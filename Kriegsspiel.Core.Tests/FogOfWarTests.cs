using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class FogOfWarTests
{
    private static Report Claim(
        string sourceId,
        string value,
        int eventMinute = 100,
        int deliveryMinute = 120,
        int confidence = 2,
        string factKey = "fact:owner",
        string zoneId = "B") =>
        Report.Create(
            eventMinute, deliveryMinute, sourceId, confidence,
            ReportKind.Contact, value, factKey, Faction.Blue, null,
            new Dictionary<string, string> { ["zoneId"] = zoneId, ["value"] = value });

    [Fact]
    public void Apply_ContradictionKeepsAllVersionsWithoutChangingConfidence()
    {
        var knowledge = new PlayerKnowledge();
        var updater = new KnowledgeUpdater();

        updater.Apply(knowledge, Claim("S1", "Blue", confidence: 2));
        updater.Apply(knowledge, Claim("S2", "Red", eventMinute: 105, deliveryMinute: 125, confidence: 2));

        var claims = knowledge.Facts["fact:owner"];
        Assert.Equal(2, claims.Count);
        Assert.Equal(2, claims[0].Confidence);
        Assert.Equal(2, claims[1].Confidence);
        Assert.True(knowledge.Zones["B"].Conflicting);
        Assert.Equal(2, knowledge.Zones["B"].Versions.Count);
        Assert.Equal(KnowledgePresence.Occupied, knowledge.Zones["B"].Presence);
    }

    [Fact]
    public void Apply_SameValueFromDifferentSourcesDoesNotMergeVersions()
    {
        var knowledge = new PlayerKnowledge();
        var updater = new KnowledgeUpdater();

        updater.Apply(knowledge, Claim("S1", "Blue", confidence: 2));
        updater.Apply(knowledge, Claim("S2", "Blue", eventMinute: 101, deliveryMinute: 121, confidence: 3));

        var claims = knowledge.Facts["fact:owner"];
        Assert.Equal(2, claims.Count);
        Assert.Equal(2, claims[0].Confidence);
        Assert.Equal(3, claims[1].Confidence);
        Assert.Equal(2, knowledge.Zones["B"].Versions.Count);
        Assert.False(knowledge.Zones["B"].Conflicting);
    }

    [Fact]
    public void Apply_EmptyReportIsDifferentFromNoDataAndKeepsPriorVersions()
    {
        var knowledge = new PlayerKnowledge();
        Assert.False(knowledge.HasZoneData("A"));
        Assert.Equal(KnowledgePresence.NoData, knowledge.Zones.GetValueOrDefault("A")?.Presence ?? KnowledgePresence.NoData);

        var updater = new KnowledgeUpdater();
        updater.Apply(knowledge, Claim("S1", "Red", factKey: "zone:A", zoneId: "A"));
        var empty = Report.Create(
            100, 110, "SCOUT", 3, ReportKind.Recon, "", "zone:A",
            observedZoneId: "A",
            facts: new Dictionary<string, string> { ["value"] = KnowledgeClaim.EmptyValue });
        updater.Apply(knowledge, empty);

        Assert.True(knowledge.HasZoneData("A"));
        Assert.True(knowledge.Zones["A"].IsEmpty);
        Assert.Equal(2, knowledge.Zones["A"].Versions.Count);
    }

    [Fact]
    public void Apply_KeepsEventAndDeliveryTimestamps()
    {
        var knowledge = new PlayerKnowledge();
        var updater = new KnowledgeUpdater();

        updater.Apply(knowledge, Claim("S1", "Red", eventMinute: 95, deliveryMinute: 130));

        var claim = Assert.Single(knowledge.Facts["fact:owner"]);
        Assert.Equal(95, claim.EventMinute);
        Assert.Equal(130, claim.DeliveryMinute);
        Assert.Equal(95, knowledge.Zones["B"].EventMinute);
        Assert.Equal(130, knowledge.Zones["B"].DeliveryMinute);
        Assert.Equal(130, knowledge.Zones["B"].LastReportMinute);
        Assert.Equal(130, knowledge.LastUpdatedMinute);
    }

    [Fact]
    public void Apply_UsesObservedZoneIdWhenPresent()
    {
        var knowledge = new PlayerKnowledge();
        var updater = new KnowledgeUpdater();

        updater.Apply(knowledge, Report.Create(
            100, 120, "S1", 2, ReportKind.Contact, "Red", "",
            observedZoneId: "C", reportedEnemyStrength: 30));

        Assert.True(knowledge.HasZoneData("C"));
        Assert.Equal(KnowledgePresence.Occupied, knowledge.Zones["C"].Presence);
        Assert.Single(knowledge.Zones["C"].Versions);
    }

    [Fact]
    public void Knowledge_DoesNotExposeHiddenUnitOrZoneTruth()
    {
        var state = new GameState
        {
            ScenarioId = "s",
            Clock = new Clock(0),
            Zones = new(),
            Units = new(),
            Knowledge = new PlayerKnowledge()
        };
        var zone = new Zone { Id = "B", Name = "B", Terrain = TerrainType.Forest, Observation = 1, Cover = 2 };
        zone.PresentUnitIds.Add("SECRET_UNIT");
        state.Zones["B"] = zone;
        state.Units["SECRET_UNIT"] = new Unit
        {
            Id = "SECRET_UNIT",
            Name = "SECRET_UNIT",
            LocationZoneId = "B",
            Experience = 3,
            Concealed = true,
            Traits = new CommanderTraits(1, 1, 1, 0)
        };

        new KnowledgeUpdater().Apply(state.Knowledge, Claim("S1", "Red"));
        var serialized = string.Join(
            "|",
            state.Knowledge.Facts.SelectMany(pair => pair.Value.Select(claim =>
                $"{claim.FactKey}:{claim.Value}:{claim.SourceId}")),
            state.Knowledge.Zones.SelectMany(pair => pair.Value.Versions.Select(claim =>
                $"{claim.FactKey}:{claim.Value}:{claim.SourceId}")));

        Assert.DoesNotContain("SECRET_UNIT", serialized);
        Assert.DoesNotContain("Concealed", serialized);
        Assert.DoesNotContain("Experience", serialized);
        Assert.DoesNotContain("Cover", serialized);
        Assert.DoesNotContain("PresentUnitIds", typeof(PlayerKnowledge).GetProperties().Select(p => p.Name));
        Assert.DoesNotContain("Experience", typeof(PlayerKnowledge).GetProperties().Select(p => p.Name));
    }

    [Theory]
    [InlineData(1, false, 0.40)]
    [InlineData(2, false, 0.55)]
    [InlineData(3, false, 0.70)]
    [InlineData(1, true, 0.25)]
    [InlineData(2, true, 0.40)]
    [InlineData(3, true, 0.55)]
    public void Recon_DetectionProbability_UsesV04Formula(int observability, bool edgePenalty, double expected)
    {
        Assert.Equal(expected, ReconResolver.DetectionProbability(observability, edgePenalty), 5);
    }

    [Fact]
    public void Recon_DetectionProbability_ClampsToBounds()
    {
        Assert.Equal(0.10, ReconResolver.DetectionProbability(0, true), 5);
        Assert.Equal(0.95, ReconResolver.DetectionProbability(10, false), 5);
    }

    [Fact]
    public void Recon_SuccessProducesSingleConfidenceThreeReportAndStops()
    {
        var zones = ReconZones(targetObservability: 3, EdgeType.Road);
        var observer = Unit("SCOUT", Faction.Blue, "A");
        var state = ReconState(zones, observer, Unit("E1", Faction.Red, "B", strength: 60));
        SetReconOrder(observer, "B", deliverAt: 10);
        var resolver = Reconary(new SequenceRandomSource(0.0, 0.0));

        var report = resolver.ResolveRecon(observer, state, 10);

        Assert.NotNull(report);
        Assert.Equal(ReportKind.Recon, report.Kind);
        Assert.Equal(3, report.Confidence);
        Assert.Null(report.ReportedOwnStrength);
        Assert.Equal(60, report.ReportedEnemyStrength);
        Assert.Equal("B", report.ObservedZoneId);
        Assert.Equal(15, report.DeliveryMinute);
        Assert.Null(resolver.ResolveRecon(observer, state, 11));
    }

    [Fact]
    public void Recon_NoSuccessWithinWindowProducesSingleConfidenceOneResult()
    {
        var zones = ReconZones(targetObservability: 1, EdgeType.Road);
        var observer = Unit("SCOUT", Faction.Blue, "A");
        var state = ReconState(zones, observer, Unit("E1", Faction.Red, "B", strength: 60));
        SetReconOrder(observer, "B", deliverAt: 10);
        var resolver = Reconary(new SequenceRandomSource(Enumerable.Repeat(0.99, 30).ToArray()));

        for (var minute = 10; minute < 40; minute++)
            Assert.Null(resolver.ResolveRecon(observer, state, minute));

        var report = resolver.ResolveRecon(observer, state, 40);

        Assert.NotNull(report);
        Assert.Equal(ReportKind.Recon, report.Kind);
        Assert.Equal(1, report.Confidence);
        Assert.Null(report.ReportedOwnStrength);
        Assert.Equal(0, report.ReportedEnemyStrength);
        Assert.Null(resolver.ResolveRecon(observer, state, 41));
    }

    [Fact]
    public void Recon_OrderChangeResetsWindow()
    {
        var zones = ReconZones(targetObservability: 1, EdgeType.Road);
        var observer = Unit("SCOUT", Faction.Blue, "A");
        var state = ReconState(zones, observer);
        var resolver = Reconary(new SequenceRandomSource(Enumerable.Repeat(0.99, 30).ToArray()));

        SetReconOrder(observer, "B", deliverAt: 10, orderId: "o1");
        for (var minute = 10; minute < 30; minute++)
            Assert.Null(resolver.ResolveRecon(observer, state, minute));

        SetReconOrder(observer, "B", deliverAt: 30, orderId: "o2");
        for (var minute = 30; minute < 40; minute++)
            Assert.Null(resolver.ResolveRecon(observer, state, minute));

        Assert.Null(resolver.ResolveRecon(observer, state, 40));

        var report = resolver.ResolveRecon(observer, state, 60);
        Assert.NotNull(report);
        Assert.Equal(1, report.Confidence);
    }

    [Fact]
    public void Recon_OffroadObservationAppliesEdgePenalty()
    {
        var roadObserver = Unit("SCOUT", Faction.Blue, "A");
        var roadState = ReconState(ReconZones(targetObservability: 1, EdgeType.Road), roadObserver);
        SetReconOrder(roadObserver, "B", deliverAt: 10);

        var offroadObserver = Unit("SCOUT", Faction.Blue, "A");
        var offroadState = ReconState(ReconZones(targetObservability: 1, EdgeType.Offroad), offroadObserver);
        SetReconOrder(offroadObserver, "B", deliverAt: 10);

        Assert.NotNull(Reconary(new SequenceRandomSource(0.30)).ResolveRecon(roadObserver, roadState, 10));
        Assert.Null(Reconary(new SequenceRandomSource(0.30)).ResolveRecon(offroadObserver, offroadState, 10));
    }

    [Fact]
    public void Recon_RequiresReconIntentAndTarget()
    {
        var zones = ReconZones(targetObservability: 3, EdgeType.Road);
        var observer = Unit("SCOUT", Faction.Blue, "A");
        var state = ReconState(zones, observer, Unit("E1", Faction.Red, "B"));

        observer.EffectiveOrder = new EffectiveOrder
        {
            SourceOrderId = "o1",
            ToUnitId = observer.Id,
            Intent = OrderIntent.Move,
            TargetZoneId = "B",
            DeliverAt = 10
        };
        Assert.Null(Reconary(new SequenceRandomSource(0.0)).ResolveRecon(observer, state, 10));

        SetReconOrder(observer, null, deliverAt: 10, orderId: "o2");
        var resolver = Reconary(new SequenceRandomSource(0.0));
        Assert.Null(resolver.ResolveRecon(observer, state, 10));
        Assert.Null(resolver.ResolveRecon(observer, state, 100));
    }

    [Fact]
    public void Recon_FromAdjacentZoneDoesNotJoinCombat()
    {
        var zones = ReconZones(targetObservability: 3, EdgeType.Road);
        var observer = Unit("SCOUT", Faction.Blue, "A");
        var state = ReconState(zones, observer, Unit("E1", Faction.Red, "B", strength: 60));
        SetReconOrder(observer, "B", deliverAt: 10);
        var resolver = Reconary(new SequenceRandomSource(0.0));

        Assert.NotNull(resolver.ResolveRecon(observer, state, 10));

        Assert.Equal("A", observer.LocationZoneId);
        Assert.Contains("E1", zones["B"].PresentUnitIds);
        Assert.DoesNotContain("SCOUT", zones["B"].PresentUnitIds);
        Assert.Null(resolver.ResolveContact(observer, state, 10));
    }

    [Fact]
    public void Contact_ProducesConfidenceTwoWithSectionSixStrength()
    {
        var zones = ReconZones(targetObservability: 1, EdgeType.Road);
        var player = Unit("P", Faction.Blue, "B", honesty: 3);
        var state = ReconState(zones, player, Unit("E1", Faction.Red, "B", strength: 60));

        var report = Reconary(new SequenceRandomSource()).ResolveContact(player, state, 100);

        Assert.NotNull(report);
        Assert.Equal(ReportKind.Contact, report.Kind);
        Assert.Equal(2, report.Confidence);
        Assert.Equal("B", report.ObservedZoneId);
        Assert.Equal(100, report.ReportedOwnStrength);
        Assert.Equal(60, report.ReportedEnemyStrength);
    }

    [Fact]
    public void Contact_HonestyDistortsReportedStrength()
    {
        var zones = ReconZones(targetObservability: 1, EdgeType.Road);
        var player = Unit("P", Faction.Blue, "B", honesty: 1);
        var state = ReconState(zones, player, Unit("E1", Faction.Red, "B", strength: 60));

        var report = Reconary(new SequenceRandomSource()).ResolveContact(player, state, 100);

        Assert.NotNull(report);
        Assert.Equal(124, report.ReportedOwnStrength);
        Assert.Equal(46, report.ReportedEnemyStrength);
    }

    [Fact]
    public void Contact_RequiresEnemyInSameZone()
    {
        var zones = ReconZones(targetObservability: 1, EdgeType.Road);
        var player = Unit("P", Faction.Blue, "B");
        var state = ReconState(zones, player, Unit("E1", Faction.Red, "A"));

        Assert.Null(Reconary(new SequenceRandomSource()).ResolveContact(player, state, 100));
    }

    private static ReconResolver Reconary(IRandomSource random) =>
        new(new ReportFactory(new FrictionTable(), new Random(1)), random);

    private static void SetReconOrder(Unit unit, string? targetZoneId, int deliverAt, string orderId = "o1") =>
        unit.EffectiveOrder = new EffectiveOrder
        {
            SourceOrderId = orderId,
            ToUnitId = unit.Id,
            Intent = OrderIntent.Recon,
            TargetZoneId = targetZoneId,
            DeliverAt = deliverAt
        };

    private static Dictionary<string, Zone> ReconZones(int targetObservability, EdgeType edgeType)
    {
        var observerZone = new Zone { Id = "A", Name = "A", Terrain = TerrainType.Open };
        var targetZone = new Zone
        {
            Id = "B",
            Name = "B",
            Terrain = TerrainType.Open,
            Observation = targetObservability
        };
        observerZone.TravelMinutes["B"] = 10;
        observerZone.EdgeTypes["B"] = edgeType;
        targetZone.TravelMinutes["A"] = 10;
        targetZone.EdgeTypes["A"] = edgeType;
        return new Dictionary<string, Zone> { ["A"] = observerZone, ["B"] = targetZone };
    }

    private static GameState ReconState(Dictionary<string, Zone> zones, params Unit[] units)
    {
        var map = units.ToDictionary(unit => unit.Id);
        foreach (var unit in units)
        {
            if (!zones.TryGetValue(unit.LocationZoneId, out var zone)) continue;
            if (!zone.PresentUnitIds.Contains(unit.Id))
                zone.PresentUnitIds.Add(unit.Id);
        }

        return new GameState
        {
            ScenarioId = "t",
            Clock = new Clock(0),
            Zones = zones,
            Units = map,
            Knowledge = new PlayerKnowledge(),
            Seed = 1
        };
    }

    private static Unit Unit(string id, Faction faction, string zone, int honesty = 3, int strength = 100) => new()
    {
        Id = id,
        Name = id,
        Faction = faction,
        Type = faction == Faction.Blue ? UnitType.Recon : UnitType.Infantry,
        LocationZoneId = zone,
        Strength = strength,
        InitialStrengthSnapshot = strength,
        Readiness = 100,
        Ammo = 100,
        Traits = new CommanderTraits(1, 1, 1, honesty)
    };
}

internal sealed class SequenceRandomSource : IRandomSource
{
    private readonly Queue<double> _values;

    public SequenceRandomSource(params double[] values)
    {
        _values = new Queue<double>(values);
        Seed = 1;
        State = 0;
    }

    public int Seed { get; }
    public long State { get; private set; }

    public double NextDouble()
    {
        State++;
        return _values.Count > 0 ? _values.Dequeue() : 0.99;
    }

    public int NextInt(int minInclusive, int maxExclusive)
    {
        var index = (int)(NextDouble() * (maxExclusive - minInclusive));
        return minInclusive + Math.Clamp(index, 0, maxExclusive - minInclusive - 1);
    }

    public void Restore(long state) => State = state;

    public void Reset() => State = 0;

    public bool Chance(double probability) => NextDouble() < probability;
}
