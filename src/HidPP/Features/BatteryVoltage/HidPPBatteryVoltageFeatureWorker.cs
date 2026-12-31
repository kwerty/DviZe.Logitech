using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltage;

internal sealed partial class HidPPBatteryVoltageFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPBatteryVoltageFeature, IHidPPBatteryVoltageFeatureCommon
{
    const byte fxnNotification = 0x00;
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly HidPPOptions options = options;
    OnDemand<EventListener> eventListenerOnDemand;

    protected override Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var eventListenerOnDemandOptions = new OnDemandOptions { RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart };
        eventListenerOnDemand = new OnDemand<EventListener>(eventListenerOnDemandOptions, () => new EventListener(this), loggerFactory);
        return Task.CompletedTask;
    }

    protected override async Task OnStoppingAsync()
    {
        await eventListenerOnDemand.DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken = default)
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

    HidPPBatteryVoltageState ParseCommand(HidPPCommand command)
    {
        LogitechChargingStatus chargingStatus;

        var flags = command.Arguments[2];
        // Unused flag: bit 5, critical level.

        if (flags.IsBitSet(7))
        {
            var s = flags & 0b00000111; // Least significant 3 bits.

            switch (s)
            {
                case 0x00 when flags.IsBitSet(4):
                    chargingStatus = LogitechChargingStatus.CreateCharging(isSlowCharge: true);
                    break;

                case 0x00 when flags.IsBitSet(3):
                    chargingStatus = LogitechChargingStatus.CreateCharging(isFastCharge: true);
                    break;

                case 0x00:
                    chargingStatus = LogitechChargingStatus.CreateCharging();
                    break;

                case 0x01:
                    chargingStatus = LogitechChargingStatus.CreateChargingComplete();
                    break;

                case 0x02:
                    chargingStatus = LogitechChargingStatus.CreateChargingStopped(LogitechChargingStoppedReason.Unspecified);
                    break;

                default: // Known errors: 0x07 hardware error.
                    var errorCode = featureContext.Descriptor.FeatureId << 16 | s; // eg.. 0x1001_0007.
                    chargingStatus = LogitechChargingStatus.CreateError(errorCode);
                    return new HidPPBatteryVoltageState(chargingStatus, voltage: 0);
            }
        }
        else
        {
            chargingStatus = LogitechChargingStatus.CreateDischarging();
        }

        var voltage = BinaryPrimitives.ReadUInt16BigEndian(command.Arguments.AsSpan(0, 2));
        return new HidPPBatteryVoltageState(chargingStatus, voltage);
    }
}
