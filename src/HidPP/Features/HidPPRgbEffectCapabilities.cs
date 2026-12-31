using System;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

// Known capabilities from the RgbEffects (0x8070) and RgbEffectsV2 (0x8071) specs; not exhaustive.
// Not wire values, as each effect has its own bit layout.
// Do not renumber; capabilities added to this enum take the next free bit.
[Flags]
public enum HidPPRgbEffectCapabilities
{
    None = 0,
    DirectionCenterIn = 1 << 0,
    DirectionCenterOut = 1 << 1,
    DirectionHorizontal = 1 << 2,
    DirectionInward = 1 << 3,
    DirectionOutward = 1 << 4,
    DirectionReverseHorizontal = 1 << 5,
    DirectionReverseVertical = 1 << 6,
    DirectionVertical = 1 << 7,
    FramePeriod = 1 << 8,
    InitFrame = 1 << 9,
    Intensity = 1 << 10,
    Length = 1 << 11,
    LocationInSlot = 1 << 12,
    NoEffect = 1 << 13,
    Period = 1 << 14,
    Ramp = 1 << 15,
    SeveralSlots = 1 << 16,
    Speed = 1 << 17,
    StartColor = 1 << 18,
    StopColor = 1 << 19,
    Sync = 1 << 20,
    WaveformExponential = 1 << 21,
    WaveformSawTooth = 1 << 22,
    WaveformSharkFin = 1 << 23,
    WaveformSine = 1 << 24,
    WaveformSquare = 1 << 25,
    WaveformTriangle = 1 << 26,
}
