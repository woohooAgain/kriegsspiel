using Kriegsspiel.Core.Ai;
using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class EnemyDoctrineTests
{
    [Fact]
    public void Author_OnCommandPhase_ProducesOnlyV04IntentsWithValidTargets()
    {
        var state = BuildState();
        var input = BuildInput(state);
        var doctrine = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(77));

        var orders = doctrine.Author(input);

        Assert.Equal(4, orders.Count);
        foreach (var order in orders)
        {
            Assert.True(doctrine.IsValidOrder(order, input));
            Assert.Contains(order.Intent, new[] { OrderIntent.Move, OrderIntent.Hold, OrderIntent.Recon });
            Assert.True(order.HasValidStructure);
            Assert.True(order.VaguePatterns.Count == 0);
            Assert.Equal(360, order.CreatedMinute);
            Assert.Equal(360, order.IssuedAt);
            Assert.Equal(420, order.Deadline);
        }

        var e1 = orders.Single(o => o.ToUnitId == "E1");
        Assert.Equal(OrderIntent.Move, e1.Intent);
        Assert.Equal("C", e1.TargetZoneId);
        Assert.Equal("B", e1.ForbiddenZoneId);

        var e2 = orders.Single(o => o.ToUnitId == "E2");
        Assert.Equal(OrderIntent.Recon, e2.Intent);
        Assert.Equal("C", e2.TargetZoneId);
        Assert.Null(e2.ForbiddenZoneId);

        var e3 = orders.Single(o => o.ToUnitId == "E3");
        Assert.Equal(OrderIntent.Hold, e3.Intent);
        Assert.Equal("A", e3.TargetZoneId);

        var e4 = orders.Single(o => o.ToUnitId == "E4");
        Assert.Equal(OrderIntent.Hold, e4.Intent);
        Assert.Equal("C", e4.TargetZoneId);
    }

    [Fact]
    public void Author_SameSeed_IsDeterministic()
    {
        var first = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(1234))
            .Author(BuildInput(BuildState()));
        var second = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(1234))
            .Author(BuildInput(BuildState()));

        Assert.Equal(first.Select(Shape), second.Select(Shape));
    }

    [Fact]
    public void Author_DoesNotDependOnHiddenTruth()
    {
        var firstState = BuildState();
        var secondState = BuildState();
        secondState.Units["B1"].LocationZoneId = "B";
        secondState.Zones["C"].PresentUnitIds.Remove("B1");
        secondState.Zones["B"].PresentUnitIds.Add("B1");

        var first = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(61))
            .Author(BuildInput(firstState));
        var second = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(61))
            .Author(BuildInput(secondState));

        Assert.Equal(first.Select(Shape), second.Select(Shape));
    }

    [Fact]
    public void Author_RejectsNonCommandPhase()
    {
        var input = BuildInput(BuildState(), minute: 365);
        var doctrine = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(1));

        Assert.Throws<ArgumentException>(() => doctrine.Author(input));
    }

    [Fact]
    public void EnemyObservation_FromReport_ExposesOnlyReportedKnowledge()
    {
        var report = Report.Create(
            eventMinute: 360,
            deliveryMinute: 370,
            sourceId: "E2",
            confidence: 2,
            kind: ReportKind.Contact,
            text: "контакт",
            sourceFaction: Faction.Red,
            observedZoneId: "B",
            reportedEnemyStrength: 42);

        var observation = EnemyObservation.FromReport(report, Faction.Red);

        Assert.NotNull(observation);
        Assert.Equal("B", observation!.ZoneId);
        Assert.Equal(Faction.Blue, observation.ObservedFaction);
        Assert.Equal(42, observation.EstimatedStrength);
        Assert.Equal(2, observation.Confidence);
        Assert.Equal("E2", observation.SourceId);
    }

    [Fact]
    public void Input_DoesNotExposeHiddenTruthTypes()
    {
        var leaking = typeof(EnemyDoctrineInput).GetProperties().Where(p =>
            p.PropertyType == typeof(GameState) ||
            p.PropertyType == typeof(Unit) ||
            p.PropertyType == typeof(Zone) ||
            typeof(GameState).IsAssignableFrom(p.PropertyType));

        Assert.Empty(leaking);
    }

    [Fact]
    public void FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated()
    {
        var first = RunTest01();
        var second = RunTest01();

        Assert.True(first.ReachedEndMinute);
        Assert.Equal(first.Summary, second.Summary);
        Assert.Equal(first.Score, second.Score, 6);
        Assert.Equal(first.IsVictory, second.IsVictory);
        Assert.True(first.WeightsValid);
        Assert.InRange(first.Score, 0.0, 1.0);
        Assert.True(first.EnemyOrderCount > 0);
        Assert.True(first.DeliveredReportCount > 0);
    }

    private static (string Summary, double Score, bool IsVictory, bool WeightsValid, bool ReachedEndMinute, int EnemyOrderCount, int DeliveredReportCount) RunTest01()
    {
        var root = FindRepoRoot();
        var bundle = new ContentLoader().Load(
            Path.Combine(root, "Content", "scenarios", "test_01.json"),
            Path.Combine(root, "Content", "friction.json"),
            Path.Combine(root, "Content", "reports.json"));
        var state = GameStateFactory.FromBundle(bundle);
        var seed = bundle.Scenario.Seed ?? 0;

        var reports = new ReportFactory(bundle.Friction, new Random(seed));
        var arbiter = new Arbiter(bundle.Friction, new Random(seed),
            new TransmissionResolver(reports),
            new UnderstandingResolver(reports),
            new ExecutionResolver(new RulesStub(), reports),
            new CombatResolver(reports));
        var doctrine = new EnemyDoctrine(new RulesStub(), new DeterministicRandomSource(seed));

        bool playerOrderIssued = false;
        while (state.Clock.Now < state.EndMinute!.Value)
        {
            var orders = new List<Order>();
            if (!playerOrderIssued)
            {
                orders.Add(new Order
                {
                    Id = "player:360:1IR",
                    ToUnitId = "1IR",
                    Intent = OrderIntent.Move,
                    TargetZoneId = "OBJ",
                    Deadline = state.EndMinute,
                    CreatedMinute = state.Clock.Now,
                    IssuedAt = state.Clock.Now
                });
                playerOrderIssued = true;
            }

            orders.AddRange(doctrine.Author(BuildInput(bundle.Scenario, state, Faction.Red)));
            var target = Math.Min(state.Clock.Now + 30, state.EndMinute.Value);
            arbiter.AdvanceTo(target, state, orders);
        }

        var evaluation = new ObjectiveEvaluator(Faction.Blue).Evaluate(bundle.Scenario, state);
        return (
            BuildSummary(state),
            evaluation.Score,
            evaluation.IsVictory,
            evaluation.WeightsValid,
            state.Clock.Now == state.EndMinute,
            state.EventLog.Count(e => e is OrderDelivered d && d.OrderId.StartsWith("enemy:", StringComparison.Ordinal)),
            state.DeliveredReports.Count);
    }

    private static string BuildSummary(GameState state)
    {
        var units = state.Units.Values
            .OrderBy(u => u.Id, StringComparer.Ordinal)
            .Select(u => $"{u.Id}:{u.LocationZoneId}:{u.IsOnEdge}:{u.Strength}:{u.Readiness}:{u.Ammo}");

        var reports = state.DeliveredReports
            .Select(r => $"{r.Kind}:{r.Minute}:{r.ArrivesAt}:{r.FromUnitId}:{r.ObservedZoneId}:{r.ReportedOwnStrength}:{r.ReportedEnemyStrength}")
            .OrderBy(s => s, StringComparer.Ordinal);

        var events = state.EventLog
            .GroupBy(e => (Name: e.GetType().Name, e.Minute))
            .OrderBy(g => g.Key.Minute)
            .ThenBy(g => g.Key.Name, StringComparer.Ordinal)
            .Select(g => $"{g.Key.Name}@{g.Key.Minute}x{g.Count()}");

        return string.Join("|", units) + "||" + string.Join("|", reports) + "||" + string.Join(",", events);
    }

    private static GameState BuildState()
    {
        var zones = new[]
        {
            new Zone
            {
                Id = "A",
                Name = "A",
                Terrain = TerrainType.Open,
                Observation = 2,
                TravelMinutes = { ["B"] = 20, ["C"] = 40 },
                EdgeTypes = { ["B"] = EdgeType.Road, ["C"] = EdgeType.Road }
            },
            new Zone
            {
                Id = "B",
                Name = "B",
                Terrain = TerrainType.Forest,
                DefenseBonus = 1,
                Observation = 1,
                TravelMinutes = { ["A"] = 20, ["C"] = 20 },
                EdgeTypes = { ["A"] = EdgeType.Road, ["C"] = EdgeType.Road }
            },
            new Zone
            {
                Id = "C",
                Name = "C",
                Terrain = TerrainType.Village,
                DefenseBonus = 2,
                Observation = 3,
                TravelMinutes = { ["A"] = 40, ["B"] = 20 },
                EdgeTypes = { ["A"] = EdgeType.Road, ["B"] = EdgeType.Road }
            }
        };

        var units = new[]
        {
            Unit("E1", UnitType.Infantry, "A", 100),
            Unit("E2", UnitType.Recon, "A", 40),
            Unit("E3", UnitType.HQ, "A", 20),
            Unit("E4", UnitType.Infantry, "C", 60),
            Unit("B1", UnitType.Infantry, "C", 80, Faction.Blue)
        };

        var state = new GameState
        {
            ScenarioId = "enemy-doctrine-tests",
            Clock = new Clock(360),
            Zones = zones.ToDictionary(z => z.Id),
            Units = units.ToDictionary(u => u.Id),
            Knowledge = new PlayerKnowledge(),
            EndMinute = 480
        };
        foreach (var unit in state.Units.Values)
            state.Zones[unit.LocationZoneId].PresentUnitIds.Add(unit.Id);

        state.DeliveredReports.Add(Report.Create(
            eventMinute: 360,
            deliveryMinute: 360,
            sourceId: "E2",
            confidence: 2,
            kind: ReportKind.Contact,
            text: "контакт в B",
            sourceFaction: Faction.Red,
            observedZoneId: "B",
            reportedEnemyStrength: 50));

        return state;
    }

    private static Unit Unit(string id, UnitType type, string zone, int strength, Faction faction = Faction.Red) => new()
    {
        Id = id,
        Name = id,
        Type = type,
        Faction = faction,
        Strength = strength,
        InitialStrengthSnapshot = strength,
        Readiness = 80,
        Ammo = 50,
        LocationZoneId = zone,
        Traits = new CommanderTraits(1, 1, 1, 2)
    };

    private static EnemyDoctrineInput BuildInput(GameState state, int? minute = null) =>
        BuildInput(SyntheticScenario(), state, Faction.Red, minute);

    private static EnemyDoctrineInput BuildInput(
        Scenario scenario,
        GameState state,
        Faction faction,
        int? minute = null)
    {
        var rules = new RulesStub();
        var observations = state.DeliveredReports
            .Where(r => r.SourceFaction == faction)
            .Select(r => EnemyObservation.FromReport(r, faction))
            .Where(o => o is not null)
            .Select(o => o!)
            .ToArray();

        return new EnemyDoctrineInput
        {
            Faction = faction,
            Minute = minute ?? state.Clock.Now,
            EndMinute = state.EndMinute,
            Units = state.Units.Values
                .Where(u => u.Faction == faction)
                .OrderBy(u => u.Id, StringComparer.Ordinal)
                .Select(u => EnemyUnitView.From(u, rules))
                .ToArray(),
            Zones = state.Zones.Values
                .OrderBy(z => z.Id, StringComparer.Ordinal)
                .Select(EnemyZoneView.From)
                .ToArray(),
            Observations = observations,
            Objectives = scenario.Objectives.Select(EnemyObjectiveView.From).ToArray()
        };
    }

    private static Scenario SyntheticScenario() => new()
    {
        Id = "enemy-doctrine-tests",
        Name = "Enemy Doctrine Tests",
        StartMinute = 360,
        EndMinute = 480,
        Seed = 1,
        HqZoneBlueId = "A",
        HqZoneRedId = "C",
        Zones = [],
        Units = [],
        Objectives =
        [
            new Objective { Type = ObjectiveType.HoldZone, Zone = "C", Weight = 1.0 }
        ]
    };

    private static OrderShape Shape(Order order) => new(
        order.Id,
        order.ToUnitId,
        order.Intent,
        order.TargetZoneId,
        order.ForbiddenZoneId,
        order.Deadline,
        order.CreatedMinute,
        order.IssuedAt);

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "Content", "scenarios", "test_01.json");
            if (File.Exists(candidate))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate repository root containing Content/scenarios/test_01.json");
    }

    private sealed record OrderShape(
        string Id,
        string ToUnitId,
        OrderIntent Intent,
        string? TargetZoneId,
        string? ForbiddenZoneId,
        int? Deadline,
        int? CreatedMinute,
        int IssuedAt);

    private sealed class RulesStub : IGameRules
    {
        public bool IsCombatEffective(Unit unit) => unit.IsCombatEffective;
    }
}
