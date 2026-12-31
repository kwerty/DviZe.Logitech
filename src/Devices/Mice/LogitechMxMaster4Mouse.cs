using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechMxMaster4Mouse : LogitechStandardDevice
{
    internal LogitechMxMaster4Mouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
