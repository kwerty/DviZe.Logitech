namespace Kwerty.DviZe.Logitech.HidPP.Features.NameAndType;

public interface IHidPPNameAndTypeFeature : IHidPPFeature
{
    string Name { get; }

    LogitechDeviceType DeviceType { get; }
}
