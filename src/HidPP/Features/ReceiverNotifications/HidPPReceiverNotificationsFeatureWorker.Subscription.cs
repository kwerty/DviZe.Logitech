using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.ReceiverNotifications;

partial class HidPPReceiverNotificationsFeatureWorker
{
    sealed class Subscription(HidPPReceiverNotificationsFeatureWorker feature, Action<HidPPPairingEvent> callback) : Worker, IDisposable
    {
        readonly ILogger logger = feature.loggerFactory.CreateLogger<Subscription>();
        readonly Channel<HidPPCommand> commands = Channel.CreateUnbounded<HidPPCommand>();
        readonly Dictionary<byte, Pairing> pairings = [];
        HidPPDeviceSession session;
        IDisposable sessionReleaser;
        IDisposable commandRegistration;
        Task backgroundTask;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            (session, sessionReleaser) = await feature.featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
            try
            {
                // Where HID++ 1.0 receivers send a paired device's notifications from its own index, this feature
                // sends events from the receiver's index, with the device's index in their arguments.

                commandRegistration = session.SubscribeToCommands(cmd =>
                {
                    return cmd.DeviceIndex == feature.featureContext.DeviceIndex
                        && cmd.FeatureIndex == feature.featureContext.FeatureIndex
                        && (cmd.FunctionIndex == fxnDeviceConnectedEvent
                            || cmd.FunctionIndex == fxnDeviceDisconnectedEvent);
                }, cmd => commands.Writer.TryWrite(cmd));

                // Where HID++ 1.0 receivers manage notifications through registers, this feature uses functions.
                // These carry the SoftwareId in the low nibble of the function index, so it's easy to tell whether
                // a response is intended for this library or for other software.

                byte reportingFlags;
                {
                    var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnGetHidppReporting);
                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                    reportingFlags = response.Arguments[0];
                }

                var ct = startingContext.CancellationToken;

                // Where a HID++ 1.0 receiver's notification flags are written whole, this feature writes only the
                // flags it names, which makes it less likely that two apps overwrite each other's changes.

                if (!reportingFlags.IsBitSet(0))
                {
                    var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnSetHidppReporting, argumentCount: 1);
                    command.Arguments[0] = byte.FromBits(true, true); // Bit 0 enables wireless notifications; bit 1 indicates bit 0 should be updated.

                    _ = await session.SendCommandAsync(command, ct).ConfigureAwait(false);
                    ct = CancellationToken.None;
                }

                // Triggers an event for each paired device.
                {
                    var command = new HidPPCommand(feature.featureContext.DeviceIndex, feature.featureContext.FeatureIndex, feature.fxnFakeDeviceArrival);
                    _ = await session.SendCommandAsync(command, ct).ConfigureAwait(false);
                }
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

                    if (command.FunctionIndex == fxnDeviceConnectedEvent)
                    {
                        // Unused argument: byte 1, protocolType.

                        if (!pairings.TryGetValue(deviceIndex, out var pairing))
                        {
                            pairing = new Pairing
                            {
                                deviceIndex = deviceIndex,
                                deviceType = HidPPPairingUtils.MapDeviceType(NibbleHelper.GetLowNibble(command.Arguments[2])),
                                wirelessProductId = BinaryPrimitives.ReadUInt16LittleEndian(command.Arguments.AsSpan(3, 2)),
                            };
                            pairings.Add(deviceIndex, pairing);

                            callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DevicePaired));
                        }

                        var isDeviceConnected = !command.Arguments[2].IsBitSet(6);
                        if (isDeviceConnected != pairing.isDeviceConnected)
                        {
                            pairing.isDeviceConnected = isDeviceConnected;

                            if (isDeviceConnected)
                            {
                                callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DeviceConnected));
                            }
                            else
                            {
                                callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DeviceDisconnected));
                            }
                        }
                    }
                    else if (command.FunctionIndex == fxnDeviceDisconnectedEvent)
                    {
                        if (command.Arguments[1] == 0x02 // disconnectionType: 0x02 = Device disconnected.
                            && pairings.Remove(deviceIndex, out var pairing))
                        {
                            if (pairing.isDeviceConnected)
                            {
                                callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DeviceDisconnected));
                            }

                            callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DeviceUnpaired));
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

        sealed class Pairing
        {
            public byte deviceIndex;
            public LogitechDeviceType deviceType;
            public ushort wirelessProductId;
            public bool isDeviceConnected;
        }
    }
}
