using Kwerty.DviZe.Common;
using System;

namespace Kwerty.DviZe.Logitech;

public readonly record struct LogitechDeviceIdleTimeouts
{
    public LogitechDeviceIdleTimeouts(TimeSpan? idleTimeout, TimeSpan? sleepTimeout)
    {
        // Wire values are 16-bit. 0xFFFF is the spec's sentinel for never.
        // An idle timeout of 0 (zero seconds) makes the device report idle immediately.
        // GHUB sends 0 for its Never, but only because it wants the idle report, to start a timer of its own.

        if (idleTimeout.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(idleTimeout.Value.TotalSeconds, 0, ushort.MaxValue - 1, nameof(idleTimeout));
        }

        if (sleepTimeout.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfOutOfRange(sleepTimeout.Value.TotalSeconds, 0, ushort.MaxValue - 1, nameof(sleepTimeout));
        }

        IdleTimeout = idleTimeout;
        SleepTimeout = sleepTimeout;
    }

    /// <summary>
    /// How long a device must go without activity to be considered idle, or null for never.
    /// </summary>
    public TimeSpan? IdleTimeout { get; }

    /// <summary>
    /// How long a device must stay idle for its lighting to sleep, or null for never.
    /// </summary>
    /// <remarks>
    /// Only takes effect while the firmware controls the device's power modes, not while a lighting
    /// session has taken control of them.
    /// </remarks>
    public TimeSpan? SleepTimeout { get; }
}
