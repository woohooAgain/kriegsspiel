using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class ArbiterIntegrationTests
{
    private const int Start = 360;

    [Fact]
    public void AdvanceTo_TickOrder_DeliveryBeforeUnderstandingBeforeMovement()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var arbiter = RealArbiter(friction, seed: 1);

        var order = MoveOrder("ord-move", "U12", "B3", Start);
        var result = arbiter.AdvanceTo(390, state, [order]);

        Assert.Equal(390, result.Now);
        Assert.Equal(390, state.Clock.Now);

        var deliveredIndex = state.EventLog.FindIndex(e => e is OrderDelivered d && d.OrderId == "ord-move");
        var acceptedIndex = state.EventLog.FindIndex(e => e is OrderAccepted a && a.OrderId == "ord-move");
        var firstMoveIndex = state.EventLog.FindIndex(e => e is UnitMoved m && m.UnitId == "U12" && m.Minute > Start);

        Assert.True(deliveredIndex >= 0);
        Assert.True(acceptedIndex >= 0);
        Assert.True(firstMoveIndex >= 0);
        Assert.True(deliveredIndex < acceptedIndex);
        Assert.True(acceptedIndex < firstMoveIndex);

        var delivered = (OrderDelivered)state.EventLog[deliveredIndex];
        Assert.Equal(Start + 5, delivered.Minute);
        Assert.Equal("B3", state.Units["U12"].LocationZoneId);
    }

    [Fact]
    public void AdvanceTo_RejectsOrdersOutsideCommandPhase_AndAcceptsOnBoundary()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var arbiter = RealArbiter(friction, seed: 1);

        arbiter.AdvanceTo(Start + 15, state, Array.Empty<Order>());
        Assert.Equal(Start + 15, state.Clock.Now);

        var order = MoveOrder("ord-offphase", "U12", "B3", Start + 15);
        Assert.Throws<InvalidOperationException>(() => arbiter.AdvanceTo(Start + 30, state, [order]));

        var boundaryState = BuildState(friction);
        var boundaryArbiter = RealArbiter(friction, seed: 1);
        var accepted = MoveOrder("ord-phase", "U12", "B3", Start);
        boundaryArbiter.AdvanceTo(Start + 30, boundaryState, [accepted]);
        Assert.Contains(boundaryState.EventLog, e => e is OrderDelivered d && d.OrderId == "ord-phase");
    }

    [Fact]
    public void AdvanceTo_InTransitReport_NotDeliveredBeforeArrival_AndTurnResultOnlyDelivered()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var arbiter = new Arbiter(
            friction,
            new ZeroRandom(),
            new FixedDelayTransmission(delayMinutes: 5, lost: false),
            new ImmediateUnderstandingResolver(),
            new DelayedReportExecutionResolver("r-delayed", arrivalOffset: 60),
            new NoContactCombatResolver());

        var order = MoveOrder("ord-intransit", "U12", "B3", Start);

        var first = arbiter.AdvanceTo(390, state, [order]);
        Assert.Equal(390, first.Now);
        Assert.DoesNotContain(first.NewReports, r => r.Id == "r-delayed");
        Assert.Contains(state.InTransitReports, r => r.Id == "r-delayed");
        Assert.DoesNotContain(state.DeliveredReports, r => r.Id == "r-delayed");
        Assert.All(first.NewReports, r => Assert.True(r.ArrivesAt <= first.Now));

        var second = arbiter.AdvanceTo(430, state, Array.Empty<Order>());
        Assert.Contains(second.NewReports, r => r.Id == "r-delayed");
        Assert.Contains(state.DeliveredReports, r => r.Id == "r-delayed");
        Assert.All(second.NewReports, r => Assert.True(r.ArrivesAt <= second.Now));
    }

    [Fact]
    public void AdvanceTo_OrderLost_IsLogged_AndNeverDelivered()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var understanding = new CountingUnderstandingResolver();
        var arbiter = new Arbiter(
            friction,
            new ZeroRandom(),
            new FixedDelayTransmission(delayMinutes: 5, lost: true),
            understanding,
            new NoopExecutionResolver(),
            new NoContactCombatResolver());

        var lostOrder = MoveOrder("ord-lost", "U12", "B3", Start);
        arbiter.AdvanceTo(390, state, [lostOrder]);

        Assert.Contains(state.EventLog, e => e is OrderLost l && l.OrderId == "ord-lost");
        Assert.DoesNotContain(state.EventLog, e => e is OrderDelivered d && d.OrderId == "ord-lost");
        Assert.Equal(0, understanding.Calls);
        Assert.Empty(state.DeliveredReports);
    }

    [Fact]
    public void AdvanceTo_QuerySilence_IsEvent_NotADelivery()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var arbiter = RealArbiter(friction, seed: 1);

        state.Clock.Schedule(new QuerySilence(Start + 20, "U9", 1), Start + 20, EventPhase.Scheduled);
        var result = arbiter.AdvanceTo(390, state, Array.Empty<Order>());

        Assert.Contains(state.EventLog, e => e is QuerySilence q && q.TargetId == "U9" && q.Minute == Start + 20);
        Assert.DoesNotContain(result.NewReports, r => r.Kind == ReportKind.Silence);
        Assert.Empty(state.DeliveredReports);
    }

    [Fact]
    public void AdvanceTo_RestRestoresFiveReadiness_ForIdleUnits_OnThirtyMinuteBoundary()
    {
        var friction = Friction();
        var state = BuildState(friction);
        var arbiter = RealArbiter(friction, seed: 1);

        var order = MoveOrder("ord-rest", "U9", "B3", Start);
        arbiter.AdvanceTo(389, state, [order]);

        Assert.Equal(80, state.Units["U12"].Readiness);
        Assert.Equal(80, state.Units["U9"].Readiness);

        arbiter.AdvanceTo(390, state, Array.Empty<Order>());

        Assert.Equal(85, state.Units["U12"].Readiness);
        Assert.Equal(80, state.Units["U9"].Readiness);
    }

    [Fact]
    public void AdvanceTo_ResolvesCombatInEveryContestedZone_AtThirtyMinuteBoundary()
    {
        var friction = Friction();
        var state = BuildState(friction, s =>
        {
            s.Zones["Z1"] = MakeZone("Z1", TerrainType.Open, 2);
            s.Zones["Z2"] = MakeZone("Z2", TerrainType.Open, 2);
            s.Units["B1"] = MakeUnit("B1", "Z1", Faction.Blue, 80, 60);
            s.Units["R1"] = MakeUnit("R1", "Z1", Faction.Red, 70, 50);
            s.Units["B2"] = MakeUnit("B2", "Z2", Faction.Blue, 80, 60);
            s.Units["R2"] = MakeUnit("R2", "Z2", Faction.Red, 70, 50);
        });
        var arbiter = RealArbiter(friction, seed: 1);

        arbiter.AdvanceTo(390, state, Array.Empty<Order>());

        Assert.Contains(state.EventLog, e => e is CombatTick c && c.ZoneId == "Z1" && c.Minute == 390);
        Assert.Contains(state.EventLog, e => e is CombatTick c && c.ZoneId == "Z2" && c.Minute == 390);
        Assert.All(state.EventLog.OfType<CombatTick>(), c => Assert.Equal(0, c.Minute % 30));

        Assert.InRange(state.Units["B1"].Strength, 1, 59);
        Assert.InRange(state.Units["B2"].Strength, 1, 59);
        Assert.InRange(state.Units["R1"].Strength, 1, 49);
        Assert.InRange(state.Units["R2"].Strength, 1, 49);
    }

    [Fact]
    public void AdvanceTo_InvokesReconResolver_AndDeliversReconReport()
    {
        var friction = Friction();
        var state = new GameState
        {
            ScenarioId = "recon",
            HqZoneId = "HQ",
            Clock = new Clock(Start),
            EndMinute = 480,
            Seed = 1,
            Zones = new Dictionary<string, Zone>
            {
                ["HQ"] = MakeZone("HQ", TerrainType.Village, 1, ("A", 10)),
                ["A"] = MakeZone("A", TerrainType.Open, 2, ("HQ", 10), ("B3", 20)),
                ["B3"] = MakeZone("B3", TerrainType.Open, 3, ("A", 20))
            },
            Units = new Dictionary<string, Unit>
            {
                ["S1"] = MakeUnit("S1", "A", Faction.Blue, 70, 40),
                ["E1"] = MakeUnit("E1", "B3", Faction.Red, 70, 60)
            },
            Knowledge = new PlayerKnowledge()
        };
        RegisterUnits(state);

        var effective = EffectiveOrder.From(new Order
        {
            Id = "recon-1",
            ToUnitId = "S1",
            Intent = OrderIntent.Recon,
            TargetZoneId = "B3",
            CreatedMinute = Start,
            IssuedAt = Start
        });
        effective.DeliverAt = Start;
        effective.EffectiveAtMinute = Start;
        state.Units["S1"].EffectiveOrder = effective;

        var arbiter = new Arbiter(
            friction,
            new ZeroRandom(),
            new TransmissionResolver(),
            new UnderstandingResolver(),
            new ExecutionResolver(new RulesStub(), new ReportFactory(friction)),
            new CombatResolver(new ReportFactory(friction)));

        var result = arbiter.AdvanceTo(370, state, Array.Empty<Order>());

        var recon = Assert.Single(result.NewReports, r => r.Kind == ReportKind.Recon && r.FromUnitId == "S1");
        Assert.Equal(3, recon.Confidence);
        Assert.Null(recon.ReportedOwnStrength);
        Assert.Equal("B3", recon.ObservedZoneId);
    }

    [Fact]
    public void AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState()
    {
        var first = RunDeterministic(seed: 77);
        var second = RunDeterministic(seed: 77);

        Assert.Equal(first.Summary, second.Summary);
        Assert.Equal(first.Events, second.Events);
        Assert.Equal(first.DeliveredReports, second.DeliveredReports);
    }

    private static (string Summary, List<string> Events, int DeliveredReports) RunDeterministic(int seed)
    {
        var friction = Friction();
        var state = BuildState(friction, s =>
        {
            s.Units["E1"].LocationZoneId = "B3";
            s.Zones["B4"].PresentUnitIds.Remove("E1");
            s.Zones["B3"].PresentUnitIds.Add("E1");
        });
        var arbiter = RealArbiter(friction, seed);
        var order = MoveOrder("ord-det", "U12", "B3", Start);

        for (int target = Start + 30; target <= Start + 90; target += 30)
            arbiter.AdvanceTo(target, state, target == Start + 30 ? [order] : Array.Empty<Order>());

        var summary = string.Join("|", state.Units.Values
            .OrderBy(u => u.Id, StringComparer.Ordinal)
            .Select(u => $"{u.Id}:{u.LocationZoneId}:{u.IsOnEdge}:{u.Strength}:{u.Readiness}:{u.Ammo}"));
        var events = state.EventLog.Select(DescribeEvent).ToList();
        return (summary, events, state.DeliveredReports.Count);
    }

    private static string DescribeEvent(GameEvent e) => e switch
    {
        OrderDelivered d => $"OrderDelivered:{d.Minute}:{d.OrderId}",
        OrderLost l => $"OrderLost:{l.Minute}:{l.OrderId}",
        OrderAccepted a => $"OrderAccepted:{a.Minute}:{a.OrderId}",
        OrderMisinterpreted m => $"OrderMisinterpreted:{m.Minute}:{m.OrderId}",
        UnitMoved m => $"UnitMoved:{m.Minute}:{m.UnitId}:{m.ToZoneId}",
        UnitArrived ar => $"UnitArrived:{ar.Minute}:{ar.UnitId}:{ar.ZoneId}",
        CombatTick c => $"CombatTick:{c.Minute}:{c.ZoneId}",
        ReportDue r => $"ReportDue:{r.Minute}:{r.UnitId}",
        QuerySent q => $"QuerySent:{q.Minute}",
        QueryAnswered qa => $"QueryAnswered:{qa.Minute}",
        QuerySilence qs => $"QuerySilence:{qs.Minute}:{qs.TargetId}",
        ReportDelivered rd => $"ReportDelivered:{rd.Minute}",
        ReportLost rl => $"ReportLost:{rl.Minute}",
        CourierLost cl => $"CourierLost:{cl.Minute}:{cl.Leg}",
        CourierReturned cr => $"CourierReturned:{cr.Minute}",
        _ => $"{e.GetType().Name}:{e.Minute}"
    };

    private static Arbiter RealArbiter(FrictionTable friction, int seed)
    {
        var reports = new ReportFactory(friction, new Random(seed));
        return new Arbiter(
            friction,
            new Random(seed),
            new TransmissionResolver(reports),
            new UnderstandingResolver(reports),
            new ExecutionResolver(new RulesStub(), reports),
            new CombatResolver(reports),
            new KnowledgeUpdater(),
            reports);
    }

    private static Order MoveOrder(string id, string unitId, string target, int created, int? deadline = 480) => new()
    {
        Id = id,
        ToUnitId = unitId,
        Intent = OrderIntent.Move,
        TargetZoneId = target,
        Deadline = deadline,
        CreatedMinute = created,
        IssuedAt = created
    };

    private static FrictionTable Friction() => new()
    {
        Hq = new FrictionTable.HqParameters
        {
            Couriers = 2,
            CourierReplacementMinutes = 60,
            DefaultDeliveryTimeMinutes = 5,
            DefaultReturnTimeMinutes = 5,
            CourierLossBase = 0.0,
            CourierLossPerKm = 0.0,
            CourierLossHostileBonus = 0.0,
            ReportLossBase = 0.0
        },
        Orders = new FrictionTable.OrderParameters
        {
            P0 = 0.0,
            PMin = 0.0,
            PMax = 1.0,
            MaxBranches = 3
        },
        Movement = new FrictionTable.MovementParameters(),
        Combat = new FrictionTable.CombatParameters(),
        Recon = new FrictionTable.ReconParameters(),
        Reports = new FrictionTable.ReportParameters
        {
            BaseDelayMinutes = 0,
            JitterMinutes = 0,
            HonestyDistortionPerLevel = 0.1,
            QuerySilenceMinutes = 60
        },
        Supply = new FrictionTable.SupplyParameters(),
        Capture = new FrictionTable.CaptureParameters(),
        Civilians = new FrictionTable.CivilianParameters(),
        Llm = new FrictionTable.LlmParameters { Enabled = false },
        DifficultyProfiles = []
    };

    private static GameState BuildState(FrictionTable friction, Action<GameState>? configure = null)
    {
        var state = new GameState
        {
            ScenarioId = "test",
            HqZoneId = "HQ",
            Clock = new Clock(Start),
            EndMinute = 480,
            Seed = 1,
            Zones = new Dictionary<string, Zone>
            {
                ["HQ"] = MakeZone("HQ", TerrainType.Village, 1, ("A", 10)),
                ["A"] = MakeZone("A", TerrainType.Open, 2, ("HQ", 10), ("B3", 20), ("B4", 20)),
                ["B3"] = MakeZone("B3", TerrainType.Bridge, 2, ("A", 20)),
                ["B4"] = MakeZone("B4", TerrainType.Forest, 2, ("A", 20))
            },
            Units = new Dictionary<string, Unit>
            {
                ["U12"] = MakeUnit("U12", "A", Faction.Blue, 80, 100),
                ["U9"] = MakeUnit("U9", "A", Faction.Blue, 80, 100),
                ["E1"] = MakeUnit("E1", "B4", Faction.Red, 70, 80)
            },
            Knowledge = new PlayerKnowledge()
        };

        RegisterUnits(state);
        configure?.Invoke(state);
        RegisterUnits(state);
        return state;
    }

    private static void RegisterUnits(GameState state)
    {
        foreach (var zone in state.Zones.Values)
            zone.PresentUnitIds.Clear();
        foreach (var unit in state.Units.Values)
            if (state.Zones.TryGetValue(unit.LocationZoneId, out var zone) && !zone.PresentUnitIds.Contains(unit.Id))
                zone.PresentUnitIds.Add(unit.Id);
    }

    private static Zone MakeZone(string id, TerrainType terrain, int observability, params (string To, int Travel)[] links)
    {
        var zone = new Zone { Id = id, Name = id, Terrain = terrain, Observation = observability };
        foreach (var (to, travel) in links)
        {
            zone.TravelMinutes[to] = travel;
            zone.CourierMinutes[to] = 5;
        }
        return zone;
    }

    private static Unit MakeUnit(string id, string zone, Faction faction, int readiness, int strength, int ammo = 100) => new()
    {
        Id = id,
        Name = id,
        Strength = strength,
        InitialStrengthSnapshot = strength,
        Readiness = readiness,
        Morale = 80,
        Ammo = ammo,
        LocationZoneId = zone,
        Faction = faction,
        Traits = new CommanderTraits(1, 1, 1, 2)
    };

    private sealed class RulesStub : IGameRules
    {
        public bool IsCombatEffective(Unit unit) => unit.IsCombatEffective;
    }

    private sealed class ZeroRandom : Random
    {
        public override int Next(int minValue, int maxValue) => minValue;
        public override int Next() => 0;
        protected override double Sample() => 0.0;
    }

    private sealed class FixedDelayTransmission : ITransmissionResolver
    {
        private readonly int _delay;
        private readonly bool _lost;

        public FixedDelayTransmission(int delayMinutes, bool lost)
        {
            _delay = delayMinutes;
            _lost = lost;
        }

        public TransmissionResult Transmit(Order o, GameState s, FrictionTable f, Random rng) => new(_delay, _lost);

        public void EnsureCouriers(GameState state, FrictionTable friction) { }

        public void UpdateTo(GameState state, int minute) { }

        public void UpdateTo(GameState state, int minute, Random rng) { }
    }

    private sealed class ImmediateUnderstandingResolver : IUnderstandingResolver
    {
        public IEnumerable<Report> Resolve(OrderDelivered e, GameState s, FrictionTable f, Random rng)
        {
            s.Clock.Schedule(new OrderAccepted(e.Minute, e.OrderId), e.Minute, EventPhase.Understanding);
            return Array.Empty<Report>();
        }
    }

    private sealed class CountingUnderstandingResolver : IUnderstandingResolver
    {
        public int Calls { get; private set; }

        public IEnumerable<Report> Resolve(OrderDelivered e, GameState s, FrictionTable f, Random rng)
        {
            Calls++;
            return Array.Empty<Report>();
        }
    }

    private sealed class NoopExecutionResolver : IExecutionResolver
    {
        public IEnumerable<Report> Start(OrderAccepted e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
        public IEnumerable<Report> OnMove(UnitMoved e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
        public IEnumerable<Report> OnArrive(UnitArrived e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
        public IEnumerable<Report> GenerateReport(ReportDue e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
    }

    private sealed class DelayedReportExecutionResolver : IExecutionResolver
    {
        private readonly string _reportId;
        private readonly int _arrivalOffset;

        public DelayedReportExecutionResolver(string reportId, int arrivalOffset)
        {
            _reportId = reportId;
            _arrivalOffset = arrivalOffset;
        }

        public IEnumerable<Report> Start(OrderAccepted e, GameState s, FrictionTable f, Random rng)
        {
            yield return new Report
            {
                Id = _reportId,
                Minute = e.Minute,
                ArrivesAt = e.Minute + _arrivalOffset,
                FromUnitId = "U12",
                Text = "delayed report",
                Kind = ReportKind.Status,
                Confidence = 2,
                FactKey = "delayed:" + _reportId
            };
        }

        public IEnumerable<Report> OnMove(UnitMoved e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
        public IEnumerable<Report> OnArrive(UnitArrived e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
        public IEnumerable<Report> GenerateReport(ReportDue e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
    }

    private sealed class NoContactCombatResolver : ICombatResolver
    {
        public IEnumerable<Report> Resolve(CombatTick e, GameState s, FrictionTable f, Random rng) => Array.Empty<Report>();
    }
}
