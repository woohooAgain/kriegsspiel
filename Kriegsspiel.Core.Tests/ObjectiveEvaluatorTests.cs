using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Assessment;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

namespace Kriegsspiel.Core.Tests;

public class ObjectiveEvaluatorTests
{
    [Fact]
    public void ControlStates_FollowCombatEffectiveness()
    {
        var objective = new Objective
        {
            Type = ObjectiveType.HoldZone,
            Zone = "A",
            Weight = 1
        };
        var scenario = ScenarioWith([objective]);
        var friendly = Unit("U1", Faction.Blue, "A", 100);
        var enemy = Unit("ENEMY_1", Faction.Red, "A", 10);
        var state = NewState(scenario, [Zone("A")], [friendly, enemy]);
        var evaluator = new ObjectiveEvaluator();

        var achieved = evaluator.EvaluateObjective(objective, state, scenario);
        Assert.Equal(ControlState.Achieved, achieved.Checks[0].Control);
        Assert.Equal(1.0, achieved.Fraction, 6);

        enemy.Strength = 100;
        var contested = evaluator.EvaluateObjective(objective, state, scenario);
        Assert.Equal(ControlState.Contested, contested.Checks[0].Control);
        Assert.Equal(0.5, contested.Fraction, 6);

        friendly.Strength = 10;
        var failed = evaluator.EvaluateObjective(objective, state, scenario);
        Assert.Equal(ControlState.Failed, failed.Checks[0].Control);
        Assert.Equal(0.0, failed.Fraction, 6);
    }

    [Fact]
    public void Score_IsWeightedSumOfStateScores_AndUsesWinThreshold()
    {
        var holdA = new Objective
        {
            Type = ObjectiveType.HoldZone,
            Zone = "A",
            Weight = 0.6
        };
        var holdB = new Objective
        {
            Type = ObjectiveType.HoldZone,
            Zone = "B",
            Weight = 0.4
        };
        var scenario = ScenarioWith([holdA, holdB], 0.7);
        var state = NewState(
            scenario,
            [Zone("A"), Zone("B")],
            [
                Unit("U1", Faction.Blue, "A", 100),
                Unit("ENEMY_1", Faction.Red, "B", 100)
            ]);

        var result = new ObjectiveEvaluator().Evaluate(scenario, state);
        Assert.Equal(0.6, result.Score, 6);
        Assert.Equal(0.7, result.WinThreshold, 6);
        Assert.False(result.IsVictory);

        var lenient = ScenarioWith([holdA, holdB], 0.5);
        Assert.True(new ObjectiveEvaluator().Evaluate(lenient, state).IsVictory);
    }

    [Fact]
    public void ContestedState_CountsHalfScore()
    {
        var objective = new Objective
        {
            Type = ObjectiveType.HoldZone,
            Zone = "A",
            Weight = 1
        };
        var scenario = ScenarioWith([objective], 0.5);
        var state = NewState(
            scenario,
            [Zone("A")],
            [
                Unit("U1", Faction.Blue, "A", 100),
                Unit("ENEMY_1", Faction.Red, "A", 100)
            ]);

        var result = new ObjectiveEvaluator().Evaluate(scenario, state);
        Assert.Equal(0.5, result.Score, 6);
        Assert.True(result.IsVictory);
    }

    [Fact]
    public void ObjectiveType_IsExactlyHoldZone()
    {
        Assert.Equal(new[] { "HoldZone" }, Enum.GetNames<ObjectiveType>());
    }

    [Fact]
    public void ObjectiveWithoutZone_IsFailedAndContributesZero()
    {
        var objective = new Objective
        {
            Type = ObjectiveType.HoldZone,
            Weight = 1
        };
        var scenario = ScenarioWith([objective], 0.7);
        var state = NewState(scenario, [Zone("A")], [Unit("U1", Faction.Blue, "A", 100)]);

        var evaluation = new ObjectiveEvaluator().EvaluateObjective(objective, state, scenario);
        Assert.Equal(ControlState.Failed, evaluation.Checks[0].Control);
        Assert.Equal(0.0, evaluation.Fraction, 6);

        var result = new ObjectiveEvaluator().Evaluate(scenario, state);
        Assert.Equal(0.0, result.Score, 6);
        Assert.False(result.IsVictory);
    }

