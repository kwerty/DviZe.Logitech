using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeysV3;

public interface IHidPPDisableKeysV3Feature : IHidPPFeature
{
    /// <summary>
    /// Whether the key can be disabled.
    /// </summary>
    bool CanDisableKey(LogitechKey key, LogitechKeyboardLayout layout);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// Keys are disabled only while Game Mode is on.
    /// A key that can't be disabled throws <see cref="NotSupportedException"/>.
    /// </remarks>
    Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, LogitechKeyboardLayout layout, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <param name="controlIndexes">Each key's control index, from 0 to 127.</param>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// Keys are disabled only while Game Mode is on.
    /// </remarks>
    Task SetDisabledKeysAsync(IEnumerable<int> controlIndexes, CancellationToken cancellationToken = default);
}
