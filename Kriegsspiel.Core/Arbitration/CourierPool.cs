using System.Globalization;
using System.Runtime.CompilerServices;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Arbitration;

public enum CourierMessageKind
{
    Order = 0,
    Query = 1
}

public sealed record CourierDispatchResult(
    int DispatchMinute,
    int DeliveryMinute,
    int ReturnMinute,
    bool OutboundLost,
    bool ReturnLost,
    bool DeliveryConfirmed,
    string CourierId);

public sealed class CourierPool
{
    private sealed class QueuedMessage
    {
        public required CourierMessageKind Kind { get; init; }
        public required string MessageId { get; init; }
        public required Faction Side { get; init; }
        public string? FromUnitId { get; init; }
        public string? ToUnitId { get; init; }
        public required int CreatedMinute { get; init; }
        public required long Sequence { get; init; }
        public required double CourierLossChance { get; init; }
        public required double ReportLossChance { get; init; }
        public required int FallbackLeg { get; init; }
        public required int FallbackLegBack { get; init; }
        public int? LegOverride { get; init; }
        public int? LegBackOverride { get; init; }
        public required IReportFactory Reports { get; init; }
        public Order? Order { get; init; }

        public bool LostAtSend { get; set; }
        public int TLeg { get; set; }
        public int TLegBack { get; set; }
        public int DeliverAt { get; set; }
        public int ReturnAt { get; set; }
        public int LossReturnAt { get; set; }
        public int? SilenceAt { get; set; }
        public bool SilenceEmitted { get; set; }
        public bool ReplyProcessed { get; set; }
        public string? ReplyReportId { get; set; }
    }

    private sealed class PoolState
    {
        public long Sequence;
        public readonly List<QueuedMessage> Queue = new();
        public readonly List<QueuedMessage> Active = new();
        public readonly HashSet<string> ReturnedOrLostApplied = new(StringComparer.Ordinal);
    }

    private readonly ConditionalWeakTable<GameState, PoolState> _states = new();
    private readonly IReportFactory? _reports;
    private readonly Random _fallbackRandom = new(0);

    public CourierPool()
    {
    }

    public CourierPool(IReportFactory reports)
    {
        _reports = reports ?? throw new ArgumentNullException(nameof(reports));
    }

    public TransmissionResult TransmitOrder(Order order, GameState state, FrictionTable friction, Random rng)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(friction);
        ArgumentNullException.ThrowIfNull(rng);

        int now = state.Clock.Now;
        if (state.EndMinute is int endMinute && now >= endMinute)
        {
            order.SentMinute = null;
            order.DeliverAt = null;
            return new TransmissionResult(1, false);
        }

        EnsureCouriers(state, friction);
        UpdateTo(state, now, rng);

        var queued = NewMessage(order, state, friction, now);
        Enqueue(state, queued);

        var dispatched = TryDispatchAvailable(state, rng, now);
        var sent = dispatched.FirstOrDefault(d => d.MessageId == order.Id);
        if (sent is null)
        {
            int dispatchAt = EstimateDispatchMinute(state, queued, now);
            int arrival = dispatchAt + ComputeLeg(state, queued);
            return new TransmissionResult(Math.Max(1, arrival - now), false);
        }

