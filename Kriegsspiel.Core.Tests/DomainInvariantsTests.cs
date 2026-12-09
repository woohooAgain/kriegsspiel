using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class DomainInvariantsTests
{
    private static Unit NewUnit(
        int strength = 100,
        int snapshot = 100,
        int readiness = 0,
        int ammo = 0) => new()
    {
        Id = "U1",
        Name = "U1",
        LocationZoneId = "A",
        Traits = new CommanderTraits(1, 1, 1, 1),
        Strength = strength,
        InitialStrengthSnapshot = snapshot,
        Readiness = readiness,
        Ammo = ammo
    };

    [Theory]
    [InlineData(0)]
    [InlineData(29)]
    public void CombatEffective_FalseBelowThirtyPercentOfInitialStrength(int strength)
    {
        Assert.False(NewUnit(strength).IsCombatEffective);
    }

    [Fact]
    public void CombatEffective_TrueAtExactThirtyPercentAndIgnoresReadinessAmmo()
    {
        var unit = NewUnit(strength: 30, readiness: 0, ammo: 0);

        Assert.True(unit.IsCombatEffective);
    }

    [Fact]
    public void CombatEffective_ZeroSnapshotUsesCurrentStrengthAsInitial()
    {
        Assert.True(NewUnit(strength: 30, snapshot: 0).IsCombatEffective);
        Assert.True(NewUnit(strength: 29, snapshot: 0).IsCombatEffective);
    }

    [Fact]
    public void EdgeLocation_StoresRemainingMinutesAndEntryEdgeType()
    {
        var unit = NewUnit();
        unit.IsOnEdge = true;
        unit.EdgeFromZoneId = "A";
        unit.EdgeToZoneId = "B";
        unit.RemainingMinutes = 17;
        unit.EntryEdgeType = EdgeType.Offroad;

        Assert.True(unit.IsOnEdge);
        Assert.Equal("A", unit.EdgeFromZoneId);
        Assert.Equal("B", unit.EdgeToZoneId);
        Assert.Equal(17, unit.RemainingMinutes);
        Assert.Equal(EdgeType.Offroad, unit.EntryEdgeType);
    }

    [Fact]
    public void Unit_HasSinglePendingOrderBufferThatIsOverwritten()
    {
        var unit = NewUnit();
        var first = new Order { ToUnitId = unit.Id, Intent = OrderIntent.Move, TargetZoneId = "B" };
        var second = new Order { ToUnitId = unit.Id, Intent = OrderIntent.Hold, TargetZoneId = "A" };

        unit.PendingOrder = first;
        Assert.Same(first, unit.PendingOrder);

        unit.PendingOrder = second;
        Assert.Same(second, unit.PendingOrder);
    }

    [Fact]
    public void Unit_TracksLastMovedAndLastFoughtMinutes()
    {
        var unit = NewUnit();
        Assert.Null(unit.LastMovedMinute);
        Assert.Null(unit.LastFoughtMinute);

        unit.LastMovedMinute = 120;
        unit.LastFoughtMinute = 150;

        Assert.Equal(120, unit.LastMovedMinute);
        Assert.Equal(150, unit.LastFoughtMinute);
    }

    [Theory]
    [InlineData(OrderIntent.Move)]
    [InlineData(OrderIntent.Hold)]
    [InlineData(OrderIntent.Recon)]
    public void Order_SupportsV04IntentsTargetDeadlineForbiddenAndOutcome(OrderIntent intent)
    {
        var order = new Order
        {
            ToUnitId = "U1",
            Intent = intent,
            TargetZoneId = "B",
            Deadline = 240,
            ForbiddenZoneId = "C",
            Outcome = "Executed",
            CreatedMinute = 100,
            SentMinute = 105,
            DeliverAt = 125
        };

        Assert.Equal(intent, order.Intent);
        Assert.Equal("B", order.TargetZoneId);
        Assert.Equal(240, order.Deadline);
        Assert.Equal(240, order.NotLaterThan);
        Assert.Equal("C", order.ForbiddenZoneId);
        Assert.Equal("Executed", order.Outcome);
        Assert.Equal(100, order.CreatedMinute);
        Assert.Equal(105, order.SentMinute);
        Assert.Equal(125, order.DeliverAt);

        var effective = EffectiveOrder.From(order);

        Assert.Equal(order.Id, effective.SourceOrderId);
        Assert.Equal(intent, effective.Intent);
        Assert.Equal("B", effective.TargetZoneId);
        Assert.Equal(240, effective.Deadline);
        Assert.Equal("C", effective.ForbiddenZoneId);
        Assert.Equal("Executed", effective.Outcome);
        Assert.Equal(100, effective.CreatedMinute);
        Assert.Equal(105, effective.SentMinute);
        Assert.Equal(125, effective.DeliverAt);
    }

    [Fact]
    public void EffectiveOrder_CanBeDistortedWithOutcomeFailure()
    {
        var order = new Order { ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "B" };
        var effective = EffectiveOrder.From(order);
        effective.Intent = OrderIntent.Hold;
        effective.Outcome = "FailedRejected";

        Assert.Equal(OrderIntent.Hold, effective.Intent);
        Assert.Equal("FailedRejected", effective.Outcome);
        Assert.Equal(OrderIntent.Move, order.Intent);
    }

    [Fact]
    public void Report_HasMandatoryFieldsAndConfidenceOneToThree()
    {
        var report = Report.Create(
            100, 120, "U1", 1,
            ReportKind.Contact, "contact", Faction.Red, "XO",
            observedZoneId: "A", reportedOwnStrength: 80, reportedEnemyStrength: 40);

        Assert.Equal(100, report.EventMinute);
        Assert.Equal(120, report.DeliveryMinute);
        Assert.Equal("U1", report.SourceId);
        Assert.Equal(1, report.Confidence);
        Assert.Equal("A", report.ObservedZoneId);
        Assert.Equal(80, report.ReportedOwnStrength);
        Assert.Equal(40, report.ReportedEnemyStrength);
        Assert.True(report.HasRequiredFields);
        Assert.Throws<ArgumentOutOfRangeException>(() => { report.Confidence = 4; });
        Assert.Throws<ArgumentOutOfRangeException>(() => { report.Confidence = 0; });
    }

    [Fact]
    public void ReconReport_HasNullReportedOwnStrength()
    {
        var report = Report.Create(
            100, 110, "SCOUT", 3,
            ReportKind.Recon, "", Faction.Blue,
            observedZoneId: "B", reportedOwnStrength: null, reportedEnemyStrength: 0);

        Assert.Null(report.ReportedOwnStrength);
        Assert.Equal(0, report.ReportedEnemyStrength);
    }

    [Fact]
    public void Knowledge_DistinguishesNoDataFromEmpty()
    {
        var knowledge = new PlayerKnowledge();
        Assert.False(knowledge.HasZoneData("A"));

        var empty = Report.Create(
            100, 110, "SCOUT", 3,
            ReportKind.Recon, "",
            observedZoneId: "A",
            facts: new Dictionary<string, string> { ["value"] = ZoneKnowledge.EmptyValue });
        knowledge.Apply(empty);

        Assert.True(knowledge.HasZoneData("A"));
        Assert.True(knowledge.Zones["A"].IsEmpty);
        Assert.Equal(100, knowledge.Zones["A"].EventMinute!.Value);
        Assert.Equal(110, knowledge.Zones["A"].DeliveryMinute!.Value);
    }

    [Fact]
    public void Knowledge_LatestReportOverwritesZoneWithoutMergingOrConfidenceChange()
    {
        var knowledge = new PlayerKnowledge();
        var first = Report.Create(
            100, 110, "S1", 2, ReportKind.Contact, "Blue",
            facts: new Dictionary<string, string> { ["zoneId"] = "B", ["value"] = "Blue" });
        var second = Report.Create(
            105, 120, "S2", 3, ReportKind.Contact, "Red",
            facts: new Dictionary<string, string> { ["zoneId"] = "B", ["value"] = "Red" });

        knowledge.Apply(first);
        knowledge.Apply(second);

        Assert.Equal("Red", knowledge.Zones["B"].ReportedOwner);
        Assert.Equal(Faction.Red, knowledge.Zones["B"].ReportedFaction);
        Assert.Equal(3, knowledge.Zones["B"].Confidence);
        Assert.Equal(KnowledgePresence.Occupied, knowledge.Zones["B"].Presence);
        Assert.Equal(120, knowledge.LastUpdatedMinute);
    }

    [Fact]
    public void Knowledge_SameValueFromTwoSourcesStaysSingleZoneState()
    {
        var knowledge = new PlayerKnowledge();
        knowledge.Apply(Report.Create(100, 110, "S1", 2, ReportKind.Contact, "Blue", observedZoneId: "B"));
        knowledge.Apply(Report.Create(101, 111, "S2", 3, ReportKind.Contact, "Blue", observedZoneId: "B"));

        var zone = knowledge.Zones["B"];
        Assert.Equal("Blue", zone.ReportedOwner);
        Assert.Equal(3, zone.Confidence);
        Assert.Equal(111, zone.DeliveryMinute);
    }

    [Fact]
    public void Knowledge_DoesNotStoreHiddenTruth()
    {
        var state = new GameState
        {
            ScenarioId = "s",
            Clock = new Clock(0),
            Zones = new Dictionary<string, Zone>(),
            Units = new Dictionary<string, Unit>(),
            Knowledge = new PlayerKnowledge()
        };
        var zone = new Zone { Id = "B", Name = "B", Terrain = TerrainType.Forest, Observation = 1 };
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

        new KnowledgeUpdater().Apply(state.Knowledge, Report.Create(
            100, 110, "S1", 2, ReportKind.Contact, "Red",
            observedZoneId: "B", facts: new Dictionary<string, string> { ["value"] = "Red" }));

        var serialized = string.Join(
            "|",
            state.Knowledge.Zones.Select(pair =>
                $"{pair.Key}:{pair.Value.ReportedOwner}:{pair.Value.ReportedFaction}"));

        Assert.DoesNotContain("SECRET_UNIT", serialized);
        Assert.DoesNotContain("Concealed", serialized);
        Assert.DoesNotContain("Experience", serialized);
        Assert.DoesNotContain("PresentUnitIds", typeof(PlayerKnowledge).GetProperties().Select(p => p.Name));
    }

    [Fact]
    public void GameState_UsesAppendOnlyLogsAndStoresV04DeterminismFields()
    {
        var state = new GameState
        {
            ScenarioId = "s",
            HqZoneBlueId = "A",
            HqZoneRedId = "A",
            Clock = new Clock(0),
            Zones = new Dictionary<string, Zone>(),
            Units = new Dictionary<string, Unit>(),
            Knowledge = new PlayerKnowledge(),
            Seed = 42,
            RngState = 17,
            EndMinute = 480
        };
        state.EventLog.Add(new OrderIssued(10, "O1"));
        state.EventLog.Add(new OrderDelivered(20, "O1"));
        state.DeliveredReports.Add(Report.Create(10, 20, "U1", 1));
        state.DeliveredReports.Add(Report.Create(11, 21, "U1", 2));

        Assert.Equal("A", state.HqZoneBlueId);
        Assert.Equal("A", state.HqZoneRedId);
        Assert.Equal(42, state.Seed);
        Assert.Equal(17, state.RngState);
        Assert.Equal(480, state.EndMinute);
        var issued = Assert.IsType<OrderIssued>(state.EventLog[0]);
        var delivered = Assert.IsType<OrderDelivered>(state.EventLog[1]);
        Assert.Equal("O1", issued.OrderId);
        Assert.Equal("O1", delivered.OrderId);
        Assert.Equal(2, state.DeliveredReports.Count);
        Assert.Same(state.Couriers, state.CourierPool);
    }

    [Fact]
    public void CommanderTraits_MapV04InitPedantryHonesty()
    {
        var traits = new CommanderTraits(1, 2, 3, 0);

        Assert.Equal(1, traits.Init);
        Assert.Equal(3, traits.Pedantry);
        Assert.Equal(0, traits.Honesty);
        Assert.True(traits.InRange);
        Assert.False(CommanderTraits.IsInRange(4));
    }

    [Fact]
    public void Zone_ExposesV04ObservabilityDefenseAndCourierTimes()
    {
        var zone = new Zone
        {
            Id = "B3",
            Name = "B3",
            Terrain = TerrainType.Bridge,
            DefenseBonus = 2,
            Observation = 3
        };
        zone.TravelMinutes["B4"] = 20;
        zone.CourierMinutes["B4"] = 8;
        zone.EdgeTypes["B4"] = EdgeType.Offroad;

        Assert.Equal(3, zone.Observability);
        Assert.Equal(2, zone.DefenseBonus);
        Assert.Equal(20, zone.TravelMinutes["B4"]);
        Assert.Equal(8, zone.CourierMinutes["B4"]);
        Assert.Equal(EdgeType.Offroad, zone.EdgeTypeFor("B4"));
    }

    [Fact]
    public void Courier_LegsMustBePositive()
    {
        var courier = new Courier();

        Assert.False(courier.HasValidLegs);

        courier.OutboundDeliveryTime = 10;
        courier.ReturnTime = 15;
        courier.TLeg = 10;
        courier.TLegBack = 15;

        Assert.True(courier.HasValidLegs);
        Assert.True(courier.IsAvailable);
        Assert.Equal(10, courier.TLeg);
        Assert.Equal(15, courier.TLegBack);
    }

    [Fact]
    public void Contracts_ExposeV04RulesAndKnowledgeUpdater()
    {
        IGameRules rules = new RulesStub();
        IKnowledgeUpdater updater = new KnowledgeUpdater();

        Assert.True(rules.IsCombatEffective(NewUnit(strength: 30)));
        Assert.False(rules.IsCombatEffective(NewUnit(strength: 29)));
        Assert.Equal(0.30, rules.CombatStrengthThreshold, 5);
        Assert.True(rules.IsConfidenceInRange(1));
        Assert.True(rules.IsConfidenceInRange(3));
        Assert.False(rules.IsConfidenceInRange(0));
        Assert.False(rules.IsConfidenceInRange(4));
        Assert.Equal(1, rules.ClampConfidence(0));

        var knowledge = new PlayerKnowledge();
        updater.Apply(knowledge, Report.Create(10, 20, "U1", 1, ReportKind.Status, "", observedZoneId: "A"));
        Assert.True(knowledge.HasZoneData("A"));
        Assert.Equal(20, knowledge.LastUpdatedMinute);
    }

    [Fact]
    public void CourierLegs_UseOwnSideHq_NotOtherSideHq()
    {
        var pool = new CourierPool();
        var friction = new FrictionTable();
        var state = BuildTwoSidedCourierState();
        var blueOrder = Order("o-blue", "UB");
        var redOrder = Order("o-red", "UR");

        pool.TransmitOrder(blueOrder, state, friction, new Random(1));
        pool.TransmitOrder(redOrder, state, friction, new Random(1));

        var blueCourier = state.Couriers.Single(c => c.Faction == Faction.Blue);
        var redCourier = state.Couriers.Single(c => c.Faction == Faction.Red);

        Assert.Equal(1, state.Couriers.Count(c => c.Faction == Faction.Blue));
        Assert.Equal(1, state.Couriers.Count(c => c.Faction == Faction.Red));
        Assert.Equal(40, blueCourier.TLeg);
        Assert.Equal(5, redCourier.TLeg);
        Assert.Equal(blueCourier.TLeg, blueOrder.DeliverAt - blueOrder.SentMinute);
        Assert.Equal(redCourier.TLeg, redOrder.DeliverAt - redOrder.SentMinute);
        Assert.NotEqual(PathPlanner.CourierLegMinutes(state, "HB", "ZR"), redCourier.TLeg);
    }

    [Fact]
    public void ReportLegBack_IsResolvedToOwnSideHq()
    {
        var state = BuildTwoSidedCourierState();

        Assert.Equal(40, ReportDeliveryResolver.ResolveLegBackMinutes(state, state.Units["UB"]));
        Assert.Equal(5, ReportDeliveryResolver.ResolveLegBackMinutes(state, state.Units["UR"]));
        Assert.NotEqual(PathPlanner.CourierLegBackMinutes(state, "ZR", "HB"), ReportDeliveryResolver.ResolveLegBackMinutes(state, state.Units["UR"]));
    }

    [Fact]
    public void CourierPools_AreIsolatedPerSide_NoCrossSideContention()
    {
        var pool = new CourierPool();
        var friction = new FrictionTable();
        var state = BuildTwoSidedCourierState();
        var firstBlue = Order("o-blue-1", "UB");
        var redOrder = Order("o-red-1", "UR");
        var secondBlue = Order("o-blue-2", "UB");

        pool.TransmitOrder(firstBlue, state, friction, new Random(1));
        var blueCourier = state.Couriers.Single(c => c.Faction == Faction.Blue);
        var blueSent = blueCourier.SentMinute;
        var blueDeliver = blueCourier.DeliverAt;
        var blueAssignment = blueCourier.AssignedOrderId;

        pool.TransmitOrder(redOrder, state, friction, new Random(1));

        var redCourier = state.Couriers.Single(c => c.Faction == Faction.Red);
        Assert.Equal("o-red-1", redCourier.AssignedOrderId);
        Assert.Equal(blueSent, blueCourier.SentMinute);
        Assert.Equal(blueDeliver, blueCourier.DeliverAt);
        Assert.Equal(blueAssignment, blueCourier.AssignedOrderId);
        Assert.Equal(0, state.Couriers.Count(c => c.Faction == Faction.Blue && c.IsAvailable));

        pool.TransmitOrder(secondBlue, state, friction, new Random(1));

        Assert.Null(secondBlue.SentMinute);
        Assert.Equal(0, state.Couriers.Count(c => c.Faction == Faction.Blue && c.IsAvailable));

        var returnAt = blueCourier.ReturnAt!.Value;
        pool.UpdateTo(state, returnAt, new Random(1));

        Assert.Equal("o-blue-2", blueCourier.AssignedOrderId);
        Assert.Equal(returnAt, secondBlue.SentMinute);
    }

    [Fact]
    public void CourierPool_TwoRunsWithSameInput_AreDeterministic()
    {
        static string Run()
        {
            var pool = new CourierPool();
            var friction = new FrictionTable();
            var state = BuildTwoSidedCourierState();
            pool.TransmitOrder(Order("o-blue", "UB"), state, friction, new Random(7));
            pool.TransmitOrder(Order("o-red", "UR"), state, friction, new Random(7));
            pool.TransmitQuery("q-blue", "UB", "UB", state, friction, new Random(7));
            pool.UpdateTo(state, 389, new Random(7));

            return string.Join("|", state.Couriers
                .OrderBy(c => c.Id, StringComparer.Ordinal)
                .Select(c => $"{c.Id}:{c.Faction}:{c.State}:{c.AssignedOrderId}:{c.AssignedQueryId}:{c.SentMinute}:{c.DeliverAt}:{c.TLeg}:{c.TLegBack}"));
        }

        Assert.Equal(Run(), Run());
    }

    [Fact]
    public void AdvanceTo_RedReport_IsDeliveredButDoesNotUpdateKnowledge()
    {
        var friction = new FrictionTable();
        var state = BuildTwoSidedCourierState();
        var report = Report.Create(
            376, 376, "UR", 2, ReportKind.Contact, "Red", Faction.Red,
            observedZoneId: "ZR",
            facts: new Dictionary<string, string> { ["zoneId"] = "ZR", ["value"] = "Red" });
        report.Id = "red-report-1";
        state.Clock.Schedule(new ReportDelivered(376, report.Id, "UR", report), 376, EventPhase.ReportDeliver);
        var arbiter = new Arbiter(
            friction, new Random(1),
            new TransmissionResolver(), new UnderstandingResolver(),
            new ExecutionResolver(new RulesStub(), new ReportFactory(friction)),
            new CombatResolver(new ReportFactory(friction)));

        var result = arbiter.AdvanceTo(380, state, Array.Empty<Order>());

        Assert.Contains(state.DeliveredReports, r => r.Id == report.Id);
        Assert.Contains(result.NewReports, r => r.Id == report.Id);
        Assert.False(state.Knowledge.HasZoneData("ZR"));
        Assert.Null(state.Knowledge.LastUpdatedMinute);
        Assert.Empty(state.Knowledge.Zones);
    }

    [Fact]
    public void AdvanceTo_BlueReport_StillUpdatesKnowledge()
    {
        var friction = new FrictionTable();
        var state = BuildTwoSidedCourierState();
        var report = Report.Create(
            376, 376, "UB", 2, ReportKind.Contact, "Blue", Faction.Blue,
            observedZoneId: "ZB",
            facts: new Dictionary<string, string> { ["zoneId"] = "ZB", ["value"] = "Blue" });
        report.Id = "blue-report-1";
        state.Clock.Schedule(new ReportDelivered(376, report.Id, "UB", report), 376, EventPhase.ReportDeliver);
        var arbiter = new Arbiter(
            friction, new Random(1),
            new TransmissionResolver(), new UnderstandingResolver(),
            new ExecutionResolver(new RulesStub(), new ReportFactory(friction)),
            new CombatResolver(new ReportFactory(friction)));

        var result = arbiter.AdvanceTo(380, state, Array.Empty<Order>());

        Assert.Contains(result.NewReports, r => r.Id == report.Id);
        Assert.True(state.Knowledge.HasZoneData("ZB"));
        Assert.Equal("Blue", state.Knowledge.Zones["ZB"].ReportedOwner);
        Assert.Equal(Faction.Blue, state.Knowledge.Zones["ZB"].ReportedFaction);
        Assert.Equal(376, state.Knowledge.LastUpdatedMinute);
    }

    private static GameState BuildTwoSidedCourierState()
    {
        var zones = new Dictionary<string, Zone>
        {
            ["HB"] = CourierZone("HB", ("X", 20)),
            ["HR"] = CourierZone("HR", ("ZR", 5)),
            ["X"] = CourierZone("X", ("HB", 20), ("ZB", 20), ("ZR", 30)),
            ["ZB"] = CourierZone("ZB", ("X", 20)),
            ["ZR"] = CourierZone("ZR", ("X", 30), ("HR", 5))
        };
        var units = new Dictionary<string, Unit>
        {
            ["UB"] = CourierUnit("UB", "ZB", Faction.Blue),
            ["UR"] = CourierUnit("UR", "ZR", Faction.Red)
        };
        foreach (var unit in units.Values)
            zones[unit.LocationZoneId].PresentUnitIds.Add(unit.Id);

        return new GameState
        {
            ScenarioId = "per-side",
            HqZoneBlueId = "HB",
            HqZoneRedId = "HR",
            CourierPoolBlueCount = 1,
            CourierPoolRedCount = 1,
            CourierPoolBlueCourierLossProbability = 0,
            CourierPoolBlueReportLossProbability = 0,
            CourierPoolRedCourierLossProbability = 0,
            CourierPoolRedReportLossProbability = 0,
            Clock = new Clock(375),
            EndMinute = 480,
            Seed = 7,
            Zones = zones,
            Units = units,
            Knowledge = new PlayerKnowledge()
        };
    }

    private static Zone CourierZone(string id, params (string To, int Minutes)[] links)
    {
        var zone = new Zone { Id = id, Name = id, Terrain = TerrainType.Open };
        foreach (var (to, minutes) in links)
        {
            zone.CourierMinutes[to] = minutes;
            zone.TravelMinutes[to] = minutes;
            zone.EdgeTypes[to] = EdgeType.Road;
        }
        return zone;
    }

    private static Unit CourierUnit(string id, string zone, Faction faction) => new()
    {
        Id = id,
        Name = id,
        Faction = faction,
        LocationZoneId = zone,
        Strength = 50,
        InitialStrengthSnapshot = 50,
        Readiness = 80,
        Ammo = 100,
        Traits = new CommanderTraits(1, 1, 1, 3)
    };

    private static Order Order(string id, string unitId) => new()
    {
        Id = id,
        ToUnitId = unitId,
        Intent = OrderIntent.Hold,
        TargetZoneId = unitId == "UB" ? "ZB" : "ZR",
        CreatedMinute = 375,
        IssuedAt = 375
    };

    private sealed class RulesStub : IGameRules
    {
        public bool IsCombatEffective(Unit unit) => unit.IsCombatEffective;
    }
}
