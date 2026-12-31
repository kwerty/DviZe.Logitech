using Kwerty.DviZe.Color;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Logitech.HidPP.Features;
using Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.Devices;

partial class LogitechStandardRgbDevice
{
    private protected sealed class LightingSession(LogitechStandardRgbDevice device) : Worker
    {
        readonly ILogger logger = device.loggerFactory.CreateLogger<LightingSession>();
        readonly SemaphoreSlim semaphore = new(1);
        readonly Channel<HidPPRgbEffectSyncEvent> effectSyncEvents = Channel.CreateUnbounded<HidPPRgbEffectSyncEvent>();
        readonly Dictionary<LogitechRgbEffectZone, ZoneState> syncedZones = [];
        IHidPPLightingSessionCommon hidPPLightingSession;
        IDisposable effectSyncSubscription;
        Task backgroundTask;
        bool isPoweredOff;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            hidPPLightingSession = await device.rgbEffectsFeature.GetLightingSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                // No cancellation past this point.

                if (device.deviceContext.Descriptor.IsRgbPowerSavingSupported) // The device's start confirmed the feature supports it.
                {
                    // Kicks the device out of idle by restarting its idle timers.
                    await device.rgbEffectsFeature.SetIdleTimeoutsAsync(device.options.DeviceIdleTimeouts, CancellationToken.None).ConfigureAwait(false);

                    // Switches to Full Power in case the device was left in Power Save or Off. Set after the idle timers, as Full Power set
                    // on an idle device causes it to falsely report active, then idle again within about a second (the G915 TKL).
                    await hidPPLightingSession.SetPowerModeAsync(HidPPRgbPowerMode.FullPower, CancellationToken.None).ConfigureAwait(false);
                }

                effectSyncSubscription = await hidPPLightingSession.SubscribeToEffectSyncEventsAsync(evt => effectSyncEvents.Writer.TryWrite(evt), CancellationToken.None).ConfigureAwait(false);
            }
            catch
            {
                await hidPPLightingSession.DisposeAsync().ConfigureAwait(false);
                throw;
            }

            backgroundTask = startingContext.Completed.ContinueWith(_ => ProcessEffectSyncEventsAsync(),
                CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
        }

        protected override async Task OnStoppingAsync()
        {
            effectSyncSubscription.Dispose();
            await backgroundTask.ConfigureAwait(false);
            await hidPPLightingSession.DisposeAsync().ConfigureAwait(false);
        }

