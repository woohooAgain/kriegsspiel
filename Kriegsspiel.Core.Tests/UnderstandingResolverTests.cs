using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

public class UnderstandingResolverTests
{
    [Fact]
    public void Probability_MatchesV04Formula()
    {
        var neutral = new CommanderTraits(0, 0, 0, 3);

        Assert.Equal(0.03, UnderstandingResolver.Probability(0, neutral), 6);
        Assert.Equal(0.73, UnderstandingResolver.Probability(0.70, neutral), 6);
        Assert.Equal(0.66, UnderstandingResolver.Probability(0.70, new CommanderTraits(1, 0, 0, 3)), 6);
        Assert.Equal(0.90, UnderstandingResolver.Probability(0.70, new CommanderTraits(0, 0, 2, 3)), 6);
        Assert.Equal(0.2025, UnderstandingResolver.Probability(0.15, new CommanderTraits(0, 0, 1, 3)), 6);
    }

    [Fact]
    public void Ambiguity_IsRecordedOnEffectiveOrder()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 3), target: null, deadline: null);

        _ = Resolve(state, order, new CountingRandom(0.99));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Equal(0.85, effective.AmbiguityScore, 6);
        Assert.Equal(AmbiguityScorer.Score(order), effective.AmbiguityScore, 6);
        Assert.Equal(OrderIntent.Move, effective.Intent);
        Assert.Equal("Executed", order.Outcome);
    }

    [Fact]
    public void Ambiguity_IsSnapshotOnEffectiveOrder_SourceOrderNotMutated()
    {
        var (state, order, _) = Scenario(
            new CommanderTraits(0, 0, 0, 3), target: null, deadline: 450, ambiguityScore: 0.42);

        _ = Resolve(state, order, new CountingRandom(0.0));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Equal(0.70, effective.AmbiguityScore, 6);
        Assert.Equal(AmbiguityScorer.Score(order), effective.AmbiguityScore, 6);
        Assert.Equal(0.42, order.AmbiguityScore, 6);
    }

    [Fact]
    public void Resolve_LeavesSourceOrderStructureIntact_OnlyOutcomeChanges()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 2), target: "B", deadline: null);
        var intent = order.Intent;
        var target = order.TargetZoneId;
        var deadline = order.Deadline;
        var forbidden = order.ForbiddenZoneId;

        _ = Resolve(state, order, new CountingRandom(0.0));

        Assert.Equal(intent, order.Intent);
        Assert.Equal(target, order.TargetZoneId);
        Assert.Equal(deadline, order.Deadline);
        Assert.Equal(forbidden, order.ForbiddenZoneId);
        Assert.Equal("Distorted", order.Outcome);
    }

    [Fact]
    public void ForbiddenConflict_StartEqualsTarget_IsNotConflict()
    {
        var (state, order, unit) = Scenario(
            new CommanderTraits(0, 0, 2, 3), intent: OrderIntent.Hold,
            target: "B", deadline: 450, forbidden: "C", startZone: "B");

        var reports = Resolve(state, order, new CountingRandom(0.99));

        Assert.DoesNotContain(reports, report => report.Kind == ReportKind.Impossible);
        Assert.NotNull(unit.EffectiveOrder);
        Assert.Equal("B", state.EffectiveOrders[order.Id].TargetZoneId);
        Assert.Equal("Executed", order.Outcome);
    }

    [Fact]
    public void ForbiddenConflict_PedantryAtLeastInit_SendsImpossible()
    {
        var (state, order, unit) = Scenario(
            new CommanderTraits(0, 0, 2, 3), target: "B", deadline: 450, forbidden: "B");

        var reports = Resolve(state, order, new CountingRandom(0.99));

        Assert.Single(reports, report => report.Kind == ReportKind.Impossible);
        Assert.Null(unit.EffectiveOrder);
        Assert.Equal(Posture.Defend, unit.Posture);
        Assert.Equal("FailedRejected", order.Outcome);
        Assert.DoesNotContain(order.Id, state.EffectiveOrders.Keys);
        Assert.All(reports, report => Assert.Equal(100, report.ReportedOwnStrength));
        Assert.All(reports, report => Assert.Equal(0, report.ReportedEnemyStrength));
    }

    [Fact]
    public void ForbiddenConflict_InitiativeDominant_DropsForbidden()
    {
        var (state, order, _) = Scenario(
            new CommanderTraits(2, 0, 0, 3), target: "B", deadline: 450, forbidden: "B");

        _ = Resolve(state, order, new CountingRandom(0.99));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Null(effective.ForbiddenZoneId);
        Assert.Equal("B", effective.TargetZoneId);
        Assert.Equal("Executed", order.Outcome);
    }

    [Fact]
    public void Distortion_PedantryAtLeastTwo_SendsClarification()
    {
        var (state, order, unit) = Scenario(
            new CommanderTraits(0, 0, 2, 3), target: "B", deadline: null);

        var reports = Resolve(state, order, new CountingRandom(0.0));

        Assert.Single(reports, report => report.Kind == ReportKind.Request);
        Assert.Null(unit.EffectiveOrder);
        Assert.Equal(Posture.Defend, unit.Posture);
        Assert.Equal("FailedRejected", order.Outcome);
        Assert.All(reports, report => Assert.Equal(100, report.ReportedOwnStrength));
        Assert.All(reports, report => Assert.Equal(0, report.ReportedEnemyStrength));
    }

    [Fact]
    public void Distortion_MissingTarget_SelectsAdjacentZone()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 3), target: null, deadline: null);

        var reports = Resolve(state, order, new CountingRandom(0.0));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Equal("B", effective.TargetZoneId);
        Assert.Equal(Misinterpretation.ShiftZone, effective.Misinterpretation);
        Assert.Equal("Distorted", order.Outcome);
        var status = Assert.Single(reports, report => report.Kind == ReportKind.Status);
        Assert.Equal(100, status.ReportedOwnStrength);
        Assert.Equal("A", status.ObservedZoneId);
    }

    [Fact]
    public void Distortion_WithTarget_SwapsMoveAndHold()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 3), target: "B", deadline: null);

        var reports = Resolve(state, order, new CountingRandom(0.0));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Equal(OrderIntent.Hold, effective.Intent);
        Assert.Equal("B", effective.TargetZoneId);
        Assert.Equal(Misinterpretation.ChangeIntent, effective.Misinterpretation);
        Assert.Equal("Distorted", order.Outcome);
        Assert.Single(reports, report => report.Kind == ReportKind.Status);
    }

    [Fact]
    public void ZeroAmbiguity_NeverDistorts()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 3), target: "B", deadline: 450);

        var reports = Resolve(state, order, new CountingRandom(0.0));

        var effective = state.EffectiveOrders[order.Id];
        Assert.Equal(OrderIntent.Move, effective.Intent);
        Assert.Equal(Misinterpretation.None, effective.Misinterpretation);
        Assert.Equal("Executed", order.Outcome);
        Assert.Empty(reports);
    }

    [Fact]
    public void Resolve_UsesExactlyOneRollPerOrder()
    {
        var (state, order, _) = Scenario(new CommanderTraits(0, 0, 0, 3), target: "B", deadline: null);
        var rng = new CountingRandom(0.99);

        _ = Resolve(state, order, rng);

        Assert.Equal(1, rng.Calls);
    }

    [Fact]
    public void DeadlineExpired_PedantryTwoAndLowInit_SendsImpossible()
    {
        var (state, order, unit) = Scenario(
            new CommanderTraits(1, 0, 2, 3), target: "B", deadline: 375);

        var reports = Resolve(state, order, new CountingRandom(0.99), minute: 380);

        Assert.Single(reports, report => report.Kind == ReportKind.Impossible);
        Assert.Null(unit.EffectiveOrder);
        Assert.Equal(Posture.Defend, unit.Posture);
        Assert.Equal("FailedRejected", order.Outcome);
    }

    [Fact]
    public void PendingOrder_OnEdge_IsOverwrittenByNewOrderAndPrepared()
    {
        var (state, order, unit) = Scenario(
            new CommanderTraits(0, 0, 0, 3), target: "B", deadline: 450, onEdge: true);

        _ = Resolve(state, order, new CountingRandom(0.99));
        Assert.Equal(order.Id, unit.PendingOrder?.Id);
        Assert.True(state.EffectiveOrders.ContainsKey(order.Id));

        var second = new Order
        {
            ToUnitId = unit.Id,
            Intent = OrderIntent.Move,
            TargetZoneId = "C",
            NotLaterThan = 450,
            IssuedAt = 360,
            DeliveredMinute = 381
        };
        state.Orders.Add(second);

        _ = Resolve(state, second, new CountingRandom(0.99), minute: 381);

        Assert.Equal(second.Id, unit.PendingOrder?.Id);
        Assert.Equal(second.Id, unit.EffectiveOrder?.SourceOrderId);
        Assert.True(state.EffectiveOrders.ContainsKey(order.Id));
        Assert.True(state.EffectiveOrders.ContainsKey(second.Id));
    }

    [Fact]
    public void Reports_CarryUnitAwareStrengthFields()
    {
        var enemy = new Unit
        {
            Id = "E1",
            Name = "E1",
            Faction = Faction.Red,
            LocationZoneId = "A",
            Strength = 40,
            InitialStrengthSnapshot = 40,
            Traits = new CommanderTraits(0, 0, 0, 3)
        };
        var (state, order, _) = Scenario(
            new CommanderTraits(0, 0, 0, 2), target: "B", deadline: null, enemy: enemy);

        var reports = Resolve(state, order, new CountingRandom(0.0));

        var status = Assert.Single(reports, report => report.Kind == ReportKind.Status);
        Assert.Equal(112, status.ReportedOwnStrength);
        Assert.Equal(35, status.ReportedEnemyStrength);
        Assert.Equal("A", status.ObservedZoneId);
    }

    private static List<Report> Resolve(GameState state, Order order, Random rng, int minute = 380) =>
        new UnderstandingResolver()
            .Resolve(new OrderDelivered(minute, order.Id), state, new FrictionTable(), rng)
            .ToList();

    private static (GameState State, Order Order, Unit Unit) Scenario(
        CommanderTraits traits,
        OrderIntent intent = OrderIntent.Move,
        string? target = "B",
        int? deadline = 450,
        string? forbidden = null,
        bool onEdge = false,
        Unit? enemy = null,
        string startZone = "A",
        double ambiguityScore = 0)
    {
        var unit = new Unit
        {
            Id = "U1",
            Name = "U1",
            Traits = traits,
            LocationZoneId = startZone,
            Faction = Faction.Blue,
            Strength = 100,
            InitialStrengthSnapshot = 100,
            Readiness = 80,
            Ammo = 10
        };
        var state = new GameState
        {
            ScenarioId = "t",
            HqZoneBlueId = "A",
            HqZoneRedId = "A",
            Clock = new Clock(360),
            Zones = new Dictionary<string, Zone>
            {
                ["A"] = Zone("A", ("B", 30), ("C", 30)),
                ["B"] = Zone("B", ("A", 30), ("D", 20)),
                ["C"] = Zone("C", ("A", 30), ("D", 25)),
                ["D"] = Zone("D", ("B", 20), ("C", 25))
            },
            Units = new Dictionary<string, Unit> { [unit.Id] = unit },
            Knowledge = new PlayerKnowledge()
        };
        state.Zones[startZone].PresentUnitIds.Add(unit.Id);
        if (enemy is not null)
        {
            state.Units[enemy.Id] = enemy;
            state.Zones[enemy.LocationZoneId].PresentUnitIds.Add(enemy.Id);
        }

        if (onEdge)
        {
            unit.IsOnEdge = true;
            unit.EdgeFromZoneId = "A";
            unit.EdgeToZoneId = "B";
            unit.RemainingMinutes = 10;
        }

        var order = new Order
        {
            ToUnitId = unit.Id,
            Intent = intent,
            TargetZoneId = target,
            NotLaterThan = deadline,
            ForbiddenZoneId = forbidden,
            IssuedAt = 360,
            DeliveredMinute = 380,
            AmbiguityScore = ambiguityScore
        };
        state.Orders.Add(order);
        return (state, order, unit);
    }

    private static Zone Zone(string id, params (string ZoneId, int Minutes)[] edges)
    {
        var zone = new Zone { Id = id, Name = id };
        foreach (var (zoneId, minutes) in edges)
        {
            zone.TravelMinutes[zoneId] = minutes;
            zone.CourierMinutes[zoneId] = minutes;
        }
        return zone;
    }

    private sealed class CountingRandom(double value) : Random
    {
        public int Calls { get; private set; }

        public override double NextDouble()
        {
            Calls++;
            return value;
        }
    }
}
