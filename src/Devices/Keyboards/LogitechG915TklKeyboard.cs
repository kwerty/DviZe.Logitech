using Kwerty.DviZe.Common;
using Kwerty.DviZe.Logitech.HidPP.Features.BrightnessControl;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG915TklKeyboard : LogitechStandardRgbKeyboard
{
    // Limitation: the F keys can't be disabled in onboard mode.

    IHidPPBrightnessControlFeature brightnessControlFeature;

    internal LogitechG915TklKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        await base.OnStartingAsync(startingContext).ConfigureAwait(false);
        if (startingContext.Completed.IsFaulted)
        {
            return;
        }

        try
        {
            brightnessControlFeature = await deviceContext.HidPPDevice.GetRequiredFeatureAsync<IHidPPBrightnessControlFeature>(deviceContext.HidPPDeviceIndex, startingContext.CancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            startingContext.Complete(ex);
            await (brightnessControlFeature ?? AsyncDisposable.Null).DisposeAsync().ConfigureAwait(false);
            await base.OnStoppingAsync().ConfigureAwait(false);
        }
    }

    protected override async Task OnStoppingAsync()
    {
        await brightnessControlFeature.DisposeAsync().ConfigureAwait(false);
        await base.OnStoppingAsync().ConfigureAwait(false);
    }

    /// <summary>
    /// Sets the brightness of the keyboard's lighting, from 0 (unlit) to 1 (its brightest).
    /// </summary>
    /// <remarks>
    /// May write to EEPROM; frequent writes may cause wear.
    /// Prefer calling <see cref="LogitechStandardRgbDevice.SetEffectAsync"/> or <see cref="LogitechStandardRgbKeyboard.SetPerKeyLightingAsync"/> instead, with a lower alpha on the colors.
    /// </remarks>
    public async Task SetBrightnessAsync(double percent, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(percent, 0, 1.0, nameof(percent));

        var brightness = deviceContext.Descriptor.BrightnessCurve.CalculateBrightness(percent, brightnessControlFeature.MinBrightness, brightnessControlFeature.MaxBrightness);

        await brightnessControlFeature.SetBrightnessAsync(brightness, cancellationToken).ConfigureAwait(false);
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4164, 4125, 4119, 4106, 4100, 4094, 4088, 4082, 4071, 4065,
        4059, 4053, 4041, 4034, 4028, 4022, 4016, 4005, 3998, 3993,
        3986, 3974, 3968, 3962, 3957, 3950, 3938, 3932, 3927, 3921,
        3914, 3902, 3896, 3891, 3884, 3872, 3866, 3860, 3855, 3848,
        3836, 3830, 3827, 3823, 3820, 3816, 3812, 3809, 3805, 3802,
        3798, 3794, 3791, 3787, 3784, 3780, 3776, 3773, 3769, 3766,
        3762, 3758, 3755, 3751, 3748, 3744, 3740, 3737, 3737, 3733,
        3730, 3726, 3722, 3719, 3715, 3712, 3708, 3704, 3701, 3697,
        3694, 3690, 3687, 3683, 3679, 3676, 3672, 3668, 3665, 3661,
        3658, 3654, 3651, 3631, 3595, 3560, 3520, 3485, 3451, 3415,
    ]);

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Wave) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Ripple),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.CustomOnboardStored) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        switch (region)
        {
            case LogitechKeyboardRegion.US:
            case LogitechKeyboardRegion.Chinese:
            case LogitechKeyboardRegion.Korean:
            case LogitechKeyboardRegion.Thai:
                return usLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.UK:
            case LogitechKeyboardRegion.Belgian:
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Italian:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Portuguese:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
            case LogitechKeyboardRegion.Turkish:
                return ukLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International:
            case LogitechKeyboardRegion.International2:
            case LogitechKeyboardRegion.Russian:
                return internationalLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.PortugueseBrazilian:
                return portugueseBrazilianLayout.DesignatedAs(region.Value);

            default:
                return internationalLayout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean, Thai.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Logo, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // UK, Belgian, French, German, Italian, Nordic, Portuguese, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout ukLayout = new(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { Logo, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // International, International2, Russian.
    static readonly LogitechKeyboardLayout internationalLayout = new(LogitechKeyboardRegion.International, new LogitechKey[,]
    {
        { Logo, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Logo, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // PortugueseBrazilian.
    static readonly LogitechKeyboardLayout portugueseBrazilianLayout = new(LogitechKeyboardRegion.PortugueseBrazilian, new LogitechKey[,]
    {
        { Logo, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });
}
