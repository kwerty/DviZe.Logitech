using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Color;
using Kwerty.DviZe.Common;
using System;

namespace Kwerty.DviZe.Logitech.HidPP.Features;

/// <summary>
/// Utilities for use with RgbEffects (0x8070) and RgbEffectsV2 (0x8071).
/// </summary>
public static class HidPPRgbEffectsUtils
{
    /// <param name="color">Alpha channel is ignored.</param>
    public static byte[] EncodeFixedColorParameters(DviZeColor color)
    {
        var parameters = new byte[10];
        parameters[0] = color.R; // param1: Red.
        parameters[1] = color.G; // param2: Green.
        parameters[2] = color.B; // param3: Blue.
        parameters[3] = 2; // param4: 2 = No transition effect.

        return parameters;
    }

    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000; devices may treat values below 256
    /// as legacy speeds rather than periods.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeCycleParameters(int periodMs, int intensity)
    {
        // The spec expects a quantized period, but GHUB doesn't bother.

        // For backward compatibility with older Logitech software, the spec has boards read param7 as a speed
        // whenever param6 is 0 (periodMs below 256), and as the period's LSB otherwise. Devices don't always honor this.

        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[5] = (byte)(periodMs >> 8); // param6: Period MSB.
        parameters[6] = (byte)periodMs; // param7: Period LSB.
        parameters[7] = (byte)intensity; // param8: Intensity.

        return parameters;
    }

