using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kwerty.DviZe.Logitech.HidPP;

public sealed class HidPPUsage
{
    internal readonly HidPPProtocol protocol;
    internal readonly int hidUsage;
    readonly byte reportIdByte;
    internal readonly int? fixedReportSize; // Null for VLP.
    internal readonly bool isWriteOnly;
    readonly string name;

    HidPPUsage(HidPPProtocol protocol, int hidUsage, int reportId, int? fixedReportSize = null, bool isWriteOnly = false, [CallerMemberName] string name = null)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(reportId, byte.MaxValue, nameof(reportId));

        this.protocol = protocol;
        this.hidUsage = hidUsage;
        ReportId = reportId;
        reportIdByte = (byte)reportId;
        this.fixedReportSize = fixedReportSize;
        this.isWriteOnly = isWriteOnly;
        this.name = name;
    }

    public int ReportId { get; }

    public override string ToString() => name;

    public static readonly HidPPUsage Short = new(HidPPProtocol.Standard, hidUsage: 0x01, reportId: 0x10, fixedReportSize: 7);

    public static readonly HidPPUsage Long = new(HidPPProtocol.Standard, hidUsage: 0x02, reportId: 0x11, fixedReportSize: 20);

    public static readonly HidPPUsage VeryLong = new(HidPPProtocol.Standard, hidUsage: 0x04, reportId: 0x12, fixedReportSize: 64);

    public static readonly HidPPUsage NormalVlp = new(HidPPProtocol.Vlp, hidUsage: 0x08, reportId: 0x13);

    public static readonly HidPPUsage ExtendedVlp = new(HidPPProtocol.Vlp, hidUsage: 0x10, reportId: 0x14, isWriteOnly: true);

    public static readonly IReadOnlyList<HidPPUsage> All = [Short, Long, VeryLong, NormalVlp, ExtendedVlp];

    public static implicit operator int(HidPPUsage usage) => usage.ReportId;

    public static explicit operator byte(HidPPUsage usage) => usage.reportIdByte;
}
