using System.Collections.Generic;

namespace Kwerty.DviZe.Logitech.HidPP.Features.FeatureSet;

public interface IHidPPFeatureSetFeature : IHidPPFeature
{
    IReadOnlyList<HidPPFeatureInfo> Features { get; }
}
