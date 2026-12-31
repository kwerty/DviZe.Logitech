using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Color;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;

internal sealed class HidPPPerKeyLightingFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPPerKeyLightingFeature, IHidPPPerKeyLightingFeatureCommon
{
    readonly byte fxnGetInfo = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnGetKeyTypeInfo = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnGetKeyColors = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    readonly byte fxnSetKeyColors = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);
    readonly byte fxnSetAllKeysToColor = NibbleHelper.CombineNibbles(0x4, options.SoftwareId);
    readonly byte fxnFlushLeds = NibbleHelper.CombineNibbles(0x5, options.SoftwareId);

    public async Task<IReadOnlySet<HidPPPerKeyLightingZone>> GetSupportedZonesAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            ushort supportedKeyTypes; // A bitfield of 16 key types (bit 0 = Keyboard, bit 1 = Consumer, etc..).
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetInfo);

                var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
                supportedKeyTypes = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(0, 2));
            }

            var supportedZones = new HashSet<HidPPPerKeyLightingZone>();

            for (var bit = 0; bit < 16; bit++)
            {
                if (!supportedKeyTypes.IsBitSet(bit))
                {
                    continue;
                }

                var keyType = 1 << bit;

                int keyCount;
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetKeyTypeInfo, argumentCount: 2);
                    BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), (ushort)keyType);

                    var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
                    keyCount = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(0, 2));
                }

                for (var startIdx = 0; startIdx < keyCount; startIdx += 14)
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetKeyColors, argumentCount: 5);
                    BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), (ushort)keyType);
                    BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(2, 2), (ushort)startIdx);
                    // Unused argument: byte 4, persistence. Probably used to query values stored in EEPROM.

                    // The response is VeryLong. 4 header bytes, then 14 x (keyId, R, G, B).
                    var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);

                    for (var i = 0; i < 14; i++)
                    {
                        var keyId = response.Arguments[4 + (4 * i)];
                        if (keyId != 0) // Empty slot.
                        {
                            supportedZones.Add(new HidPPPerKeyLightingZone((HidPPKeyType)keyType, keyId));
                        }
                    }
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

    public async Task SetPerKeyLightingAsync(IEnumerable<(HidPPPerKeyLightingZone Zone, DviZeColor Color)> colors, bool persist = false, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(colors, nameof(colors));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var colors1 = colors.Reverse().DistinctBy(x => x.Zone).ToList(); // Filter duplicates; the last entry wins.
        if (colors1.Count == 0)
        {
            return;
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var ct = linkedCts.Token;

            foreach (var typeGroup in colors1.GroupBy(x => x.Zone.KeyType))
            {
                foreach (var chunk in typeGroup.Chunk(14)) // 4 header bytes + 14 x 4 fills VeryLong's argument space exactly.
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetKeyColors, argumentCount: 4 + (4 * chunk.Length));
                    BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), (ushort)typeGroup.Key);
                    BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(2, 2), (ushort)chunk.Length);

                    for (var i = 0; i < chunk.Length; i++)
                    {
                        var (zone, color) = chunk[i];
                        command.Arguments[4 + (4 * i) + 0] = (byte)zone.KeyId;
                        command.Arguments[4 + (4 * i) + 1] = color.R;
                        command.Arguments[4 + (4 * i) + 2] = color.G;
                        command.Arguments[4 + (4 * i) + 3] = color.B;
                    }

                    _ = await session.SendCommandAsync(command, ct).ConfigureAwait(false);
                    ct = Context.StoppingToken;
                }
            }

            await FlushLedsAsync(session, persist, ct).ConfigureAwait(false);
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
            if (!layout.TryGetPerKeyLightingZone(x.Key, out var zone))
            {
                throw new NotSupportedException($"Key '{x.Key.Name}' has no zone on this layout.");
            }

            return (zone, x.Color);
        });

        await SetPerKeyLightingAsync(colors1, persist, cancellationToken).ConfigureAwait(false);
    }

    Task IHidPPPerKeyLightingFeatureCommon.SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, LogitechKeyboardLayout layout, CancellationToken cancellationToken)
        => SetPerKeyLightingAsync(colors, layout, persist: false, cancellationToken);

    // Unused. Sets every key of one type to one color, shown on the next flush.
    async Task SetAllKeysToColorAsync(HidPPDeviceSession session, HidPPKeyType keyType, DviZeColor color, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetAllKeysToColor, argumentCount: 5);
        BinaryPrimitives.WriteUInt16BigEndian(command.Arguments.AsSpan(0, 2), (ushort)keyType);
        command.Arguments[2] = color.R;
        command.Arguments[3] = color.G;
        command.Arguments[4] = color.B;

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }

    async Task FlushLedsAsync(HidPPDeviceSession session, bool persist, CancellationToken cancellationToken)
    {
        var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnFlushLeds, [Convert.ToByte(persist)]);

        _ = await session.SendCommandAsync(command, cancellationToken).ConfigureAwait(false);
    }
}