        async Task ProcessEffectSyncEventsAsync()
        {
            try
            {
                await foreach (var evt in effectSyncEvents.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
                {
                    await semaphore.WaitAsync(Context.StoppingToken).ConfigureAwait(false);
                    try
                    {
                        if (!syncedZones.TryGetValue(evt.Zone, out var zoneState) // No synced effect on the zone.
                            || evt.Timestamp < zoneState.ValidFrom) // Received before the zone was last set.
                        {
                            continue;
                        }

                        var driftMs = device.options.RgbEffectClock.GetElapsedMs(zoneState.EffectPeriodMs, evt.Timestamp) - evt.ElapsedMs;

                        // While an effect catches up after a correction, the device may report a position
                        // past the end of its period. Ignored, as GHUB does.
                        if (Math.Abs(driftMs) >= zoneState.EffectPeriodMs)
                        {
                            continue;
                        }

                        // The effect is sped up or slowed down, whichever is the smaller correction, as GHUB does.
                        if (Math.Abs(driftMs) > (zoneState.EffectPeriodMs * 0.5))
                        {
                            driftMs -= Math.Sign(driftMs) * zoneState.EffectPeriodMs;
                        }

                        // A drift within 3% of the effect's period is ignored, as GHUB does.
                        if (Math.Abs(driftMs) <= (zoneState.EffectPeriodMs * 0.03))
                        {
                            continue;
                        }

                        try
                        {
                            await hidPPLightingSession.CorrectEffectDriftAsync(evt.Zone, driftMs, Context.StoppingToken).ConfigureAwait(false);

                            logger.LogDebug(device.defaultLogState, (_, _) => $"Corrected {zoneState.Effect} drift on {evt.Zone} by {driftMs}ms.");
                        }
                        catch (LogitechException ex)
                        {
                            logger.LogWarning(device.defaultLogState, ex, (_, _) => $"Failed to correct {zoneState.Effect} drift on {evt.Zone}.");

                            // Correction is attempted again on the next sync event.
                        }
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                logger.LogCritical(device.defaultLogState, ex, static (_, _) => "Unhandled exception in background task.");
            }
        }

        // Assumes the caller is passing an effect from the descriptor's effect table, converted to monochrome where applicable.
        internal async Task SetEffectAsyncCore(LogitechRgbEffectZone zone, LogitechRgbEffect effect, CancellationToken cancellationToken)
        {
            await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var ct = cancellationToken;

                if (await PowerOnAsync(ct).ConfigureAwait(false))
                {
                    ct = CancellationToken.None;
                }

                await hidPPLightingSession.SetEffectAsync(zone, effect, ct).ConfigureAwait(false);

                if (zone == LogitechRgbEffectZone.All)
                {
                    syncedZones.Clear();
                }
                else
                {
                    syncedZones.Remove(zone);
                    syncedZones.Remove(LogitechRgbEffectZone.All);
                }

                if (effect.SyncPeriodMs.HasValue)
                {
                    syncedZones.Add(zone, new ZoneState(effect.EffectType, effect.SyncPeriodMs.Value, Stopwatch.GetTimestamp()));
                }
            }
            finally
            {
                semaphore.Release();
            }
        }

        // Assumes the caller has checked that per-key lighting is supported via the descriptor, and is passing only the
        // layout's keys, with colors converted to monochrome where applicable, then composited over black.
        internal async Task SetPerKeyLightingAsyncCore(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors,
            LogitechKeyboardLayout keyboardLayout, CancellationToken cancellationToken)
        {
            await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var ct = cancellationToken;

                if (await PowerOnAsync(ct).ConfigureAwait(false))
                {
                    ct = CancellationToken.None;
                }

                await device.perKeyLightingFeature.SetPerKeyLightingAsync(colors, keyboardLayout, ct).ConfigureAwait(false);
            }
            finally
            {
                semaphore.Release();
            }
        }

        // Assumes the caller has checked that power saving is supported via the descriptor.
        internal async Task SleepAsyncCore(CancellationToken cancellationToken)
        {
            await semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                var ct = cancellationToken;

                foreach (var (zone, effectType) in device.deviceContext.Descriptor.RgbEffectTable.rows.Keys)
                {
                    if (effectType == LogitechRgbEffectType.Unlit)
                    {
                        await hidPPLightingSession.SetEffectAsync(zone, LogitechRgbEffect.Unlit.Default, ct).ConfigureAwait(false);
                        ct = CancellationToken.None;
                    }
                }

                syncedZones.Clear();

                await hidPPLightingSession.SetPowerModeAsync(HidPPRgbPowerMode.PowerOff, ct).ConfigureAwait(false);

                isPoweredOff = true;
            }
            finally
            {
                semaphore.Release();
            }
        }

        internal Task<IDisposable> SubscribeToIdleEventsAsyncCore(Action<LogitechDeviceIdleEvent> callback, CancellationToken cancellationToken)
            => hidPPLightingSession.SubscribeToIdleEventsAsync(callback, cancellationToken);

        // Must be called from inside the semaphore.
        async Task<bool> PowerOnAsync(CancellationToken cancellationToken)
        {
            if (!isPoweredOff)
            {
                return false;
            }

            // Kicks the device out of idle by restarting its idle timers.
            await device.rgbEffectsFeature.SetIdleTimeoutsAsync(device.options.DeviceIdleTimeouts, cancellationToken).ConfigureAwait(false);

            // No cancellation past this point.

            // Switches to Full Power from Off. Set after the idle timers, as Full Power set on an idle device causes it to
            // falsely report active, then idle again within about a second (the G915 TKL).
            await hidPPLightingSession.SetPowerModeAsync(HidPPRgbPowerMode.FullPower, CancellationToken.None).ConfigureAwait(false);

            isPoweredOff = false;

            return true;
        }

        readonly record struct ZoneState(LogitechRgbEffectType Effect, int EffectPeriodMs, long ValidFrom);
    }
}
