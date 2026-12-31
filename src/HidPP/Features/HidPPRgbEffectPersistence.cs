namespace Kwerty.DviZe.Logitech.HidPP.Features;

// Wire values differ between RgbEffects (0x8070) and RgbEffectsV2 (0x8071), so each feature maps its own.
public enum HidPPRgbEffectPersistence
{
    Ram,
    Eeprom,
    RamAndEeprom,
}
