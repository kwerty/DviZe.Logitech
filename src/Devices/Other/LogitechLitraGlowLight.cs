using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Other;

public sealed class LogitechLitraGlowLight : LogitechStandardDevice
{
    internal LogitechLitraGlowLight(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
