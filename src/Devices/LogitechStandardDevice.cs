using Kwerty.DviZe.Common;
using Kwerty.DviZe.Linq;
using Kwerty.DviZe.Logitech.HidPP;
using Kwerty.DviZe.Logitech.HidPP.Features;
using Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;
using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.Devices;

public class LogitechStandardDevice : Worker, ILogitechDevice
{
    private protected readonly LogitechDeviceContext deviceContext;
    private protected readonly LogitechOptions options;
    private protected readonly ILoggerFactory loggerFactory;
    private protected readonly ILogger logger;
    private protected readonly LogitechDeviceLogState defaultLogState;
    private protected IHidPPUnitAndModelFeature unitAndModelFeature;
    private protected IHidPPBatteryVoltageFeatureCommon batteryVoltageFeature;
    private protected IHidPPBatteryStatusFeatureCommon batteryStatusFeature;
    private protected IHidPPOnboardProfilesFeatureCommon onboardProfilesFeature;
    readonly bool isUnitAndModelFeatureShared;
    readonly bool isBatteryVoltageFeatureShared;

    internal LogitechStandardDevice(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
    {
        this.deviceContext = deviceContext;
        this.options = options;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.CreateLogger(GetType());
        defaultLogState = new LogitechDeviceLogState
        {
            DeviceName = deviceContext.Descriptor.DeviceName,
            DeviceInstanceId = deviceContext.InstanceId,
            HidPPDeviceInstanceId = deviceContext.HidPPDevice.InstanceId,
            HidPPDeviceIndex = deviceContext.HidPPDeviceIndex,
            HidProductId = deviceContext.HidPPDevice.HidProductId,
            HidContainerId = deviceContext.HidPPDevice.HidContainerId,
        };

        // Do not dispose. Shared features outlive the device.
        isUnitAndModelFeatureShared = deviceContext.SharedFeatures.OfType<IHidPPUnitAndModelFeature>().TryFirst(out unitAndModelFeature);
        isBatteryVoltageFeatureShared = deviceContext.SharedFeatures.OfType<IHidPPBatteryVoltageFeatureCommon>().TryFirst(out batteryVoltageFeature);
    }

    public ILogitechDevice Parent => deviceContext.Parent;

    public string Name => deviceContext.Descriptor.DeviceName;

    public int InstanceId => deviceContext.InstanceId;

    public LogitechDeviceType DeviceType => deviceContext.Descriptor.DeviceType;

    public string SerialNumber => unitAndModelFeature?.SerialNumber;

    public IHidPPDevice HidPPDevice => deviceContext.HidPPDevice;

    public int? HidPPDeviceIndex => deviceContext.HidPPDeviceIndex;

    public bool IsBatteryReportingSupported => batteryVoltageFeature != null || batteryStatusFeature != null;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        deviceContext.HidPPDevice.SetQuirkHandling(deviceContext.HidPPDeviceIndex, deviceContext.Descriptor.Quirks);

        try
        {
            // Already set where shared.
            unitAndModelFeature ??= await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPUnitAndModelFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);
            batteryVoltageFeature ??= await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPBatteryVoltageFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);

            if (batteryVoltageFeature == null)
            {
                batteryStatusFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPBatteryStatusFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);
            }

            onboardProfilesFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPOnboardProfilesFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            startingContext.Complete(ex);

            if (!isUnitAndModelFeatureShared)
            {
                await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            }

            if (!isBatteryVoltageFeatureShared)
            {
                await (batteryVoltageFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            }

            await (batteryStatusFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await (onboardProfilesFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        if (!isUnitAndModelFeatureShared)
        {
            await (unitAndModelFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        }

        if (!isBatteryVoltageFeatureShared)
        {
            await (batteryVoltageFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        }

        await (batteryStatusFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        await (onboardProfilesFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeToBatteryEventsAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));

        if (!IsBatteryReportingSupported)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        if (batteryStatusFeature != null)
        {
            return await batteryStatusFeature.SubscribeAsync(callback, cancellationToken).ConfigureAwait(false);
        }

        // No battery status feature, so the level is worked out from the battery's voltage using a curve.
        LogitechBatteryState currState = null;
        var subscription = await batteryVoltageFeature.SubscribeAsync(evt =>
        {
            var levelPercent = deviceContext.Descriptor.BatteryCurve?.CalculateLevelPercent(evt.State);
            var state = new LogitechBatteryState(evt.State.ChargingStatus, level: null, levelPercent);

            // De-duplicated, as a new voltage doesn't always give a new percentage.
            if (state != currState)
            {
                currState = state;
                callback.Invoke(new LogitechBatteryEvent(state));
            }
        }, cancellationToken).ConfigureAwait(false);

        // A subscription to BatteryVoltageV2 (0x1F20) outlives this device, as the feature is owned by the dongle.
        // This means a subscription held when the device drops off and comes back would continue to fire.
        // The simple fix is to end the subscription with the device. This makes no difference to BatteryVoltage (0x1001),
        // as its subscriptions end with the device anyway.
        Context.StoppingToken.Register(subscription.Dispose);

        return subscription;
    }

    public async Task<LogitechProfileMode> GetProfileModeAsync(CancellationToken cancellationToken = default)
    {
        if (onboardProfilesFeature == null)
        {
            return LogitechProfileMode.Fixed;
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        return await onboardProfilesFeature.GetProfileModeAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task SetProfileModeAsync(LogitechProfileMode mode, CancellationToken cancellationToken = default)
    {
        if (onboardProfilesFeature == null)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        await onboardProfilesFeature.SetProfileModeAsync(mode, cancellationToken).ConfigureAwait(false);
    }
}
