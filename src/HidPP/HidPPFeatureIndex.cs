namespace Kwerty.DviZe.Logitech.HidPP;

internal readonly record struct HidPPFeatureIndex(HidPPProtocol Protocol, byte Index)
{
    public static explicit operator byte(HidPPFeatureIndex featureIndex) => featureIndex.Index;
}
