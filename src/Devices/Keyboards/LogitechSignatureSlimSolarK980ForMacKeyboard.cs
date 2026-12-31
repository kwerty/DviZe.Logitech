using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.Devices.Keyboards;

public sealed class LogitechSignatureSlimSolarK980ForMacKeyboard : LogitechStandardKeyboard
{
    internal LogitechSignatureSlimSolarK980ForMacKeyboard(LogitechDeviceContext deviceContext, LogitechOptions options, ILoggerFactory loggerFactory)
        : base(deviceContext, options, loggerFactory)
    {
    }
}
