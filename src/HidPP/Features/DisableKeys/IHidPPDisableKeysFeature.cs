using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.DisableKeys;

public interface IHidPPDisableKeysFeature : IHidPPFeature
{
    /// <summary>
    /// Whether the key can be disabled.
    /// </summary>
    /// <remarks>Devices support a subset of CapsLock, KeypadNumLock, ScrollLock, Insert and LeftGui.</remarks>
    bool CanDisableKey(LogitechKey key);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// A key that can't be disabled throws <see cref="NotSupportedException"/>.
    /// </remarks>
    Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default);
}
