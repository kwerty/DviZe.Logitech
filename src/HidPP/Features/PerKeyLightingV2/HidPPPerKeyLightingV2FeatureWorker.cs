using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Color;
using Kwerty.DviZe.Common;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLightingV2;

internal sealed class HidPPPerKeyLightingV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPPerKeyLightingV2Feature, IHidPPPerKeyLightingFeatureCommon
{
    readonly byte fxnGetInfo = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnSetIndividualRgbZones = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnSetConsecutiveRgbZones = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly byte fxnSetRangeRgbZones = NibbleHelper.CombineNibbles(0x5, options.SoftwareId);
    readonly byte fxnSetRgbZonesSingleValue = NibbleHelper.CombineNibbles(0x6, options.SoftwareId);
    readonly byte fxnFrameEnd = NibbleHelper.CombineNibbles(0x7, options.SoftwareId);

    public async Task<IReadOnlySet<int>> GetSupportedZonesAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var payload = new byte[32]; // Payload is a bitfield of 256 values.

            var received = 0;
            for (byte i = 0; i < 3; i++) // Received in 3 chunks.
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo, argumentCount: 2);
                command.Arguments[0] = 0x00; // typeOfInfo.
                command.Arguments[1] = i;

                var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);

                // The response repeats typeOfInfo and param1, then up to 14 bytes of the bitfield.
                var count = Math.Min(14, payload.Length - received);
                Array.Copy(response.Arguments, 2, payload, received, count);
                received += count;
            }

            var supportedZones = new HashSet<int>();
            for (var zone = 1; zone < byte.MaxValue; zone++) // Valid zones are 1 to 254, per spec.
            {
                if (payload[zone / 8].IsBitSet(zone % 8))
                {
                    supportedZones.Add(zone);
                }
            }

            return supportedZones;
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }

    public async Task SetPerKeyLightingAsync(IEnumerable<(int Zone, DviZeColor Color)> colors, bool persist = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(colors, nameof(colors));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var colors1 = colors.Reverse().DistinctBy(x => x.Zone).ToList(); // Filter duplicates; the last entry wins.
        if (colors1.Count == 0)
        {
            return;
        }

        foreach (var (zone, _) in colors1)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(zone, 1, 254, nameof(colors)); // Per the spec.
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            // This feature provides several functions for setting zones, including:
            // SetRangeRgbZonesAsync: Sets up to 3 zone ranges, each to its own color.
            // SetRgbZonesSingleValueAsync: Sets up to 13 zones to one color.
            // SetIndividualRgbZonesAsync: Sets up to 4 zones, each to its own color.
            // This code uses a combination of all three to keep the number of requests down.

            var ranges = new List<(byte FirstZoneId, byte LastZoneId, DviZeColor Color)>();
            var singleValueZones = new List<(byte[] ZoneIds, DviZeColor Color)>();
            var individualZones = new List<(byte ZoneId, DviZeColor Color)>();

            foreach (var colorGroup in colors1.GroupBy(x => x.Color, x => (byte)x.Zone))
            {
                var zoneIds = colorGroup.ToArray();
                zoneIds.Sort(); // Sorted in place before calling EnumerateSequences.
                var remainingZoneIds = new List<byte>();

                foreach (var sequence in zoneIds.EnumerateSequences())
                {
                    if (sequence.Length >= 13)
                    {
                        ranges.Add((sequence[0], sequence[^1], colorGroup.Key));
                    }
                    else
                    {
                        remainingZoneIds.AddRange(sequence);
                    }
                }

                foreach (var chunk in remainingZoneIds.Chunk(13))
                {
                    if (chunk.Length > 4)
                    {
                        singleValueZones.Add((chunk, colorGroup.Key));
                    }
                    else
                    {
                        foreach (var zoneId in chunk)
                        {
                            individualZones.Add((zoneId, colorGroup.Key));
                        }
                    }
                }
            }

            var ct = linkedCts.Token;

            foreach (var chunk in ranges.Chunk(3))
            {
                await SetRangeRgbZonesAsync(session, chunk, ct).ConfigureAwait(false);
                ct = Context.StoppingToken;
            }

            foreach (var (zoneIds, color) in singleValueZones)
            {
                await SetRgbZonesSingleValueAsync(session, zoneIds, color, ct).ConfigureAwait(false);
                ct = Context.StoppingToken;
            }

            foreach (var chunk in individualZones.Chunk(4))
            {
                await SetIndividualRgbZonesAsync(session, chunk, ct).ConfigureAwait(false);
                ct = Context.StoppingToken;
            }

            await FrameEndAsync(session, persist, ct).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }

    public async Task SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, LogitechKeyboardLayout layout, bool persist = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(colors, nameof(colors));
        ArgumentNullException.ThrowIfNull(layout, nameof(layout));

        var colors1 = colors.Select(x =>
        {
            if (!layout.TryGetPerKeyLightingV2Zone(x.Key, out var zone))
            {
                throw new NotSupportedException($"Key '{x.Key.Name}' has no zone on this layout.");
            }

            return (zone, x.Color);
        });

        await SetPerKeyLightingAsync(colors1, persist, cancellationToken).ConfigureAwait(false);
    }

    Task IHidPPPerKeyLightingFeatureCommon.SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, LogitechKeyboardLayout layout, CancellationToken cancellationToken)
        => SetPerKeyLightingAsync(colors, layout, persist: false, cancellationToken);

    // Sets up to 3 zone ranges, each to its own color. Callers must chunk to fit, as the count isn't checked.
    async Task SetRangeRgbZonesAsync(HidPPDeviceSession session, (byte FirstZoneId, byte LastZoneId, DviZeColor Color)[] ranges, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetRangeRgbZones, argumentCount: 16);

        for (var i = 0; i < ranges.Length; i++)
        {
            var (firstZoneId, lastZoneId, color) = ranges[i];
            command.Arguments[(5 * i) + 0] = firstZoneId;
            command.Arguments[(5 * i) + 1] = lastZoneId;
            command.Arguments[(5 * i) + 2] = color.R;
            command.Arguments[(5 * i) + 3] = color.G;
            command.Arguments[(5 * i) + 4] = color.B;
        }

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    // Sets up to 13 zones to one color. Callers must chunk to fit, as the count isn't checked.
    async Task SetRgbZonesSingleValueAsync(HidPPDeviceSession session, byte[] zoneIds, DviZeColor color, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetRgbZonesSingleValue, argumentCount: 16);
        command.Arguments[0] = color.R;
        command.Arguments[1] = color.G;
        command.Arguments[2] = color.B;
        zoneIds.CopyTo(command.Arguments, 3);

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    // Sets up to 4 zones, each to its own color. Callers must chunk to fit, as the count isn't checked.
    async Task SetIndividualRgbZonesAsync(HidPPDeviceSession session, (byte ZoneId, DviZeColor Color)[] zones, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetIndividualRgbZones, argumentCount: 16);

        for (var i = 0; i < zones.Length; i++)
        {
            var (zoneId, color) = zones[i];
            command.Arguments[(4 * i) + 0] = zoneId;
            command.Arguments[(4 * i) + 1] = color.R;
            command.Arguments[(4 * i) + 2] = color.G;
            command.Arguments[(4 * i) + 3] = color.B;
        }

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    // Unused. Sets the 5 zones from firstZoneId on. Callers must chunk to fit, as the count isn't checked.
    async Task SetConsecutiveRgbZonesAsync(HidPPDeviceSession session, byte firstZoneId, DviZeColor[] colors, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetConsecutiveRgbZones, argumentCount: 16);
        command.Arguments[0] = firstZoneId;

        for (var i = 0; i < colors.Length; i++)
        {
            var color = colors[i];
            command.Arguments[(3 * i) + 1] = color.R;
            command.Arguments[(3 * i) + 2] = color.G;
            command.Arguments[(3 * i) + 3] = color.B;
        }

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    async Task FrameEndAsync(HidPPDeviceSession session, bool persist, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnFrameEnd, argumentCount: 5);
        command.Arguments[0] = Convert.ToByte(persist); // persistence (0 = RAM, 1 = RAM+EEPROM).

        // Unused arguments, for storing animations on the device:
        // Bytes 1-2, CurrentFrame (u16 be).
        // Bytes 3-4, nFramesTillNextChange (u16 be).
        // GHUB/OpenRGB/Solaar send 0 for both.

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }
}
