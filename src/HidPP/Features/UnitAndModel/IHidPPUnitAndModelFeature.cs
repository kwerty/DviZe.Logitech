using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;

public interface IHidPPUnitAndModelFeature : IHidPPFeature
{
    int UnitId { get; }

    /// <summary>
    /// The device's serial number.
    /// </summary>
    /// <remarks>Null where the device doesn't report one.</remarks>
    string SerialNumber { get; }

    int ExtendedModelId { get; }

    /// <summary>
    /// The transports the device supports.
    /// </summary>
    /// <remarks>May contain transports the enum doesn't name, as a cast of the raw value.</remarks>
    HidPPTransports Transports { get; }

    int? BtProductId { get; }

    int? BtleProductId { get; }

    /// <summary>
    /// The device's eQuad ID, which identifies it when connected via a Logitech receiver.
    /// </summary>
    int? WirelessProductId { get; }

    int? UsbProductId { get; }

    /// <summary>
    /// Reported by some accessories (eg.. the RS shifter and handbrake).
    /// </summary>
    int? AccessoryProductId { get; }

    /// <summary>
    /// Gets every firmware entity the device reports.
    /// </summary>
    Task<IReadOnlyList<HidPPFirmwareEntityInfo>> GetFirmwareEntitiesAsync(CancellationToken cancellationToken = default);
}
