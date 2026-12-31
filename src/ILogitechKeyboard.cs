using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech;

public interface ILogitechKeyboard : ILogitechDevice
{
    /// <summary>
    /// The keyboard's layout.
    /// </summary>
    /// <remarks>Null where the library has no layout for the keyboard.</remarks>
    LogitechKeyboardLayout KeyboardLayout { get; }

    /// <summary>
    /// Whether the key can be disabled.
    /// </summary>
    bool CanDisableKey(LogitechKey key);

    /// <summary>
    /// Sets which keys are disabled.
    /// </summary>
    /// <remarks>
    /// Replaces the previous list. An empty list enables all keys.
    /// Keys that can't be disabled are skipped (see <see cref="CanDisableKey"/>).
    /// On gaming keyboards, keys are disabled only while Game Mode is on. Some automatically include the Windows key.
    /// Changes last until the next power cycle.
    /// </remarks>
    /// <exception cref="NotSupportedException" />
    /// <exception cref="LogitechException" />
    Task SetDisabledKeysAsync(IEnumerable<LogitechKey> keys, CancellationToken cancellationToken = default);
}
