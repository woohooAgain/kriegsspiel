namespace Kriegsspiel.Core.Domain;

public enum KnowledgePresence
{
    NoData = 0,
    Empty = 1,
    Occupied = 2
}

public sealed class ZoneKnowledge
{
    private int _confidence;
    private int? _deliveryMinute;

    public const string EmptyValue = "EMPTY";

    public KnowledgePresence Presence { get; set; } = KnowledgePresence.NoData;
    public string? ReportedOwner { get; set; }
    public Faction? ReportedFaction { get; set; }
    public int LastReportMinute { get; set; }
    public int? EventMinute { get; set; }

    public bool HasData => Presence != KnowledgePresence.NoData;
    public bool IsEmpty => Presence == KnowledgePresence.Empty;

    public bool OccupancyKnown
    {
        get => HasData;
        set => Presence = value
            ? (string.IsNullOrEmpty(ReportedOwner) ? KnowledgePresence.Empty : KnowledgePresence.Occupied)
            : KnowledgePresence.NoData;
    }

    public int Confidence
    {
        get => _confidence;
        set => _confidence = Math.Clamp(value, 0, 3);
    }

    public int? DeliveryMinute
    {
        get => _deliveryMinute;
        set
        {
            _deliveryMinute = value;
            if (value.HasValue)
                LastReportMinute = value.Value;
        }
    }
}

public sealed class PlayerKnowledge
{
    public Dictionary<string, ZoneKnowledge> Zones { get; } = new();
    public int? LastUpdatedMinute { get; set; }

    public bool HasZoneData(string zoneId) =>
        Zones.TryGetValue(zoneId, out var knowledge) && knowledge.HasData;

    public ZoneKnowledge GetOrCreate(string zoneId)
    {
        if (!Zones.TryGetValue(zoneId, out var knowledge))
        {
            knowledge = new ZoneKnowledge();
            Zones[zoneId] = knowledge;
        }
        return knowledge;
    }

    public void Apply(Report report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var zoneId = ZoneId(report);
        if (zoneId is not null)
            AppendZone(zoneId, report);

        LastUpdatedMinute = LastUpdatedMinute is null
            ? report.DeliveryMinute
            : Math.Max(LastUpdatedMinute.Value, report.DeliveryMinute);
    }

    public void Apply(IEnumerable<Report> reports)
    {
        ArgumentNullException.ThrowIfNull(reports);
        foreach (var report in reports)
            Apply(report);
    }

    public static bool IsConfidenceInRange(int value) => value is >= 1 and <= 3;

    private void AppendZone(string zoneId, Report report)
    {
        var zone = GetOrCreate(zoneId);
        var value = ClaimValue(report);
        zone.Confidence = report.Confidence;
        zone.DeliveryMinute = report.DeliveryMinute;
        zone.LastReportMinute = Math.Max(zone.LastReportMinute, report.DeliveryMinute);
        zone.EventMinute = report.EventMinute;
        zone.Presence = PresenceFor(report, value);

        if (IsEmptyValue(value))
        {
            zone.ReportedOwner = null;
            zone.ReportedFaction = null;
            return;
        }

        zone.ReportedOwner = value;
        zone.ReportedFaction = Enum.TryParse<Faction>(value, true, out var faction) ? faction : null;
    }

    private static bool IsEmptyValue(string value) =>
        string.IsNullOrEmpty(value) ||
        string.Equals(value, ZoneKnowledge.EmptyValue, StringComparison.OrdinalIgnoreCase);

    private static KnowledgePresence PresenceFor(Report report, string value)
    {
        if (IsEmptyValue(value))
            return KnowledgePresence.Empty;
        if (report.ReportedEnemyStrength is 0 && report.ReportedOwnStrength is null)
            return KnowledgePresence.Empty;
        return KnowledgePresence.Occupied;
    }

    private static string? ZoneId(Report report)
    {
        if (!string.IsNullOrWhiteSpace(report.ObservedZoneId))
            return report.ObservedZoneId;
        if (report.Facts.TryGetValue("zoneId", out var zoneId) && !string.IsNullOrWhiteSpace(zoneId))
            return zoneId;
        if (report.Facts.TryGetValue("zone", out var zone) && !string.IsNullOrWhiteSpace(zone))
            return zone;
        return null;
    }

    private static string ClaimValue(Report report)
    {
        if (report.Facts.TryGetValue("value", out var value) && !string.IsNullOrEmpty(value))
            return value;
        return string.IsNullOrWhiteSpace(report.Text) ? ZoneKnowledge.EmptyValue : report.Text;
    }
}
