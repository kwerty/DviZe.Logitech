using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG512X98Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG512X98Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.WaveSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.RippleSaturation),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.SignatureKitt),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.SignatureNeon),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.SignatureOuterSpace),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.WaveSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.SignatureKitt),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.SignatureNeon),
        new(LogitechRgbEffectZone.Combined, LogitechRgbEffectType.SignatureOuterSpace),
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.CustomOnboardStored) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.WaveSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.RippleSaturation),
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignaturePulsarPoint) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignatureKitt),
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignatureNeon),
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignatureOuterSpace),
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
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Italian:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
                return ukLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International2:
            case LogitechKeyboardRegion.Russian:
                return international2Layout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            default:
                return international2Layout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean, Thai.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Escape, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, Delete, PrintScreen, null, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, UpArrow, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, KeypadPeriod, null },
    });

    // UK, French, German, Italian, Nordic, Spanish, Swiss.
    static readonly LogitechKeyboardLayout ukLayout = new(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { Escape, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, Delete, PrintScreen, null, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, UpArrow, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, KeypadPeriod, null },
    });

    // International2, Russian.
    static readonly LogitechKeyboardLayout international2Layout = new(LogitechKeyboardRegion.International2, new LogitechKey[,]
    {
        { Escape, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, Delete, PrintScreen, null, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, UpArrow, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, KeypadPeriod, null },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Escape, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, Delete, PrintScreen, null, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, RightShift, UpArrow, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, LeftGui, null, LeftAlt, International5, null, Space, null, null, International4, International2, Function, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, KeypadPeriod, null },
    });
}
