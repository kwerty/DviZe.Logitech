using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG713Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG713Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.CustomOnboardStored) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.WaveSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.RippleSaturation),
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignatureImmerse) { IsIntensityFixed = false },
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        switch (region)
        {
            case LogitechKeyboardRegion.US:
            case LogitechKeyboardRegion.Chinese:
            case LogitechKeyboardRegion.Korean:
                return usLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.UK:
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Portuguese:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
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

    // US, Chinese, Korean.
    static readonly LogitechKeyboardLayout usLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl, LeftArrow, DownArrow, RightArrow },
    })
        .WithRemappedPerKeyLightingV2Zone(BrightnessIndicator, 150)
        .WithRemappedPerKeyLightingV2Zone(PlayPause, 152)
        .WithRemappedPerKeyLightingV2Zone(Mute, 153)
        .WithRemappedPerKeyLightingV2Zone(ScanNextTrack, 154)
        .WithRemappedPerKeyLightingV2Zone(ScanPreviousTrack, 155);

    // UK, French, German, Nordic, Portuguese, Spanish, Swiss.
    static readonly LogitechKeyboardLayout ukLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl, LeftArrow, DownArrow, RightArrow },
    })
        .WithRemappedPerKeyLightingV2Zone(BrightnessIndicator, 150)
        .WithRemappedPerKeyLightingV2Zone(PlayPause, 152)
        .WithRemappedPerKeyLightingV2Zone(Mute, 153)
        .WithRemappedPerKeyLightingV2Zone(ScanNextTrack, 154)
        .WithRemappedPerKeyLightingV2Zone(ScanPreviousTrack, 155);

    // International, International2, Russian.
    static readonly LogitechKeyboardLayout internationalLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.International, new LogitechKey[,]
    {
        { null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl, LeftArrow, DownArrow, RightArrow },
    })
        .WithRemappedPerKeyLightingV2Zone(BrightnessIndicator, 150)
        .WithRemappedPerKeyLightingV2Zone(PlayPause, 152)
        .WithRemappedPerKeyLightingV2Zone(Mute, 153)
        .WithRemappedPerKeyLightingV2Zone(ScanNextTrack, 154)
        .WithRemappedPerKeyLightingV2Zone(ScanPreviousTrack, 155);

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null },
        { LeftControl, LeftGui, null, LeftAlt, International5, null, Space, null, null, International4, International2, Function, null, Application, RightControl, LeftArrow, DownArrow, RightArrow },
    })
        .WithRemappedPerKeyLightingV2Zone(BrightnessIndicator, 150)
        .WithRemappedPerKeyLightingV2Zone(PlayPause, 152)
        .WithRemappedPerKeyLightingV2Zone(Mute, 153)
        .WithRemappedPerKeyLightingV2Zone(ScanNextTrack, 154)
        .WithRemappedPerKeyLightingV2Zone(ScanPreviousTrack, 155);

    // PortugueseBrazilian.
    static readonly LogitechKeyboardLayout portugueseBrazilianLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.PortugueseBrazilian, new LogitechKey[,]
    {
        { null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl, LeftArrow, DownArrow, RightArrow },
    })
        .WithRemappedPerKeyLightingV2Zone(BrightnessIndicator, 150)
        .WithRemappedPerKeyLightingV2Zone(PlayPause, 152)
        .WithRemappedPerKeyLightingV2Zone(Mute, 153)
        .WithRemappedPerKeyLightingV2Zone(ScanNextTrack, 154)
        .WithRemappedPerKeyLightingV2Zone(ScanPreviousTrack, 155);
}
