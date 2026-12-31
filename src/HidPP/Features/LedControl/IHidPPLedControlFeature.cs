using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

public interface IHidPPLedControlFeature : IHidPPFeature
{
    /// <summary>
    /// The device's LEDs and the modes each supports.
    /// </summary>
    IReadOnlyList<HidPPLedInfo> Leds { get; }

    /// <summary>
    /// Takes control of every LED on the device from its firmware.
    /// </summary>
    /// <returns>An <see cref="IHidPPLedLightingSession"/> which gives control back when disposed.</returns>
    /// <remarks>
    /// While the session is active, the firmware may stop driving its indicators (eg.. the DPI LED may not show DPI changes).
    /// Throws <see cref="InvalidOperationException"/> if a session is already active.
    /// </remarks>
    Task<IHidPPLedLightingSession> GetLightingSessionAsync(CancellationToken cancellationToken = default);
}
