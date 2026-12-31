using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;

internal sealed partial class HidPPBatteryVoltageV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPBatteryVoltageV2Feature, IHidPPBatteryVoltageFeatureCommon
{
    const byte fxnNotification = 0x00;
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly HidPPOptions options = options;
    OnDemand<LinkEventListener> linkEventListenerOnDemand;
    OnDemand<BatteryEventListener> batteryEventListenerOnDemand;

    protected override Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var onDemandOptions = new OnDemandOptions { RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart };
        linkEventListenerOnDemand = new OnDemand<LinkEventListener>(onDemandOptions, () => new LinkEventListener(this), loggerFactory);
        batteryEventListenerOnDemand = new OnDemand<BatteryEventListener>(onDemandOptions, () => new BatteryEventListener(this), loggerFactory);
        return Task.CompletedTask;
    }

    protected override async Task OnStoppingAsync()
    {
        await linkEventListenerOnDemand.DisposeAsync().ConfigureAwait(false);
        await batteryEventListenerOnDemand.DisposeAsync().ConfigureAwait(false);
    }

    public async Task<IDisposable> SubscribeToLinkEventsAsync(Action<HidPPLinkEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        LinkEventListener linkEventListener;
        IDisposable releaser;
        try
        {
            (linkEventListener, releaser) = await linkEventListenerOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        var callbackRegistration = linkEventListener.RegisterCallback(callback);

        return Disposable.FromCallback(() =>
        {
            callbackRegistration.Dispose();
            releaser.Dispose();
        });
    }

    public async Task<IDisposable> SubscribeToBatteryEventsAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(callback, nameof(callback));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        BatteryEventListener batteryEventListener;
        IDisposable releaser;
        try
        {
            (batteryEventListener, releaser) = await batteryEventListenerOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }

        var callbackRegistration = batteryEventListener.RegisterCallback(callback);

        return Disposable.FromCallback(() =>
        {
            callbackRegistration.Dispose();
            releaser.Dispose();
        });
    }

    Task<IDisposable> IHidPPBatteryVoltageFeatureCommon.SubscribeAsync(Action<HidPPBatteryVoltageEvent> callback, CancellationToken cancellationToken)
        => SubscribeToBatteryEventsAsync(callback, cancellationToken);

    HidPPBatteryVoltageState ParseCommand(HidPPCommand command)
    {
        // flags: bit 0 = device connected, bit 1 = charging, bit 2 = charging complete (v3 onwards).
        var flags = command.Arguments[2];
        if (!flags.IsBitSet(0))
        {
            return null; // The device is disconnected.
        }

        LogitechChargingStatus chargingStatus;
        if (featureContext.FeatureVersion >= 3
            && flags.IsBitSet(2))
        {
            chargingStatus = LogitechChargingStatus.CreateChargingComplete();
        }
        else if (flags.IsBitSet(1))
        {
            chargingStatus = LogitechChargingStatus.CreateCharging();
        }
        else
        {
            chargingStatus = LogitechChargingStatus.CreateDischarging();
        }

        var voltage = BinaryPrimitives.ReadUInt16BigEndian(command.Arguments.AsSpan(0, 2));
        return new HidPPBatteryVoltageState(chargingStatus, voltage);
    }
}
