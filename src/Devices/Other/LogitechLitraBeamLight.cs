using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Other;

public sealed class LogitechLitraBeamLight : LogitechStandardDevice
{
    internal LogitechLitraBeamLight(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