    /// <param name="startColor">Alpha channel is ignored.</param>
    /// <param name="stopColor">Alpha channel is ignored.</param>
    /// <param name="direction">GHUB never sends Inward or Outward, and defaults to Horizontal on keyboards and mice,
    /// not Default.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000; devices may treat values below 256
    /// as legacy speeds rather than periods.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeWaveParameters(DviZeColor startColor, DviZeColor stopColor,
        LogitechRgbWaveDirection direction, int periodMs, int intensity)
    {
        // The spec expects a quantized period, but GHUB doesn't bother.

        // For backward compatibility with older Logitech software, the spec has boards read param7 as a speed
        // whenever param10 is 0 (periodMs below 256), and as the period's LSB otherwise. Devices don't always honor this.

        // Unlike most effects, period is LSB first, per the spec. Its MSB doesn't follow contiguously.

        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[0] = startColor.R; // param1: Red (start).
        parameters[1] = startColor.G; // param2: Green (start).
        parameters[2] = startColor.B; // param3: Blue (start).
        parameters[3] = stopColor.R; // param4: Red (stop).
        parameters[4] = stopColor.G; // param5: Green (stop).
        parameters[5] = stopColor.B; // param6: Blue (stop).
        parameters[6] = (byte)periodMs; // param7: Period LSB.
        parameters[7] = (byte)direction; // param8: Direction.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)(periodMs >> 8); // param10: Period MSB.

        return parameters;
    }

    /// <param name="color">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeBreathingParameters(DviZeColor color, int periodMs, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[0] = color.R; // param1: Red.
        parameters[1] = color.G; // param2: Green.
        parameters[2] = color.B; // param3: Blue.
        parameters[3] = (byte)(periodMs >> 8); // param4: Period MSB.
        parameters[4] = (byte)periodMs; // param5: Period LSB.
        parameters[5] = 0; // param6: 0 = Default waveform.
        parameters[6] = (byte)intensity; // param7: Intensity.

        return parameters;
    }

    /// <param name="color">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 2 to 200, or 5000 as the idle effect.</param>
    /// <param name="skipStartupAnimation">Not supported on RgbEffects (0x8070).</param>
    public static byte[] EncodeRippleParameters(DviZeColor color, int periodMs, bool skipStartupAnimation)
    {
        // param4 is unused on RgbEffects (0x8070).

        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));

        var parameters = new byte[10];
        parameters[0] = color.R; // param1: Red.
        parameters[1] = color.G; // param2: Green.
        parameters[2] = color.B; // param3: Blue.
        parameters[3] = Convert.ToByte(skipStartupAnimation); // param4: 0 = Default, 1 = Skip startup animation.
        parameters[4] = (byte)(periodMs >> 8); // param5: Period MSB.
        parameters[5] = (byte)periodMs; // param6: Period LSB.

        return parameters;
    }

    /// <param name="slot">Valid values are 0 to 255. Typically 0, but some devices support additional slots.</param>
    /// <param name="framePeriodMs">Valid values are 0 to 65535. GHUB sends 32 to 64 on most devices, but inexplicably
    /// sends 50 to 100 on a few newer ones, while still giving them a default of 32.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeCustomOnboardStoredParameters(int slot, int framePeriodMs, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(slot, 0, byte.MaxValue, nameof(slot));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(framePeriodMs, 0, ushort.MaxValue, nameof(framePeriodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[0] = (byte)slot; // param1: Slot.
        parameters[1] = 0; // param2: Init frame MSB, 0 as GHUB sends it.
        parameters[2] = 0; // param3: Init frame LSB.
        parameters[3] = 0; // param4: Length MSB, 0 as GHUB sends it.
        parameters[4] = 0; // param5: Length LSB.
        parameters[5] = (byte)(framePeriodMs >> 8); // param6: Frame period MSB (ms per frame).
        parameters[6] = (byte)framePeriodMs; // param7: Frame period LSB.
        parameters[7] = (byte)intensity; // param8: Intensity.

        return parameters;
    }

    /// <param name="foregroundColor">Alpha channel is ignored.</param>
    /// <param name="backgroundColor">Alpha channel is ignored.</param>
    /// <param name="overlap">Valid values are 0 to 255.</param>
    /// <param name="periodMs">Valid values are 0 to 65535.</param>
    /// <param name="intensity">Valid values are 0 to 255.</param>
    /// <remarks>GHUB doesn't offer this effect for any device.</remarks>
    public static byte[] EncodeKittParameters(DviZeColor foregroundColor, DviZeColor backgroundColor,
        int overlap, int periodMs, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(overlap, 0, byte.MaxValue, nameof(overlap));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[0] = foregroundColor.R; // param1: Red (foreground).
        parameters[1] = foregroundColor.G; // param2: Green (foreground).
        parameters[2] = foregroundColor.B; // param3: Blue (foreground).
        parameters[3] = (byte)overlap; // param4: LED overlap (percent).
        parameters[4] = (byte)(periodMs >> 8); // param5: Period MSB.
        parameters[5] = (byte)periodMs; // param6: Period LSB.
        parameters[6] = backgroundColor.R; // param7: Red (background).
        parameters[7] = backgroundColor.G; // param8: Green (background).
        parameters[8] = backgroundColor.B; // param9: Blue (background).
        parameters[9] = (byte)intensity; // param10: Brightness.

        return parameters;
    }

    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100.</param>
    public static byte[] EncodeBlendParameters(int periodMs, int intensity)
    {
        // Unlike most effects, period is LSB first, per the spec.

        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[6] = (byte)periodMs; // param7: Period LSB.
        parameters[7] = (byte)(periodMs >> 8); // param8: Period MSB.
        parameters[8] = (byte)intensity; // param9: Brightness.

        return parameters;
    }

    /// <param name="framePeriodMs">Valid values are 0 to 65535. GHUB sends 32 to 64.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeSignatureFrameActiveParameters(int framePeriodMs, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(framePeriodMs, 0, ushort.MaxValue, nameof(framePeriodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[5] = (byte)(framePeriodMs >> 8); // param6: Frame period MSB (ms per frame).
        parameters[6] = (byte)framePeriodMs; // param7: Frame period LSB.
        parameters[7] = (byte)intensity; // param8: Intensity.

        return parameters;
    }

    /// <param name="framePeriodMs">Valid values are 0 to 65535. GHUB sends 32 to 64.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeSignatureFrameInactiveParameters(int framePeriodMs, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(framePeriodMs, 0, ushort.MaxValue, nameof(framePeriodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[5] = (byte)(framePeriodMs >> 8); // param6: Frame period MSB (ms per frame).
        parameters[6] = (byte)framePeriodMs; // param7: Frame period LSB.
        parameters[7] = (byte)intensity; // param8: Intensity.

        return parameters;
    }

    /// <param name="colorOne">Alpha channel is ignored.</param>
    /// <param name="colorTwo">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535.</param>
    /// <param name="intensity">Valid values are 0 to 255.</param>
    /// <param name="index">Valid values are 0 to 255.</param>
    /// <remarks>GHUB doesn't offer this effect for any device.</remarks>
    public static byte[] EncodeSnipePulseParameters(DviZeColor colorOne, DviZeColor colorTwo, int periodMs, int intensity, int index)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(index, 0, byte.MaxValue, nameof(index));

        var parameters = new byte[10];
        parameters[0] = colorOne.R; // param1: Red (first).
        parameters[1] = colorOne.G; // param2: Green (first).
        parameters[2] = colorOne.B; // param3: Blue (first).
        parameters[3] = colorTwo.R; // param4: Red (second).
        parameters[4] = colorTwo.G; // param5: Green (second).
        parameters[5] = colorTwo.B; // param6: Blue (second).
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)index; // param10: Index.

        return parameters;
    }

    /// <param name="colorOne">Alpha channel is ignored.</param>
    /// <param name="colorTwo">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535.</param>
    /// <param name="intensity">Valid values are 0 to 255.</param>
    /// <param name="index">Valid values are 0 to 255.</param>
    /// <remarks>GHUB doesn't offer this effect for any device.</remarks>
    public static byte[] EncodeNeuralWaveParameters(DviZeColor colorOne, DviZeColor colorTwo, int periodMs, int intensity, int index)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(index, 0, byte.MaxValue, nameof(index));

        var parameters = new byte[10];
        parameters[0] = colorOne.R; // param1: Red (first).
        parameters[1] = colorOne.G; // param2: Green (first).
        parameters[2] = colorOne.B; // param3: Blue (first).
        parameters[3] = colorTwo.R; // param4: Red (second).
        parameters[4] = colorTwo.G; // param5: Green (second).
        parameters[5] = colorTwo.B; // param6: Blue (second).
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)index; // param10: Index.

        return parameters;
    }

    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="saturation">Valid values are 0 to 255. GHUB defaults to 255 (full), or 1 as the idle effect.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeCycleSaturationParameters(int periodMs, int saturation, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(saturation, 0, byte.MaxValue, nameof(saturation));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[1] = (byte)saturation; // param2: Saturation.
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.

        return parameters;
    }

    /// <param name="direction">GHUB never sends Inward or Outward, and defaults to Horizontal on keyboards and mice,
    /// not Default.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="saturation">Valid values are 0 to 255. GHUB defaults to 255 (full), or 1 as the idle effect.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    public static byte[] EncodeWaveSaturationParameters(LogitechRgbWaveDirection direction, int periodMs, int saturation, int intensity)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(saturation, 0, byte.MaxValue, nameof(saturation));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));

        var parameters = new byte[10];
        parameters[1] = (byte)saturation; // param2: Saturation.
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)direction; // param10: Direction.

        return parameters;
    }

    /// <param name="color">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 2 to 200, or 5000 as the idle effect.</param>
    /// <param name="saturation">Valid values are 0 to 255. GHUB defaults to 255 (full), or 1 as the idle effect.</param>
    public static byte[] EncodeRippleSaturationParameters(DviZeColor color, int periodMs, int saturation, bool skipStartupAnimation)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(saturation, 0, byte.MaxValue, nameof(saturation));

        var parameters = new byte[10];
        parameters[0] = color.R; // param1: Red.
        parameters[1] = color.G; // param2: Green.
        parameters[2] = color.B; // param3: Blue.
        parameters[3] = (byte)saturation; // param4: Saturation.
        parameters[4] = Convert.ToByte(skipStartupAnimation); // param5: 0 = Default, 1 = Skip startup animation.
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.

        return parameters;
    }

    /// <param name="colorOne">Alpha channel is ignored.</param>
    /// <param name="colorTwo">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    /// <param name="index">Valid values are 0 to 255. GHUB sends 0 to 3.</param>
    public static byte[] EncodeSignatureAlgorithmicActiveParameters(DviZeColor colorOne, DviZeColor colorTwo,
        int periodMs, int intensity, int index)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(index, 0, byte.MaxValue, nameof(index));

        var parameters = new byte[10];
        parameters[0] = colorOne.R; // param1: Red (first).
        parameters[1] = colorOne.G; // param2: Green (first).
        parameters[2] = colorOne.B; // param3: Blue (first).
        parameters[3] = colorTwo.R; // param4: Red (second).
        parameters[4] = colorTwo.G; // param5: Green (second).
        parameters[5] = colorTwo.B; // param6: Blue (second).
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)index; // param10: Index.

        return parameters;
    }

    /// <param name="colorOne">Alpha channel is ignored.</param>
    /// <param name="colorTwo">Alpha channel is ignored.</param>
    /// <param name="periodMs">Valid values are 0 to 65535. GHUB sends 1000 to 20000.</param>
    /// <param name="intensity">Valid values are 0 to 255. GHUB sends 1 to 100; 0 means default, not zero.</param>
    /// <param name="index">Valid values are 0 to 255. GHUB always sends 0.</param>
    public static byte[] EncodeSignatureAlgorithmicInactiveParameters(DviZeColor colorOne, DviZeColor colorTwo,
        int periodMs, int intensity, int index)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(intensity, 0, byte.MaxValue, nameof(intensity));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(index, 0, byte.MaxValue, nameof(index));

        var parameters = new byte[10];
        parameters[0] = colorOne.R; // param1: Red (first).
        parameters[1] = colorOne.G; // param2: Green (first).
        parameters[2] = colorOne.B; // param3: Blue (first).
        parameters[3] = colorTwo.R; // param4: Red (second).
        parameters[4] = colorTwo.G; // param5: Green (second).
        parameters[5] = colorTwo.B; // param6: Blue (second).
        parameters[6] = (byte)(periodMs >> 8); // param7: Period MSB.
        parameters[7] = (byte)periodMs; // param8: Period LSB.
        parameters[8] = (byte)intensity; // param9: Intensity.
        parameters[9] = (byte)index; // param10: Index.

        return parameters;
    }

    /// <param name="colorOne">Alpha channel is ignored.</param>
    /// <param name="colorTwo">Alpha channel is ignored.</param>
    /// <param name="baseBrightness">Valid values are 0 to 255.</param>
    /// <param name="pressBrightness">Valid values are 0 to 255.</param>
    /// <remarks>GHUB doesn't offer this effect for any device.</remarks>
    public static byte[] EncodeKeyTravelGlowParameters(DviZeColor colorOne, DviZeColor colorTwo, int baseBrightness, int pressBrightness)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(baseBrightness, 0, byte.MaxValue, nameof(baseBrightness));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(pressBrightness, 0, byte.MaxValue, nameof(pressBrightness));

        var parameters = new byte[10];
        parameters[0] = colorOne.R; // param1: Red (first).
        parameters[1] = colorOne.G; // param2: Green (first).
        parameters[2] = colorOne.B; // param3: Blue (first).
        parameters[3] = colorTwo.R; // param4: Red (second).
        parameters[4] = colorTwo.G; // param5: Green (second).
        parameters[5] = colorTwo.B; // param6: Blue (second).
        parameters[6] = (byte)baseBrightness; // param7: Base brightness (percent).
        parameters[7] = (byte)pressBrightness; // param8: Press brightness (percent).

        return parameters;
    }

    /// <summary>
    /// Decodes an effect's known capabilities, as defined in the spec.
    /// </summary>
    /// <remarks>
    /// Not exhaustive. The spec doesn't define capabilities for many effects.
    /// Some devices are known to misreport effect capabilities.
    /// </remarks>
    public static HidPPRgbEffectCapabilities DecodeCapabilities(HidPPRgbEffect effect, int effectCapabilities, bool isRgbEffectsV2)
    {
        // Per the spec, capabilities without bit 0 must not be read,
        // unless they're exactly zero, which means defaults are assumed.
        if (!effectCapabilities.IsBitSet(0)
            && effectCapabilities != 0)
        {
            return HidPPRgbEffectCapabilities.None;
        }

        switch (effect)
        {
            case HidPPRgbEffect.FixedColor:
            {
                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.Ramp)
                    .Bit(2, HidPPRgbEffectCapabilities.NoEffect)
                    .Build();
            }

            case HidPPRgbEffect.Cycle:
            {
                // Raptor capabilities, per the spec.
                // The spec incorrectly lists Wave's directions, which Cycle doesn't have.
                if (effectCapabilities == 0)
                {
                    return HidPPRgbEffectCapabilities.Speed;
                }

                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.Speed)
                    .Bit(2, HidPPRgbEffectCapabilities.Intensity)
                    .Bit(14, HidPPRgbEffectCapabilities.Sync)
                    .Bit(15, HidPPRgbEffectCapabilities.Period)
                    .Build();
            }

            case HidPPRgbEffect.Wave:
            {
                // Raptor capabilities, per the spec.
                if (effectCapabilities == 0)
                {
                    return HidPPRgbEffectCapabilities.Speed
                        | HidPPRgbEffectCapabilities.DirectionHorizontal
                        | HidPPRgbEffectCapabilities.DirectionVertical
                        | HidPPRgbEffectCapabilities.DirectionCenterOut;
                }

                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.StartColor)
                    .Bit(2, HidPPRgbEffectCapabilities.StopColor)
                    .Bit(3, HidPPRgbEffectCapabilities.Speed)
                    .Bit(4, HidPPRgbEffectCapabilities.Intensity)
                    .Bit(5, HidPPRgbEffectCapabilities.DirectionHorizontal)
                    .Bit(6, HidPPRgbEffectCapabilities.DirectionVertical)
                    .Bit(7, HidPPRgbEffectCapabilities.DirectionCenterOut)
                    .Bit(8, HidPPRgbEffectCapabilities.DirectionInward)
                    .Bit(9, HidPPRgbEffectCapabilities.DirectionOutward)
                    .Bit(10, HidPPRgbEffectCapabilities.DirectionReverseHorizontal)
                    .Bit(11, HidPPRgbEffectCapabilities.DirectionReverseVertical)
                    .Bit(12, HidPPRgbEffectCapabilities.DirectionCenterIn)
                    .Bit(14, HidPPRgbEffectCapabilities.Sync)
                    .Bit(15, HidPPRgbEffectCapabilities.Period)
                    .Build();
            }

            case HidPPRgbEffect.Breathing:
            {
                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.Speed)
                    .Bit(2, HidPPRgbEffectCapabilities.Intensity)
                    .Bit(3, HidPPRgbEffectCapabilities.WaveformSine)
                    .Bit(4, HidPPRgbEffectCapabilities.WaveformSquare)
                    .Bit(5, HidPPRgbEffectCapabilities.WaveformTriangle)
                    .Bit(6, HidPPRgbEffectCapabilities.WaveformSawTooth)
                    .Bit(7, HidPPRgbEffectCapabilities.WaveformSharkFin)
                    .Bit(8, HidPPRgbEffectCapabilities.WaveformExponential)
                    .Bit(14, HidPPRgbEffectCapabilities.Sync)
                    .Bit(15, HidPPRgbEffectCapabilities.Period)
                    .Build();
            }

            case HidPPRgbEffect.Ripple:
            {
                // The RgbEffectsV2 (0x8071) spec defines no bits for Ripple.
                if (isRgbEffectsV2)
                {
                    return HidPPRgbEffectCapabilities.None;
                }

                // FlyingV capabilities, per the spec.
                if (effectCapabilities == 0)
                {
                    return HidPPRgbEffectCapabilities.Speed;
                }

                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.Speed)
                    .Build();
            }

            case HidPPRgbEffect.CustomOnboardStored:
            {
                // CustomOnboardStored is RgbEffectsV2 (0x8071) only.
                if (!isRgbEffectsV2)
                {
                    return HidPPRgbEffectCapabilities.None;
                }

                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.SeveralSlots)
                    .Bit(2, HidPPRgbEffectCapabilities.Intensity)
                    .Bit(3, HidPPRgbEffectCapabilities.LocationInSlot)
                    .Bit(4, HidPPRgbEffectCapabilities.FramePeriod)
                    .Bit(5, HidPPRgbEffectCapabilities.InitFrame)
                    .Bit(6, HidPPRgbEffectCapabilities.Length)
                    .Bit(14, HidPPRgbEffectCapabilities.Sync)
                    .Build();
            }

            case HidPPRgbEffect.SignatureAlgorithmicActive:
            case HidPPRgbEffect.SignatureAlgorithmicInactive:
            {
                // The SignatureAlgorithmic effects are RgbEffectsV2 (0x8071) only.
                if (!isRgbEffectsV2)
                {
                    return HidPPRgbEffectCapabilities.None;
                }

                return new CapabilitiesBuilder(effectCapabilities)
                    .Bit(1, HidPPRgbEffectCapabilities.Speed)
                    .Bit(2, HidPPRgbEffectCapabilities.Intensity)
                    .Bit(3, HidPPRgbEffectCapabilities.Sync)
                    .Bit(4, HidPPRgbEffectCapabilities.Period) // The spec incorrectly calls this frame period.
                    .Build();
            }

            default:
                return HidPPRgbEffectCapabilities.None;
        }
    }

    /// <summary>
    /// Rounds a period to the nearest multiple of the effect's base period.
    /// </summary>
    public static int QuantizePeriodMs(int periodMs, int basePeriodMs)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(periodMs, 0, ushort.MaxValue, nameof(periodMs));
        ArgumentOutOfRangeException.ThrowIfOutOfRange(basePeriodMs, 0, ushort.MaxValue, nameof(basePeriodMs));

        // A period can't be quantized if the effect has no base period.
        if (basePeriodMs == 0)
        {
            return periodMs;
        }

        // A period below 256 may be treated by the device as a legacy speed, so the lowest we return is one multiple
        // of the base period, which we assume is always 256 or more.
        var nearestMultiple = (int)Math.RoundAway((double)periodMs / basePeriodMs);
        var maxMultiple = ushort.MaxValue / basePeriodMs;
        return Math.Clamp(nearestMultiple, 1, maxMultiple) * basePeriodMs;
    }

    sealed class CapabilitiesBuilder(int effectCapabilities)
    {
        HidPPRgbEffectCapabilities capabilities;

        public CapabilitiesBuilder Bit(int bit, HidPPRgbEffectCapabilities capability)
        {
            if (effectCapabilities.IsBitSet(bit))
            {
                capabilities |= capability;
            }

            return this;
        }

        public HidPPRgbEffectCapabilities Build() => capabilities;
    }
}
