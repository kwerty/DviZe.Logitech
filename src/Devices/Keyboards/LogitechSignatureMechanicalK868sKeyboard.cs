using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechSignatureMechanicalK868sKeyboard : LogitechStandardKeyboard
{
    internal LogitechSignatureMechanicalK868sKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
