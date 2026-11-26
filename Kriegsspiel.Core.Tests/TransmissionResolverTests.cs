using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

public class TransmissionResolverTests
{
    [Fact]
    public void TransmitOrder_UsesCourierLegsForSentDeliverAndReturn()
    {
        var (state, friction) = Build(courierLeg: 7);
        var resolver = new TransmissionResolver();
        var order = new Order { Id = "o1", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A", CreatedMinute = 375 };

        var result = resolver.Transmit(order, state, friction, new Random(1));

        Assert.False(result.Lost);
        Assert.Equal(7, result.DelayMinutes);
        Assert.Equal(375, order.CreatedMinute);
        Assert.Equal(375, order.SentMinute);
        Assert.Equal(382, order.DeliverAt);

        var courier = Assert.Single(state.Couriers);
        Assert.Equal(375, courier.SentMinute);
        Assert.Equal(382, courier.DeliverAt);
        Assert.Equal(389, courier.ReturnAt);
        Assert.Equal(7, courier.TLeg);
        Assert.Equal(7, courier.TLegBack);
        Assert.Equal(CourierState.Delivering, courier.State);
        Assert.Equal(382, courier.ExpectedDeliveryMinute);
        Assert.Equal(389, courier.ExpectedReturnMinute);

        resolver.UpdateTo(state, 389, new Random(1));

        Assert.Equal(CourierState.Idle, courier.State);
        Assert.True(courier.DeliveryConfirmed);
    }

    [Fact]
    public void CourierLeg_IsAtLeastFiveMinutes()
    {
        var (state, friction) = Build(courierLeg: 2);
        var resolver = new TransmissionResolver();
        var order = new Order { Id = "o1", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };

        resolver.Transmit(order, state, friction, new Random(1));

        var courier = Assert.Single(state.Couriers);
        Assert.Equal(5, courier.TLeg);
        Assert.Equal(380, order.DeliverAt);
        Assert.Equal(385, courier.ReturnAt);
    }

    [Fact]
    public void Queue_PrioritizesQueryOverOrder_ThenFifo_AndUsesActualDispatchMinute()
    {
        var (state, friction) = Build(courierLeg: 7);
        var resolver = new TransmissionResolver();
        var busyOrder = new Order { Id = "o1", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };
        var secondOrder = new Order { Id = "o2", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };
        var thirdOrder = new Order { Id = "o3", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };

        resolver.Transmit(busyOrder, state, friction, new Random(1));
        Assert.Equal(389, Assert.Single(state.Couriers).ReturnAt);

        resolver.Transmit(secondOrder, state, friction, new Random(1));
        resolver.Transmit(thirdOrder, state, friction, new Random(1));
        Assert.Null(secondOrder.SentMinute);
        Assert.Null(thirdOrder.SentMinute);

        var queuedQuery = resolver.TransmitQuery("q1", "HQ", "U1", state, friction, new Random(1));
        Assert.Null(queuedQuery);

        var queue = resolver.Pool.GetQueue(state);
        Assert.Equal(new[] { "q1", "o2", "o3" }, queue.Select(m => m.MessageId).ToArray());
        Assert.Equal(CourierMessageKind.Query, queue[0].Kind);

        resolver.UpdateTo(state, 389, new Random(1));

        var courier = Assert.Single(state.Couriers);
        Assert.Equal("q1", courier.AssignedQueryId);
        Assert.Null(courier.AssignedOrderId);
        Assert.Equal(389, courier.SentMinute);
        Assert.Equal(396, courier.DeliverAt);
        Assert.Equal(403, courier.ReturnAt);
        Assert.Null(secondOrder.SentMinute);

        resolver.UpdateTo(state, 403, new Random(1));

        Assert.Equal("o2", courier.AssignedOrderId);
        Assert.Null(courier.AssignedQueryId);
        Assert.Equal(403, secondOrder.SentMinute);
        Assert.Equal(410, secondOrder.DeliverAt);
        Assert.Null(thirdOrder.SentMinute);
        Assert.Equal(new[] { "o3" }, resolver.Pool.GetQueue(state).Select(m => m.MessageId).ToArray());
    }

    [Fact]
    public void CourierLoss_MarksOrderFailedRejected_AndDoesNotDeliver()
    {
        var (state, friction) = Build(courierLeg: 7, courierLoss: 1.0);
        var resolver = new TransmissionResolver();
        var order = new Order { Id = "o1", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };

        var result = resolver.Transmit(order, state, friction, new Random(1));

        Assert.True(result.Lost);
        Assert.Equal(7, result.DelayMinutes);
        Assert.Equal(375, order.SentMinute);
        Assert.Null(order.DeliverAt);
        Assert.Equal("FailedRejected", order.Outcome);

        var courier = Assert.Single(state.Couriers);
        Assert.Equal(CourierState.Lost, courier.State);
        Assert.True(courier.LostOnOutbound);
        Assert.Null(courier.DeliverAt);
        Assert.Null(courier.ExpectedDeliveryMinute);
        Assert.Equal(449, courier.LossReturnAt);
        Assert.Equal(449, courier.ReplacementMinute);
        Assert.Contains(state.Clock.PendingKeys, k => k.Minute == 375);

        resolver.UpdateTo(state, 449, new Random(1));

        Assert.DoesNotContain(state.Couriers, c => c.State == CourierState.Lost);
        Assert.Contains(state.Couriers, c => c.State == CourierState.Idle);
    }

    [Fact]
    public void QueryReply_IsFormedAtDeliverAt_WithSection6Strength()
    {
        var (state, friction) = Build(courierLeg: 7, honesty: 3);
        var resolver = new TransmissionResolver();

        var dispatch = resolver.TransmitQuery("q1", "HQ", "U1", state, friction, new Random(1));

        Assert.NotNull(dispatch);
        Assert.False(dispatch!.OutboundLost);
        Assert.Equal(382, dispatch.DeliveryMinute);
        Assert.Equal(389, dispatch.ReturnMinute);

        resolver.UpdateTo(state, 382, new Random(1));

        var answered = Assert.Single(state.EventLog.OfType<QueryAnswered>());
        Assert.Equal(382, answered.Minute);
        var report = answered.Report;
        Assert.NotNull(report);
        Assert.Equal(ReportKind.QueryAnswer, report!.Kind);
        Assert.Equal(2, report.Confidence);
        Assert.Equal(382, report.EventMinute);
        Assert.Equal(389, report.DeliveryMinute);
        Assert.Equal(60, report.ReportedOwnStrength);
        Assert.Equal(40, report.ReportedEnemyStrength);
        Assert.Contains(state.InTransitReports, r => r.Id == report.Id);
        Assert.Contains(state.Clock.PendingKeys, k => k.Minute == 389 && k.Phase == EventPhase.ReportDeliver);
    }

    [Fact]
    public void QueryReplyLoss_ProducesSilenceAtExpectedReplyAt()
    {
        var (state, friction) = Build(courierLeg: 7, reportLoss: 1.0);
        var resolver = new TransmissionResolver();

        resolver.TransmitQuery("q1", "HQ", "U1", state, friction, new Random(1));
        resolver.UpdateTo(state, 382, new Random(1));

        Assert.Empty(state.EventLog.OfType<QueryAnswered>());
        Assert.Contains(state.EventLog, e => e is ReportLost lost && lost.Minute == 389);
        Assert.Contains(state.LostReports, r => r.Kind == ReportKind.QueryAnswer);
        Assert.DoesNotContain(state.Clock.PendingKeys, k => k.Minute == 389 && k.Phase == EventPhase.ReportDeliver);

        resolver.UpdateTo(state, 404, new Random(1));

        var silence = Assert.Single(state.EventLog.OfType<QuerySilence>());
        Assert.Equal(404, silence.Minute);
        Assert.Equal("U1", silence.TargetId);
    }

    [Fact]
    public void QueryCourierLoss_ProducesSilenceAtSentPlusTwiceLegPlus30()
    {
        var (state, friction) = Build(courierLeg: 7, courierLoss: 1.0);
        var resolver = new TransmissionResolver();

        var dispatch = resolver.TransmitQuery("q1", "HQ", "U1", state, friction, new Random(1));

        Assert.NotNull(dispatch);
        Assert.True(dispatch!.OutboundLost);
        var courier = Assert.Single(state.Couriers);
        Assert.Equal(CourierState.Lost, courier.State);
        Assert.Equal(449, courier.ReplacementMinute);

        resolver.UpdateTo(state, 419, new Random(1));

        var silence = Assert.Single(state.EventLog.OfType<QuerySilence>());
        Assert.Equal(419, silence.Minute);
        Assert.Empty(state.EventLog.OfType<QueryAnswered>());
    }

    [Fact]
    public void UnsentBeforeEndMinute_LeavesNullSentMinuteAndDeliverAt()
    {
        var (state, friction) = Build(courierLeg: 20, endMinute: 390);
        var resolver = new TransmissionResolver();
        var first = new Order { Id = "o1", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };
        var second = new Order { Id = "o2", ToUnitId = "U1", Intent = OrderIntent.Move, TargetZoneId = "A" };

        resolver.Transmit(first, state, friction, new Random(1));
        Assert.Equal(395, Assert.Single(state.Couriers).DeliverAt);

        resolver.Transmit(second, state, friction, new Random(1));
        Assert.Null(second.SentMinute);

        resolver.UpdateTo(state, 390, new Random(1));

        Assert.Null(second.SentMinute);
        Assert.Null(second.DeliverAt);
        Assert.Empty(resolver.Pool.GetQueue(state));
    }

    private static (GameState State, FrictionTable Friction) Build(
        int courierLeg = 7,
        int couriers = 1,
        double courierLoss = 0,
        double reportLoss = 0,
        int honesty = 3,
        int endMinute = 480,
        bool enemyPresent = true)
    {
        var zones = new Dictionary<string, Zone>
        {
            ["HQ"] = Zone("HQ", "HQ", ("A", courierLeg)),
            ["A"] = Zone("A", "A", ("HQ", courierLeg))
        };
        var units = new Dictionary<string, Unit>
        {
            ["HQ"] = Unit("HQ", "HQ", "HQ", Faction.Blue, UnitType.HQ, 20, 3),
            ["U1"] = Unit("U1", "U1", "A", Faction.Blue, UnitType.Infantry, 60, honesty)
        };
        if (enemyPresent)
            units["E1"] = Unit("E1", "E1", "A", Faction.Red, UnitType.Infantry, 40, 3);

        var state = new GameState
        {
            ScenarioId = "t55",
            HqZoneId = "HQ",
            Clock = new Clock(375),
            Zones = zones,
            Units = units,
            Knowledge = new PlayerKnowledge(),
            EndMinute = endMinute,
            Seed = 42
        };
        foreach (var unit in units.Values)
            zones[unit.LocationZoneId].PresentUnitIds.Add(unit.Id);

        var friction = new FrictionTable
        {
            Hq = new FrictionTable.HqParameters
            {
                Couriers = couriers,
                CourierLossBase = courierLoss,
                ReportLossBase = reportLoss
            }
        };
        return (state, friction);
    }

    private static Zone Zone(string id, string name, params (string To, int Minutes)[] links)
    {
        var zone = new Zone { Id = id, Name = name, Terrain = TerrainType.Open };
        foreach (var (to, minutes) in links)
        {
            zone.TravelMinutes[to] = minutes;
            zone.CourierMinutes[to] = minutes;
            zone.EdgeTypes[to] = EdgeType.Road;
        }
        return zone;
    }

    private static Unit Unit(string id, string name, string zone, Faction faction, UnitType type, int strength, int honesty) => new()
    {
        Id = id,
        Name = name,
        Type = type,
        Faction = faction,
        Strength = strength,
        InitialStrengthSnapshot = strength,
        Readiness = 80,
        Ammo = 100,
        Morale = 80,
        Fatigue = 0,
        LocationZoneId = zone,
        Traits = new CommanderTraits(1, 1, 1, honesty)
    };
}
