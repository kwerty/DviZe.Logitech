using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechRsShifterHandbrake : LogitechStandardDevice
{
    internal LogitechRsShifterHandbrake(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
