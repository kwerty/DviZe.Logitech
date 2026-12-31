using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG310Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG310Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Cosmetic, LogitechRgbEffectType.Breathing) { IsIntensityFixed = true },
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        switch (region)
        {
            case LogitechKeyboardRegion.US:
            case LogitechKeyboardRegion.Chinese:
            case LogitechKeyboardRegion.Korean:
                return usLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International:
            case LogitechKeyboardRegion.UK:
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
            case LogitechKeyboardRegion.Turkish:
                return internationalLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Russian:
                return russianLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Thai:
                return thaiLayout.DesignatedAs(region.Value);

            default:
                return internationalLayout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // International, UK, French, German, Nordic, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout internationalLayout = new(LogitechKeyboardRegion.International, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // Russian.
    static readonly LogitechKeyboardLayout russianLayout = new(LogitechKeyboardRegion.Russian, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });

    // Thai.
    static readonly LogitechKeyboardLayout thaiLayout = new(LogitechKeyboardRegion.Thai, new LogitechKey[,]
    {
        { Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null },
        { LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow },
    });
}
