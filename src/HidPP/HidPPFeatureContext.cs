namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPFeatureContext
{
    public required HidPPDevice Device { get; init; }

    public required LogitechDeviceIndex DeviceIndex { get; init; }

    public required LogitechDeviceQuirks DeviceQuirks { get; init; }

    public required IHidPPFeatureDescriptor<IHidPPFeature> Descriptor { get; init; }

    public required HidPPFeatureIndex FeatureIndex { get; init; }

    public required HidPPFeatureFlags FeatureFlags { get; init; }

    public required byte FeatureVersion { get; init; }

    public required int? MaxVlpMessageSize { get; init; }
}
