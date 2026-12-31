using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.BrightnessControl;

public interface IHidPPBrightnessControlFeature : IHidPPFeature
{
    int MinBrightness { get; }

    int MaxBrightness { get; }

    bool IsIlluminationSupported { get; }

    /// <summary>
    /// Whether settings are persisted across power cycles.
    /// </summary>
    /// <remarks>Assumed true when the device doesn't report it.</remarks>
    bool MayPersist { get; }

    Task<int> GetBrightnessAsync(CancellationToken cancellationToken = default);

    Task SetBrightnessAsync(int brightness, CancellationToken cancellationToken = default);

    /// <summary>
    /// Whether the device's illumination is on.
    /// </summary>
    /// <remarks>Throws <see cref="NotSupportedException"/> if the device doesn't support it.</remarks>
    Task<bool> IsIlluminationEnabledAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Turns the device's illumination on or off.
    /// </summary>
    /// <remarks>Throws <see cref="NotSupportedException"/> if the device doesn't support it.</remarks>
    Task SetIlluminationEnabledAsync(bool enabled, CancellationToken cancellationToken = default);
}
