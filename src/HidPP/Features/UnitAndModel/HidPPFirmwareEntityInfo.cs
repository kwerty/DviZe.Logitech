namespace Kwerty.DviZe.Logitech.HidPP.Features.UnitAndModel;

public sealed class HidPPFirmwareEntityInfo
{
    internal HidPPFirmwareEntityInfo(HidPPFirmwareEntityType entityType, string firmwarePrefix, int firmwareNumber,
        int revision, int build, bool isActive, int? transportProductId)
    {
        EntityType = entityType;
        FirmwarePrefix = firmwarePrefix;
        FirmwareNumber = firmwareNumber;
        Revision = revision;
        Build = build;
        IsActive = isActive;
        TransportProductId = transportProductId;
    }

    public HidPPFirmwareEntityType EntityType { get; }

    public string FirmwarePrefix { get; }

    public int FirmwareNumber { get; }

    public int Revision { get; }

    public int Build { get; }

    public bool IsActive { get; }

    public int? TransportProductId { get; }
}
