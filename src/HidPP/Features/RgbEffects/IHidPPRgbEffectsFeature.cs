using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffects;

public interface IHidPPRgbEffectsFeature : IHidPPFeature
{
    /// <summary>
    /// The device's lighting zones and the effects each supports.
    /// </summary>
    IReadOnlyList<HidPPRgbZoneInfo> Zones { get; }

    /// <summary>
    /// Whether the device supports effect synchronization.
    /// </summary>
    /// <remarks>Support is assumed for feature versions 1 to 5, since those versions have no way to report it.</remarks>
    bool IsEffectSyncSupported { get; }

    /// <summary>
    /// Takes control of the device's lighting from its firmware.
    /// </summary>
    /// <returns>An <see cref="IHidPPLightingSession"/> which gives control back when disposed.</returns>
    /// <remarks>Throws <see cref="InvalidOperationException"/> if a session is already active.</remarks>
    Task<IHidPPLightingSession> GetLightingSessionAsync(CancellationToken cancellationToken = default);
}
