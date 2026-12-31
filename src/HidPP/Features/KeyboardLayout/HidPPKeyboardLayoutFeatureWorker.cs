using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.KeyboardLayout;

internal sealed class HidPPKeyboardLayoutFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPKeyboardLayoutFeature
{
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);

    public LogitechKeyboardRegion Region { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnQuery);
            var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

            Region = MapWireValue(response.Arguments[0]);
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    static LogitechKeyboardRegion MapWireValue(int value)
    {
        switch (value)
        {
            case 0x01:
                return LogitechKeyboardRegion.US;

            case 0x02:
                return LogitechKeyboardRegion.International;

            case 0x03:
                return LogitechKeyboardRegion.UK;

            case 0x04:
                return LogitechKeyboardRegion.German;

            case 0x05:
                return LogitechKeyboardRegion.French;

            case 0x07:
            case 0x3B:
                return LogitechKeyboardRegion.Russian;

            case 0x08:
            case 0x16:
            case 0x1D:
            case 0x21:
                return LogitechKeyboardRegion.Nordic;

            case 0x09:
            case 0x3E:
                return LogitechKeyboardRegion.Korean;

            case 0x0A:
                return LogitechKeyboardRegion.Japanese;

            case 0x0B:
                return LogitechKeyboardRegion.Chinese;

            case 0x0D:
                return LogitechKeyboardRegion.Swiss;

            case 0x0E:
            case 0x24:
                return LogitechKeyboardRegion.Turkish;

            case 0x0F:
                return LogitechKeyboardRegion.Spanish;

            case 0x1A:
                return LogitechKeyboardRegion.Italian;

            case 0x33:
                return LogitechKeyboardRegion.Thai;

            case 0x37:
                return LogitechKeyboardRegion.International2;

            case 0x11:
                return LogitechKeyboardRegion.Belgian;

            case 0x1F:
                return LogitechKeyboardRegion.Portuguese;

            case 0x38:
                return LogitechKeyboardRegion.PortugueseBrazilian;

            case 0x10:
            case 0x3A:
                return LogitechKeyboardRegion.Arabic;

            case 0x2D:
                return LogitechKeyboardRegion.Ukrainian;

            case 0x19:
                return LogitechKeyboardRegion.Hungarian;

            case 0x14:
            case 0x41:
                return LogitechKeyboardRegion.Czech;

            case 0x40:
                return LogitechKeyboardRegion.CroatianSlovenian;

            case 0x28:
                return LogitechKeyboardRegion.Bulgarian;

            case 0x18:
                return LogitechKeyboardRegion.Hebrew;

            case 0x17:
                return LogitechKeyboardRegion.Greek;

            default:
                throw new NotImplementedException($"Unmapped keyboard layout code 0x{value:X2}.");
        }
    }
}
