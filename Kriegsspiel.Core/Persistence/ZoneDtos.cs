using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Persistence;

public sealed class ZoneObjectDto
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public ZoneObjectKind Kind { get; init; }
    public string? ZoneId { get; init; }
    public string? EdgeId { get; init; }
    public int Integrity { get; init; }
    public ZoneObjectState State { get; init; }
    public int DefenseBonus { get; init; }
    public int ObservationBonus { get; init; }
    public int AmmoCapacity { get; init; }
    public Faction? ControlledBy { get; init; }

    public static ZoneObjectDto From(ZoneObject obj) => new()
    {
        Id = obj.Id,
        Name = obj.Name,
        Kind = obj.Kind,
        ZoneId = obj.ZoneId,
        EdgeId = obj.EdgeId,
        Integrity = obj.Integrity,
        State = obj.State,
        DefenseBonus = obj.DefenseBonus,
        ObservationBonus = obj.ObservationBonus,
        AmmoCapacity = obj.AmmoCapacity,
        ControlledBy = obj.ControlledBy
    };

    public ZoneObject ToDomain() => new()
    {
        Id = Id,
        Name = Name,
        Kind = Kind,
        ZoneId = ZoneId,
        EdgeId = EdgeId,
        Integrity = Integrity,
        State = State,
        DefenseBonus = DefenseBonus,
        ObservationBonus = ObservationBonus,
        AmmoCapacity = AmmoCapacity,
        ControlledBy = ControlledBy
    };
}

public sealed class ZoneDto
{
    public string Id { get; init; } = "";
    public string Name { get; init; } = "";
    public TerrainType Terrain { get; init; }
    public Dictionary<string, int> TravelMinutes { get; init; } = new();
    public Dictionary<string, int> CourierMinutes { get; init; } = new();
    public int DefenseBonus { get; init; }
    public int Observation { get; init; }
    public List<string> PresentUnitIds { get; init; } = new();
    public bool BridgeIntact { get; init; }
    public int FortificationLevel { get; init; }
    public Dictionary<string, EdgeType> EdgeTypes { get; init; } = new();
    public List<ZoneObjectDto> Objects { get; init; } = new();
    public Faction? ControllingFaction { get; init; }
    public double Cover { get; init; }
    public double MoveMultiplier { get; init; }
    public int TemporaryDefenseBonus { get; init; }

    public static ZoneDto From(Zone zone) => new()
    {
        Id = zone.Id,
        Name = zone.Name,
        Terrain = zone.Terrain,
        TravelMinutes = new Dictionary<string, int>(zone.TravelMinutes),
        CourierMinutes = new Dictionary<string, int>(zone.CourierMinutes),
        DefenseBonus = zone.DefenseBonus,
        Observation = zone.Observation,
        PresentUnitIds = new List<string>(zone.PresentUnitIds),
        BridgeIntact = zone.BridgeIntact,
        FortificationLevel = zone.FortificationLevel,
        EdgeTypes = new Dictionary<string, EdgeType>(zone.EdgeTypes),
        Objects = zone.Objects.Select(ZoneObjectDto.From).ToList(),
        ControllingFaction = zone.ControllingFaction,
        Cover = zone.Cover,
        MoveMultiplier = zone.MoveMultiplier,
        TemporaryDefenseBonus = zone.TemporaryDefenseBonus
    };

    public Zone ToDomain() => new()
    {
        Id = Id,
        Name = Name,
        Terrain = Terrain,
        TravelMinutes = new Dictionary<string, int>(TravelMinutes),
        CourierMinutes = new Dictionary<string, int>(CourierMinutes),
        DefenseBonus = DefenseBonus,
        Observation = Observation,
        PresentUnitIds = new List<string>(PresentUnitIds),
        BridgeIntact = BridgeIntact,
        FortificationLevel = FortificationLevel,
        EdgeTypes = new Dictionary<string, EdgeType>(EdgeTypes),
        Objects = Objects.Select(o => o.ToDomain()).ToList(),
        ControllingFaction = ControllingFaction,
        Cover = Cover,
        MoveMultiplier = MoveMultiplier,
        TemporaryDefenseBonus = TemporaryDefenseBonus
    };
}
