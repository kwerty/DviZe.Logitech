using System;

namespace Kwerty.DviZe.Logitech.HidPP;

internal sealed class HidPPSubscription(Action<HidPPEvent> callback)
{
    public void InvokeCallback(IHidPPDevice device, HidPPEventType eventType)
    {
        callback.Invoke(new HidPPEvent(device, eventType));
    }
}
