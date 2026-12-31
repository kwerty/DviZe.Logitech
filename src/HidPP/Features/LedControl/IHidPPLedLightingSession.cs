using System;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.LedControl;

public interface IHidPPLedLightingSession : IAsyncDisposable
{
    /// <summary>
    /// Sets the given mode on the given LED.
    /// </summary>
    /// <remarks>
    /// Parameters are specific to each mode. Valid values are 0 to 65535.
    /// Throws <see cref="NotSupportedException"/> if the device doesn't have the LED.
    /// </remarks>
    Task SetLedModeAsync(HidPPLed led, HidPPLedMode mode, int param1, int param2, int param3,
        CancellationToken cancellationToken = default);
}
