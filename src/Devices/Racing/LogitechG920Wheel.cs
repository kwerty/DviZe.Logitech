using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechG920Wheel : LogitechStandardDevice
{
    // This device has different modes for each platform, and must be switched to PC mode to use it.

    internal LogitechG920Wheel(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
