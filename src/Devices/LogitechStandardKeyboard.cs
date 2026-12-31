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

namespace Kwerty.DviZe.Logitech.Devices;

public class LogitechStandardKeyboard : LogitechStandardDevice, ILogitechKeyboard
{
    IHidPPControlListFeature controlListFeature;
    IHidPPDisableKeysFeatureCommon disableKeysFeature;
    IHidPPKeyboardLayoutFeature keyboardLayoutFeature;
    LogitechKeyboardLayout keyboardLayout;

    internal LogitechStandardKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    public LogitechKeyboardLayout KeyboardLayout => keyboardLayout;

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        await base.OnStartingAsync(startingContext).ConfigureAwait(false);
        if (startingContext.Completed.IsFaulted)
        {
            return;
        }

        try
        {
            if (deviceContext.Descriptor.KeyboardLayoutFactory != null)
            {
                keyboardLayoutFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPKeyboardLayoutFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);

                keyboardLayout = deviceContext.Descriptor.KeyboardLayoutFactory(keyboardLayoutFeature?.Region, unitAndModelFeature?.ExtendedModelId)
                    ?? throw new NotImplementedException("Misconfigured descriptor. KeyboardLayoutFactory returned null.");
            }

            disableKeysFeature = await deviceContext.HidPPDevice.GetFeatureAsync<IHidPPDisableKeysFeatureCommon>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);

            // DisableKeysV3 (0x4523) needs a layout and ControlList (0x1B10).
            if (disableKeysFeature is IHidPPDisableKeysV3Feature
                && keyboardLayout != null)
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

        // DisableKeysV3 (0x4523) needs a layout.
        if (disableKeysFeature is IHidPPDisableKeysV3Feature
            && keyboardLayout == null)
        {
            return false;
        }

        return disableKeysFeature != null
            && (keyboardLayout == null || keyboardLayout.HasKey(key))
            && disableKeysFeature.CanDisableKey(key, keyboardLayout);
    }

    public async Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(keys, nameof(keys));

        if (disableKeysFeature == null)
        {
            throw new NotSupportedException();
        }

        // DisableKeysV3 (0x4523) needs a layout.
        if (disableKeysFeature is IHidPPDisableKeysV3Feature
            && keyboardLayout == null)
        {
            throw new NotSupportedException();
        }

        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        var keys1 = keys.Where(key => CanDisableKey(key));

        await disableKeysFeature.SetDisabledKeysAsync(keys1, keyboardLayout, cancellationToken).ConfigureAwait(false);
    }
}
