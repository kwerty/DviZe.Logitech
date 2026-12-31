using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG316XKeyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG316XKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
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
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.SignatureTide),
    ]);

    internal static LogitechKeyboardLayout CreateKeyboardLayout(LogitechKeyboardRegion? region, int? extendedModelId)
    {
        switch (region)
        {
            case LogitechKeyboardRegion.US:
                return usLayout.DesignatedAs(region.Value);

            default:
                return usLayout; // Fallback, not observed.
        }
    }

    // US.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Escape, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, Delete, null, null, null, null },
        { Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, Keypad4, Keypad5, Keypad6, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, UpArrow, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, KeypadPeriod, null },
    });
}
