using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.ControlList;

internal sealed class HidPPControlListFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPControlListFeature
{
    readonly byte fxnGetCount = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnGetControlIds = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);

    public IReadOnlyDictionary<int, int> ControlIndexes { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            int controlCount;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetCount);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                controlCount = response.Arguments[0];
            }

            var controlIndexes = new Dictionary<int, int>();
            for (var startIdx = 0; startIdx < controlCount; startIdx += 8) // 8 per response.
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnGetControlIds, [(byte)startIdx]);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                for (var i = 0; i < 8; i++)
                {
                    var controlId = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(2 * i, 2));
                    if (controlId != 0) // Empty slot.
                    {
                        controlIndexes.Add(controlId, startIdx + i);
                    }
                }
            }

            ControlIndexes = controlIndexes;
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }
}
