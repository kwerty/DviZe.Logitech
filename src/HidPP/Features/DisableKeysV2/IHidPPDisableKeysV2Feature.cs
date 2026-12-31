using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV2;

public interface IHidPPDisableKeysV2Feature : IHidPPFeature
{
    /// <summary>
    /// Whether the key can be disabled.
    /// </summary>
    /// <remarks>Only checks that the feature allows the key, not that the device has it.</remarks>
    bool CanDisableKey(LogitechKey key);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// Keys are disabled only while Game Mode is on.
    /// A key that can't be disabled throws <see cref="NotSupportedException"/>.
    /// </remarks>
    Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <param name="usages">Keyboard HID usages, from 1 to 255.</param>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// Keys are disabled only while Game Mode is on.
    /// </remarks>
    Task SetDisabledKeysAsync(IEnumerable<int> usages, CancellationToken cancellationToken = default);
}
