using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechPebbleKeys2K390ForMacKeyboard : LogitechStandardKeyboard
{
    internal LogitechPebbleKeys2K390ForMacKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
