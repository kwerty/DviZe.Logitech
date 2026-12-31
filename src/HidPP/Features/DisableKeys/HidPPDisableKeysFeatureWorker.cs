using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeys;

internal sealed class HidPPDisableKeysFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPDisableKeysFeature, IHidPPDisableKeysFeatureCommon
{
    static readonly LogitechKey[] disableableKeys = [CapsLock, KeypadNumLock, ScrollLock, Insert, LeftGui]; // The order matches the feature's bits.
    readonly byte fxnGetCapabilities = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnSetDisabledKeys = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    HashSet<LogitechKey> supportedKeys;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetCapabilities);
            var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

            supportedKeys = [];
            for (var bit = 0; bit < disableableKeys.Length; bit++)
            {
                if (response.Arguments[0].IsBitSet(bit))
                {
                    supportedKeys.Add(disableableKeys[bit]);
                }
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public bool CanDisableKey(LogitechKey key)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));

        return supportedKeys.Contains(key);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys, nameof(keys));
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var disabledKeys = keys.ToHashSet();
        if (!disabledKeys.IsSubsetOf(supportedKeys))
        {
            throw new NotSupportedException();
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            byte payload = 0;
            for (var bit = 0; bit < disableableKeys.Length; bit++)
            {
                if (disabledKeys.Contains(disableableKeys[bit]))
                {
                    payload = payload.SetBit(bit);
                }
            }

            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSetDisabledKeys, [payload]);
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

    bool IHidPPDisableKeysFeatureCommon.CanDisableKey(LogitechKey key, LogitechKeyboardLayout layout)
        => CanDisableKey(key);

    Task IHidPPDisableKeysFeatureCommon.SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, LogitechKeyboardLayout layout, CancellationToken cancellationToken)
        => SetDisabledKeysAsync(keys, cancellationToken);
}
