using Microsoft.Extensions.Logging;
using static Kwerty.DviZe.Logitech.LogitechKey;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechProX60Keyboard : LogitechStandardRgbKeyboard
{
    internal LogitechProX60Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }

    internal static readonly LogitechRgbEffectTable RgbEffectTable = new(
    [
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Unlit),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.FixedColor),
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.Breathing) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.Primary, LogitechRgbEffectType.CycleSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.CustomOnboardStored) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.WaveSaturation) { IsIntensityFixed = false },
        new(LogitechRgbEffectZone.All, LogitechRgbEffectType.RippleSaturation),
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

            case LogitechKeyboardRegion.Belgian:
            case LogitechKeyboardRegion.French:
            case LogitechKeyboardRegion.German:
            case LogitechKeyboardRegion.Italian:
            case LogitechKeyboardRegion.Nordic:
            case LogitechKeyboardRegion.Portuguese:
            case LogitechKeyboardRegion.Spanish:
            case LogitechKeyboardRegion.Swiss:
            case LogitechKeyboardRegion.Turkish:
                return belgianLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.International:
                return internationalLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.Japanese:
                return japaneseLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.PortugueseBrazilian:
                return portugueseBrazilianLayout.DesignatedAs(region.Value);

            case LogitechKeyboardRegion.UK:
                return ukLayout.DesignatedAs(region.Value);

            default:
                return internationalLayout; // Fallback, not observed.
        }
    }

    // US, Chinese, Korean, Thai.
    static readonly LogitechKeyboardLayout usLayout = new(LogitechKeyboardRegion.US, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Backslash },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, Enter, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl },
    });

    // Belgian, French, German, Italian, Nordic, Portuguese, Spanish, Swiss, Turkish.
    static readonly LogitechKeyboardLayout belgianLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.Belgian, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null },
        { LeftShift, Backslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null },
        { LeftControl, LeftGui, LeftAlt, null, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl },
    })
        .WithRemappedControlId(Backslash, 362);

    // International.
    static readonly LogitechKeyboardLayout internationalLayout = new(LogitechKeyboardRegion.International, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null },
        { LeftControl, LeftGui, null, LeftAlt, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl },
    });

    // Japanese.
    static readonly LogitechKeyboardLayout japaneseLayout = new(LogitechKeyboardRegion.Japanese, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, International3, Backspace },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null },
        { LeftShift, null, Z, X, C, V, B, N, M, Comma, Period, Slash, International1, null, RightShift },
        { LeftControl, LeftGui, null, LeftAlt, International5, null, Space, null, null, International4, International2, Function, null, Application, RightControl },
    });

    // PortugueseBrazilian.
    static readonly LogitechKeyboardLayout portugueseBrazilianLayout = new LogitechKeyboardLayout(LogitechKeyboardRegion.PortugueseBrazilian, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null },
        { LeftShift, Backslash, Z, X, C, V, B, N, M, Comma, Period, Slash, KeypadSubtract, null, RightShift },
        { LeftControl, LeftGui, LeftAlt, null, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl },
    })
        .WithRemappedControlId(Backslash, 362)
        .WithRemappedControlId(KeypadSubtract, 380);

    // UK.
    static readonly LogitechKeyboardLayout ukLayout = new(LogitechKeyboardRegion.UK, new LogitechKey[,]
    {
        { Escape, Digit1, Digit2, Digit3, Digit4, Digit5, Digit6, Digit7, Digit8, Digit9, Digit0, Minus, Equal, Backspace, null },
        { Tab, Q, W, E, R, T, Y, U, I, O, P, LeftBracket, RightBracket, null, Enter },
        { CapsLock, null, A, S, D, F, G, H, J, K, L, Semicolon, Apostrophe, NonUsHash, null },
        { LeftShift, NonUsBackslash, Z, X, C, V, B, N, M, Comma, Period, Slash, null, RightShift, null },
        { LeftControl, LeftGui, LeftAlt, null, null, null, Space, null, null, null, RightAlt, Function, null, Application, RightControl },
    });
}
