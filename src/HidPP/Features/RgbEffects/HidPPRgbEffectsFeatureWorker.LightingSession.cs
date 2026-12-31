using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

partial class HidPPRgbEffectsFeatureWorker
{
    sealed class LightingSession : Worker, IHidPPLightingSession, IHidPPLightingSessionCommon
    {
        readonly HidPPRgbEffectsFeatureWorker feature;
        readonly ILogger logger;
        readonly OnDemand<EventListener> eventListenerOnDemand;
        HidPPDeviceSession deviceSession;
        IDisposable deviceSessionReleaser;

        public LightingSession(HidPPRgbEffectsFeatureWorker feature)
        {
            this.feature = feature;
            logger = feature.loggerFactory.CreateLogger<LightingSession>();

            var eventListenerOnDemandOptions = new OnDemandOptions { RetryPolicy = OnDemandRetryPolicy.RetryAfterWorkerFailedToStart };
            eventListenerOnDemand = new OnDemand<EventListener>(eventListenerOnDemandOptions, CreateEventListener, feature.loggerFactory);
        }

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (deviceSession, deviceSessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: true, syncEventsEnabled: false, startingContext.CancellationToken).ConfigureAwait(false);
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
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: false, syncEventsEnabled: false, CancellationToken.None).ConfigureAwait(false);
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
            HidPPRgbEffectPersistence persistence = HidPPRgbEffectPersistence.Ram,
            CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(parameters.Length, 10, nameof(parameters));

            if (!feature.effects.TryGetValue((zone, effect), out var effectInfo))
            {
                throw new NotSupportedException();
            }

            await SetEffectAsyncCore(effectInfo, parameters, persistence, cancellationToken).ConfigureAwait(false);
        }

        async Task IHidPPLightingSessionCommon.SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(effect, nameof(effect));

            if (!feature.effects.TryGetValue((zone, (HidPPRgbEffect)effect.EffectType), out var effectInfo))
            {
                throw new NotSupportedException();
            }

            await SetEffectAsyncCore(effectInfo, effect.EncodeParameters(), HidPPRgbEffectPersistence.Ram, cancellationToken).ConfigureAwait(false);
        }

        async Task SetEffectAsyncCore(HidPPRgbEffectInfo effectInfo, ReadOnlyMemory<byte> parameters, HidPPRgbEffectPersistence persistence, CancellationToken cancellationToken)
        {
            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSetZoneEffect, argumentCount: 13);
            command.Arguments[0] = effectInfo.zone.zoneIndex;
            command.Arguments[1] = effectInfo.effectIndex;
            parameters.Span.CopyTo(command.Arguments.AsSpan(2)); // param1 to param10.
            command.Arguments[12] = MapPersistence(persistence);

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

            if (!feature.indexesByLocation.TryGetValue(zone, out var zoneIndex))
            {
                throw new NotSupportedException();
            }

            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSynchronizeEffect, argumentCount: 3);
            command.Arguments[0] = zoneIndex;
            // The spec's table incorrectly lists driftValue at bytes 2-3.
            BinaryPrimitives.WriteInt16BigEndian(command.Arguments.AsSpan(1, 2), (short)correctionMs); // driftValue: signed ms.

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

        EventListener CreateEventListener() => new(feature, deviceSession);

        static byte MapPersistence(HidPPRgbEffectPersistence persistence)
        {
            // As per the spec, 0 = RAM, 1 = RAM and EEPROM, 2 = EEPROM.
            return persistence switch
            {
                HidPPRgbEffectPersistence.Ram => 0,
                HidPPRgbEffectPersistence.Eeprom => 2,
                HidPPRgbEffectPersistence.RamAndEeprom => 1,
                _ => throw new NotImplementedException(),
            };
        }
    }
}
