using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BatteryVoltageV2;

partial class HidPPBatteryVoltageV2FeatureWorker
{
    sealed class BatteryEventListener(HidPPBatteryVoltageV2FeatureWorker feature) : Worker
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<BatteryEventListener>();
        readonly Channel<HidPPCommand> commands = Channel.CreateUnbounded<HidPPCommand>();
        readonly TaskScheduler eventScheduler = new ConcurrentExclusiveSchedulerPair().ExclusiveScheduler;
        HidPPDeviceSession session;
        IDisposable sessionReleaser;
        IDisposable commandRegistration;
        Task commandProcessingTask;
        Task pollingTask;
        HidPPBatteryVoltageState currState;
        Action<HidPPBatteryVoltageEvent> callbacks;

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
                try
                {
                    _ = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                }
                catch (HidPPDeviceErrorException ex) when (ex.Error != HidPPDeviceError.Busy)
                {
                    // Any error response is taken to mean the device is disconnected, as GHUB does.
                    // Busy is excluded as its meaning is unambiguous.
                }
            }
            catch
            {
                commandRegistration?.Dispose();
                sessionReleaser.Dispose();
                throw;
            }

            commandProcessingTask = ProcessCommandsAsync();
            pollingTask = PollAsync();
        }

        protected override async Task OnStoppingAsync()
        {
            commandRegistration.Dispose();
            await commandProcessingTask.ConfigureAwait(false);
            await pollingTask.ConfigureAwait(false);
            sessionReleaser.Dispose();
        }

        public IDisposable RegisterCallback(Action<HidPPBatteryVoltageEvent> callback)
        {
            lock (Context.LockObj)
            {
                callbacks += callback;

                if (currState != null)
                {
                    var state = currState;
                    _ = Task.CompletedTask.ContinueWith(_ => callback.Invoke(new HidPPBatteryVoltageEvent(state)),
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

                    lock (Context.LockObj)
                    {
                        if (state != currState)
                        {
                            currState = state;

                            if (state == null)
                            {
                                continue; // The device is disconnected.
                            }

                            var callbacks = this.callbacks;
                            if (callbacks != null)
                            {
                                _ = Task.CompletedTask.ContinueWith(_ => callbacks.Invoke(new HidPPBatteryVoltageEvent(state)),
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

        async Task PollAsync()
        {
            try
            {
                var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnQuery);

                while (true)
                {
                    await Task.Delay(feature.options.BatteryVoltagePollingInterval, Context.StoppingToken).ConfigureAwait(false);

                    try
                    {
                        _ = await session.SendCommandAsync(command, Context.StoppingToken).ConfigureAwait(false);
                    }
                    catch (LogitechException)
                    {
                        // A failed read (eg.. a command timeout) will be retried after the next interval.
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
