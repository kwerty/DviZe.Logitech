using System;

namespace Kwerty.DviZe.Logitech.HidPP;

[Flags]
public enum HidPPFeatureFlags
{
    ComplianceDeactivatable = 1 << 3,
    ManufacturingDeactivatable = 1 << 4,
    Engineering = 1 << 5,
    Hidden = 1 << 6,
    Obsolete = 1 << 7,
}
