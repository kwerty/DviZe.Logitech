using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryStatusV2;

partial class HidPPBatteryStatusV2FeatureWorker
{
    sealed class EventListener(HidPPBatteryStatusV2FeatureWorker feature) : Worker
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<EventListener>();
        readonly Channel<HidPPCommand> commands = Channel.CreateUnbounded<HidPPCommand>();
        readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
        HidPPDeviceSession session;
        IDisposable sessionReleaser;
        IDisposable commandRegistration;
        Task backgroundTask;
        LogitechBatteryState currState;
        Action<LogitechBatteryEvent> callbacks;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (session, sessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                commandRegistration = session.SubscribeToCommands(cmd =>
                {
                    return cmd.DeviceIndex == feature.featureContext.DeviceIndex
                        && cmd.FeatureIndex == feature.featureContext.FeatureIndex
                        && (cmd.FunctionIndex == fxnNotification || cmd.FunctionIndex == feature.fxnQuery);
                }, cmd => commands.Writer.TryWrite(cmd));

                var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnQuery);
                _ = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
            }
            catch
            {
                commandRegistration?.Dispose();
                sessionReleaser.Dispose();
                throw;
            }

            backgroundTask = ProcessCommandsAsync();
        }

        protected override async Task OnStoppingAsync()
        {
            commandRegistration.Dispose();
            await backgroundTask.ConfigureAwait(false);
            sessionReleaser.Dispose();
        }

        public IDisposable RegisterCallback(Action<LogitechBatteryEvent> callback)
        {
            lock (Context.LockObj)
            {
                callbacks += callback;

                if (currState != null)
                {
                    var state = currState;
                    _ = Task.CompletedTask.ContinueWith(_ => callback.Invoke(new LogitechBatteryEvent(state)),
                        CancellationToken.None, TaskContinuationOptions.None, eventScheduler);
                }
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
                await foreach (var command in commands.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
                {
                    var state = feature.ParseCommand(command);
                    if (state == null)
                    {
                        continue; // The report has bogus data.
                    }

                    lock (Context.LockObj)
                    {
                        if (state != currState)
                        {
                            currState = state;

                            var callbacks = this.callbacks;
                            if (callbacks != null)
                            {
                                _ = Task.CompletedTask.ContinueWith(_ => callbacks.Invoke(new LogitechBatteryEvent(state)),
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
