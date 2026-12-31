using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

partial class HidPPRgbEffectsV2FeatureWorker
{
    sealed class EventListener(HidPPRgbEffectsV2FeatureWorker feature, LightingSession lightingSession, HidPPDeviceSession deviceSession) : Worker
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<EventListener>();
        readonly Channel<(HidPPCommand Command, long Timestamp)> commands = Channel.CreateUnbounded<(HidPPCommand Command, long Timestamp)>();
        readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
        IDisposable commandRegistration;
        Task backgroundTask;
        bool isIdle;
        Action<LogitechDeviceIdleEvent> idleCallbacks;
        Action<HidPPRgbEffectSyncEvent> effectSyncCallbacks;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            var ct = startingContext.CancellationToken;

            if (!lightingSession.powerModeControlClaim.TryGetValue(out _))
            {
                await lightingSession.powerModeControlClaim.GetValueAsync(ct).ConfigureAwait(false);
                ct = CancellationToken.None;
            }

            commandRegistration = deviceSession.SubscribeToCommands(cmd =>
            {
                return cmd.DeviceIndex == feature.featureContext.DeviceIndex
                    && cmd.FeatureIndex == feature.featureContext.FeatureIndex
                    && (cmd.FunctionIndex == fxnEffectSyncEvent || cmd.FunctionIndex == fxnUserActivityEvent);
            }, cmd => commands.Writer.TryWrite((cmd, Stopwatch.GetTimestamp())));

            try
            {
                // Enabling both the active and idle events makes the device report its current state at once.

                // swControlFlags: Bit 0 = All clusters, bit 1 = Power modes.
                // eventsNotificationFlags: Bit 0 = Effect sync, bit 1 = User activity, bit 2 = No user activity timeout.
                await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0b11, eventsNotificationFlags: 0b111, ct).ConfigureAwait(false);
            }
            catch
            {
                commandRegistration.Dispose();
                throw;
            }

            backgroundTask = ProcessCommandsAsync();
        }

        protected override async Task OnStoppingAsync()
        {
            commandRegistration.Dispose();
            await backgroundTask.ConfigureAwait(false);

            try
            {
                // swControlFlags: Bit 0 = All clusters, bit 1 = Power modes.
                await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0b11, eventsNotificationFlags: 0, CancellationToken.None).ConfigureAwait(false);
            }
            catch (LogitechException ex)
            {
                if (!feature.Context.StoppingToken.IsCancellationRequested)
                {
                    logger.LogWarning(feature.defaultLogState, ex, static (_, _) => "Failed to update SW control.");
                }
            }
        }

        public IDisposable RegisterIdleCallback(Action<LogitechDeviceIdleEvent> callback)
        {
            lock (Context.LockObj)
            {
                idleCallbacks += callback;

                if (isIdle)
                {
                    _ = Task.CompletedTask.ContinueWith(_ => callback.Invoke(new LogitechDeviceIdleEvent(isIdle: true)),
                        CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                }
            }

            return Disposable.FromCallback(() =>
            {
                lock (Context.LockObj)
                {
                    idleCallbacks -= callback;
                }
            });
        }

        public IDisposable RegisterEffectSyncCallback(Action<HidPPRgbEffectSyncEvent> callback)
        {
            lock (Context.LockObj)
            {
                effectSyncCallbacks += callback;
            }

            return Disposable.FromCallback(() =>
            {
                lock (Context.LockObj)
                {
                    effectSyncCallbacks -= callback;
                }
            });
        }

        async Task ProcessCommandsAsync()
        {
            try
            {
                await foreach (var (command, timestamp) in commands.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
                {
                    if (command.FunctionIndex == fxnEffectSyncEvent)
                    {
                        if (!feature.locationsByIndex.TryGetValue(command.Arguments[0], out var location))
                        {
                            continue; // Bad firmware, not observed.
                        }

                        if (feature.featureContext.DeviceQuirks.HasFlag(LogitechDeviceQuirks.EffectSyncPrimaryAndLogoSwapped))
                        {
                            location = SwapPrimaryAndLogo(location);
                        }

                        var elapsedMs = BinaryPrimitives.ReadUInt16BigEndian(command.Arguments.AsSpan(1, 2)); // effectCounter: ms into the period.

                        lock (Context.LockObj)
                        {
                            var effectSyncCallbacks = this.effectSyncCallbacks;
                            if (effectSyncCallbacks != null)
                            {
                                _ = Task.CompletedTask.ContinueWith(_ => effectSyncCallbacks.Invoke(new HidPPRgbEffectSyncEvent(location, elapsedMs, timestamp)),
                                    CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                            }
                        }
                    }
                    else if (command.FunctionIndex == fxnUserActivityEvent)
                    {
                        var isIdle = command.Arguments[0] == 0x00; // activityEventType: 0x00 = No activity, 0x01 = User activity detected.

                        lock (Context.LockObj)
                        {
                            if (isIdle != this.isIdle) // Duplicate events are expected.
                            {
                                this.isIdle = isIdle;

                                var idleCallbacks = this.idleCallbacks;
                                if (idleCallbacks != null)
                                {
                                    _ = Task.CompletedTask.ContinueWith(_ => idleCallbacks.Invoke(new LogitechDeviceIdleEvent(isIdle)),
                                        CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                                }
                            }
                        }

                        // To minimize the chance of activity events being lost over RF, the firmware repeats each one
                        // several times. Disabling an event is treated as an acknowledgment, preventing further repeats.
                        // From the first event onwards, only one activity event is enabled at a time (eg.. while idle, only
                        // the active event is enabled).

                        try
                        {
                            var eventsNotificationFlags = int.FromBits(true, isIdle, !isIdle); // Bit 0 = Effect sync, bit 1 = User activity, bit 2 = No user activity timeout.

                            // swControlFlags: Bit 0 = All clusters, bit 1 = Power modes.
                            await feature.ManageSwControlAsync(deviceSession, swControlFlags: 0b11, eventsNotificationFlags, Context.StoppingToken).ConfigureAwait(false);
                        }
                        catch (LogitechException ex)
                        {
                            // A failed acknowledgment (eg.. a command timeout) will be retried when the device resends the event.

                            if (!feature.Context.StoppingToken.IsCancellationRequested)
                            {
                                logger.LogWarning(feature.defaultLogState, ex, static (_, _) => "Failed to update SW control.");
                            }
                        }
                    }
                }
            }
            catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception ex)
            {
                logger.LogCritical(feature.defaultLogState, ex, static (_, _) => "Unhandled exception in background task.");
            }
        }
    }
}
