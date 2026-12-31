using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Threading;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

partial class HidPPRgbEffectsV2FeatureWorker
{
    sealed class LightingSession : Worker, IHidPPLightingSessionV2, IHidPPLightingSessionCommon
    {
        readonly HidPPRgbEffectsV2FeatureWorker feature;
        readonly ILogger logger;
        readonly OnDemand<EventListener> eventListenerOnDemand;
        internal readonly AsyncLazy<object> powerModeControlClaim;
        HidPPDeviceSession deviceSession;
        IDisposable deviceSessionReleaser;

        public LightingSession(HidPPRgbEffectsV2FeatureWorker feature)
        {
            this.feature = feature;
            logger = feature.loggerFactory.CreateLogger<LightingSession>();

            var eventListenerOnDemandOptions = new OnDemandOptions { RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart };
            eventListenerOnDemand = new OnDemand<EventListener>(eventListenerOnDemandOptions, CreateEventListener, feature.loggerFactory);

            // Power mode control is claimed lazily and held until the session ends.
            powerModeControlClaim = new AsyncLazy<object>(async ct =>
            {
                using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, ct);
                try
                {
                    // swControlFlags: Bit 0 = All clusters, bit 1 = Power modes.
                    await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0b11, eventsNotificationFlags: 0, linkedCts.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
                {
                    throw new LogitechException();
                }

                return null;
            }, canRetry: true);
        }

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (deviceSession, deviceSessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                // swControlFlags: Bit 0 = All clusters.
                await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0b1, eventsNotificationFlags: 0, startingContext.CancellationToken).ConfigureAwait(false);
            }
            catch
            {
                deviceSessionReleaser.Dispose();
                throw;
            }
        }

        protected override async Task OnStoppingAsync()
        {
            await eventListenerOnDemand.DisposeAsync().ConfigureAwait(false);

            try
            {
                await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0, eventsNotificationFlags: 0, CancellationToken.None).ConfigureAwait(false);
            }
            catch (LogitechException ex)
            {
                if (!feature.Context.StoppingToken.IsCancellationRequested)
                {
                    logger.LogWarning(feature.defaultLogState, ex, static (_, _) => "Failed to release SW control.");
                }
            }

            deviceSessionReleaser.Dispose();
        }

        public async Task SetEffectAsync(LogitechRgbEffectZone zone, HidPPRgbEffect effect, ReadOnlyMemory<byte> parameters,
            HidPPRgbPowerMode powerMode = HidPPRgbPowerMode.FullPower,
            HidPPRgbEffectPersistence persistence = HidPPRgbEffectPersistence.Ram,
            CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(parameters.Length, 10, nameof(parameters));
            ArgumentOutOfRangeException.ThrowIfEqual(powerMode, HidPPRgbPowerMode.PowerOff, nameof(powerMode));

            if (!feature.effects.TryGetValue((zone, effect), out var effectInfo))
            {
                throw new NotSupportedException();
            }

            await SetEffectAsyncCore(effectInfo, parameters, powerMode, persistence, cancellationToken).ConfigureAwait(false);
        }

        async Task IHidPPLightingSessionCommon.SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(effect, nameof(effect));

            if (!feature.effects.TryGetValue((zone, MapEffectType(effect.EffectType)), out var effectInfo))
            {
                throw new NotSupportedException();
            }

            await SetEffectAsyncCore(effectInfo, effect.EncodeParameters(), HidPPRgbPowerMode.FullPower, HidPPRgbEffectPersistence.Ram, cancellationToken).ConfigureAwait(false);
        }

        async Task SetEffectAsyncCore(HidPPRgbEffectInfoV2 effectInfo, ReadOnlyMemory<byte> parameters, HidPPRgbPowerMode powerMode,
            HidPPRgbEffectPersistence persistence, CancellationToken cancellationToken)
        {
            // effectInfo.cluster.IsEepromSupported isn't checked; it's left to the caller to decide whether to trust it.

            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSetRgbClusterEffect, argumentCount: 13);
            command.Arguments[0] = effectInfo.cluster.clusterIndex;
            command.Arguments[1] = effectInfo.effectIndex;
            parameters.Span.CopyTo(command.Arguments.AsSpan(2)); // param1 onwards.

            command.Arguments[12] = byte.FromBits(
                persistence == HidPPRgbEffectPersistence.Ram || persistence == HidPPRgbEffectPersistence.RamAndEeprom, // Bit 0 = RAM.
                persistence == HidPPRgbEffectPersistence.Eeprom || persistence == HidPPRgbEffectPersistence.RamAndEeprom, // Bit 1 = EEPROM.
                powerMode == HidPPRgbPowerMode.PowerSave); // Bit 2 = Power Save.

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);
            try
            {
                _ = await deviceSession.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
                throw new LogitechException();
            }
        }

        public async Task ClaimPowerModeControlAsync(CancellationToken cancellationToken = default)
        {
            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            await powerModeControlClaim.GetValueAsync(cancellationToken).ConfigureAwait(false);
        }

        public async Task SetPowerModeAsync(HidPPRgbPowerMode powerMode, CancellationToken cancellationToken = default)
        {
            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var ct = cancellationToken;

            if (!powerModeControlClaim.TryGetValue(out _))
            {
                await powerModeControlClaim.GetValueAsync(ct).ConfigureAwait(false);
                ct = CancellationToken.None;
            }

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnManageRgbPowerMode, argumentCount: 2);
            command.Arguments[0] = 0x01; // getOrSet: 0x01 = Set.
            command.Arguments[1] = (byte)powerMode; // rgbPowerMode: 0x01 = Full RGB, 0x02 = Power Save, 0x03 = Power Off.

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, ct);
            try
            {
                _ = await deviceSession.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
                throw new LogitechException();
            }
        }

        public async Task<IDisposable> SubscribeToIdleEventsAsync(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(callback, nameof(callback));

            var (eventListener, releaser) = await GetEventListenerAsync(cancellationToken).ConfigureAwait(false);

            var callbackRegistration = eventListener.RegisterIdleCallback(callback);

            return Disposable.FromCallback(() =>
            {
                callbackRegistration.Dispose();
                releaser.Dispose();
            });
        }

        public async Task<IDisposable> SubscribeToEffectSyncEventsAsync(Action<HidPPRgbEffectSyncEvent> callback, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(callback, nameof(callback));

            // feature.IsEffectSyncSupported isn't checked; it's left to the caller to decide whether to trust it.

            var (eventListener, releaser) = await GetEventListenerAsync(cancellationToken).ConfigureAwait(false);

            var callbackRegistration = eventListener.RegisterEffectSyncCallback(callback);

            return Disposable.FromCallback(() =>
            {
                callbackRegistration.Dispose();
                releaser.Dispose();
            });
        }

        public async Task CorrectEffectDriftAsync(LogitechRgbEffectZone zone, int correctionMs, CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(correctionMs, short.MinValue, short.MaxValue, nameof(correctionMs));

            // feature.IsEffectSyncSupported isn't checked; it's left to the caller to decide whether to trust it.

            if (feature.featureContext.DeviceQuirks.HasFlag(LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped))
            {
                zone = SwapPrimaryAndLogo(zone);
            }

            if (!feature.indexesByLocation.TryGetValue(zone, out var clusterIndex))
            {
                throw new NotSupportedException();
            }

            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSetEffectSyncCorrection, argumentCount: 4);
            command.Arguments[0] = clusterIndex; // rgbClusterIndex: 0xFF = All clusters.
            // Unused argument: byte 1, reserved.
            BinaryPrimitives.WriteInt16BigEndian(command.Arguments.AsSpan(2, 2), (short)correctionMs); // driftValue: signed ms.

            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);
            try
            {
                _ = await deviceSession.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
                throw new LogitechException();
            }
        }

        async Task<WorkerLease<EventListener>> GetEventListenerAsync(CancellationToken cancellationToken)
        {
            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            try
            {
                return await eventListenerOnDemand.LeaseAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (ObjectDisposedException) when (Context.StoppingToken.IsCancellationRequested)
            {
                throw new LogitechException();
            }
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            Context.TryStop();
            await Context.Stopped.ConfigureAwait(false);
        }

        EventListener CreateEventListener() => new(feature, this, deviceSession);
    }
}
