using Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;
using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG513Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG513Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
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
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Ripple),
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        var isAlternativeLayout = extendedModelId is 3 or 4 or 6 or 7 or 8 or 9 or 10;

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

            case LogitechKeyboardRegion.International2:
            case LogitechKeyboardRegion.Russian:
                return international2Layout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese when isAlternativeLayout:
                return japaneseAlternativeLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.PortugueseBrazilian:
                return portugueseBrazilianLayout.DesignatedAs(region.Value);

            default:
                return international2Layout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean, Thai.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // UK, Belgian, French, German, Italian, Nordic, Portuguese, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout ukLayout = new(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // International2, Russian.
    static readonly LogitechKeyboardLayout international2Layout = new(LogitechKeyboardRegion.International2, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    })
        .WithRemappedPerKeyLightingZone(Function, new HidPPPerKeyLightingZone(HidPPKeyType.Keyboard, keyId: 230))
        .WithRemappedPerKeyLightingV2Zone(Function, 110);

    // PortugueseBrazilian.
    // If International1 doesn't light, it may need remapping to key id 136.
    static readonly LogitechKeyboardLayout portugueseBrazilianLayout = new(LogitechKeyboardRegion.PortugueseBrazilian, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // Japanese, for extended models 3, 4, 6, 7, 8, 9 and 10.
    static readonly LogitechKeyboardLayout japaneseAlternativeLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, CapsLockIndicator, GameModeIndicator, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });
}
