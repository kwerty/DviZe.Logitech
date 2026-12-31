using Kwerty.DviZe.Color;
using Kwerty.DviZe.Common;
using System;
using static Kwerty.DviZe.Logitech.HidPP.Features.HidPPRgbEffectsUtils;
using static Kwerty.DviZe.Logitech.LogitechLightingUtils;

namespace Kwerty.DviZe.Logitech;

public abstract record LogitechRgbEffect // Todo: Use 'closed' modifier when .NET 11 is released.
{
    LogitechRgbEffect(LogitechRgbEffectType effectType)
    {
        EffectType = effectType;
    }

    public LogitechRgbEffectType EffectType { get; }

    // Overridden by effects known to sync.
    internal virtual int? SyncPeriodMs => null;

    internal abstract byte[] EncodeParameters();

    internal virtual LogitechRgbEffect ToMonochrome() => this;

    public sealed record Unlit() : LogitechRgbEffect(LogitechRgbEffectType.Unlit)
    {
        internal override byte[] EncodeParameters() => [];

        public static readonly Unlit Default = new();
    }

    public sealed record FixedColor() : LogitechRgbEffect(LogitechRgbEffectType.FixedColor)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        internal override byte[] EncodeParameters()
            => EncodeFixedColorParameters(ScaleRgbByAlpha(Color));

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly FixedColor Default = new();
    }

    public sealed record Cycle() : LogitechRgbEffect(LogitechRgbEffectType.Cycle)
    {
        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeCycleParameters(PeriodMs, IntensityToInt(Intensity));

        public static readonly Cycle Default = new();
    }

    public sealed record Wave() : LogitechRgbEffect(LogitechRgbEffectType.Wave)
    {
        /// <summary>
        /// The color the wave starts with.
        /// </summary>
        /// <remarks>The device may not honor this, and may show a rainbow instead.</remarks>
        public DviZeColor StartColor { get; init; } = DviZeColor.Fuchsia;

        /// <summary>
        /// The color the wave ends with.
        /// </summary>
        /// <remarks>The device may not honor this, and may show a rainbow instead.</remarks>
        public DviZeColor StopColor { get; init; } = DviZeColor.Aqua;

        public LogitechRgbWaveDirection Direction { get; init; }

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeWaveParameters(ScaleRgbByAlpha(StartColor), ScaleRgbByAlpha(StopColor), Direction, PeriodMs, IntensityToInt(Intensity));

        internal override LogitechRgbEffect ToMonochrome()
            => this with { StartColor = ToMonochromeColor(StartColor), StopColor = ToMonochromeColor(StopColor) };

        public static readonly Wave Default = new();
    }

    public sealed record Breathing() : LogitechRgbEffect(LogitechRgbEffectType.Breathing)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeBreathingParameters(ScaleRgbByAlpha(Color), PeriodMs, IntensityToInt(Intensity));

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly Breathing Default = new();
    }

    public sealed record Ripple() : LogitechRgbEffect(LogitechRgbEffectType.Ripple)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// Whether to skip the effect's startup animation.
        /// </summary>
        /// <remarks>Not honored by all devices.</remarks>
        public bool SkipStartupAnimation { get; init; }

        internal int PeriodMs => Speed.GetPeriodMs(slow: 200, fast: 2); // GHUB's range.

        internal override byte[] EncodeParameters()
            => EncodeRippleParameters(ScaleRgbByAlpha(Color), PeriodMs, SkipStartupAnimation);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly Ripple Default = new();
    }

    public sealed record CustomOnboardStored() : LogitechRgbEffect(LogitechRgbEffectType.CustomOnboardStored)
    {
        /// <summary>
        /// The slot the effect is stored in.
        /// </summary>
        /// <remarks>Valid values are 0 to 255. Typically 0, but some devices support additional slots.</remarks>
        public int Slot
        {
            get;
            init
            {
                ArgumentOutOfRangeException.ThrowIfOutOfRange(value, 0, byte.MaxValue, nameof(value));
                field = value;
            }
        }

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int FramePeriodMs => Speed.GetPeriodMs(slow: 64, fast: 32); // GHUB's range.

        internal override byte[] EncodeParameters()
            => EncodeCustomOnboardStoredParameters(Slot, FramePeriodMs, IntensityToInt(Intensity));

        public static readonly CustomOnboardStored Default = new();
    }

    public sealed record Blend() : LogitechRgbEffect(LogitechRgbEffectType.Blend)
    {
        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override byte[] EncodeParameters()
            => EncodeBlendParameters(PeriodMs, IntensityToInt(Intensity));

        public static readonly Blend Default = new();
    }

    public sealed record CycleSaturation() : LogitechRgbEffect(LogitechRgbEffectType.CycleSaturation)
    {
        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's saturation as a percentage (0 to 1).
        /// </summary>
        public double Saturation
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeCycleSaturationParameters(PeriodMs, PercentToInt(Saturation, byte.MaxValue), IntensityToInt(Intensity));

        public static readonly CycleSaturation Default = new();
    }

    public sealed record WaveSaturation() : LogitechRgbEffect(LogitechRgbEffectType.WaveSaturation)
    {
        public LogitechRgbWaveDirection Direction { get; init; }

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's saturation as a percentage (0 to 1).
        /// </summary>
        public double Saturation
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeWaveSaturationParameters(Direction, PeriodMs, PercentToInt(Saturation, byte.MaxValue), IntensityToInt(Intensity));

        public static readonly WaveSaturation Default = new();
    }

    public sealed record RippleSaturation() : LogitechRgbEffect(LogitechRgbEffectType.RippleSaturation)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's saturation as a percentage (0 to 1).
        /// </summary>
        public double Saturation
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        public bool SkipStartupAnimation { get; init; }

        internal int PeriodMs => Speed.GetPeriodMs(slow: 200, fast: 2); // GHUB's range.

        internal override byte[] EncodeParameters()
            => EncodeRippleSaturationParameters(ScaleRgbByAlpha(Color), PeriodMs, PercentToInt(Saturation, byte.MaxValue), SkipStartupAnimation);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly RippleSaturation Default = new();
    }

    public sealed record SignatureImmerse() : LogitechRgbEffect(LogitechRgbEffectType.SignatureImmerse)
    {
        public DviZeColor ColorOne { get; init; } = DviZeColor.Fuchsia;

        public DviZeColor ColorTwo { get; init; } = DviZeColor.Aqua;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's usual range, as it offers no speed for this one.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(ColorOne), ScaleRgbByAlpha(ColorTwo), PeriodMs, IntensityToInt(Intensity), index: 0);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { ColorOne = ToMonochromeColor(ColorOne), ColorTwo = ToMonochromeColor(ColorTwo) };

        public static readonly SignatureImmerse Default = new();
    }

    public sealed record SignaturePulsarPoint() : LogitechRgbEffect(LogitechRgbEffectType.SignaturePulsarPoint)
    {
        public DviZeColor ColorOne { get; init; } = DviZeColor.Fuchsia;

        public DviZeColor ColorTwo { get; init; } = DviZeColor.Aqua;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's usual range, as it offers no speed for this one.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(ColorOne), ScaleRgbByAlpha(ColorTwo), PeriodMs, IntensityToInt(Intensity), index: 0);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { ColorOne = ToMonochromeColor(ColorOne), ColorTwo = ToMonochromeColor(ColorTwo) };

        public static readonly SignaturePulsarPoint Default = new();
    }

    public sealed record SignatureG3() : LogitechRgbEffect(LogitechRgbEffectType.SignatureG3)
    {
        public DviZeColor ColorOne { get; init; } = DviZeColor.Fuchsia;

        public DviZeColor ColorTwo { get; init; } = DviZeColor.Aqua;

        public LogitechRgbEffectSpeed Speed { get; init; }

        /// <summary>
        /// The effect's intensity as a percentage (0 to 1).
        /// </summary>
        public double Intensity
        {
            get;
            init
            {
                ValidatePercent(value, nameof(value));
                field = value;
            }
        } = 1.0;

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's range.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(ColorOne), ScaleRgbByAlpha(ColorTwo), PeriodMs, IntensityToInt(Intensity), index: 0);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { ColorOne = ToMonochromeColor(ColorOne), ColorTwo = ToMonochromeColor(ColorTwo) };

        public static readonly SignatureG3 Default = new();
    }

    public sealed record SignatureKitt() : LogitechRgbEffect(LogitechRgbEffectType.SignatureKitt)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's usual range, as it offers no speed for this one.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(Color), DviZeColor.Black, PeriodMs, intensity: 100, index: 1);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly SignatureKitt Default = new();
    }

    public sealed record SignatureNeon() : LogitechRgbEffect(LogitechRgbEffectType.SignatureNeon)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's usual range, as it offers no speed for this one.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(Color), DviZeColor.Black, PeriodMs, intensity: 100, index: 2);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly SignatureNeon Default = new();
    }

    public sealed record SignatureOuterSpace() : LogitechRgbEffect(LogitechRgbEffectType.SignatureOuterSpace)
    {
        public DviZeColor Color { get; init; } = DviZeColor.Fuchsia;

        public LogitechRgbEffectSpeed Speed { get; init; }

        internal int PeriodMs => Speed.GetPeriodMs(slow: 20_000, fast: 1000); // GHUB's usual range, as it offers no speed for this one.

        internal override int? SyncPeriodMs => PeriodMs;

        internal override byte[] EncodeParameters()
            => EncodeSignatureAlgorithmicActiveParameters(ScaleRgbByAlpha(Color), DviZeColor.Black, PeriodMs, intensity: 100, index: 3);

        internal override LogitechRgbEffect ToMonochrome()
            => this with { Color = ToMonochromeColor(Color) };

        public static readonly SignatureOuterSpace Default = new();
    }

    public sealed record SignatureTide() : LogitechRgbEffect(LogitechRgbEffectType.SignatureTide)
    {
        internal override byte[] EncodeParameters() => [];

        public static readonly SignatureTide Default = new();
    }

    static void ValidatePercent(double percent, string paramName)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(percent, 0, 1.0, paramName);
    }

    static int PercentToInt(double percent, int max)
    {
        return (int)Math.RoundAway(max * percent);
    }

    static int IntensityToInt(double intensity)
    {
        var percent = (int)Math.RoundAway(intensity * 100);
        return Math.Max(1, percent); // At least 1, as 0 on the wire means default.
    }
}
