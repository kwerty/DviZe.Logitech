using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.VlpFeatureSet;

public interface IHidPPVlpFeatureSetFeature : IHidPPFeature
{
    IReadOnlyList<HidPPFeatureInfo> Features { get; }
}
