using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Audio;

public sealed class LogitechProXHeadset : LogitechStandardDevice
{
    internal LogitechProXHeadset(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
