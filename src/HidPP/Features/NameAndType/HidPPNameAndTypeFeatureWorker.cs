using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.NameAndType;

internal sealed class HidPPNameAndTypeFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPNameAndTypeFeature
{
    readonly byte fxnLength = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnName = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnType = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);

    public string Name { get; private set; }

    public LogitechDeviceType DeviceType { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            // Query name length.
            int nameLength;
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnLength);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);
                nameLength = response.Arguments[0];
            }

            // Query name.
            {
                var nameBytes = new byte[nameLength];
                var nameBytesReceived = 0;

                while (nameBytesReceived < nameBytes.Length)
                {
                    var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnName, argumentCount: 1);
                    command.Arguments[0] = (byte)nameBytesReceived; // Offset to receive from.

                    var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                    var count = Math.Min(response.Arguments.Length, nameBytes.Length - nameBytesReceived);
                    response.Arguments.AsSpan(0, count).CopyTo(nameBytes.AsSpan(nameBytesReceived));
                    nameBytesReceived += count;
                }

                var nullIdx = nameBytes.AsSpan().IndexOf(byte.MinValue);
                Name = Encoding.UTF8.GetString(nameBytes, 0, nullIdx == -1 ? nameBytes.Length : nullIdx);
            }

            // Query type.
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnType);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                DeviceType = (LogitechDeviceType)(0xFF00 | response.Arguments[0]); // Modern values are offset.
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }
}
