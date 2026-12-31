using Kwerty.DviZe.Bits;

namespace Kwerty.DviZe.Logitech.HidPP;

internal readonly struct HidPPVlpPartInfo(int partNumber, bool isFirstPart, bool isLastPart, bool isAckSet)
{
    public int PartNumber => partNumber;

    public bool IsFirstPart => isFirstPart;

    public bool IsLastPart => isLastPart;

    public bool IsAckSet => isAckSet;

    public static HidPPVlpPartInfo FromWireValue(byte wireValue)
    {
        return new HidPPVlpPartInfo(NibbleHelper.GetLowNibble(wireValue), isFirstPart: wireValue.IsBitSet(7), isLastPart: wireValue.IsBitSet(6), isAckSet: wireValue.IsBitSet(5));
    }

    public static explicit operator byte(HidPPVlpPartInfo vlpPartInfo)
    {
        return (byte)vlpPartInfo.PartNumber
            .ReplaceBit(5, vlpPartInfo.IsAckSet)
            .ReplaceBit(6, vlpPartInfo.IsLastPart)
            .ReplaceBit(7, vlpPartInfo.IsFirstPart);
    }
}
