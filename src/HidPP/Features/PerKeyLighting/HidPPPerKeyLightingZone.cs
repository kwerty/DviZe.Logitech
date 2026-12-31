using Kwerty.DviZe.Common;
using System;

namespace Kwerty.DviZe.Logitech.HidPP.Features.PerKeyLighting;

public readonly record struct HidPPPerKeyLightingZone
{
    public HidPPPerKeyLightingZone(HidPPKeyType keyType, int keyId)
    {
        ArgumentOutOfRangeException.ThrowIfOutOfRange(keyId, 1, byte.MaxValue, nameof(keyId));

        KeyType = keyType;
        KeyId = keyId;
    }

    public HidPPKeyType KeyType { get; }

    public int KeyId { get; }
}
