using Kwerty.DviZe.Logitech.HidPP.Features;

namespace Kwerty.DviZe.Logitech;

// A subset of HidPPRgbEffect naming the effects backed by a LogitechRgbEffect class.
public enum LogitechRgbEffectType
{
    Unlit = HidPPRgbEffect.Unlit,
    FixedColor = HidPPRgbEffect.FixedColor,
    Cycle = HidPPRgbEffect.Cycle,
    Wave = HidPPRgbEffect.Wave,
    Breathing = HidPPRgbEffect.Breathing,
    Ripple = HidPPRgbEffect.Ripple,

    // RgbEffectsV2 (0x8071) only:
    CustomOnboardStored = HidPPRgbEffect.CustomOnboardStored,
    Blend = HidPPRgbEffect.Blend,
    CycleSaturation = HidPPRgbEffect.CycleSaturation,
    WaveSaturation = HidPPRgbEffect.WaveSaturation,
    RippleSaturation = HidPPRgbEffect.RippleSaturation,
    SignatureImmerse = 0xFF00 | 0x01, // SignatureAlgorithmicActive effects share one id, so their values are the library's own.
    SignaturePulsarPoint = 0xFF00 | 0x02,
    SignatureG3 = 0xFF00 | 0x03,
    SignatureKitt = 0xFF00 | 0x04,
    SignatureNeon = 0xFF00 | 0x05,
    SignatureOuterSpace = 0xFF00 | 0x06,
    SignatureTide = HidPPRgbEffect.SignatureHardcodedActive,
}
