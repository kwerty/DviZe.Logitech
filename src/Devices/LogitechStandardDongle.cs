using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.Devices;

internal sealed class LogitechStandardDongle : Worker, ILogitechDongle
{
    readonly LogitechDeviceContext deviceContext;
    readonly LogitechOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly ILogger logger;
    readonly LogitechDeviceLogState defaultLogState;
    readonly Channel<HidPPLinkEvent> linkEvents = Channel.CreateUnbounded<HidPPLinkEvent>();
    readonly SemaphoreSlim turns = new(1);
    readonly Runner<DeviceBinding> deviceRunner;
    IHidPPBatteryVoltageV2Feature batteryVoltageFeature;
    IDisposable linkSubscription;
    Task backgroundTask;

    public LogitechStandardDongle(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
    {
        this.deviceContext = deviceContext;
        this.options = options;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.CreateLogger<LogitechStandardDongle>();
        defaultLogState = new LogitechDeviceLogState
        {
            DeviceName = deviceContext.Descriptor.DeviceName,
            DeviceInstanceId = deviceContext.InstanceId,
            HidPPDeviceInstanceId = deviceContext.HidPPDevice.InstanceId,
            HidPPDeviceIndex = deviceContext.HidPPDeviceIndex,
            HidProductId = deviceContext.HidPPDevice.HidProductId,
            HidContainerId = deviceContext.HidPPDevice.HidContainerId,
        };
        deviceRunner = new Runner<DeviceBinding>(loggerFactory);
    }

    public ILogitechDevice Parent => deviceContext.Parent;

    public string Name => deviceContext.Descriptor.DeviceName;

    public int InstanceId => deviceContext.InstanceId;

    public LogitechDeviceType DeviceType => deviceContext.Descriptor.DeviceType;

    public IHidPPDevice HidPPDevice => deviceContext.HidPPDevice;

    public int? HidPPDeviceIndex => deviceContext.HidPPDeviceIndex;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        deviceContext.HidPPDevice.SetQuirkHandling(deviceContext.HidPPDeviceIndex, deviceContext.Descriptor.Quirks);

        if (deviceContext.Descriptor.Children.Count == 0)
        {
            throw new NotImplementedException("Misconfigured descriptor. A dongle requires Children.");
        }

        try
        {
            batteryVoltageFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPBatteryVoltageV2Feature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false)
                ?? throw new NotImplementedException("Misconfigured descriptor. A dongle requires BatteryVoltageV2 (0x1F20).");

            linkSubscription = await batteryVoltageFeature.SubscribeToLinkEventsAsync(evt => linkEvents.Writer.TryWrite(evt), startingContext.CancellationToken).ConfigureAwait(false);
        }
        catch
        {
            await (batteryVoltageFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            throw;
        }

        backgroundTask = startingContext.Completed.ContinueWith(_ => ProcessLinkEventsAsync(),
            CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
    }

    protected override async Task OnStoppingAsync()
    {
        linkSubscription.Dispose();
        await backgroundTask.ConfigureAwait(false);
        await deviceRunner.DisposeAsync().ConfigureAwait(false);
        await batteryVoltageFeature.DisposeAsync().ConfigureAwait(false);
    }

    async Task ProcessLinkEventsAsync()
    {
        try
        {
            DeviceBinding currBinding = null;

            await foreach (var evt in linkEvents.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
            {
                if (evt.IsConnected)
                {
                    currBinding = new DeviceBinding(this);
                    _ = deviceRunner.StartWorkerAsync(currBinding, CancellationToken.None); // Starts synchronously.
                }
                else
                {
                    currBinding.TryStop();
                    currBinding = null;
                }
            }
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            logger.LogCritical(defaultLogState, ex, static (_, _) => "Unhandled exception in background task.");
        }
    }

    sealed class DeviceBinding(LogitechStandardDongle dongle)
        : LogitechDeviceBinding(dongle, dongle.deviceContext.Session, dongle.deviceContext.HidPPDevice, dongle.deviceContext.HidPPDeviceIndex,
            dongle.options, dongle.loggerFactory)
    {
        protected override async Task<IDisposable> TakeTurnAsync()
        {
            await dongle.turns.WaitAsync(Context.StoppingToken).ConfigureAwait(false);
            return Disposable.FromCallback(() => dongle.turns.Release());
        }

        protected override Task<IReadOnlyList<LogitechDeviceDescriptor>> GetCandidateDescriptorsAsync()
            => Task.FromResult(dongle.deviceContext.Descriptor.Children);

        protected override IReadOnlyList<IHidPPFeature> GetSharedFeatures() => [.. base.GetSharedFeatures(), dongle.batteryVoltageFeature];
    }
}
