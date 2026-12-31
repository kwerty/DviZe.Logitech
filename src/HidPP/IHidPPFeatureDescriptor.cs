using Microsoft.Extensions.Logging;

namespace Kwerty.DviZe.Logitech.HidPP;

internal interface IHidPPFeatureDescriptor<out TFeature> where TFeature : class, IHidPPFeature
{
    string FeatureName { get; }

    ushort FeatureId { get; }

    HidPPProtocol Protocol { get; }

    byte MinVersion { get; }

    byte MaxVersion { get; }

    TFeature CreateInstance(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory);
}