    [Fact]
    public void Metrics_ExposeExactlyThreeV04Metrics()
    {
        var scenario = ScenarioWith(
            [new Objective { Type = ObjectiveType.HoldZone, Zone = "A", Weight = 1 }]);
        var state = NewState(scenario, [Zone("A")], [Unit("U1", Faction.Blue, "A", 100)]);

        var executed = new Order
        {
            Id = "O1",
            ToUnitId = "U1",
            Intent = OrderIntent.Hold,
            TargetZoneId = "A",
            Deadline = 480,
            CreatedMinute = 360,
            SentMinute = 362,
            DeliverAt = 380,
            Outcome = "Executed",
            AmbiguityScore = 0.9
        };
        var failed = new Order
        {
            Id = "O2",
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            CreatedMinute = 360,
            Outcome = "FailedRejected"
        };
        var distorted = new Order
        {
            Id = "O3",
            ToUnitId = "U1",
            Intent = OrderIntent.Hold,
            TargetZoneId = "A",
            Deadline = 480,
            CreatedMinute = 360,
            SentMinute = 365,
            DeliverAt = 390,
            Outcome = "Distorted"
        };
        var alias = new Order
        {
            Id = "O4",
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            CreatedMinute = 360,
            Outcome = "Failed/Rejected"
        };
        state.Orders.AddRange([executed, failed, distorted, alias]);

        var metrics = new MetricCalculator(scenario).Calculate(state);

        Assert.Equal(3, typeof(MetricSnapshot).GetProperties().Length);

        Assert.Equal(25.0, metrics.OrderDelay.AverageMinutes, 6);
        Assert.Equal(2, metrics.OrderDelay.DeliveredOrders);

        Assert.Equal(4, metrics.Ambiguity.TotalOrders);
        Assert.Equal(2, metrics.Ambiguity.AmbiguousOrders);
        Assert.Equal(0.5, metrics.Ambiguity.Share, 6);

        Assert.Equal(4, metrics.Failures.TotalOrders);
        Assert.Equal(2, metrics.Failures.AmbiguousOrders);
        Assert.Equal(0.5, metrics.Failures.Share, 6);

        Assert.Equal(0.9, executed.AmbiguityScore, 6);
        Assert.Empty(state.EffectiveOrders);
    }

    [Fact]
    public void AfterActionReport_CapturesOrderAndEffectiveFields()
    {
        var scenario = ScenarioWith(
            [new Objective { Type = ObjectiveType.HoldZone, Zone = "A", Weight = 1 }]);
        var state = NewState(
            scenario,
            [Zone("A")],
            [Unit("U1", Faction.Blue, "A", 100)]);
        state.Knowledge.GetOrCreate("A").Confidence = 2;

        var sent = new Order
        {
            Id = "O1",
            ToUnitId = "U1",
            Intent = OrderIntent.Hold,
            TargetZoneId = "A",
            Deadline = 480,
            CreatedMinute = 360,
            SentMinute = 362,
            DeliverAt = 380,
            Outcome = "Executed"
        };
        var lost = new Order
        {
            Id = "O2",
            ToUnitId = "U1",
            Intent = OrderIntent.Move,
            CreatedMinute = 365,
            Outcome = "FailedRejected"
        };
        state.Orders.AddRange([sent, lost]);

        var effective = EffectiveOrder.From(sent);
        effective.Intent = OrderIntent.Hold;
        state.EffectiveOrders[effective.Id] = effective;

        var knowledgeZones = state.Knowledge.Zones.Count;
        var report = AfterActionReport.Build(scenario, state);

        Assert.Equal(2, report.Orders.Count);
        Assert.NotNull(report.Orders.Single(o => o.Id == "O1").SentMinute);
        Assert.Equal(362, report.Orders.Single(o => o.Id == "O1").SentMinute);
        Assert.Equal(380, report.Orders.Single(o => o.Id == "O1").DeliverAt);
        Assert.Equal("Executed", report.Orders.Single(o => o.Id == "O1").Outcome);
        Assert.Null(report.Orders.Single(o => o.Id == "O2").SentMinute);
        Assert.Null(report.Orders.Single(o => o.Id == "O2").DeliverAt);
        Assert.Equal("FailedRejected", report.Orders.Single(o => o.Id == "O2").Outcome);

        var recorded = report.EffectiveOrders.Values.Single(e => e.SourceOrderId == "O1");
        Assert.Equal(OrderIntent.Hold, recorded.Intent);

        Assert.Equal(report.Objectives.Score, report.Score, 6);
        Assert.Equal(report.Objectives.IsVictory, report.IsVictory);
        Assert.Same(report.Metrics, report.StaffWork);
        Assert.Equal(480, report.EndMinute);
        Assert.Equal(knowledgeZones, state.Knowledge.Zones.Count);
    }

