using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechK840Keyboard : LogitechStandardKeyboard
{
    internal LogitechK840Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
