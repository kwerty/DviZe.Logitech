using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.RgbEffectsV2;

public interface IHidPPRgbEffectsV2Feature : IHidPPFeature
{
    /// <summary>
    /// The device's lighting clusters (zones) and the effects each supports.
    /// </summary>
    IReadOnlyList<HidPPRgbClusterInfo> Clusters { get; }

    bool IsEffectSyncSupported { get; }

    /// <summary>
    /// Takes control of the device's lighting from its firmware.
    /// </summary>
    /// <returns>An <see cref="IHidPPLightingSessionV2"/> which gives control back when disposed.</returns>
    /// <remarks>Throws <see cref="InvalidOperationException"/> if a session is already active.</remarks>
    Task<IHidPPLightingSessionV2> GetLightingSessionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the device's idle timeouts.
    /// </summary>
    Task<LogitechDeviceIdleTimeouts> GetIdleTimeoutsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Brings the device out of idle and restarts its idle timers with the given timeouts.
    /// </summary>
    Task SetIdleTimeoutsAsync(LogitechDeviceIdleTimeouts idleTimeouts, CancellationToken cancellationToken = default);
}