    [Fact]
    public void Ambiguity_UsesScorerForOriginalOrders_NotCachedScore()
    {
        var scenario = ScenarioWith(
            [new Objective { Type = ObjectiveType.HoldZone, Zone = "A", Weight = 1 }]);
        var state = NewState(scenario, [Zone("A")], [Unit("U1", Faction.Blue, "A", 100)]);

        var cachedButClear = new Order
        {
            Id = "O1",
            ToUnitId = "U1",
            Intent = OrderIntent.Hold,
            TargetZoneId = "A",
            Deadline = 480,
            AmbiguityScore = 0.9
        };
        var ambiguousWithoutEffective = new Order
        {
            Id = "O2",
            ToUnitId = "U1",
            Intent = OrderIntent.Move
        };
        state.Orders.AddRange([cachedButClear, ambiguousWithoutEffective]);

        var metrics = new MetricCalculator(scenario).Calculate(state);

        Assert.Equal(0, AmbiguityScorer.Score(cachedButClear), 6);
        Assert.True(AmbiguityScorer.Score(ambiguousWithoutEffective) > 0);
        Assert.Equal(2, metrics.Ambiguity.TotalOrders);
        Assert.Equal(1, metrics.Ambiguity.AmbiguousOrders);
        Assert.Equal(0.5, metrics.Ambiguity.Share, 6);
        Assert.Empty(state.EffectiveOrders);
    }

    private static Scenario ScenarioWith(
        IEnumerable<Objective> objectives,
        double winThreshold = 0.7) => new()
    {
        Id = "s",
        Name = "s",
        StartMinute = 360,
        EndMinute = 480,
        Seed = 42,
        WinThreshold = winThreshold,
        Objectives = objectives.ToList()
    };

    private static GameState NewState(Scenario scenario, Zone[] zones, Unit[] units)
    {
        var state = new GameState
        {
            ScenarioId = scenario.Id,
            Clock = new Clock(scenario.StartMinute),
            Zones = zones.ToDictionary(z => z.Id),
            Units = units.ToDictionary(u => u.Id),
            Knowledge = new PlayerKnowledge(),
            EndMinute = scenario.EndMinute
        };
        foreach (var zone in zones)
        {
            foreach (var unit in units.Where(u => u.LocationZoneId == zone.Id))
                zone.PresentUnitIds.Add(unit.Id);
        }
        return state;
    }

    private static Zone Zone(string id) => new()
    {
        Id = id,
        Name = id,
        Terrain = TerrainType.Open
    };

    private static Unit Unit(
        string id,
        Faction faction,
        string zoneId,
        int strength,
        int snapshot = 100) => new()
    {
        Id = id,
        Name = id,
        Faction = faction,
        LocationZoneId = zoneId,
        Strength = strength,
        InitialStrengthSnapshot = snapshot,
        Readiness = 80,
        Ammo = 10,
        Traits = new CommanderTraits(1, 1, 1, 1)
    };
}
