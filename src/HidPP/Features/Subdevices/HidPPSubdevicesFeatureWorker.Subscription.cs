using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.Subdevices;

partial class HidPPSubdevicesFeatureWorker
{
    sealed class Subscription(HidPPSubdevicesFeatureWorker feature, Action<HidPPSubdeviceEvent> callback) : Worker, IDisposable
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<Subscription>();
        readonly Channel<HidPPCommand> commands = Channel.CreateUnbounded<HidPPCommand>();
        readonly HashSet<byte> connectedIndexes = [];
        HidPPDeviceSession session;
        IDisposable sessionReleaser;
        IDisposable commandRegistration;
        Task backgroundTask;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (session, sessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                commandRegistration = session.SubscribeToCommands(cmd =>
                {
                    return cmd.DeviceIndex == feature.featureContext.DeviceIndex
                        && cmd.FeatureIndex == feature.featureContext.FeatureIndex
                        && cmd.FunctionIndex == fxnSubdeviceEvent;
                }, cmd => commands.Writer.TryWrite(cmd));

                // Triggers events for each connected subdevice.
                var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnDiscover);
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

        async Task ProcessCommandsAsync()
        {
            try
            {
                await foreach (var command in commands.Reader.ReadAllAsync(Context.StoppingToken).ConfigureAwait(false))
                {
                    var deviceIndex = command.Arguments[0];
                    if (deviceIndex == 0 || deviceIndex == HidPPConstants.RootDeviceIndex)
                    {
                        continue; // Bad firmware, not observed.
                    }

                    var isConnected = command.Arguments[1].IsBitSet(7); // flags: Bit 7 = On.
                    // Unused argument: byte 2, maxPacketSize.

                    if (isConnected)
                    {
                        if (connectedIndexes.Add(deviceIndex))
                        {
                            callback.Invoke(new HidPPSubdeviceEvent(deviceIndex, HidPPSubdeviceEventType.DeviceConnected));
                        }
                    }
                    else
                    {
                        if (connectedIndexes.Remove(deviceIndex))
                        {
                            callback.Invoke(new HidPPSubdeviceEvent(deviceIndex, HidPPSubdeviceEventType.DeviceDisconnected));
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

        void IDisposable.Dispose() => Context.TryStop();
    }
}
