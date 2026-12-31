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

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

partial class HidPPRgbEffectsFeatureWorker
{
    sealed class EventListener(HidPPRgbEffectsFeatureWorker feature, HidPPDeviceSession deviceSession) : Worker
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<EventListener>();
        readonly Channel<(HidPPCommand Command, long Timestamp)> commands = Channel.CreateUnbounded<(HidPPCommand Command, long Timestamp)>();
        readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
        IDisposable commandRegistration;
        Task backgroundTask;
        Action<HidPPRgbEffectSyncEvent> callbacks;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            commandRegistration = deviceSession.SubscribeToCommands(cmd =>
            {
                return cmd.DeviceIndex == feature.featureContext.DeviceIndex
                    && cmd.FeatureIndex == feature.featureContext.FeatureIndex
                    && cmd.FunctionIndex == fxnSyncEffectEvent;
            }, cmd => commands.Writer.TryWrite((cmd, Stopwatch.GetTimestamp())));

            try
            {
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: true, syncEventsEnabled: true, startingContext.CancellationToken).ConfigureAwait(false);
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
                await feature.SetSwControlAsync(deviceSession, swControlEnabled: true, syncEventsEnabled: false, CancellationToken.None).ConfigureAwait(false);
            }
            catch (LogitechException ex)
            {
                if (!feature.Context.StoppingToken.IsCancellationRequested)
                {
                    logger.LogWarning(feature.defaultLogState, ex, static (_, _) => "Failed to update SW control.");
                }
            }
        }

        public IDisposable RegisterEffectSyncCallback(Action<HidPPRgbEffectSyncEvent> callback)
        {
            lock (Context.LockObj)
            {
                callbacks += callback;
            }

            return Disposable.FromCallback(() =>
            {
                lock (Context.LockObj)
                {
                    callbacks -= callback;
                }
            });
        }

        async Task ProcessCommandsAsync()
        {
            try
            {
                await foreach (var (command, timestamp) in commands.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
                {
                    if (command.FunctionIndex == fxnSyncEffectEvent)
                    {
                        if (!feature.locationsByIndex.TryGetValue(command.Arguments[0], out var location))
                        {
                            continue; // Bad firmware, not observed.
                        }

                        var elapsedMs = BinaryPrimitives.ReadUInt16BigEndian(command.Arguments.AsSpan(1, 2)); // effectCounter: ms into the period.

                        lock (Context.LockObj)
                        {
                            var callbacks = this.callbacks;
                            if (callbacks != null)
                            {
                                _ = Task.CompletedTask.ContinueWith(_ => callbacks.Invoke(new HidPPRgbEffectSyncEvent(location, elapsedMs, timestamp)),
                                    CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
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
