using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Racing;

public sealed class LogitechRacingAdapter : LogitechStandardDevice
{
    internal LogitechRacingAdapter(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
