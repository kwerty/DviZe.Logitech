using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Other;

public sealed class LogitechSpotlightPresenter : LogitechStandardDevice
{
    internal LogitechSpotlightPresenter(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
