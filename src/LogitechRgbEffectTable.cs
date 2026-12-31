using System;
using System.Collections.Generic;
using System.Linq;

namespace Kwerty.DviZe.Logitech;

internal sealed class LogitechRgbEffectTable
{
    internal readonly IReadOnlyDictionary<(LogitechRgbEffectZone Zone, LogitechRgbEffectType EffectType), Row> rows;

    public LogitechRgbEffectTable(IEnumerable<Row> rows)
    {
        ArgumentNullException.ThrowIfNull(rows, nameof(rows));

        this.rows = rows.ToDictionary(row => (row.Zone, row.EffectType));
    }

    public bool TryGetRow(LogitechRgbEffectZone zone, LogitechRgbEffectType effectType, out Row row)
        => rows.TryGetValue((zone, effectType), out row);

    public readonly record struct Row(LogitechRgbEffectZone Zone, LogitechRgbEffectType EffectType)
    {
        public bool? IsIntensityFixed { get; init; }
    }
}
