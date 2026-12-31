using Kwerty.DviZe.Color;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public interface ILogitechRgbKeyboard : ILogitechRgbDevice, ILogitechKeyboard
{
    /// <summary>
    /// Whether each key can be set to its own color.
    /// </summary>
    bool IsPerKeyLightingSupported { get; }

    /// <summary>
    /// Sets each key to its own color.
    /// </summary>
    /// <remarks>
    /// Valid keys are those present in <see cref="ILogitechKeyboard.KeyboardLayout"/>. Invalid keys are skipped, and a call with no valid keys is a no-op.
    /// <para>Takes control of the device's lighting (see <see cref="LogitechOptions.LightingSessionReleasePolicy"/>).</para>
    /// </remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task SetPerKeyLightingAsync(IEnumerable<(LogitechKey Key, DviZeColor Color)> colors, CancellationToken cancellationToken = default);
}
