using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechMxMechanicalMiniKeyboard : LogitechStandardKeyboard
{
    internal LogitechMxMechanicalMiniKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
