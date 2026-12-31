using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechRsHShifter : LogitechStandardDevice
{
    internal LogitechRsHShifter(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
