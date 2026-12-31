namespace Kwerty.DviZe.Logitech;

public enum LogitechRgbEffectZone
{
    Primary = 0x01,
    Logo = 0x02,
    LeftSide = 0x03,
    RightSide = 0x04,
    Combined = 0x05,
    Zone1 = 0x06,
    Zone2 = 0x07,
    Zone3 = 0x08,
    Zone4 = 0x09,
    Zone5 = 0x0A,
    Zone6 = 0x0B,
    Zone7 = 0x0C,

    // RgbEffectsV2 (0x8071) only:
    All = 0xFF,
    // Unlike the locations above, these pseudo-locations represent states, with each holding the effect the device
    // shows in that state, eg.. a Breathing effect set on MutedState has the Yeti Orb microphone breathe while muted.
    IdleState = 0x81,
    InUseState = 0x82,
    MutedState = 0x83,
    SoftMutedState = 0x84,

    // LedControl (0x1300) only; offset past the 16-bit values above to avoid collisions.
    Cosmetic = 0xFF0000 | 0x05,
}
