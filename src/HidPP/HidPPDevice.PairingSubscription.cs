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

namespace Kwerty.DviZe.Logitech.HidPP;

partial class HidPPDevice
{
    sealed class PairingSubscription(HidPPDevice device, Action<HidPPPairingEvent> callback) : Worker, IDisposable
    {
        readonly ILogger logger = device.loggerFactory.CreateLogger<PairingSubscription>();
        readonly Channel<HidPPCommand> commands = Channel.CreateUnbounded<HidPPCommand>();
        readonly Dictionary<byte, Pairing> pairings = [];
        HidPPDeviceSession session;
        IDisposable sessionReleaser;
        IDisposable commandRegistration;
        Task backgroundTask;

        protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
        {
            // This operation uses the legacy GetRegister and SetRegister features, which do not include the SoftwareId
            // in the low nibble of Command.FunctionIndex. As a result, we have no way to determine whether a response
            // is intended for us, versus other software. Fortunately, devices don't seem to respond to this command with
            // errors, so the worst thing that can happen is that we treat some other software's response as our own.
            // Note, this operation is atomic only within this library, and we can't prevent other software on the system
            // from overwriting our changes, or vice versa.

            (session, sessionReleaser) = await device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false); // May throw LogitechException.

            try
            {
                try
                {
                    using var scope = await session.EnterExclusiveScopeAsync(LogitechDeviceIndex.Root, startingContext.CancellationToken).ConfigureAwait(false);

                    commandRegistration = session.SubscribeToCommands(static cmd =>
                    {
                        return cmd.FeatureIndex == HidPPConstants.LegacyDeviceConnectedNotification
                            || cmd.FeatureIndex == HidPPConstants.LegacyDeviceDisconnectedNotification;
                    }, cmd => commands.Writer.TryWrite(cmd));

                    // Get the EnableNotifications register value.
                    int flags;
                    {
                        var command = new HidPPCommand(LogitechDeviceIndex.Root, HidPPConstants.LegacyGetRegisterFeature, HidPPConstants.LegacyEnableNotificationsRegister);
                        var response = await scope.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                        flags = BinaryPrimitives.ReadInt32BigEndian([0, .. response.Arguments]); // Padded to make 4 bytes.
                    }

                    var ct = startingContext.CancellationToken;

                    // Update the EnableNotifications register value to enable wireless notifications.
                    if (!flags.IsBitSet(8))
                    {
                        flags = flags.SetBit(8); // Bit 8 enables wireless notifications.

                        var buffer = new byte[4];
                        BinaryPrimitives.WriteInt32BigEndian(buffer, flags);

                        var command = new HidPPCommand(LogitechDeviceIndex.Root, HidPPConstants.LegacySetRegisterFeature, HidPPConstants.LegacyEnableNotificationsRegister, buffer[1..]);
                        _ = await scope.SendCommandAsync(command, ct).ConfigureAwait(false);
                        ct = CancellationToken.None;
                    }

                    // Triggers a notification for each paired device, via the ConnectionState register.
                    {
                        var command = new HidPPCommand(LogitechDeviceIndex.Root, HidPPConstants.LegacySetRegisterFeature, HidPPConstants.LegacyConnectionStateRegister, argumentCount: 1);
                        command.Arguments[0] = byte.FromBits(false, true); // Bit 1 triggers wireless notifications.

                        _ = await scope.SendCommandAsync(command, ct).ConfigureAwait(false);
                    }
                }
                catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidAddress)
                {
                    throw new NotSupportedException(); // Device is not a receiver (legacy error).
                }
                catch (HidPPDeviceErrorException ex) when (ex.Error == HidPPDeviceError.InvalidFeatureIndex)
                {
                    throw new NotSupportedException(); // Device is not a receiver (modern error).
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
                    var deviceIndex = (byte)command.DeviceIndex;
                    if (deviceIndex == 0 || deviceIndex == HidPPConstants.RootDeviceIndex)
                    {
                        continue; // Bad firmware, not observed.
                    }

                    if (command.FeatureIndex == HidPPConstants.LegacyDeviceConnectedNotification)
                    {
                        // 27 MHz devices are ignored, as GHUB does. The receiver reports no link state or unpairing for
                        // them, and their notification has a different byte layout.
                        if (command.FunctionIndex == 0x02) // protocolType: 0x02 = 27 MHz.
                        {
                            continue;
                        }

                        if (!pairings.TryGetValue(deviceIndex, out var pairing))
                        {
                            if (device.quirks.GetValueOrDefault(LogitechDeviceIndex.Root).HasFlag(LogitechDeviceQuirks.BogusPairingNotifications))
                            {
                                try
                                {
                                    var command1 = new HidPPCommand(LogitechDeviceIndex.Root, HidPPConstants.LegacyGetLongRegisterFeature, HidPPConstants.LegacyPairingInformationRegister, argumentCount: 1);
                                    command1.Arguments[0] = (byte)(0x20 + deviceIndex - 1); // 0x20, 0x21, 0x22 for device indexes 1, 2, 3, etc..

                                    _ = await session.SendCommandAsync(command1, Context.StoppingToken).ConfigureAwait(false);
                                }
                                catch (LogitechException ex)
                                {
                                    logger.LogDebug(device.defaultLogState, ex, static (_, _) => "Ignored what looks like a bogus pairing notification, a known quirk of this receiver. If a device is missing, try switching it off and on.");
                                    continue;
                                }
                            }

                            pairing = new Pairing
                            {
                                deviceIndex = deviceIndex,
                                deviceType = HidPPPairingUtils.MapDeviceType(NibbleHelper.GetLowNibble(command.Arguments[0])),
                                wirelessProductId = BinaryPrimitives.ReadUInt16LittleEndian(command.Arguments.AsSpan(1, 2)),
                            };
                            pairings.Add(deviceIndex, pairing);

                            callback.Invoke(new HidPPPairingEvent(pairing.deviceIndex, pairing.deviceType, pairing.wirelessProductId, HidPPPairingEventType.DevicePaired));
                        }

                        var isDeviceConnected = !command.Arguments[0].IsBitSet(6);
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
                    else if (command.FeatureIndex == HidPPConstants.LegacyDeviceDisconnectedNotification)
                    {
                        if (command.FunctionIndex == 0x02 // disconnectionType: 0x02 = Device disconnected.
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
                logger.LogCritical(device.defaultLogState, ex, static (_, _) => "Unhandled exception in background task.");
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
