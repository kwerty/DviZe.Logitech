using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatus;

internal sealed partial class HidPPBatteryStatusFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPBatteryStatusFeature, IHidPPBatteryStatusFeatureCommon
{
    const byte fxnNotification = 0x00;
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnCapabilities = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly ILogger logger = loggerFactory.CreateLogger<HidPPBatteryStatusFeatureWorker>();
    OnDemand<EventListener> eventListenerOnDemand;
    int numLevels;
    bool mileageFlag;

    public bool IsBatteryRechargeable { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnCapabilities);
            var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

            numLevels = response.Arguments[0];
            var flags = response.Arguments[1];
            // Unused flag: bit 0, disable battery OSD.
            mileageFlag = flags.IsBitSet(1);
            IsBatteryRechargeable = flags.IsBitSet(2);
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
        LogitechChargingStatus chargingStatus;
        LogitechBatteryLevel? level = null;
        double? levelPercent = null;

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
                chargingStatus = LogitechChargingStatus.CreateCharging(isChargingAlmostComplete: true);
                break;

            case 0x03:
                chargingStatus = LogitechChargingStatus.CreateChargingComplete();
                break;

            case 0x04:
                chargingStatus = LogitechChargingStatus.CreateCharging(isSlowCharge: true);
                break;

            default: // Known errors: 0x05 invalid battery type, 0x06 thermal error, 0x07 other charging error.
                var errorCode = featureContext.Descriptor.FeatureId << 16 | s; // eg.. 0x1000_0005.
                chargingStatus = LogitechChargingStatus.CreateError(errorCode);
                return new LogitechBatteryState(chargingStatus, level, levelPercent);
        }

        var currLevel = command.Arguments[0];
        // Unused argument: byte 1, next level.

        if (currLevel > 100)
        {
            logger.LogWarning(defaultLogState, (_, _) => $"Bogus battery level: {currLevel}.");
            return null;
        }

        if (currLevel > 0) // As per spec, 0 means unknown (not 0%).
        {
            if (numLevels >= 10
                && mileageFlag)
            {
                // With 10 or more levels and mileage enabled, the value is treated as a percentage.
                // This matches the spec, but deviates from GHUB and Options+, which only ever show a coarse level.
                levelPercent = currLevel / 100.0;
            }
            else if (numLevels == 2)
            {
                // Matches the levels Logitech Options uses for its battery icon exactly.
                level = currLevel <= 10 ? LogitechBatteryLevel.Critical : LogitechBatteryLevel.Good;
            }
            else
            {
                // One rule for every other device: the spec's bands, but with Critical at 15 instead of 10, as GHUB has it.
                // Logitech Options and Options+ keep it at 10, so for certain devices we could show Critical slightly
                // sooner than they do.
                level = currLevel switch
                {
                    <= 15 => LogitechBatteryLevel.Critical,
                    <= 30 => LogitechBatteryLevel.Low,
                    <= 80 => LogitechBatteryLevel.Good,
                    _ => LogitechBatteryLevel.Full,
                };
            }
        }

        return new LogitechBatteryState(chargingStatus, level, levelPercent);
    }
}
