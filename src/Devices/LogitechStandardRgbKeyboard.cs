using Kwerty.DviZe.Color;
using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logitech.HidPP.Features;
using Kwerty.DviZe.Logitech.HidPP.Features.ControlList;
using Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV3;
using Kwerty.DviZe.Logitech.HidPP.Features.KeyboardLayout;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static Kwerty.DviZe.Logitech.LogitechLightingUtils;

namespace Kwerty.DviZe.Logitech.Devices;

public class LogitechStandardRgbKeyboard : LogitechStandardRgbDevice, ILogitechRgbKeyboard
{
    IHidPPControlListFeature controlListFeature;
    IHidPPDisableKeysFeatureCommon disableKeysFeature;
    IHidPPKeyboardLayoutFeature keyboardLayoutFeature;
    LogitechKeyboardLayout keyboardLayout;

    internal LogitechStandardRgbKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    public LogitechKeyboardLayout KeyboardLayout => keyboardLayout;

    public bool IsPerKeyLightingSupported => deviceContext.Descriptor.IsPerKeyLightingSupported;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        await base.OnStartingAsync(startingContext).ConfigureAwait(false);
        if (startingContext.Completed.IsFaulted)
        {
            return;
        }

        try
        {
            if (deviceContext.Descriptor.KeyboardLayoutFactory == null)
            {
                throw new NotImplementedException("Misconfigured descriptor. An RGB keyboard requires a KeyboardLayoutFactory.");
            }

            keyboardLayoutFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPKeyboardLayoutFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);

            keyboardLayout = deviceContext.Descriptor.KeyboardLayoutFactory(keyboardLayoutFeature?.Region, unitAndModelFeature?.ExtendedModelId)
                ?? throw new NotImplementedException("Misconfigured descriptor. KeyboardLayoutFactory returned null.");

            disableKeysFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPDisableKeysFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);

            if (disableKeysFeature is IHidPPDisableKeysV3Feature)
            {
                controlListFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPControlListFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false)
                    ?? throw new NotImplementedException("Misconfigured descriptor. DisableKeysV3 (0x4523) requires ControlList (0x1B10).");

                keyboardLayout = keyboardLayout.WithControlIndexes(controlListFeature.ControlIndexes);
            }
        }
        catch (Exception ex)
        {
            startingContext.Complete(ex);
            await (controlListFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await (disableKeysFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await (keyboardLayoutFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await base.OnStoppingAsync().ConfigureAwait(false);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        await (controlListFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        await (disableKeysFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        await (keyboardLayoutFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
        await base.OnStoppingAsync().ConfigureAwait(false);
    }

    public bool CanDisableKey(LogitechKey key)
    {
        ArgumentNullException.ThrowIfNull(key, nameof(key));

        return disableKeysFeature != null
            && key != LogitechKey.Function // GHUB doesn't allow the function key to be disabled, though some devices will allow it.
            && keyboardLayout.HasKey(key)
            && disableKeysFeature.CanDisableKey(key, keyboardLayout);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys, nameof(keys));

        if (disableKeysFeature == null)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var keys1 = keys.Where(key => CanDisableKey(key));

        await disableKeysFeature.SetDisabledKeysAsync(keys1, keyboardLayout, cancellationToken).ConfigureAwait(false);
    }

    public async Task SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(colors, nameof(colors));

        if (!IsPerKeyLightingSupported)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var colors1 = new List<(LogitechKey Key, DviZeColor Color)>();
        foreach (var (key, color) in colors)
        {
            if (keyboardLayout.HasKey(key))
            {
                colors1.Add((key, ScaleRgbByAlpha(IsLightingMonochrome ? ToMonochromeColor(color) : color)));
            }
        }

        if (colors1.Count == 0)
        {
            return;
        }

        var ct = cancellationToken;

        var lease = await GetLightingSessionAsync(ct).ConfigureAwait(false);
        try
        {
            if (lease.MayHaveStartedWorker)
            {
                ct = CancellationToken.None;
            }

            await lease.Worker.SetPerKeyLightingAsyncCore(colors1, keyboardLayout, ct).ConfigureAwait(false);
        }
        finally
        {
            lease.Releaser.Dispose();
        }
    }
}
