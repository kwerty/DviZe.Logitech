using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechK850Keyboard : LogitechStandardKeyboard
{
    internal LogitechK850Keyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
