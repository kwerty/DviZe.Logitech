namespace Kwerty.DviZe.Logitech.HidPP;

internal readonly struct HidPPCommand(LogitechDeviceIndex deviceIndex, HidPPFeatureIndex featureIndex, byte functionIndex, byte[] arguments, HidPPVlpPartInfo? vlpPartInfo = null)
{
    public HidPPCommand(LogitechDeviceIndex deviceIndex, HidPPFeatureIndex featureIndex, byte functionIndex, int argumentCount = 0)
        : this(deviceIndex, featureIndex, functionIndex, new byte[argumentCount])
    {
    }

    public LogitechDeviceIndex DeviceIndex => deviceIndex;

    public HidPPFeatureIndex FeatureIndex => featureIndex;

    public byte FunctionIndex => functionIndex;

    public HidPPVlpPartInfo? VlpPartInfo => vlpPartInfo; // VLP only; always null for errors.

    public byte[] Arguments => arguments;

    public bool IsError(out HidPPDeviceError error)
    {
        if ((byte)FeatureIndex == HidPPConstants.LegacyError)
        {
            error = (HidPPDeviceError)Arguments[1];
            return true;
        }
        else if ((byte)FeatureIndex == HidPPConstants.ModernError)
        {
            error = MapModernErrorCode(Arguments[1]);
            return true;
        }
        error = default;
        return false;
    }

    static HidPPDeviceError MapModernErrorCode(byte modernErrorCode)
    {
        return modernErrorCode switch
        {
            0x00 => HidPPDeviceError.None,
            0x08 => HidPPDeviceError.Busy,
            _ => (HidPPDeviceError)(0xFF00 | modernErrorCode),
        };
    }
}
