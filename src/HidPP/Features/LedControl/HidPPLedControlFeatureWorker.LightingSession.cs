using Kwerty.DviZe.Color;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Threading;
using System.Threading.Tasks;
using static Kwerty.DviZe.Logitech.LogitechLightingUtils;

namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

partial class HidPPLedControlFeatureWorker
{
    sealed class LightingSession(HidPPLedControlFeatureWorker feature) : Worker, IHidPPLedLightingSession, IHidPPLightingSessionCommon
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<LightingSession>();
        HidPPDeviceSession deviceSession;
        IDisposable deviceSessionReleaser;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (deviceSession, deviceSessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: true, startingContext.CancellationToken).ConfigureAwait(false);
            }
            catch
            {
                deviceSessionReleaser.Dispose();
                throw;
            }
        }

        protected override async Task OnStoppingAsync()
        {
            try
            {
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: false, CancellationToken.None).ConfigureAwait(false);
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

        public async Task SetLedModeAsync(HidPPLed led, HidPPLedMode mode, int param1, int param2, int param3,
            CancellationToken cancellationToken = default)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(param1, 0, ushort.MaxValue, nameof(param1));
            ArgumentOutOfRangeException.ThrowIfOutOfRange(param2, 0, ushort.MaxValue, nameof(param2));
            ArgumentOutOfRangeException.ThrowIfOutOfRange(param3, 0, ushort.MaxValue, nameof(param3));

            if (!feature.ledsByType.TryGetValue(led, out var ledInfo))
            {
                throw new NotSupportedException();
            }

            await SetLedModeAsyncCore(ledInfo, mode, param1, param2, param3, cancellationToken).ConfigureAwait(false);
        }

        async Task SetLedModeAsyncCore(HidPPLedInfo ledInfo, HidPPLedMode mode, int param1, int param2, int param3, CancellationToken cancellationToken)
        {
            LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

            var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSetLedState, argumentCount: 9);
            command.Arguments[0] = ledInfo.ledIndex;
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(1, 2), (ushort)mode);
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(3, 2), (ushort)param1);
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(5, 2), (ushort)param2);
            BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(7, 2), (ushort)param3);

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

        async Task IHidPPLightingSessionCommon.SetEffectAsync(LogitechRgbEffectZone zone, LogitechRgbEffect effect,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(effect, nameof(effect));

            if (!feature.ledsByEffect.TryGetValue((zone, effect.EffectType), out var ledInfo))
            {
                throw new NotSupportedException();
            }

            // Breathing mode emulates Unlit, FixedColor and Breathing, the first two through undocumented behaviors.
            // Sending a brightness of 0 emulates Unlit, and a period of 0 emulates FixedColor. GHUB does exactly this.
            var color = DviZeColor.Black;
            var periodMs = 0;

            if (effect is LogitechRgbEffect.FixedColor fixedColor)
            {
                color = fixedColor.Color;
            }
            else if (effect is LogitechRgbEffect.Breathing breathing)
            {
                color = breathing.Color;
                periodMs = breathing.PeriodMs;
            }

            var brightness = ScaleRgbByAlpha(ToMonochromeColor(color)).R; // R/G/B are equal once monochrome.

            await SetLedModeAsyncCore(ledInfo, HidPPLedMode.Breathing, brightness, periodMs, param3: 0, cancellationToken).ConfigureAwait(false);
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            Context.TryStop();
            await Context.Stopped.ConfigureAwait(false);
        }
    }
}
