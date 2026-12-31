namespace Kwerty.DviZe.Logitech.HidPP.Features.KeyboardLayout;

public interface IHidPPKeyboardLayoutFeature : IHidPPFeature
{
    LogitechKeyboardRegion Region { get; }
}
