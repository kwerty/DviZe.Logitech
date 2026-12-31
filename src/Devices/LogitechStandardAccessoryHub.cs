using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;
using Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;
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

public class LogitechStandardAccessoryHub : LogitechStandardDevice, ILogitechAccessoryHub
{
    readonly Channel<HidPPSubdeviceEvent> subdeviceEvents = Channel.CreateUnbounded<HidPPSubdeviceEvent>();
    readonly KeyedSemaphore<int> turns = new();
    readonly Dictionary<int, DeviceBinding> deviceBindings = [];
    readonly Runner<DeviceBinding> deviceRunner;
    IHidPPSubdevicesFeature subdevicesFeature;
    IDisposable subdeviceSubscription;
    Task backgroundTask;

    internal LogitechStandardAccessoryHub(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
        deviceRunner = new Runner<DeviceBinding>(loggerFactory);
    }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        await base.OnStartingAsync(startingContext).ConfigureAwait(false);
        if (startingContext.Completed.IsFaulted)
        {
            return;
        }

        try
        {
            subdevicesFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPSubdevicesFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false)
                ?? throw new NotImplementedException("Misconfigured descriptor. An accessory hub requires Subdevices (0x0009).");

            subdeviceSubscription = await subdevicesFeature.SubscribeAsync(evt => subdeviceEvents.Writer.TryWrite(evt), startingContext.CancellationToken).ConfigureAwait(false);

            backgroundTask = startingContext.Completed.ContinueWith(_ => ProcessSubdeviceEventsAsync(),
                CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
        }
        catch (Exception ex)
        {
            startingContext.Complete(ex);
            subdeviceSubscription?.Dispose();
            await (subdevicesFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await base.OnStoppingAsync().ConfigureAwait(false);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        subdeviceSubscription.Dispose();
        await backgroundTask.ConfigureAwait(false);
        await deviceRunner.DisposeAsync().ConfigureAwait(false);
        await subdevicesFeature.DisposeAsync().ConfigureAwait(false);
        await base.OnStoppingAsync().ConfigureAwait(false);
    }

    async Task ProcessSubdeviceEventsAsync()
    {
        try
        {
            await foreach (var evt in subdeviceEvents.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
            {
                if (evt.EventType == HidPPSubdeviceEventType.DeviceConnected)
                {
                    var deviceBinding = new DeviceBinding(this, evt.DeviceIndex);
                    _ = deviceRunner.StartWorkerAsync(deviceBinding, CancellationToken.None); // Starts synchronously.
                    deviceBindings.Add(evt.DeviceIndex, deviceBinding);
                }
                else if (evt.EventType == HidPPSubdeviceEventType.DeviceDisconnected)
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

    sealed class DeviceBinding(LogitechStandardAccessoryHub hub, int deviceIndex)
        : LogitechDeviceBinding(hub, hub.deviceContext.Session, hub.deviceContext.HidPPDevice, deviceIndex, hub.options, hub.loggerFactory)
    {
        protected override Task<IDisposable> TakeTurnAsync() => hub.turns.WaitAsync(deviceIndex, Context.StoppingToken);

        protected override async Task<IReadOnlyList<LogitechDeviceDescriptor>> GetCandidateDescriptorsAsync()
        {
            var unitAndModelFeature = await GetUnitAndModelFeatureAsync().ConfigureAwait(false)
                ?? throw new LogitechException("Accessory identification requires UnitAndModel (0x0003).");

            if (unitAndModelFeature.Transports == HidPPTransports.Accessory) // Matched exactly, as GHUB does.
            {
                return LogitechDeviceDescriptor.ResolveByAccessoryPid(unitAndModelFeature.AccessoryProductId.Value);
            }
            else
            {
                var firmwareEntities = await unitAndModelFeature.GetFirmwareEntitiesAsync(Context.StoppingToken).ConfigureAwait(false);
                var activeFirmwareEntity = firmwareEntities.FirstOrDefault(x => x.IsActive)
                    ?? throw new LogitechException("Accessory identification failed.");

                // FirmwareNumber is a packed BCD number.
                var firmwareName = $"{activeFirmwareEntity.FirmwarePrefix}{activeFirmwareEntity.FirmwareNumber:X2}";
                return LogitechDeviceDescriptor.ResolveByAccessoryFirmwareName(firmwareName);
            }
        }
    }
}
