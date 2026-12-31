using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechRs50Drive : LogitechStandardDevice
{
    internal LogitechRs50Drive(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
