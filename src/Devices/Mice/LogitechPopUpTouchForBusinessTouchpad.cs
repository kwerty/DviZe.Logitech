using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Mice;

public sealed class LogitechPopUpTouchForBusinessTouchpad : LogitechStandardDevice
{
    internal LogitechPopUpTouchForBusinessTouchpad(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
