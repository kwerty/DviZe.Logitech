using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechSignatureSlimWiredK620ForBusinessKeyboard : LogitechStandardKeyboard
{
    internal LogitechSignatureSlimWiredK620ForBusinessKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
