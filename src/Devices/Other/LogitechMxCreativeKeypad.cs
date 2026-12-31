using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Other;

public sealed class LogitechMxCreativeKeypad : LogitechStandardDevice
{
    internal LogitechMxCreativeKeypad(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
