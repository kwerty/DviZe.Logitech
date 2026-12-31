namespace Kwerty.DviZe.Logitech.HidPP.Features;

public sealed class HidPPFeatureInfo
{
    internal HidPPFeatureInfo()
    {
    }

    public required int FeatureId { get; init; }

    public required int FeatureIndex { get; init; }

    public required HidPPFeatureFlags FeatureFlags { get; init; }

    public required int FeatureVersion { get; init; }

    public int? MaxVlpMessageSize { get; init; }
}
