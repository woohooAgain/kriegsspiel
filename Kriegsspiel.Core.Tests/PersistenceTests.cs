using System.Text.Json.Nodes;
using Kriegsspiel.Core.Ai;
using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Persistence;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class PersistenceTests
{
    [Fact]
    public void RoundTrip_PreservesV04State()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal(state.ScenarioId, loaded.ScenarioId);
        Assert.Equal(state.HqZoneBlueId, loaded.HqZoneBlueId);
        Assert.Equal(state.HqZoneRedId, loaded.HqZoneRedId);
        Assert.Equal(state.CourierPoolBlueCount, loaded.CourierPoolBlueCount);
        Assert.Equal(state.CourierPoolRedCount, loaded.CourierPoolRedCount);
        Assert.Equal(state.CourierPoolBlueCourierLossProbability, loaded.CourierPoolBlueCourierLossProbability);
        Assert.Equal(state.CourierPoolBlueReportLossProbability, loaded.CourierPoolBlueReportLossProbability);
        Assert.Equal(state.CourierPoolRedCourierLossProbability, loaded.CourierPoolRedCourierLossProbability);
        Assert.Equal(state.CourierPoolRedReportLossProbability, loaded.CourierPoolRedReportLossProbability);
        Assert.Equal(3, PersistenceSchema.CurrentVersion);
        Assert.Equal(state.Seed, loaded.Seed);
        Assert.Equal(state.RngState, loaded.RngState);
        Assert.Equal(state.RngCallCount, loaded.RngCallCount);
        Assert.Equal(state.Turn, loaded.Turn);
        Assert.Equal(state.EndMinute, loaded.EndMinute);
    }

    [Fact]
    public void RoundTrip_PreservesClockQueue()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal(state.Clock.Now, loaded.Clock.Now);
        Assert.Equal(state.Clock.PendingCount, loaded.Clock.PendingCount);
        Assert.Equal(state.Clock.PendingKeys, loaded.Clock.PendingKeys);
    }

    [Fact]
    public void RoundTrip_PreservesZonesEdgesAndCourierTimes()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal(state.Zones["A"].TravelMinutes, loaded.Zones["A"].TravelMinutes);
        Assert.Equal(state.Zones["A"].CourierMinutes, loaded.Zones["A"].CourierMinutes);
        Assert.Equal(state.Zones["B"].TravelMinutes, loaded.Zones["B"].TravelMinutes);
        Assert.Equal(state.Zones["B"].CourierMinutes, loaded.Zones["B"].CourierMinutes);
        Assert.Equal(state.Zones["B"].EdgeTypes, loaded.Zones["B"].EdgeTypes);
        Assert.Equal(TerrainType.Bridge, loaded.Zones["B"].Terrain);
        Assert.Equal(0.25, loaded.Zones["B"].Cover);
        Assert.Equal(0.8, loaded.Zones["B"].MoveMultiplier);
        Assert.Equal(1, loaded.Zones["B"].TemporaryDefenseBonus);
        Assert.False(loaded.Zones["B"].BridgeIntact);
        Assert.Equal(Faction.Red, loaded.Zones["B"].ControllingFaction);
        Assert.Equal(state.Zones["A"].PresentUnitIds, loaded.Zones["A"].PresentUnitIds);
    }

    [Fact]
    public void RoundTrip_PreservesUnitEdgeLocation()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));
        var unit = loaded.Units["U1"];

        Assert.True(unit.IsOnEdge);
        Assert.Equal("A", unit.EdgeFromZoneId);
        Assert.Equal("B", unit.EdgeToZoneId);
        Assert.Equal(12, unit.RemainingMinutes);
        Assert.Equal(EdgeType.Road, unit.EntryEdgeType);
        Assert.Equal(360, unit.LastMovedMinute);
        Assert.Equal(330, unit.LastFoughtMinute);
        Assert.Equal(Posture.March, unit.Posture);
        Assert.Equal(40, unit.Strength);
        Assert.Equal(70, unit.Readiness);
        Assert.Equal(80, unit.Ammo);
        Assert.Equal(Faction.Blue, unit.Faction);
        Assert.Equal(50, unit.InitialStrengthSnapshot);
        Assert.Equal("O1", unit.CurrentOrderId);
        Assert.Equal(new CommanderTraits(2, 1, 3, 0, 2), unit.Traits);
    }

    [Fact]
    public void RoundTrip_PreservesOrdersAndPendingOrder()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        var order = Assert.Single(loaded.Orders);
        Assert.Equal("O1", order.Id);
        Assert.Equal("U1", order.ToUnitId);
        Assert.Equal(OrderIntent.Move, order.Intent);
        Assert.Equal("B", order.TargetZoneId);
        Assert.Equal("C", order.ForbiddenZoneId);
        Assert.Equal("Distorted", order.Outcome);
        Assert.Equal(355, order.CreatedMinute);
        Assert.Equal(360, order.SentMinute);
        Assert.Equal(365, order.DeliverAt);
        Assert.Equal(400, order.NotLaterThan);
        Assert.Equal(400, order.Deadline);
        Assert.Equal(410, order.ReportBy);
        Assert.Equal(2, order.OrderVersion);

        var pending = loaded.Units["U1"].PendingOrder;
        Assert.NotNull(pending);
        Assert.Same(order, pending);
        Assert.Equal("O1", pending.Id);
        Assert.Equal(OrderIntent.Move, pending.Intent);
        Assert.Equal("B", pending.TargetZoneId);
        Assert.Equal("C", pending.ForbiddenZoneId);
        Assert.Equal("Distorted", pending.Outcome);
        Assert.Equal(355, pending.CreatedMinute);
        Assert.Equal(360, pending.SentMinute);
        Assert.Equal(365, pending.DeliverAt);
    }

    [Fact]
    public void RoundTrip_PreservesEffectiveOrders()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        var effective = loaded.EffectiveOrders["O1"];
        Assert.Equal("E1", effective.Id);
        Assert.Equal("O1", effective.SourceOrderId);
        Assert.Equal(2, effective.OrderVersion);
        Assert.Equal("U1", effective.ToUnitId);
        Assert.Equal(OrderIntent.Move, effective.Intent);
        Assert.Equal("B", effective.TargetZoneId);
        Assert.Equal("C", effective.ForbiddenZoneId);
        Assert.Equal("Distorted", effective.Outcome);
        Assert.Equal(355, effective.CreatedMinute);
        Assert.Equal(360, effective.SentMinute);
        Assert.Equal(365, effective.DeliverAt);
        Assert.Equal(365, effective.EffectiveAtMinute);
        Assert.Same(effective, loaded.Units["U1"].EffectiveOrder);
        Assert.Equal("custom-ref", loaded.Units["U1"].EffectiveOrderId);
    }

    [Fact]
    public void RoundTrip_PreservesCouriersAndEta()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal(state.Couriers.Count, loaded.Couriers.Count);
        for (int i = 0; i < state.Couriers.Count; i++)
        {
            var source = state.Couriers[i];
            var result = loaded.Couriers[i];
            Assert.Equal(source.Id, result.Id);
            Assert.Equal(source.Faction, result.Faction);
            Assert.Equal(source.State, result.State);
            Assert.Equal(source.AssignedOrderId, result.AssignedOrderId);
            Assert.Equal(source.AssignedQueryId, result.AssignedQueryId);
            Assert.Equal(source.OutboundDepartureMinute, result.OutboundDepartureMinute);
            Assert.Equal(source.OutboundDeliveryTime, result.OutboundDeliveryTime);
            Assert.Equal(source.ReturnTime, result.ReturnTime);
            Assert.Equal(source.ExpectedDeliveryMinute, result.ExpectedDeliveryMinute);
            Assert.Equal(source.ExpectedReturnMinute, result.ExpectedReturnMinute);
            Assert.Equal(source.ReplacementMinute, result.ReplacementMinute);
            Assert.Equal(source.SentMinute, result.SentMinute);
            Assert.Equal(source.DeliverAt, result.DeliverAt);
            Assert.Equal(source.ReturnAt, result.ReturnAt);
            Assert.Equal(source.LossReturnAt, result.LossReturnAt);
            Assert.Equal(source.TLeg, result.TLeg);
            Assert.Equal(source.TLegBack, result.TLegBack);
            Assert.Equal(source.DeliveryConfirmed, result.DeliveryConfirmed);
            Assert.Equal(source.LostOnOutbound, result.LostOnOutbound);
            Assert.Equal(source.LostOnReturn, result.LostOnReturn);
        }
    }

    [Fact]
    public void RoundTrip_PreservesReports()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        AssertReports(state.InTransitReports, loaded.InTransitReports);
        AssertReports(state.DeliveredReports, loaded.DeliveredReports);
        AssertReports(state.LostReports, loaded.LostReports);
        Assert.Equal(40, loaded.InTransitReports[0].ReportedOwnStrength);
        Assert.Null(loaded.InTransitReports[0].ReportedEnemyStrength);
        Assert.Equal(25, loaded.DeliveredReports[0].ReportedEnemyStrength);
        Assert.Equal("B", loaded.DeliveredReports[0].ObservedZoneId);
    }

    [Fact]
    public void RoundTrip_KeepsRedReportsInJournal_WithoutAddingEnemyKnowledge()
    {
        var state = NewJournalState();
        var blue = Report.Create(360, 365, "UB", 2, ReportKind.Contact, "Blue",
            Faction.Blue, observedZoneId: "B");
        blue.Id = "BLUE1";
        var red = Report.Create(365, 370, "UR", 2, ReportKind.Contact, "Red",
            Faction.Red, observedZoneId: "R");
        red.Id = "RED1";
        state.DeliveredReports.Add(blue);
        state.DeliveredReports.Add(red);
        state.Knowledge.Apply(blue);

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal(2, loaded.DeliveredReports.Count);
        var storedBlue = Assert.Single(loaded.DeliveredReports, report => report.Id == "BLUE1");
        var storedRed = Assert.Single(loaded.DeliveredReports, report => report.Id == "RED1");
        Assert.Equal(Faction.Blue, storedBlue.SourceFaction);
        Assert.Equal(2, storedBlue.Confidence);
        Assert.Equal(Faction.Red, storedRed.SourceFaction);
        Assert.Equal(2, storedRed.Confidence);

        Assert.True(loaded.Knowledge.Zones.ContainsKey("B"));
        Assert.False(loaded.Knowledge.Zones.ContainsKey("R"));
        Assert.Equal(Faction.Blue, loaded.Knowledge.Zones["B"].ReportedFaction);
        Assert.Single(loaded.Knowledge.Zones);
    }

    [Fact]
    public void RoundTrip_PreservesPerSideHqPoolsAndCourierFaction()
    {
        var state = new GameState
        {
            ScenarioId = "per-side",
            HqZoneBlueId = "HB",
            HqZoneRedId = "HR",
            CourierPoolBlueCount = 3,
            CourierPoolRedCount = 2,
            CourierPoolBlueCourierLossProbability = 0.05,
            CourierPoolBlueReportLossProbability = 0.03,
            CourierPoolRedCourierLossProbability = 0.10,
            CourierPoolRedReportLossProbability = 0.07,
            Clock = new Clock(360),
            Zones = new Dictionary<string, Zone>(),
            Units = new Dictionary<string, Unit>(),
            Knowledge = new PlayerKnowledge()
        };
        state.Couriers.Add(new Courier { Id = "B01", Faction = Faction.Blue, State = CourierState.Idle });
        state.Couriers.Add(new Courier { Id = "R01", Faction = Faction.Red, State = CourierState.Idle });

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal("HB", loaded.HqZoneBlueId);
        Assert.Equal("HR", loaded.HqZoneRedId);
        Assert.Equal(3, loaded.CourierPoolBlueCount);
        Assert.Equal(2, loaded.CourierPoolRedCount);
        Assert.Equal(0.05, loaded.CourierPoolBlueCourierLossProbability);
        Assert.Equal(0.03, loaded.CourierPoolBlueReportLossProbability);
        Assert.Equal(0.10, loaded.CourierPoolRedCourierLossProbability);
        Assert.Equal(0.07, loaded.CourierPoolRedReportLossProbability);
        Assert.Equal(Faction.Blue, loaded.Couriers.Single(courier => courier.Id == "B01").Faction);
        Assert.Equal(Faction.Red, loaded.Couriers.Single(courier => courier.Id == "R01").Faction);
    }

    [Fact]
    public void ContinuationAfterLoad_ProducesIdenticalArbiterDecisions()
    {
        var friction = ContinuationFriction();
        var original = CreateContinuationState();
        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(original));

        var first = ContinuationArbiter(friction, seed: 7);
        var second = ContinuationArbiter(friction, seed: 7);

        var originalResult = first.AdvanceTo(420, original, ContinuationOrders());
        var loadedResult = second.AdvanceTo(420, loaded, ContinuationOrders());

        Assert.NotEmpty(original.EventLog);
        Assert.Contains(original.EventLog, evt => evt is OrderDelivered);
        Assert.Equal(DescribeEvents(original), DescribeEvents(loaded));
        Assert.Equal(DescribeReports(original.DeliveredReports), DescribeReports(loaded.DeliveredReports));
        Assert.Equal(
            DescribeReports(originalResult.NewReports),
            DescribeReports(loadedResult.NewReports));
        Assert.Equal(DescribeUnits(original), DescribeUnits(loaded));
    }

    [Fact]
    public void RoundTrip_PreservesKnowledgeAndEventLog()
    {
        var state = CreateV04State();

        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        Assert.Equal("Red", loaded.Knowledge.Zones["B"].ReportedOwner);
        Assert.Equal(Faction.Red, loaded.Knowledge.Zones["B"].ReportedFaction);
        Assert.Equal(state.Knowledge.Zones["B"].Presence, loaded.Knowledge.Zones["B"].Presence);
        Assert.Equal(state.Knowledge.Zones["B"].Confidence, loaded.Knowledge.Zones["B"].Confidence);
        Assert.Equal(state.Knowledge.Zones["B"].DeliveryMinute, loaded.Knowledge.Zones["B"].DeliveryMinute);
        Assert.Equal(state.Knowledge.LastUpdatedMinute, loaded.Knowledge.LastUpdatedMinute);

        Assert.Equal(
            state.EventLog.Select(e => (e.GetType().Name, e.Minute)),
            loaded.EventLog.Select(e => (e.GetType().Name, e.Minute)));
        Assert.Equal(
            state.PendingEvents.Select(e => (e.GetType().Name, e.Minute)),
            loaded.PendingEvents.Select(e => (e.GetType().Name, e.Minute)));

        var answered = Assert.IsType<QueryAnswered>(loaded.EventLog[1]);
        Assert.Equal("U1", answered.SourceId);
        Assert.Equal("R3", answered.Report.Id);
        Assert.Equal(ReportKind.Contact, answered.Report.Kind);
        Assert.Equal(25, answered.Report.ReportedEnemyStrength);

        var delivered = Assert.IsType<ReportDelivered>(loaded.EventLog[2]);
        Assert.Equal("R1", delivered.ReportId);
        Assert.Equal("R1", delivered.Payload?.Id);
    }

    [Fact]
    public void ContinuationAfterLoad_IsDeterministic()
    {
        var state = CreateV04State();
        var loaded = GameStatePersistence.Deserialize(GameStatePersistence.Serialize(state));

        ScheduleContinuation(state);
        ScheduleContinuation(loaded);

        int target = state.Clock.Now + 20;
        var original = state.Clock.AdvanceTo(target).Select(e => (e.GetType().Name, e.Minute)).ToList();
        var restored = loaded.Clock.AdvanceTo(target).Select(e => (e.GetType().Name, e.Minute)).ToList();

        Assert.NotEmpty(original);
        Assert.Equal(original, restored);
        Assert.Equal(state.Clock.Now, loaded.Clock.Now);
        Assert.Equal(state.Clock.PendingKeys, loaded.Clock.PendingKeys);

        var originalRng = new DeterministicRandomSource(state.Seed);
        originalRng.Restore(state.RngState);
        var restoredRng = new DeterministicRandomSource(loaded.Seed);
        restoredRng.Restore(loaded.RngState);

        for (int i = 0; i < 32; i++)
            Assert.Equal(originalRng.NextInt(0, 1000), restoredRng.NextInt(0, 1000));

        static void ScheduleContinuation(GameState target)
        {
            int now = target.Clock.Now;
            target.Clock.Schedule(new ReportDue(now + 5, "U1", ReportKind.Status), now + 5, EventPhase.ReportCreate);
            target.Clock.Schedule(new CombatTick(now + 10, "B"), now + 10, EventPhase.Combat);
        }
    }

    [Fact]
    public void Deserialize_RejectsUnsupportedSchemaVersion()
    {
        var json = GameStatePersistence.Serialize(CreateV04State());
        var node = JsonNode.Parse(json)!;
        node["schemaVersion"] = PersistenceSchema.CurrentVersion + 1;

        Assert.Throws<NotSupportedException>(() => GameStatePersistence.Deserialize(node.ToJsonString()));
    }

    [Fact]
    public void Deserialize_RejectsLegacyV2Schema_WithVersionInMessage()
    {
        var json = GameStatePersistence.Serialize(CreateV04State());
        var node = JsonNode.Parse(json)!;
        node["schemaVersion"] = 2;

        var ex = Assert.Throws<NotSupportedException>(() => GameStatePersistence.Deserialize(node.ToJsonString()));

        Assert.Contains("2", ex.Message, StringComparison.Ordinal);
        Assert.Contains("3", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ApplyTo_RestoresExistingState()
    {
        var state = CreateV04State();
        var json = GameStatePersistence.Serialize(state);
        var target = new GameState
        {
            ScenarioId = "old",
            HqZoneBlueId = "Z",
            HqZoneRedId = "Z",
            Clock = new Clock(0),
            Zones = new(),
            Units = new(),
            Knowledge = new PlayerKnowledge()
        };

        GameStatePersistence.ApplyTo(json, target);

        Assert.Equal(state.ScenarioId, target.ScenarioId);
        Assert.Equal(state.HqZoneBlueId, target.HqZoneBlueId);
        Assert.Equal(state.HqZoneRedId, target.HqZoneRedId);
        Assert.Equal(state.CourierPoolBlueCount, target.CourierPoolBlueCount);
        Assert.Equal(state.CourierPoolRedCount, target.CourierPoolRedCount);
        Assert.Equal(state.CourierPoolRedReportLossProbability, target.CourierPoolRedReportLossProbability);
        Assert.Equal(state.Clock.Now, target.Clock.Now);
        Assert.Equal(state.Clock.PendingKeys, target.Clock.PendingKeys);
        Assert.Equal(state.RngState, target.RngState);
        Assert.Equal(state.EffectiveOrders.Count, target.EffectiveOrders.Count);
        Assert.Equal(state.InTransitReports.Count, target.InTransitReports.Count);
        Assert.Equal(state.Knowledge.Zones["B"].Confidence, target.Knowledge.Zones["B"].Confidence);
        Assert.Equal(state.Knowledge.Zones["B"].ReportedOwner, target.Knowledge.Zones["B"].ReportedOwner);
    }

    [Fact]
    public void Serialize_ReportsFromSameSeedProduceIdenticalSavedJson()
    {
        var first = SerializeWithGeneratedReports(seed: 42);
        var second = SerializeWithGeneratedReports(seed: 42);

        Assert.Equal(first, second);
        Assert.Contains("\"id\": \"R000001\"", first);
    }

    private static string SerializeWithGeneratedReports(int seed)
    {
        var factory = new ReportFactory(new FrictionTable(), new DeterministicRandomSource(seed));
        var source = ReportSource();
        var state = new GameState
        {
            ScenarioId = "s",
            HqZoneBlueId = "HQ",
            HqZoneRedId = "HQ",
            Clock = new Clock(0),
            Zones = new Dictionary<string, Zone>(),
            Units = new Dictionary<string, Unit>(),
            Knowledge = new PlayerKnowledge()
        };

        for (var index = 0; index < 3; index++)
        {
            var report = factory.CreateWithHonesty(100 + index, 130 + index, source, 2, ReportKind.Contact, "contact");
            state.InTransitReports.Add(report);
            state.Knowledge.Apply(report);
        }

        return GameStatePersistence.Serialize(state);
    }

    private static Unit ReportSource() => new()
    {
        Id = "U1",
        Name = "U1",
        LocationZoneId = "B",
        Strength = 100,
        InitialStrengthSnapshot = 100,
        Traits = new CommanderTraits(1, 1, 1, 3)
    };

    [Fact]
    public void Serialize_DeterministicIdsProduceIdenticalJson()
    {
        var first = SerializeDeterministicIds();
        var second = SerializeDeterministicIds();

        Assert.Equal(first, second);
        Assert.Contains("\"id\": \"O1:v2\"", first);
        Assert.Contains("\"B01\"", first);
        Assert.Contains("\"B02\"", first);
    }

    [Fact]
    public void RoundTrip_PreservesDeterministicEffectiveOrderAndCourierIds()
    {
        var state = CreateDeterministicIdsState();
        var json = GameStatePersistence.Serialize(state);
        var loaded = GameStatePersistence.Deserialize(json);

        Assert.Equal("O1:v2", loaded.EffectiveOrders["O1"].Id);
        Assert.Equal(state.Couriers.Select(courier => courier.Id), loaded.Couriers.Select(courier => courier.Id));
        Assert.Equal(json, GameStatePersistence.Serialize(loaded));
    }

    private static string SerializeDeterministicIds() =>
        GameStatePersistence.Serialize(CreateDeterministicIdsState());

    private static GameState CreateDeterministicIdsState()
    {
        var friction = new FrictionTable();
        var factory = new ReportFactory(friction, new DeterministicRandomSource(42));
        var source = ReportSource();
        var order = new Order
        {
            Id = "O1",
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            TargetZoneId = "B",
            OrderVersion = 2,
            CreatedMinute = 100,
            IssuedAt = 100
        };
        var state = new GameState
        {
            ScenarioId = "s",
            HqZoneBlueId = "HQ",
            HqZoneRedId = "HQ",
            Clock = new Clock(0),
            Zones = new Dictionary<string, Zone>(),
            Units = new Dictionary<string, Unit>(),
            Knowledge = new PlayerKnowledge()
        };

        state.Orders.Add(order);
        state.EffectiveOrders[order.Id] = EffectiveOrder.From(order);
        new CourierPool(factory).EnsureCouriers(state, friction);

        for (var index = 0; index < 3; index++)
        {
            var report = factory.CreateWithHonesty(100 + index, 130 + index, source, 2, ReportKind.Contact, "contact");
            state.InTransitReports.Add(report);
            state.Knowledge.Apply(report);
        }

        return state;
    }

    private static void AssertReports(List<Report> expected, List<Report> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            var source = expected[i];
            var result = actual[i];
            Assert.Equal(source.Id, result.Id);
            Assert.Equal(source.Minute, result.Minute);
            Assert.Equal(source.ArrivesAt, result.ArrivesAt);
            Assert.Equal(source.FromUnitId, result.FromUnitId);
            Assert.Equal(source.Text, result.Text);
            Assert.Equal(source.Confidence, result.Confidence);
            Assert.Equal(source.Kind, result.Kind);
            Assert.Equal(source.SourceFaction, result.SourceFaction);
            Assert.Equal(source.ObservedZoneId, result.ObservedZoneId);
            Assert.Equal(source.ReportedOwnStrength, result.ReportedOwnStrength);
            Assert.Equal(source.ReportedEnemyStrength, result.ReportedEnemyStrength);
            Assert.Equal(source.Facts, result.Facts);
            Assert.Equal(source.ReportedBy, result.ReportedBy);
        }
    }

    private static GameState NewJournalState() => new()
    {
        ScenarioId = "journal",
        HqZoneBlueId = "HB",
        HqZoneRedId = "HR",
        Clock = new Clock(360),
        Zones = new Dictionary<string, Zone>
        {
            ["HB"] = ContinuationZone("HB", ("B", 30)),
            ["HR"] = ContinuationZone("HR", ("R", 15)),
            ["B"] = ContinuationZone("B", ("HB", 30)),
            ["R"] = ContinuationZone("R", ("HR", 15))
        },
        Units = new Dictionary<string, Unit>(),
        Knowledge = new PlayerKnowledge()
    };

    private static FrictionTable ContinuationFriction() => new()
    {
        Hq = new FrictionTable.HqParameters
        {
            Couriers = 2,
            DefaultDeliveryTimeMinutes = 5,
            DefaultReturnTimeMinutes = 5,
            CourierLossBase = 0.0,
            ReportLossBase = 0.0
        },
        Combat = new FrictionTable.CombatParameters()
    };

    private static Arbiter ContinuationArbiter(FrictionTable friction, int seed)
    {
        var reports = new ReportFactory(friction, new Random(seed));
        return new Arbiter(
            friction,
            new Random(seed),
            new TransmissionResolver(reports),
            new UnderstandingResolver(reports),
            new ExecutionResolver(),
            new CombatResolver(reports),
            new KnowledgeUpdater(),
            reports);
    }

    private static GameState CreateContinuationState()
    {
        var zones = new Dictionary<string, Zone>
        {
            ["HB"] = ContinuationZone("HB", ("X", 20)),
            ["HR"] = ContinuationZone("HR", ("ZR", 5)),
            ["X"] = ContinuationZone("X", ("HB", 20), ("ZB", 20), ("Y", 10)),
            ["ZB"] = ContinuationZone("ZB", ("X", 20)),
            ["Y"] = ContinuationZone("Y", ("X", 10), ("ZR", 30)),
            ["ZR"] = ContinuationZone("ZR", ("Y", 30), ("HR", 5))
        };
        var units = new Dictionary<string, Unit>
        {
            ["UB"] = ContinuationUnit("UB", "ZB", Faction.Blue, 80, 60),
            ["UR"] = ContinuationUnit("UR", "ZR", Faction.Red, 70, 60)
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
            Clock = new Clock(360),
            EndMinute = 600,
            Seed = 7,
            Zones = zones,
            Units = units,
            Knowledge = new PlayerKnowledge()
        };
    }

    private static IReadOnlyList<Order> ContinuationOrders() =>
    [
        new Order
        {
            Id = "blue-move",
            ToUnitId = "UB",
            Intent = OrderIntent.Move,
            TargetZoneId = "X",
            Deadline = 480,
            CreatedMinute = 360,
            IssuedAt = 360
        },
        new Order
        {
            Id = "red-move",
            ToUnitId = "UR",
            Intent = OrderIntent.Move,
            TargetZoneId = "Y",
            Deadline = 480,
            CreatedMinute = 360,
            IssuedAt = 360
        }
    ];

    private static Zone ContinuationZone(string id, params (string To, int Minutes)[] links)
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

    private static Unit ContinuationUnit(string id, string zone, Faction faction, int readiness, int strength) => new()
    {
        Id = id,
        Name = id,
        Strength = strength,
        InitialStrengthSnapshot = strength,
        Readiness = readiness,
        Ammo = 100,
        LocationZoneId = zone,
        Faction = faction,
        Traits = new CommanderTraits(1, 1, 1, 2)
    };

    private static string DescribeEvents(GameState state) =>
        string.Join("|", state.EventLog.Select(e => $"{e.GetType().Name}:{e.Minute}"));

    private static string DescribeReports(IEnumerable<Report> reports) =>
        string.Join("|", reports.Select(r =>
            $"{r.Id}:{r.SourceFaction}:{r.Kind}:{r.Confidence}:{r.ArrivesAt}"));

    private static string DescribeUnits(GameState state) =>
        string.Join("|", state.Units.Values
            .OrderBy(unit => unit.Id, StringComparer.Ordinal)
            .Select(unit =>
                $"{unit.Id}:{unit.LocationZoneId}:{unit.Strength}:{unit.IsOnEdge}:{unit.RemainingMinutes}"));

    private static GameState CreateV04State()
    {
        var clock = new Clock(360);
        clock.Schedule(new OrderIssued(360, "O0"), new ScheduledAt(360, EventPhase.Dispatch, 1));
        clock.AdvanceTo(360).ToList();
        clock.Schedule(new OrderDelivered(365, "O1"), new ScheduledAt(365, EventPhase.Delivery, 2));
        clock.Schedule(new ReportDue(375, "U1", ReportKind.Status), new ScheduledAt(375, EventPhase.ReportCreate, 3));
        clock.AdvanceTo(365).ToList();

        var zoneA = new Zone
        {
            Id = "A",
            Name = "A",
            Terrain = TerrainType.Open,
            TravelMinutes = { ["B"] = 30 },
            CourierMinutes = { ["B"] = 10 },
            EdgeTypes = { ["B"] = EdgeType.Road },
            DefenseBonus = 1,
            Observation = 2,
            PresentUnitIds = ["U1"]
        };
        var zoneB = new Zone
        {
            Id = "B",
            Name = "B",
            Terrain = TerrainType.Bridge,
            TravelMinutes = { ["A"] = 30 },
            CourierMinutes = { ["A"] = 10 },
            EdgeTypes = { ["A"] = EdgeType.Crossing },
            BridgeIntact = false,
            FortificationLevel = 2,
            ControllingFaction = Faction.Red,
            Cover = 0.25,
            MoveMultiplier = 0.8,
            TemporaryDefenseBonus = 1
        };

        var order = new Order
        {
            Id = "O1",
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            TargetZoneId = "B",
            ForbiddenZoneId = "C",
            Outcome = "Distorted",
            CreatedMinute = 355,
            SentMinute = 360,
            DeliverAt = 365,
            NotLaterThan = 400,
            ReportBy = 410,
            IssuedAt = 355,
            AmbiguityScore = 0.25,
            OrderVersion = 2,
            OriginalText = "move B",
            Explanation = "shortest road",
            IssuerId = "HQ"
        };
        var effectiveOrder = new EffectiveOrder
        {
            Id = "E1",
            SourceOrderId = "O1",
            OrderVersion = 2,
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            TargetZoneId = "B",
            ForbiddenZoneId = "C",
            Outcome = "Distorted",
            CreatedMinute = 355,
            SentMinute = 360,
            DeliverAt = 365,
            NotLaterThan = 400,
            ReportBy = 410,
            EffectiveAtMinute = 365,
            AmbiguityScore = 0.25,
            OriginalText = "move B",
            Note = "accepted"
        };

        var unit = new Unit
        {
            Id = "U1",
            Name = "U1",
            Type = UnitType.Infantry,
            Strength = 40,
            Readiness = 70,
            Ammo = 80,
            LocationZoneId = "A",
            IsOnEdge = true,
            EdgeFromZoneId = "A",
            EdgeToZoneId = "B",
            RemainingMinutes = 12,
            EntryEdgeType = EdgeType.Road,
            PendingOrder = order,
            LastMovedMinute = 360,
            LastFoughtMinute = 330,
            Posture = Posture.March,
            SpeedKmh = 4,
            Traits = new CommanderTraits(2, 1, 3, 0, 2),
            CurrentOrderId = "O1",
            Faction = Faction.Blue,
            InitialStrengthSnapshot = 50,
            Training = 2,
            Experience = 3,
            EffectiveOrder = effectiveOrder
        };
        unit.EffectiveOrderId = "custom-ref";

        var transit = Report.Create(360, 400, "U1", 2, ReportKind.Status, "status", Faction.Blue, "U1",
            new Dictionary<string, string> { ["zoneId"] = "B", ["strength"] = "80" },
            observedZoneId: "B", reportedOwnStrength: 40);
        transit.Id = "R1";
        var delivered = Report.Create(370, 375, "U1", 3, ReportKind.Contact, "contact", Faction.Blue, "U1",
            new Dictionary<string, string> { ["zoneId"] = "B", ["strength"] = "40" },
            observedZoneId: "B", reportedOwnStrength: 40, reportedEnemyStrength: 25);
        delivered.Id = "R3";
        var lost = Report.Create(365, 395, "ENEMY_1", 1, ReportKind.Silence, "silence", Faction.Red);
        lost.Id = "R2";

        var state = new GameState
        {
            ScenarioId = "SCN",
            HqZoneBlueId = "A",
            HqZoneRedId = "B",
            CourierPoolBlueCount = 2,
            CourierPoolRedCount = 2,
            CourierPoolBlueCourierLossProbability = 0.05,
            CourierPoolBlueReportLossProbability = 0.03,
            CourierPoolRedCourierLossProbability = 0.05,
            CourierPoolRedReportLossProbability = 0.03,
            Clock = clock,
            Zones = new Dictionary<string, Zone> { ["A"] = zoneA, ["B"] = zoneB },
            Units = new Dictionary<string, Unit> { ["U1"] = unit },
            Knowledge = new PlayerKnowledge(),
            Seed = 42,
            RngState = 987654321,
            RngCallCount = 17,
            Turn = 2,
            EndMinute = 480
        };
        state.Orders.Add(order);
        state.EffectiveOrders["O1"] = effectiveOrder;
        state.InTransitReports.Add(transit);
        state.DeliveredReports.Add(delivered);
        state.LostReports.Add(lost);
        state.Couriers.Add(new Courier
        {
            Id = "C1",
            Faction = Faction.Blue,
            State = CourierState.Delivering,
            AssignedOrderId = "O1",
            OutboundDepartureMinute = 360,
            OutboundDeliveryTime = 30,
            ReturnTime = 30,
            ExpectedDeliveryMinute = 390,
            ExpectedReturnMinute = 420,
            ReplacementMinute = 480,
            SentMinute = 360,
            DeliverAt = 390,
            ReturnAt = 420,
            TLeg = 30,
            TLegBack = 30
        });
        state.Couriers.Add(new Courier
        {
            Id = "C2",
            Faction = Faction.Red,
            State = CourierState.Returning,
            AssignedQueryId = "Q1",
            OutboundDepartureMinute = 365,
            OutboundDeliveryTime = 15,
            ReturnTime = 20,
            ExpectedDeliveryMinute = 380,
            ExpectedReturnMinute = 400,
            DeliveryConfirmed = true,
            LossReturnAt = 445,
            TLeg = 15,
            TLegBack = 20
        });
        state.PendingEvents.Add(new ReportDue(370, "U1", ReportKind.Status));
        state.Knowledge.Apply(new Report
        {
            Id = "K1",
            Minute = 360,
            ArrivesAt = 370,
            FromUnitId = "U1",
            Text = "Blue",
            Confidence = 2,
            ObservedZoneId = "B",
            Facts = new Dictionary<string, string> { ["zoneId"] = "B", ["value"] = "Blue" }
        });
        state.Knowledge.Apply(new Report
        {
            Id = "K2",
            Minute = 365,
            ArrivesAt = 375,
            FromUnitId = "ENEMY_1",
            Text = "Red",
            Confidence = 2,
            ObservedZoneId = "B",
            Facts = new Dictionary<string, string> { ["zoneId"] = "B", ["value"] = "Red" }
        });
        state.EventLog.Add(new OrderIssued(360, "O1"));
        state.EventLog.Add(new QueryAnswered(370, "U1", delivered));
        state.EventLog.Add(new ReportDelivered(380, "R1", "U1", transit));
        state.EventLog.Add(new ReportLost(375, "R2"));
        state.EventLog.Add(new CourierLost(385, "C1", "return"));
        return state;
    }
}
