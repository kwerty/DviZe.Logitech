using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.VlpFeatureSet;

internal sealed class HidPPVlpFeatureSetFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPVlpFeatureSetFeature
{
    readonly byte fxnCount = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);

    public IReadOnlyList<HidPPFeatureInfo> Features { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            int featureCount;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnCount);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                featureCount = response.Arguments[0];
            }

            var features = new List<HidPPFeatureInfo>();
            for (var i = 1; i <= featureCount; i++)
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnQuery, [(byte)i]);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                features.Add(new HidPPFeatureInfo
                {
                    FeatureId = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(1, 2)),
                    FeatureIndex = i, // response.Arguments[0] mirrors this.
                    FeatureFlags = (HidPPFeatureFlags)response.Arguments[3],
                    FeatureVersion = response.Arguments[4],
                    MaxVlpMessageSize = BinaryPrimitives.ReadInt32BigEndian(response.Arguments.AsSpan(5, 4)),
                });
            }

            Features = features;
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }
}
