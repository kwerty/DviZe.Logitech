using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechPebbleMouse2M350sMouse : LogitechStandardDevice
{
    internal LogitechPebbleMouse2M350sMouse(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
