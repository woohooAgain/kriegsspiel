using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class CombatResolverTests
{
    [Fact]
    public void Resolve_DoesNothing_WhenMinuteIsNotMultipleOfThirty()
    {
        var state = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend));

        var reports = Resolver().Resolve(new CombatTick(100, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.Empty(reports);
        Assert.Equal(100, state.Units["P"].Strength);
        Assert.Equal(100, state.Units["E"].Strength);
        Assert.Null(state.Units["P"].LastFoughtMinute);
    }

    [Fact]
    public void Resolve_ComputesPowerAndSimultaneousLosses()
    {
        var state = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.Equal(86, state.Units["P"].Strength);
        Assert.Equal(89, state.Units["E"].Strength);
        Assert.Equal(90, state.Units["P"].Readiness);
        Assert.Equal(90, state.Units["E"].Readiness);
        Assert.Equal(99, state.Units["P"].Ammo);
        Assert.Equal(99, state.Units["E"].Ammo);
        Assert.Equal(120, state.Units["P"].LastFoughtMinute);
        Assert.Equal(120, state.Units["E"].LastFoughtMinute);
        Assert.Equal(80, state.Units["P"].Morale);
        Assert.Empty(state.PendingCasualties);
        Assert.False(state.Units["P"].Captured);
    }

    [Fact]
    public void Resolve_TerrainBonus_OnlyAppliesWhenDefending()
    {
        var defended = State(
            Zones("C", 2, ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend));
        var attacking = State(
            Zones("C", 2, ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Attack));
        var attackingNoBonus = State(
            Zones("C", 0, ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Attack));

        Resolver().Resolve(new CombatTick(120, "C"), defended, new FrictionTable(), new Random(1)).ToList();
        Resolver().Resolve(new CombatTick(120, "C"), attacking, new FrictionTable(), new Random(1)).ToList();
        Resolver().Resolve(new CombatTick(120, "C"), attackingNoBonus, new FrictionTable(), new Random(1)).ToList();

        Assert.Equal(90, defended.Units["E"].Strength);
        Assert.Equal(85, defended.Units["P"].Strength);
        Assert.Equal(87, attacking.Units["E"].Strength);
        Assert.Equal(87, attackingNoBonus.Units["E"].Strength);
    }

    [Fact]
    public void Resolve_AmmoZero_HalvesPower()
    {
        var withAmmo = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack, ammo: 100),
            Unit("E", Faction.Red, "C", Posture.Defend));
        var noAmmo = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack, ammo: 0),
            Unit("E", Faction.Red, "C", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), withAmmo, new FrictionTable(), new Random(1)).ToList();
        Resolver().Resolve(new CombatTick(120, "C"), noAmmo, new FrictionTable(), new Random(1)).ToList();

        Assert.Equal(86, withAmmo.Units["P"].Strength);
        Assert.Equal(82, noAmmo.Units["P"].Strength);
        Assert.Equal(89, withAmmo.Units["E"].Strength);
        Assert.Equal(93, noAmmo.Units["E"].Strength);
        Assert.Equal(0, noAmmo.Units["P"].Ammo);
    }

    [Fact]
    public void Resolve_MarchPosture_LowersPower()
    {
        var march = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.March),
            Unit("E", Faction.Red, "C", Posture.Attack));
        var attack = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Attack));

        Resolver().Resolve(new CombatTick(120, "C"), march, new FrictionTable(), new Random(1)).ToList();
        Resolver().Resolve(new CombatTick(120, "C"), attack, new FrictionTable(), new Random(1)).ToList();

        Assert.Equal(83, march.Units["P"].Strength);
        Assert.Equal(92, march.Units["E"].Strength);
        Assert.Equal(87, attack.Units["P"].Strength);
        Assert.Equal(87, attack.Units["E"].Strength);
    }

    [Fact]
    public void Resolve_RetreatsToNearestFreeAdjacentZone()
    {
        var zones = Zones("C", ("A", 10), ("B", 5));
        var player = Unit("P", Faction.Blue, "C", Posture.Attack, strength: 20, initialStrength: 100);
        player.EffectiveOrder = new EffectiveOrder { SourceOrderId = "o1", ToUnitId = "P" };
        var state = State(zones, player, Unit("E", Faction.Red, "C", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.True(state.Units.ContainsKey("P"));
        Assert.Equal("B", state.Units["P"].LocationZoneId);
        Assert.Null(state.Units["P"].EffectiveOrder);
        Assert.Contains("P", zones["B"].PresentUnitIds);
        Assert.DoesNotContain("P", zones["C"].PresentUnitIds);
    }

    [Fact]
    public void Resolve_DestroysUnit_WhenNoFreeAdjacentZone()
    {
        var zones = Zones("C", ("A", 10));
        var player = Unit("P", Faction.Blue, "C", Posture.Attack, strength: 20, initialStrength: 100);
        var state = State(
            zones,
            player,
            Unit("E", Faction.Red, "C", Posture.Defend),
            Unit("E2", Faction.Red, "A", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.False(state.Units.ContainsKey("P"));
        Assert.Equal(0, player.Strength);
        Assert.DoesNotContain("P", zones["C"].PresentUnitIds);
    }

    [Fact]
    public void Resolve_RemovesUnitsAlreadyAtZeroStrength()
    {
        var zones = Zones("C", ("A", 10));
        var state = State(
            zones,
            Unit("P0", Faction.Blue, "C", Posture.Attack, strength: 0, initialStrength: 100),
            Unit("E", Faction.Red, "C", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.False(state.Units.ContainsKey("P0"));
        Assert.DoesNotContain("P0", zones["C"].PresentUnitIds);
    }

    [Fact]
    public void Resolve_EmitsContactThroughUnitAwareFactory_WithSectionSixStrength()
    {
        var state = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack, honesty: 3),
            Unit("E", Faction.Red, "C", Posture.Defend, strength: 60));

        var reports = Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        var contact = Assert.Single(reports);
        Assert.Equal(ReportKind.Contact, contact.Kind);
        Assert.Equal(2, contact.Confidence);
        Assert.Equal("P", contact.FromUnitId);
        Assert.Equal("C", contact.ObservedZoneId);
        Assert.Equal(100, contact.ReportedOwnStrength);
        Assert.Equal(60, contact.ReportedEnemyStrength);
    }

    [Fact]
    public void Resolve_Contact_HonestyDistortsReportedStrength()
    {
        var state = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack, honesty: 1),
            Unit("E", Faction.Red, "C", Posture.Defend, strength: 60));

        var reports = Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        var contact = Assert.Single(reports);
        Assert.Equal(124, contact.ReportedOwnStrength);
        Assert.Equal(46, contact.ReportedEnemyStrength);
    }

    [Fact]
    public void Resolve_ExcludesReconFromNeighbor_AndUnitsOnEdges()
    {
        var zones = Zones("C", ("A", 10));
        var recon = Unit("R", Faction.Blue, "A", Posture.Defend);
        var onEdge = Unit("X", Faction.Blue, "C", Posture.March, onEdge: true);
        var state = State(
            zones,
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend),
            recon,
            onEdge);

        var reports = Resolver().Resolve(new CombatTick(120, "C"), state, new FrictionTable(), new Random(1)).ToList();

        Assert.Equal(100, recon.Strength);
        Assert.Equal(100, onEdge.Strength);
        Assert.Equal(86, state.Units["P"].Strength);
        Assert.Single(reports);
    }

    [Fact]
    public void Resolve_IsDeterministic()
    {
        var stateA = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend));
        var stateB = State(
            Zones("C", ("A", 10)),
            Unit("P", Faction.Blue, "C", Posture.Attack),
            Unit("E", Faction.Red, "C", Posture.Defend));

        Resolver().Resolve(new CombatTick(120, "C"), stateA, new FrictionTable(), new Random(7)).ToList();
        Resolver().Resolve(new CombatTick(120, "C"), stateB, new FrictionTable(), new Random(99)).ToList();

        Assert.Equal(stateA.Units["P"].Strength, stateB.Units["P"].Strength);
        Assert.Equal(stateA.Units["E"].Strength, stateB.Units["E"].Strength);
        Assert.Equal(stateA.Units["P"].Readiness, stateB.Units["P"].Readiness);
        Assert.Equal(stateA.Units["P"].Ammo, stateB.Units["P"].Ammo);
    }

    private static CombatResolver Resolver() =>
        new(new ReportFactory(new FrictionTable(), new Random(1)));

    private static Dictionary<string, Zone> Zones(string center, params (string Id, int TravelMinutes)[] neighbors) =>
        Zones(center, 0, neighbors);

    private static Dictionary<string, Zone> Zones(string center, int defenseBonus, params (string Id, int TravelMinutes)[] neighbors)
    {
        var centerZone = new Zone
        {
            Id = center,
            Name = center,
            Terrain = TerrainType.Open,
            DefenseBonus = defenseBonus
        };
        var map = new Dictionary<string, Zone> { [center] = centerZone };

        foreach (var (id, travelMinutes) in neighbors)
        {
            centerZone.TravelMinutes[id] = travelMinutes;
            centerZone.EdgeTypes[id] = EdgeType.Road;

            var neighbor = new Zone { Id = id, Name = id, Terrain = TerrainType.Open };
            neighbor.TravelMinutes[center] = travelMinutes;
            neighbor.EdgeTypes[center] = EdgeType.Road;
            map[id] = neighbor;
        }

        return map;
    }

    private static GameState State(Dictionary<string, Zone> zones, params Unit[] units)
    {
        var map = units.ToDictionary(u => u.Id);
        foreach (var unit in units)
        {
            if (!zones.TryGetValue(unit.LocationZoneId, out var zone)) continue;
            if (!zone.PresentUnitIds.Contains(unit.Id))
                zone.PresentUnitIds.Add(unit.Id);
        }

        return new GameState
        {
            ScenarioId = "t",
            Clock = new Clock(120),
            Zones = zones,
            Units = map,
            Knowledge = new PlayerKnowledge(),
            Seed = 1
        };
    }

    private static Unit Unit(
        string id,
        Faction faction,
        string zone,
        Posture posture,
        int strength = 100,
        int initialStrength = 100,
        int readiness = 100,
        int ammo = 100,
        int honesty = 3,
        bool onEdge = false) =>
        new()
        {
            Id = id,
            Name = id,
            Faction = faction,
            LocationZoneId = zone,
            Posture = posture,
            Strength = strength,
            InitialStrengthSnapshot = initialStrength,
            Readiness = readiness,
            Morale = 80,
            Ammo = ammo,
            IsOnEdge = onEdge,
            Traits = new CommanderTraits(1, 1, 1, honesty)
        };
}
