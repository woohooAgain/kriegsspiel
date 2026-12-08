using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Persistence;

public sealed class ZoneKnowledgeDto
{
    public KnowledgePresence Presence { get; init; }
    public string? ReportedOwner { get; init; }
    public Faction? ReportedFaction { get; init; }
    public int LastReportMinute { get; init; }
    public int? EventMinute { get; init; }
    public int Confidence { get; init; }
    public int? DeliveryMinute { get; init; }

    public static ZoneKnowledgeDto From(ZoneKnowledge knowledge) => new()
    {
        Presence = knowledge.Presence,
        ReportedOwner = knowledge.ReportedOwner,
        ReportedFaction = knowledge.ReportedFaction,
        LastReportMinute = knowledge.LastReportMinute,
        EventMinute = knowledge.EventMinute,
        Confidence = knowledge.Confidence,
        DeliveryMinute = knowledge.DeliveryMinute
    };

    public ZoneKnowledge ToDomain()
    {
        var knowledge = new ZoneKnowledge
        {
            Presence = Presence,
            ReportedOwner = ReportedOwner,
            ReportedFaction = ReportedFaction,
            EventMinute = EventMinute,
            Confidence = Confidence
        };
        knowledge.DeliveryMinute = DeliveryMinute;
        knowledge.LastReportMinute = LastReportMinute;
        return knowledge;
    }
}

public sealed class PlayerKnowledgeDto
{
    public Dictionary<string, ZoneKnowledgeDto> Zones { get; init; } = new();
    public int? LastUpdatedMinute { get; init; }

    public static PlayerKnowledgeDto From(PlayerKnowledge knowledge) => new()
    {
        Zones = knowledge.Zones.ToDictionary(kv => kv.Key, kv => ZoneKnowledgeDto.From(kv.Value)),
        LastUpdatedMinute = knowledge.LastUpdatedMinute
    };

    public PlayerKnowledge ToDomain()
    {
        var knowledge = new PlayerKnowledge { LastUpdatedMinute = LastUpdatedMinute };
        foreach (var (key, value) in Zones)
            knowledge.Zones[key] = value.ToDomain();
        return knowledge;
    }
}
