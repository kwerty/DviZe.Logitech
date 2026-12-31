using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechG915Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechG915Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechBatteryCurve BatteryCurve = new(
    [
        4154, 4106, 4100, 4094, 4088, 4077, 4071, 4065, 4059, 4053,
        4041, 4034, 4028, 4022, 4011, 4005, 3998, 3993, 3980, 3974,
        3968, 3962, 3950, 3944, 3938, 3932, 3927, 3914, 3908, 3902,
        3896, 3884, 3878, 3872, 3866, 3855, 3848, 3842, 3842, 3836,
        3830, 3830, 3823, 3820, 3816, 3816, 3812, 3809, 3805, 3802,
        3798, 3794, 3791, 3791, 3787, 3784, 3780, 3776, 3773, 3769,
        3766, 3766, 3762, 3758, 3755, 3751, 3748, 3744, 3740, 3740,
        3737, 3733, 3730, 3726, 3722, 3719, 3715, 3715, 3712, 3708,
        3704, 3701, 3697, 3694, 3690, 3690, 3687, 3683, 3679, 3676,
        3672, 3668, 3665, 3645, 3625, 3526, 3431, 3421, 3415, 3405,
    ]);

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Cycle) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Wave) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Ripple),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.CustomOnboardStored) { IsIntensityFixed = true },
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
        { Logo, null, null, null, null, null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, null, null, null, null, null, null, null },
        { null, Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute },
        { G1, Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { G2, Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { G3, CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { G4, LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { G5, LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // UK, Belgian, French, German, Italian, Nordic, Portuguese, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout ukLayout = new(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, null, null, null, null, null, null, null },
        { null, Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute },
        { G1, Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { G2, Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { G3, CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { G4, LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { G5, LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // International2, Russian.
    static readonly LogitechKeyboardLayout international2Layout = new(LogitechKeyboardRegion.International2, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, null, null, null, null, null, null, null },
        { null, Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute },
        { G1, Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { G2, Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { G3, CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { G4, LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { G5, LeftControl, null, LeftGui, LeftAlt, null, null, Space, null, null, null, RightAlt, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Logo, null, null, null, null, null, null, null, null, null, BrightnessIndicator, null, null, null, null, null, null, null, null, null, null, null, null },
        { null, Escape, null, F1, F2, F3, F4, F5, F6, F7, F8, null, F9, F10, F11, F12, PrintScreen, ScrollLock, Pause, ScanPreviousTrack, PlayPause, ScanNextTrack, Mute },
        { G1, Tilde, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace, Insert, Home, PageUp, KeypadNumLock, KeypadDivide, KeypadMultiply, KeypadSubtract },
        { G2, Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter, Delete, End, PageDown, Keypad7, Keypad8, Keypad9, KeypadAdd },
        { G3, CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null, null, null, null, Keypad4, Keypad5, Keypad6, null },
        { G4, LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, RightShift, null, null, UpArrow, null, Keypad1, Keypad2, Keypad3, KeypadEnter },
        { G5, LeftControl, null, LeftGui, LeftAlt, International5, null, Space, null, null, International4, International2, RightGui, Application, null, RightControl, LeftArrow, DownArrow, RightArrow, Keypad0, null, KeypadPeriod, null },
    });
}
