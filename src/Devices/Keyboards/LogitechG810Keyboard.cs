using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG810Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG810Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Cycle) { IsIntensityFixed = true },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Wave) { IsIntensityFixed = true },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Cycle) { IsIntensityFixed = true },
        new(LogitechRgbEffectZone.Logo, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        var isAlternativeLayout = extendedModelId == 1;

        switch (region)
        {
            case LogitechKeyboardRegion.US:
            case LogitechKeyboardRegion.Chinese:
            case LogitechKeyboardRegion.Korean:
            case LogitechKeyboardRegion.Thai:
                return usLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International when isAlternativeLayout:
                return international2Layout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International:
            case LogitechKeyboardRegion.UK:
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
            case LogitechKeyboardRegion.Turkish:
                return internationalLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International2:
                return international2Layout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Russian:
                return russianLayout.DesignatedAs(region.Value);

            default:
                return international2Layout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean, Thai.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, null, NumLockIndicator, CapsLockIndicator, ScrollLockIndicator, null, GameModeIndicator, null, BrightnessIndicator, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, PlayPause, Stop, ScanPreviousTrack, ScanNextTrack },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // International, UK, French, German, Nordic, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout internationalLayout = new(LogitechKeyboardRegion.International, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, null, NumLockIndicator, CapsLockIndicator, ScrollLockIndicator, null, GameModeIndicator, null, BrightnessIndicator, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, PlayPause, Stop, ScanPreviousTrack, ScanNextTrack },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // International2, and International for extended model 1.
    static readonly LogitechKeyboardLayout international2Layout = new(LogitechKeyboardRegion.International2, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, null, NumLockIndicator, CapsLockIndicator, ScrollLockIndicator, null, GameModeIndicator, null, BrightnessIndicator, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, PlayPause, Stop, ScanPreviousTrack, ScanNextTrack },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, null, NumLockIndicator, CapsLockIndicator, ScrollLockIndicator, null, GameModeIndicator, null, BrightnessIndicator, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, PlayPause, Stop, ScanPreviousTrack, ScanNextTrack },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, RightAlt, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // Russian.
    static readonly LogitechKeyboardLayout russianLayout = new(LogitechKeyboardRegion.Russian, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, null, NumLockIndicator, CapsLockIndicator, ScrollLockIndicator, null, GameModeIndicator, null, BrightnessIndicator, Mute, null, null, null },
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, PlayPause, Stop, ScanPreviousTrack, ScanNextTrack },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Backslash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });
}
