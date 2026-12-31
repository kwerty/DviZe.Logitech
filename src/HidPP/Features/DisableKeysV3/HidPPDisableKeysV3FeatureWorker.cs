using Kwerty.DviZe.Bits;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV3;

internal sealed class HidPPDisableKeysV3FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPDisableKeysV3Feature, IHidPPDisableKeysFeatureCommon
{
    readonly byte fxnSetDisabledKeys = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);

    public bool CanDisableKey(LogitechKey key, LogitechKeyboardLayout layout)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));
        ArgumentNullException.ThrowIfNull(layout, nameof(layout));

        return layout.TryGetControlIndex(key, out var index)
            && IsValidIndex(index);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, LogitechKeyboardLayout layout, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys, nameof(keys));
        ArgumentNullException.ThrowIfNull(layout, nameof(layout));

        var controlIndexes = keys.Select(key =>
        {
            if (!layout.TryGetControlIndex(key, out var index)
                || !IsValidIndex(index))
            {
                throw new NotSupportedException();
            }

            return index;
        });

        await SetDisabledKeysAsync(controlIndexes, cancellationToken).ConfigureAwait(false);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<int> controlIndexes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(controlIndexes, nameof(controlIndexes));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var controlIndexes1 = controlIndexes.ToList();
        foreach (var index in controlIndexes1)
        {
            if (!IsValidIndex(index))
            {
                throw new ArgumentOutOfRangeException(nameof(controlIndexes));
            }
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var payload = new byte[16]; // 128 keys, a bit each.
            foreach (var index in controlIndexes1)
            {
                var byteIndex = index / 8;
                var bitIndex = index % 8;
                payload[byteIndex] = payload[byteIndex].SetBit(bitIndex);
            }

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetDisabledKeys, payload);
            _ = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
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

    static bool IsValidIndex(int index)
    {
        return index >= 0
            && index < 128; // GHUB never sends more than 128.
    }
}
