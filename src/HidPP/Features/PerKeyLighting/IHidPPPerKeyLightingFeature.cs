using Kwerty.DviZe.Color;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;

public interface IHidPPPerKeyLightingFeature : IHidPPFeature
{
    /// <summary>
    /// Gets the supported zones as reported by the board.
    /// </summary>
    /// <remarks>Some boards may report zones they don't have, or miss some they do.</remarks>
    Task<IReadOnlySet<HidPPPerKeyLightingZone>> GetSupportedZonesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the color of each given zone.
    /// </summary>
    /// <param name="colors">Alpha channel is ignored.</param>
    /// <param name="persist">Not supported by all devices. Frequent EEPROM writes may cause wear.</param>
    /// <remarks>Zones are sent whether or not the board has them. Duplicates are filtered; the last entry wins.</remarks>
    Task SetPerKeyLightingAsync(IEnumerable<(HidPPPerKeyLightingZone Zone, DviZeColor Color)> colors, bool persist = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets the color of each given key.
    /// </summary>
    /// <param name="colors">Alpha channel is ignored.</param>
    /// <param name="persist">Not supported by all devices. Frequent EEPROM writes may cause wear.</param>
    /// <remarks>Duplicates are filtered; the last entry wins. A key with no zone on <paramref name="layout"/> throws <see cref="NotSupportedException"/>.</remarks>
    Task SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, LogitechKeyboardLayout layout, bool persist = false, CancellationToken cancellationToken = default);
}
