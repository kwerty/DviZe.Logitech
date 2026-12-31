using Kwerty.DviZe.Common;
using Kwerty.DviZe.Linq;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Logitech.HidPP.Features.ReceiverNotifications;
using Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Threading;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.Devices;

internal sealed class LogitechStandardReceiver : Worker, ILogitechReceiver
{
    readonly LogitechDeviceContext deviceContext;
    readonly LogitechOptions options;
    readonly ILoggerFactory loggerFactory;
    readonly ILogger logger;
    readonly LogitechDeviceLogState defaultLogState;
    readonly Channel<HidPPPairingEvent> pairingEvents = Channel.CreateUnbounded<HidPPPairingEvent>();
    readonly KeyedSemaphore<int> turns = new();
    readonly Dictionary<int, DeviceBinding> deviceBindings = [];
    readonly Runner<DeviceBinding> deviceRunner;
    readonly bool isUnitAndModelFeatureShared;
    IHidPPReceiverNotificationsFeature receiverNotificationsFeature;
    IHidPPUnitAndModelFeature unitAndModelFeature;
    IDisposable pairingSubscription;
    Task backgroundTask;

    public LogitechStandardReceiver(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
    {
        this.deviceContext = deviceContext;
        this.options = options;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.CreateLogger<LogitechStandardReceiver>();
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

        isUnitAndModelFeatureShared = deviceContext.SharedFeatures.OfType<IHidPPUnitAndModelFeature>().TryFirst(out unitAndModelFeature);
    }

    public ILogitechDevice Parent => deviceContext.Parent;

    public string Name => deviceContext.Descriptor.DeviceName;

    public int InstanceId => deviceContext.InstanceId;

    public LogitechDeviceType DeviceType => deviceContext.Descriptor.DeviceType;

    public string SerialNumber => unitAndModelFeature?.SerialNumber;

    public IHidPPDevice HidPPDevice => deviceContext.HidPPDevice;

    public int? HidPPDeviceIndex => deviceContext.HidPPDeviceIndex;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        deviceContext.HidPPDevice.SetQuirkHandling(deviceContext.HidPPDeviceIndex, deviceContext.Descriptor.Quirks);

        try
        {
            receiverNotificationsFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPReceiverNotificationsFeature>(startingContext.CancellationToken).ConfigureAwait(false);

            // Uses ReceiverNotifications (0x1895) if present, otherwise falls back to HID++ 1.0, as GHUB does.
            if (receiverNotificationsFeature != null)
            {
                // Not supported by HID++ 1.0.
                unitAndModelFeature ??= await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPUnitAndModelFeature>(startingContext.CancellationToken).ConfigureAwait(false);

                pairingSubscription = await receiverNotificationsFeature.SubscribeToPairingEventsAsync(evt => pairingEvents.Writer.TryWrite(evt), startingContext.CancellationToken).ConfigureAwait(false);
            }
            else
            {
                try
                {
                    pairingSubscription = await deviceContext.HidPPDevice.SubscribeToPairingEventsAsync(evt => pairingEvents.Writer.TryWrite(evt), startingContext.CancellationToken).ConfigureAwait(false);
                }
                catch (NotSupportedException)
                {
                    throw new NotImplementedException("Misconfigured descriptor. The device isn't a receiver.");
                }
            }
        }
        catch
        {
            pairingSubscription?.Dispose();

            if (!isUnitAndModelFeatureShared)
            {
                await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            }

            await (receiverNotificationsFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            throw;
        }

        backgroundTask = startingContext.Completed.ContinueWith(_ => ProcessPairingEventsAsync(),
            CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
    }

    protected override async Task OnStoppingAsync()
    {
        pairingSubscription.Dispose();
        await backgroundTask.ConfigureAwait(false);
        await deviceRunner.DisposeAsync().ConfigureAwait(false);

        if (!isUnitAndModelFeatureShared)
        {
            await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        }

        await (receiverNotificationsFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
    }

    async Task ProcessPairingEventsAsync()
    {
        try
        {
            await foreach (var evt in pairingEvents.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
            {
                if (evt.EventType == HidPPPairingEventType.DeviceConnected)
                {
                    var deviceBinding = new DeviceBinding(this, evt.DeviceIndex, evt.WirelessProductId);
                    _ = deviceRunner.StartWorkerAsync(deviceBinding, CancellationToken.None); // Starts synchronously.
                    deviceBindings.Add(evt.DeviceIndex, deviceBinding);
                }
                else if (evt.EventType == HidPPPairingEventType.DeviceDisconnected)
                {
                    if (deviceBindings.Remove(evt.DeviceIndex, out var deviceBinding))
                    {
                        deviceBinding.TryStop();
                    }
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

    sealed class DeviceBinding(LogitechStandardReceiver receiver, int deviceIndex, int wirelessProductId)
        : LogitechDeviceBinding(receiver, receiver.deviceContext.Session, receiver.deviceContext.HidPPDevice, deviceIndex, receiver.options, receiver.loggerFactory)
    {
        protected override Task<IDisposable> TakeTurnAsync() => receiver.turns.WaitAsync(deviceIndex, Context.StoppingToken);

        protected override Task<IReadOnlyList<LogitechDeviceDescriptor>> GetCandidateDescriptorsAsync()
            => Task.FromResult(LogitechDeviceDescriptor.ResolveByWirelessOrBluetoothPid(wirelessProductId));
    }
}
