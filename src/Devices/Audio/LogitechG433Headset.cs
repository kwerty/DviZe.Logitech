using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechG433Headset : LogitechStandardDevice
{
    internal LogitechG433Headset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
