using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechM187Gen2Mouse : LogitechStandardDevice
{
    internal LogitechM187Gen2Mouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