        return new TransmissionResult(Math.Max(1, sent.DeliveryMinute - now), sent.OutboundLost);
    }

    public CourierDispatchResult? TransmitQuery(
        string queryId,
        string requesterId,
        string targetId,
        GameState state,
        FrictionTable friction,
        Random rng,
        int? outboundTimeOverride = null,
        int? returnTimeOverride = null,
        double? outboundLossChance = null,
        double? returnLossChance = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(queryId);
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(friction);
        ArgumentNullException.ThrowIfNull(rng);

        int now = state.Clock.Now;
        if (state.EndMinute is int endMinute && now >= endMinute)
            return null;

        EnsureCouriers(state, friction);
        UpdateTo(state, now, rng);

        var side = ResolveSide(state, targetId);
        var queued = new QueuedMessage
        {
            Kind = CourierMessageKind.Query,
            MessageId = queryId,
            Side = side,
            FromUnitId = requesterId,
            ToUnitId = targetId,
            CreatedMinute = now,
            Sequence = NextSequence(state),
            CourierLossChance = Clamp01(outboundLossChance ?? state.OwnCourierLossProbability(side) ?? friction.Hq.CourierLossBase),
            ReportLossChance = Clamp01(returnLossChance ?? state.OwnReportLossProbability(side) ?? friction.Hq.ReportLossBase),
            FallbackLeg = Math.Max(1, friction.Hq.DefaultDeliveryTimeMinutes),
            FallbackLegBack = Math.Max(1, friction.Hq.DefaultReturnTimeMinutes),
            LegOverride = outboundTimeOverride,
            LegBackOverride = returnTimeOverride,
            Reports = _reports ?? new ReportFactory(friction)
        };

        Enqueue(state, queued);
        state.Clock.Schedule(new QuerySent(now, requesterId, targetId), now);
        var dispatches = TryDispatchAvailable(state, rng, now);
        var sent = dispatches.FirstOrDefault(d => d.MessageId == queryId);
        return sent is null ? null : ToPublicResult(sent);
    }

    public void UpdateTo(GameState state, int minute) => UpdateTo(state, minute, null);

    public void UpdateTo(GameState state, int minute, Random? rng)
    {
        ArgumentNullException.ThrowIfNull(state);
        var poolState = _states.GetValue(state, _ => new PoolState());

        foreach (var courier in state.Couriers.ToList())
        {
            if (courier.State == CourierState.Delivering &&
                (courier.DeliverAt ?? courier.ExpectedDeliveryMinute) is int deliveryAt &&
                deliveryAt <= minute)
            {
                courier.State = CourierState.Returning;
            }

            if (courier.State == CourierState.Returning &&
                (courier.ReturnAt ?? courier.ExpectedReturnMinute) is int returnAt &&
                returnAt <= minute)
            {
                courier.State = CourierState.Returned;
                courier.DeliveryConfirmed = true;
            }

            if (courier.State == CourierState.Lost &&
                courier.ReplacementMinute is int replacementAt &&
                replacementAt <= minute &&
                poolState.ReturnedOrLostApplied.Add(courier.Id + ":replaced@" + replacementAt))
            {
                state.Couriers.Remove(courier);
                state.Couriers.Add(CreateIdleCourier(courier.Id, courier.Faction));
            }
        }

        ProcessQueries(state, poolState, minute, rng ?? _fallbackRandom);
        ExpireUnsent(state, poolState, minute);

        if (rng is not null)
            TryDispatchAvailable(state, rng, minute);
    }

    public IReadOnlyList<QueuedMessageSnapshot> GetQueue(GameState state)
    {
        if (!_states.TryGetValue(state, out var poolState))
            return Array.Empty<QueuedMessageSnapshot>();
        return Ordered(poolState.Queue)
            .Select(m => new QueuedMessageSnapshot(m.Kind, m.MessageId, m.CreatedMinute, m.TLeg, m.TLeg))
            .ToList();
    }

    public void EnsureCouriers(GameState state, FrictionTable friction)
    {
        EnsureSideCouriers(state, Faction.Blue, friction);
        if (state.CourierPoolRedCount is not null || state.Couriers.Any(c => c.Faction == Faction.Red))
            EnsureSideCouriers(state, Faction.Red, friction);
    }

    private static void EnsureSideCouriers(GameState state, Faction side, FrictionTable friction)
    {
        if (state.Couriers.Any(c => c.Faction == side))
            return;
        int count = state.OwnCourierCount(side) ?? Math.Max(1, friction.Hq.Couriers);
        var prefix = side == Faction.Red ? "R" : "B";
        for (int i = 0; i < count; i++)
            state.Couriers.Add(CreateIdleCourier(prefix + (i + 1).ToString("D2", CultureInfo.InvariantCulture), side));
    }

    private QueuedMessage NewMessage(Order order, GameState state, FrictionTable friction, int now) => new()
    {
        Kind = CourierMessageKind.Order,
        MessageId = order.Id,
        Side = ResolveSide(state, order.ToUnitId),
        FromUnitId = order.ToUnitId,
        ToUnitId = order.ToUnitId,
        CreatedMinute = order.CreatedMinute ?? now,
        Sequence = NextSequence(state),
        CourierLossChance = Clamp01(state.OwnCourierLossProbability(ResolveSide(state, order.ToUnitId)) ?? friction.Hq.CourierLossBase),
        ReportLossChance = Clamp01(state.OwnReportLossProbability(ResolveSide(state, order.ToUnitId)) ?? friction.Hq.ReportLossBase),
        FallbackLeg = Math.Max(1, friction.Hq.DefaultDeliveryTimeMinutes),
        FallbackLegBack = Math.Max(1, friction.Hq.DefaultReturnTimeMinutes),
        Reports = _reports ?? new ReportFactory(friction),
        Order = order
    };

    private void Enqueue(GameState state, QueuedMessage message)
    {
        var poolState = _states.GetValue(state, _ => new PoolState());
        message.TLeg = ComputeLeg(state, message);
        message.TLegBack = ComputeLegBack(state, message);
        poolState.Queue.Add(message);
    }

    private long NextSequence(GameState state)
    {
        var poolState = _states.GetValue(state, _ => new PoolState());
        return ++poolState.Sequence;
    }

    private static IOrderedEnumerable<QueuedMessage> Ordered(IEnumerable<QueuedMessage> messages) =>
        messages
            .OrderBy(m => m.Kind == CourierMessageKind.Query ? 0 : 1)
            .ThenBy(m => m.CreatedMinute)
            .ThenBy(m => m.Sequence);

    private static IOrderedEnumerable<QueuedMessage> OrderedForSide(IEnumerable<QueuedMessage> messages, Faction side) =>
        Ordered(messages.Where(m => m.Side == side));

    private List<InternalDispatch> TryDispatchAvailable(GameState state, Random rng, int now)
    {
        var poolState = _states.GetValue(state, _ => new PoolState());
        var dispatched = new List<InternalDispatch>();
        foreach (var side in new[] { Faction.Blue, Faction.Red })
        {
            while (true)
            {
                var courier = state.Couriers.FirstOrDefault(c => c.Faction == side && (c.IsAvailable || c.State == CourierState.Returned));
                if (courier is null) break;
                if (courier.State == CourierState.Returned)
                    MakeIdle(courier);
                var next = OrderedForSide(poolState.Queue, side).FirstOrDefault();
                if (next is null) break;
                poolState.Queue.Remove(next);
                dispatched.Add(DispatchMessage(state, poolState, courier, next, rng, now));
            }
        }
        return dispatched;
    }

    private InternalDispatch DispatchMessage(
        GameState state,
        PoolState poolState,
        Courier courier,
        QueuedMessage message,
        Random rng,
        int dispatchMinute)
    {
        int tLeg = ComputeLeg(state, message);
        int tLegBack = ComputeLegBack(state, message);
        int deliverAt = dispatchMinute + tLeg;
        int returnAt = dispatchMinute + tLeg * 2;

        message.TLeg = tLeg;
        message.TLegBack = tLegBack;
        message.DeliverAt = deliverAt;
        message.ReturnAt = returnAt;

        bool lost = Roll(rng, message.CourierLossChance);
        message.LostAtSend = lost;
        message.SilenceAt = lost && message.Kind == CourierMessageKind.Query
            ? dispatchMinute + tLeg * 2 + 30
            : null;

        courier.AssignedOrderId = message.Kind == CourierMessageKind.Order ? message.MessageId : null;
        courier.AssignedQueryId = message.Kind == CourierMessageKind.Query ? message.MessageId : null;
        courier.SentMinute = dispatchMinute;
        courier.TLeg = tLeg;
        courier.TLegBack = tLegBack;
        courier.OutboundDepartureMinute = dispatchMinute;
        courier.OutboundDeliveryTime = tLeg;
        courier.ReturnTime = tLeg;
        courier.DeliveryConfirmed = false;
        courier.LostOnReturn = false;

        if (message.Order is not null)
        {
            message.Order.SentMinute = dispatchMinute;
            if (lost) message.Order.Outcome = "FailedRejected";
        }

        if (lost)
        {
            int replacementAt = dispatchMinute + tLeg * 2 + 60;
            message.LossReturnAt = replacementAt;
            courier.State = CourierState.Lost;
            courier.DeliverAt = null;
            courier.ReturnAt = null;
            courier.LossReturnAt = replacementAt;
            courier.ExpectedDeliveryMinute = null;
            courier.ExpectedReturnMinute = null;
            courier.ReplacementMinute = replacementAt;
            courier.LostOnOutbound = true;
            if (!state.EventLog.OfType<CourierLost>().Any(e => e.Minute == dispatchMinute && e.CourierId == courier.Id && e.Leg == "Outbound"))
                state.Clock.Schedule(new CourierLost(dispatchMinute, courier.Id, "Outbound"), dispatchMinute);
            if (message.Order is not null) message.Order.DeliverAt = null;
        }
        else
        {
            courier.State = CourierState.Delivering;
            courier.DeliverAt = deliverAt;
            courier.ReturnAt = returnAt;
            courier.LossReturnAt = 0;
            courier.ExpectedDeliveryMinute = deliverAt;
            courier.ExpectedReturnMinute = returnAt;
            courier.ReplacementMinute = null;
            courier.LostOnOutbound = false;
            state.Clock.Schedule(new CourierReturned(returnAt, courier.Id), returnAt);
            if (message.Order is not null) message.Order.DeliverAt = deliverAt;
        }

        poolState.Active.Add(message);

        return new InternalDispatch(
            message.MessageId,
            message.Kind,
            courier.Id,
            dispatchMinute,
            deliverAt,
            lost ? message.LossReturnAt : returnAt,
            lost,
            false);
    }

    private void ProcessQueries(GameState state, PoolState poolState, int minute, Random rng)
    {
        foreach (var message in poolState.Active.Where(m => m.Kind == CourierMessageKind.Query).ToList())
        {
            if (message.LostAtSend)
            {
                EmitSilence(state, message, minute);
                continue;
            }

            if (!message.ReplyProcessed && minute >= message.DeliverAt)
                ProcessReply(state, message, minute, rng);

            EmitSilence(state, message, minute);
        }
    }

    private void ProcessReply(GameState state, QueuedMessage message, int minute, Random rng)
    {
        message.ReplyProcessed = true;
        int legBack = ComputeLegBack(state, message);
        message.TLegBack = legBack;
        int expectedReplyAt = message.DeliverAt + legBack + 15;
        message.SilenceAt = expectedReplyAt;

        if (string.IsNullOrWhiteSpace(message.ToUnitId) ||
            !state.Units.TryGetValue(message.ToUnitId, out var source) ||
            source.Strength <= 0)
        {
            return;
        }

        var zoneId = source.IsOnEdge && !string.IsNullOrWhiteSpace(source.EdgeToZoneId)
            ? source.EdgeToZoneId
            : source.LocationZoneId;
        var enemies = ResolveObservedEnemies(state, zoneId, source.Faction);
        var facts = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["tLegBack"] = legBack.ToString(CultureInfo.InvariantCulture),
            ["queryId"] = message.MessageId
        };

        var report = message.Reports.CreateWithHonesty(
            message.DeliverAt,
            message.DeliverAt + legBack,
            source,
            2,
            ReportKind.QueryAnswer,
            text: "",
            facts: facts,
            reportedBy: null,
            honesty: source.Traits.ReportHonesty,
            observedZoneId: zoneId,
            observedEnemies: enemies);

        if (Roll(rng, message.ReportLossChance))
        {
            if (!state.LostReports.Any(r => r.Id == report.Id))
                state.LostReports.Add(report);
            state.EventLog.Add(new ReportLost(report.DeliveryMinute, report.Id));
            return;
        }

        message.ReplyReportId = report.Id;
        if (!state.InTransitReports.Any(r => r.Id == report.Id))
            state.InTransitReports.Add(report);
        state.EventLog.Add(new QueryAnswered(message.DeliverAt, source.Id, report));
        ScheduleReportDelivered(state, report, minute);
    }

    private static void ScheduleReportDelivered(GameState state, Report report, int minute)
    {
        if (report.ArrivesAt > state.Clock.Now && report.ArrivesAt >= minute)
        {
            state.Clock.Schedule(
                new ReportDelivered(report.ArrivesAt, report.Id, report.FromUnitId, report),
                report.ArrivesAt,
                EventPhase.ReportDeliver);
            return;
        }

        if (!state.DeliveredReports.Any(r => r.Id == report.Id))
            state.DeliveredReports.Add(report);
        state.EventLog.Add(new ReportDelivered(report.ArrivesAt, report.Id, report.FromUnitId, report));
    }

    private static void EmitSilence(GameState state, QueuedMessage message, int minute)
    {
        if (message.SilenceEmitted || message.SilenceAt is not int silenceAt || minute < silenceAt)
            return;
        message.SilenceEmitted = true;
        if (message.ReplyReportId is not null && state.DeliveredReports.Any(r => r.Id == message.ReplyReportId))
            return;
        state.EventLog.Add(new QuerySilence(silenceAt, message.ToUnitId ?? message.MessageId));
    }

    private void ExpireUnsent(GameState state, PoolState poolState, int minute)
    {
        if (state.EndMinute is not int endMinute || minute < endMinute)
            return;
        foreach (var message in poolState.Queue)
        {
            if (message.Order is null) continue;
            message.Order.SentMinute = null;
            message.Order.DeliverAt = null;
        }
        poolState.Queue.Clear();
    }

    private int EstimateDispatchMinute(GameState state, QueuedMessage candidate, int now)
    {
        var poolState = _states.GetValue(state, _ => new PoolState());
        var ordered = OrderedForSide(poolState.Queue, candidate.Side).ToList();
        int index = ordered.FindIndex(m => ReferenceEquals(m, candidate));
        if (index < 0) index = ordered.Count - 1;
        if (index < 0) return now;

        var slots = state.Couriers
            .Where(c => c.Faction == candidate.Side)
            .Select(c => NextFreeMinute(c, now))
            .OrderBy(t => t)
            .ToList();
        if (slots.Count == 0)
            slots.Add(now);

        int dispatchMinute = now;
        for (int i = 0; i <= index && i < ordered.Count; i++)
        {
            slots.Sort();
            dispatchMinute = Math.Max(slots[0], ordered[i].CreatedMinute);
            int completion = dispatchMinute + ordered[i].TLeg * 2;
            slots[0] = completion;
        }
        return dispatchMinute;
    }

    private static int NextFreeMinute(Courier courier, int now)
    {
        if (courier.IsAvailable || courier.State == CourierState.Returned)
            return now;
        if (courier.State == CourierState.Lost)
            return Math.Max(now, courier.ReplacementMinute ?? now);
        if (courier.State is CourierState.Delivering or CourierState.Returning)
            return Math.Max(now, courier.ReturnAt ?? courier.ExpectedReturnMinute ?? now);
        return now;
    }

    private int ComputeLeg(GameState state, QueuedMessage message)
    {
        if (message.LegOverride is int overrideMinutes)
            return Math.Max(PathPlanner.MinCourierLegMinutes, overrideMinutes);
        return ComputeLegMinutes(state, message.ToUnitId, message.Side, message.FallbackLeg, forward: true);
    }

    private int ComputeLegBack(GameState state, QueuedMessage message)
    {
        if (message.LegBackOverride is int overrideMinutes)
            return Math.Max(PathPlanner.MinCourierLegMinutes, overrideMinutes);
        return ComputeLegMinutes(state, message.ToUnitId, message.Side, message.FallbackLegBack, forward: false);
    }

    private static int ComputeLegMinutes(GameState state, string? unitId, Faction side, int fallback, bool forward)
    {
        string? hq = state.OwnHqZoneId(side);
        string? node = ResolveNodeForUnit(state, unitId);
        if (string.IsNullOrWhiteSpace(hq) || node is null || !state.Zones.ContainsKey(hq) || !state.Zones.ContainsKey(node))
            return Math.Max(PathPlanner.MinCourierLegMinutes, fallback);

        int minutes = forward
            ? PathPlanner.CourierLegMinutes(state, hq, node)
            : PathPlanner.CourierLegBackMinutes(state, node, hq);
        return minutes == int.MaxValue
            ? Math.Max(PathPlanner.MinCourierLegMinutes, fallback)
            : Math.Max(PathPlanner.MinCourierLegMinutes, minutes);
    }

    private static Faction ResolveSide(GameState state, string? unitId) =>
        !string.IsNullOrWhiteSpace(unitId) && state.Units.TryGetValue(unitId, out var unit)
            ? unit.Faction
            : Faction.Blue;

    private static string? ResolveNodeForUnit(GameState state, string? unitId)
    {
        if (string.IsNullOrWhiteSpace(unitId) || !state.Units.TryGetValue(unitId, out var unit))
            return null;
        if (unit.IsOnEdge && !string.IsNullOrWhiteSpace(unit.EdgeToZoneId))
            return unit.EdgeToZoneId;
        return unit.LocationZoneId;
    }

    private static IReadOnlyCollection<Unit> ResolveObservedEnemies(GameState state, string? zoneId, Faction faction)
    {
        if (string.IsNullOrWhiteSpace(zoneId) || !state.Zones.TryGetValue(zoneId, out var zone))
            return Array.Empty<Unit>();
        return zone.PresentUnitIds
            .Where(id => state.Units.TryGetValue(id, out var unit))
            .Select(id => state.Units[id])
            .Where(unit => unit.Strength > 0 && unit.IsEnemyOf(faction))
            .ToList();
    }

    private static Courier CreateIdleCourier(string id, Faction side) => new()
    {
        Id = id,
        Faction = side,
        State = CourierState.Idle,
        DeliveryConfirmed = false
    };

    private static void MakeIdle(Courier courier)
    {
        courier.State = CourierState.Idle;
        courier.AssignedOrderId = null;
        courier.AssignedQueryId = null;
        courier.SentMinute = null;
        courier.DeliverAt = null;
        courier.ReturnAt = null;
        courier.LossReturnAt = 0;
        courier.TLeg = 0;
        courier.TLegBack = 0;
        courier.OutboundDepartureMinute = 0;
        courier.OutboundDeliveryTime = 0;
        courier.ReturnTime = 0;
        courier.ExpectedDeliveryMinute = null;
        courier.ExpectedReturnMinute = null;
        courier.ReplacementMinute = null;
        courier.LostOnOutbound = false;
        courier.LostOnReturn = false;
    }

    private static bool Roll(Random rng, double probability)
    {
        if (probability <= 0) return false;
        if (probability >= 1) return true;
        return rng.NextDouble() < probability;
    }

    private static double Clamp01(double value) => value < 0 ? 0 : (value > 1 ? 1 : value);

    private static CourierDispatchResult ToPublicResult(InternalDispatch d) => new(
        d.DispatchMinute,
        d.DeliveryMinute,
        d.ReturnMinute,
        d.OutboundLost,
        d.ReturnLost,
        !d.OutboundLost && !d.ReturnLost,
        d.CourierId);

    private sealed record InternalDispatch(
        string MessageId,
        CourierMessageKind Kind,
        string CourierId,
        int DispatchMinute,
        int DeliveryMinute,
        int ReturnMinute,
        bool OutboundLost,
        bool ReturnLost);

    public sealed record QueuedMessageSnapshot(
        CourierMessageKind Kind,
        string MessageId,
        int EnqueuedMinute,
        int OutboundTime,
        int ReturnTime);
}
