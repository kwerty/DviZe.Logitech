using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatusV2;

internal sealed partial class HidPPBatteryStatusV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPBatteryStatusV2Feature, IHidPPBatteryStatusFeatureCommon
{
    const byte fxnNotification = 0x00;
    readonly byte fxnCapabilities = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly ILogger logger = loggerFactory.CreateLogger<HidPPBatteryStatusV2FeatureWorker>();
    OnDemand<EventListener> eventListenerOnDemand;
    bool supportsBatteryLevelPercentage;

    public bool IsBatteryRechargeable { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnCapabilities);
            var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

            // Unused argument: byte 0, supported levels.
            var flags = response.Arguments[1];
            IsBatteryRechargeable = flags.IsBitSet(0);
            supportsBatteryLevelPercentage = flags.IsBitSet(1);
        }
        finally
        {
            sessionReleaser.Dispose();
        }

        var eventListenerOnDemandOptions = new OnDemandOptions { RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart };
        eventListenerOnDemand = new OnDemand<EventListener>(eventListenerOnDemandOptions, () => new EventListener(this), loggerFactory);
    }

    protected override async Task OnStoppingAsync()
    {
        await eventListenerOnDemand.DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeAsync(Action<LogitechBatteryEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        EventListener eventListener;
        IDisposable releaser;
        try
        {
            (eventListener, releaser) = await eventListenerOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        var callbackRegistration = eventListener.RegisterCallback(callback);

        return Disposable.FromCallback(() =>
        {
            callbackRegistration.Dispose();
            releaser.Dispose();
        });
    }

    LogitechBatteryState ParseCommand(HidPPCommand command)
    {
        // This feature uses function index 0x0 for both notifications and capabilities queries,
        // distinguishing between the two using SoftwareId, which is always 0x0 for notifications,
        // and should always be non-zero for capabilities queries. The one caveat: if some other
        // software on the system was to send a capabilities query with SoftwareId 0x0, the
        // response would be indistinguishable from a notification.

        LogitechChargingStatus chargingStatus;
        LogitechBatteryLevel? level = null;
        double? levelPercent = null;

        if (featureContext.FeatureVersion >= 5
            && command.Arguments[5] == 0x01) // Battery removed (v5 onwards).
        {
            chargingStatus = LogitechChargingStatus.CreateChargingStopped(LogitechChargingStoppedReason.BatteryRemoved);
            return new LogitechBatteryState(chargingStatus, level, levelPercent);
        }

        var s = command.Arguments[2];
        switch (s)
        {
            case 0x00:
                chargingStatus = LogitechChargingStatus.CreateDischarging();
                break;

            case 0x01:
                chargingStatus = LogitechChargingStatus.CreateCharging();
                break;

            case 0x02:
                chargingStatus = LogitechChargingStatus.CreateCharging(isSlowCharge: true);
                break;

            case 0x03:
                chargingStatus = LogitechChargingStatus.CreateChargingComplete();
                break;

            case 0x05:
                chargingStatus = LogitechChargingStatus.CreateCharging(isChargingWirelessly: true);
                break;

            default: // Known errors: 0x04 charging error.
                var errorCode = featureContext.Descriptor.FeatureId << 16 | s; // eg.. 0x1004_0004.
                chargingStatus = LogitechChargingStatus.CreateError(errorCode);
                return new LogitechBatteryState(chargingStatus, level, levelPercent);
        }

        if (supportsBatteryLevelPercentage)
        {
            var lp = command.Arguments[0];
            if (lp > 100)
            {
                logger.LogWarning(defaultLogState, (_, _) => $"Bogus battery level percent: {lp}.");
                return null;
            }

            levelPercent = lp / 100.0;
        }
        else
        {
            var levelByte = command.Arguments[1];
            if (levelByte.IsBitSet(0))
            {
                level = LogitechBatteryLevel.Critical;
            }
            else if (levelByte.IsBitSet(1))
            {
                level = LogitechBatteryLevel.Low;
            }
            else if (levelByte.IsBitSet(2))
            {
                level = LogitechBatteryLevel.Good;
            }
            else if (levelByte.IsBitSet(3))
            {
                level = LogitechBatteryLevel.Full;
            }
            else
            {
                logger.LogWarning(defaultLogState, (_, _) => $"Bogus battery level: 0x{levelByte:X2}.");
                return null;
            }
        }

        return new LogitechBatteryState(chargingStatus, level, levelPercent);
    }
}
