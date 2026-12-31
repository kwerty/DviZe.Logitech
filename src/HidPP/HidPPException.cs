using System;
using System.Text;

namespace Kwerty.DviZe.Logitech.HidPP;

public class HidPPException(string message = "Could not complete operation.", Exception innerException = null)
    : LogitechException(message, innerException);

public sealed class HidPPTimeoutException(string message)
    : HidPPException(message);

public sealed class HidPPDeviceErrorException(HidPPDeviceError error)
    : HidPPException(FormatMessage(error))
{
    public HidPPDeviceError Error => error;

    static string FormatMessage(HidPPDeviceError error)
    {
        var sb = new StringBuilder();

        sb.AppendFormat("Error 0x{0:X4}", (int)error);

        // Include the error's name if it's a known one.
        if (Enum.IsDefined(error))
        {
            sb.AppendFormat(" ({0})", error);
        }

        sb.Append('.');

        return sb.ToString();
    }
}
