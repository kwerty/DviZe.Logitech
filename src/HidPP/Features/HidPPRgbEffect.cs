namespace Kwerty.DviZe.Logitech.HidPP.Features;

public enum HidPPRgbEffect
{
    Unlit = 0, // Disabled.
    FixedColor = 1,
    Pulsing = 2, // Legacy version of Breathing.
    Cycle = 3,
    Wave = 4,
    Starlight = 5,
    LightOnPress = 6,
    AudioVisualizer = 7,
    BootUp = 8,
    DemoMode = 9,
    Breathing = 10,
    Ripple = 11,

    // RgbEffectsV2 (0x8071) only:
    CustomOnboardStored = 12,
    Kitt = 13,
    Blend = 14, // GHUB calls this Color Blend; the spec calls it Color Decomposition.
    SignatureFrameActive = 15,
    SignatureFrameInactive = 16,
    SnipePulse = 17,
    NeuralWave = 18,
    HostStreaming = 19,
    HsvBreathing = 20,
    CycleSaturation = 21,
    WaveSaturation = 22,
    RippleSaturation = 23,
    SignatureAlgorithmicActive = 24,
    SignatureAlgorithmicInactive = 25,
    SignatureHardcodedActive = 26,
    SignatureHardcodedInactive = 27,
    KeyTravelGlow = 28,
}
