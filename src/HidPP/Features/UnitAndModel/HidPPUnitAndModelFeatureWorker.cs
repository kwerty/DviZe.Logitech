using Kwerty.DviZe.Bits;
using Kwerty.DviZe.Workers;
using Microsoft.Extensions.Logging;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;

internal sealed class HidPPUnitAndModelFeatureWorker(HidPPFeatureContext featureContext, HidPPOptions options, ILoggerFactory loggerFactory)
    : HidPPFeatureWorker(featureContext, loggerFactory), IHidPPUnitAndModelFeature
{
    readonly byte fxnQuery = NibbleHelper.CombineNibbles(0x0, options.SoftwareId);
    readonly byte fxnFirmwareInfo = NibbleHelper.CombineNibbles(0x1, options.SoftwareId);
    readonly byte fxnSerialNumber = NibbleHelper.CombineNibbles(0x2, options.SoftwareId);
    int firmwareEntityCount;
    bool isSerialNumberSupported;

    public int UnitId { get; private set; }

    public string SerialNumber { get; private set; }

    public int ExtendedModelId { get; private set; }

    public HidPPTransports Transports { get; private set; }

    public int? BtProductId { get; private set; }

    public int? BtleProductId { get; private set; }

    public int? WirelessProductId { get; private set; }

    public int? UsbProductId { get; private set; }

    public int? AccessoryProductId { get; private set; }

    protected override async Task OnStartingAsync(WorkerStartingContext startingContext)
    {
        var (session, sessionReleaser) = await featureContext.Device.GetSessionAsync(startingContext.CancellationToken).ConfigureAwait(false);
        try
        {
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnQuery);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                firmwareEntityCount = response.Arguments[0];
                UnitId = BinaryPrimitives.ReadInt32BigEndian(response.Arguments.AsSpan(1, 4));
                Transports = (HidPPTransports)BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(5, 2));
                var transportPids = response.Arguments.AsSpan(7, 6);

                // According to the spec, devices can support a maximum of three transports. PIDs for the supported
                // transports are packed contiguously as three 16-bit values, in the order of their bits.
                for (var i = 0; i < 3; i++)
                {
                    var pid = BinaryPrimitives.ReadUInt16BigEndian(transportPids.Slice(i * 2, 2));

                    if (Transports.HasFlag(HidPPTransports.Bt) && !BtProductId.HasValue)
                    {
                        BtProductId = pid;
                    }
                    else if (Transports.HasFlag(HidPPTransports.Btle) && !BtleProductId.HasValue)
                    {
                        BtleProductId = pid;
                    }
                    else if (Transports.HasFlag(HidPPTransports.Wireless) && !WirelessProductId.HasValue)
                    {
                        WirelessProductId = pid;
                    }
                    else if (Transports.HasFlag(HidPPTransports.Usb) && !UsbProductId.HasValue)
                    {
                        UsbProductId = pid;
                    }
                    else if (Transports.HasFlag(HidPPTransports.Accessory) && !AccessoryProductId.HasValue)
                    {
                        AccessoryProductId = pid;
                    }
                }

                ExtendedModelId = response.Arguments[13];
                var capabilities = response.Arguments[14];
                isSerialNumberSupported = capabilities.IsBitSet(0);
            }

            if (isSerialNumberSupported)
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnSerialNumber);
                var response = await session.SendCommandAsync(command, startingContext.CancellationToken).ConfigureAwait(false);

                var s = response.Arguments.AsSpan(0, 12);
                if (s.IndexOfAnyExcept(byte.MinValue) != -1) // All zeros is read as no serial number. Not observed.
                {
                    SerialNumber = Encoding.ASCII.GetString(s);
                }
            }
        }
        finally
        {
            sessionReleaser.Dispose();
        }
    }

    public async Task<IReadOnlyList<HidPPFirmwareEntityInfo>> GetFirmwareEntitiesAsync(CancellationToken cancellationToken = default)
    {
        LogitechException.ThrowIf(Context.StoppingToken.IsCancellationRequested);

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(Context.StoppingToken, cancellationToken);

        IDisposable sessionReleaser = null;
        try
        {
            (var session, sessionReleaser) = await featureContext.Device.GetSessionAsync(linkedCts.Token).ConfigureAwait(false);

            var entities = new List<HidPPFirmwareEntityInfo>();
            for (byte firmwareEntityIndex = 0; firmwareEntityIndex < firmwareEntityCount; firmwareEntityIndex++)
            {
                var command = new HidPPCommand(featureContext.DeviceIndex, featureContext.FeatureIndex, fxnFirmwareInfo, [firmwareEntityIndex]);
                var response = await session.SendCommandAsync(command, linkedCts.Token).ConfigureAwait(false);

                var entityType = (HidPPFirmwareEntityType)response.Arguments[0];
                var fw = response.Arguments.AsSpan(1, 4); // fwName: bytes 1-3 a null-padded ASCII prefix, byte 4 a packed BCD number.
                var firmwarePrefix = Encoding.ASCII.GetString(fw[..3].TrimEnd(byte.MinValue));
                var firmwareNumber = fw[3];
                var revision = response.Arguments[5]; // rev: packed BCD.
                var build = BinaryPrimitives.ReadUInt16BigEndian(response.Arguments.AsSpan(6, 2)); // build: packed BCD (u16 be), or a plain number for a SoftDevice.
                var isActive = response.Arguments[8].IsBitSet(0); // active: bit 0 = The entity answering this request.
                var tp = response.Arguments.AsSpan(9, 2); // trPid: zero where the entity gives none.
                int? transportProductId = tp.ContainsAnyExcept(byte.MinValue) ? BinaryPrimitives.ReadUInt16BigEndian(tp) : null;

                entities.Add(new HidPPFirmwareEntityInfo(entityType, firmwarePrefix, firmwareNumber, revision, build, isActive, transportProductId));
            }

            return entities;
        }
        catch (OperationCanceledException) when (Context.StoppingToken.IsCancellationRequested)
        {
            throw new LogitechException();
        }
        finally
        {
            sessionReleaser?.Dispose();
        }
    }
}
