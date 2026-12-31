using Kwerty.DviZe.Logitech.Logging;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP;

internal abstract class HidPPFeatureWorker : Worker, IHidPPFeature
{
    protected readonly HidPPFeatureContext featureContext;
    protected readonly ILoggerFactory loggerFactory; // Taken by the base so that CS9113 doesn't complain when a subclass leaves it unused.
    protected readonly HidPPFeatureLogState defaultLogState;

    protected HidPPFeatureWorker(HidPPFeatureContext featureContext, ILoggerFactory loggerFactory)
    {
        this.featureContext = featureContext;
        this.loggerFactory = loggerFactory;
        defaultLogState = new HidPPFeatureLogState
        {
            FeatureId = featureContext.Descriptor.FeatureId,
            FeatureName = featureContext.Descriptor.FeatureName,
            DeviceInstanceId = featureContext.Device.InstanceId,
            DeviceIndex = (int?)featureContext.DeviceIndex,
            HidProductId = featureContext.Device.HidProductId,
            HidContainerId = featureContext.Device.HidContainerId,
        };
    }

    public async ValueTask DisposeAsync()
    {
        Context.TryStop();
        await Context.Stopped.ConfigureAwait(false);
    }
}
