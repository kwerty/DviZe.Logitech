using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechM315Mouse : LogitechStandardDevice
{
    internal LogitechM315Mouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
