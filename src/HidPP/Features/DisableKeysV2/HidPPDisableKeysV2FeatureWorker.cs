using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Common;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV2;

internal sealed class HidPPDisableKeysV2FeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPDisableKeysV2Feature, IHidPPDisableKeysFeatureCommon
{
    readonly byte fxnDisableKeys = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnEnableAllKeys = NibbleHelper.CombineNibbles(0x3, options.SoftwareId);

    public bool CanDisableKey(LogitechKey key)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));

        return key.hidUsage?.UsagePage == LogitechKey.HidUsage.KeyboardPage;
    }

    public async Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys, nameof(keys));

        var usages = keys.Select(key =>
        {
            if (!CanDisableKey(key))
            {
                throw new NotSupportedException();
            }

            return key.hidUsage.Value.Usage;
        });

        await SetDisabledKeysAsync(usages, cancellationToken).ConfigureAwait(false);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<int> usages, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(usages, nameof(usages));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var usages1 = usages.Distinct().ToList();
        foreach (var usage in usages1)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(usage, 1, byte.MaxValue, nameof(usages));
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            using var scope = await session.EnterExclusiveScopeAsync(featureContext.DeviceIndex, linkedCts.Token).ConfigureAwait(false);

            // Enable all keys first.
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnEnableAllKeys);
                _ = await scope.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);
            }

            // No cancellation past this point.

            foreach (var chunk in usages1.Chunk(15)) // GHUB never sends more than 15.
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnDisableKeys, argumentCount: 16);

                for (var i = 0; i < chunk.Length; i++)
                {
                    command.Arguments[i] = (byte)chunk[i];
                }

                _ = await scope.SendCommandAsync(command, Context.StoppingToken).ConfigureAwait(false);
            }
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

    bool IHidPPDisableKeysFeatureCommon.CanDisableKey(LogitechKey key, LogitechKeyboardLayout layout)
        => CanDisableKey(key);

    Task IHidPPDisableKeysFeatureCommon.SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, LogitechKeyboardLayout layout, CancellationToken cancellationToken)
        => SetDisabledKeysAsync(keys, cancellationToken);
}
