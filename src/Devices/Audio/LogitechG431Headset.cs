using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG431Headset : LogitechStandardDevice
{
    internal LogitechG431Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
