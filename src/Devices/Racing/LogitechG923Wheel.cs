using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechG923Wheel : LogitechStandardDevice
{
    // This device has different modes for each platform, and must be switched to PC mode to use it.

    internal LogitechG923Wheel(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
