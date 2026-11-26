using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Arbitration;

public sealed record UnderstandingOptions(
    double PMinModifier = 0,
    string? ReserveZoneId = null,
    string? ResolvedTargetId = null,
    string? ProfileId = null);

public sealed class UnderstandingResolver : IUnderstandingResolver
{
    private const string ExecutedOutcome = "Executed";
    private const string DistortedOutcome = "Distorted";
    private const string FailedOutcome = "Failed/Rejected";

    private const double BaseProbability = 0.03;
    private const double MinProbability = 0.03;
    private const double MaxProbability = 0.90;
    private const double PedantryCoefficient = 0.15;
    private const double InitiativeCoefficient = 0.10;

    private readonly IReportFactory _reports;

    public UnderstandingResolver() : this(new ReportFactory(new FrictionTable()))
    {
    }

    public UnderstandingResolver(IReportFactory reports)
    {
        _reports = reports ?? throw new ArgumentNullException(nameof(reports));
    }

    public IEnumerable<Report> Resolve(OrderDelivered e, GameState s, FrictionTable f, Random rng) =>
        Resolve(e, s, f, rng, new UnderstandingOptions());

    public IEnumerable<Report> Resolve(
        OrderDelivered e,
        GameState s,
        FrictionTable f,
        Random rng,
        UnderstandingOptions options)
    {
        ArgumentNullException.ThrowIfNull(e);
        ArgumentNullException.ThrowIfNull(s);
        ArgumentNullException.ThrowIfNull(f);
        ArgumentNullException.ThrowIfNull(rng);

        options ??= new UnderstandingOptions();
        if (s.Orders.FirstOrDefault(order => order.Id == e.OrderId) is not { } order) yield break;
        if (!s.Units.TryGetValue(order.ToUnitId, out var unit)) yield break;

        var ambiguity = AmbiguityScorer.Score(order);
        var effective = EffectiveOrder.From(order);
        effective.SourceOrderId = order.Id;
        effective.AmbiguityScore = ambiguity;
        effective.EffectiveAtMinute = e.Minute;
        effective.Note = string.Empty;

        var conflict = ConflictResolver.Resolve(s, order, unit);
        if (conflict.Outcome == ConflictOutcome.Impossible)
        {
            Reject(order, effective, unit);
            yield return BuildReport(s, unit, e.Minute, ReportKind.Impossible,
                $"{unit.Name}: не может выполнить приказ {order.Id} ({conflict.Note}).",
                "impossible:" + order.Id);
            yield break;
        }

        if (conflict.Outcome == ConflictOutcome.DropForbidden)
        {
            effective.ForbiddenZoneId = null;
            effective.Note = AppendNote(effective.Note, conflict.Note);
        }

        var probability = Probability(ambiguity, unit.Traits);
        var roll = rng.NextDouble();
        var triggered = ambiguity > 0 && roll < probability;

        if (triggered && unit.Traits.Pedantry >= 2)
        {
            effective.IsClarification = true;
            Reject(order, effective, unit);
            yield return BuildReport(s, unit, e.Minute, ReportKind.Request,
                $"{unit.Name}: уточните приказ {order.Id}.", "clarify:" + order.Id);
            yield break;
        }

        if (triggered)
        {
            if (string.IsNullOrWhiteSpace(effective.TargetZoneId))
            {
                var candidates = DistortionTargets(s, unit, effective.Intent);
                if (candidates.Count > 0)
                {
                    var index = Math.Min((int)(roll * candidates.Count), candidates.Count - 1);
                    effective.TargetZoneId = candidates[index];
                    effective.Misinterpretation = Misinterpretation.ShiftZone;
                    effective.Note = AppendNote(effective.Note, "сдвиг цели к смежному узлу");
                }
            }
            else if (effective.Intent is OrderIntent.Move or OrderIntent.Hold)
            {
                effective.Intent = effective.Intent == OrderIntent.Move ? OrderIntent.Hold : OrderIntent.Move;
                effective.Misinterpretation = Misinterpretation.ChangeIntent;
                effective.Note = AppendNote(effective.Note, "подмена намерения move/hold");
            }
        }

        if (DeadlineExpired(order, effective, unit, e.Minute))
        {
            Reject(order, effective, unit);
            yield return BuildReport(s, unit, e.Minute, ReportKind.Impossible,
                $"{unit.Name}: срок приказа {order.Id} истёк.", "impossible:" + order.Id);
            yield break;
        }

        var outcome = effective.Misinterpretation == Misinterpretation.None ? ExecutedOutcome : DistortedOutcome;
        order.Outcome = outcome;
        effective.Outcome = outcome;
        Commit(s, unit, order, effective, e.Minute);

        if (outcome == DistortedOutcome)
            yield return BuildReport(s, unit, e.Minute, ReportKind.Status,
                $"{unit.Name}: приказ {order.Id} понят с искажением.", "distorted:" + order.Id);
    }

    public static double Probability(double ambiguity, CommanderTraits traits)
    {
        ArgumentNullException.ThrowIfNull(traits);

        var factor = 1.0
            + PedantryCoefficient * traits.Pedantry
            - InitiativeCoefficient * traits.Init;
        return Math.Clamp(BaseProbability + ambiguity * factor, MinProbability, MaxProbability);
    }

    private static void Reject(Order order, EffectiveOrder effective, Unit unit)
    {
        order.Outcome = FailedOutcome;
        effective.Outcome = FailedOutcome;
        unit.EffectiveOrder = null;
        unit.PendingOrder = null;
        unit.Posture = Posture.Defend;
    }

    private static bool DeadlineExpired(Order order, EffectiveOrder effective, Unit unit, int minute)
    {
        if (order.Deadline is not int deadline || minute <= deadline) return false;
        if (unit.Traits.Pedantry < 2 || unit.Traits.Init > 1) return false;

        var target = effective.TargetZoneId;
        if (string.IsNullOrWhiteSpace(target)) return false;
        return !string.Equals(ConflictResolver.CurrentZone(unit), target, StringComparison.Ordinal);
    }

    private static List<string> DistortionTargets(GameState s, Unit unit, OrderIntent intent)
    {
        var start = ConflictResolver.CurrentZone(unit);
        if (!s.Zones.TryGetValue(start, out var zone)) return [];

        var adjacent = zone.TravelMinutes.Keys
            .Where(zoneId => zoneId != start && s.Zones.ContainsKey(zoneId))
            .OrderBy(zoneId => zoneId, StringComparer.Ordinal)
            .ToList();
        if (intent != OrderIntent.Recon)
            return adjacent;

        var candidates = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var via in adjacent)
        {
            if (!s.Zones.TryGetValue(via, out var viaZone)) continue;
            foreach (var target in viaZone.TravelMinutes.Keys)
                if (target != start) candidates.Add(target);
        }
        return candidates.Count > 0 ? candidates.ToList() : adjacent;
    }

    private static void Commit(GameState s, Unit unit, Order order, EffectiveOrder effective, int minute)
    {
        s.EffectiveOrders[order.Id] = effective;
        unit.EffectiveOrder = effective;

        if (effective.Misinterpretation != Misinterpretation.None)
            s.Clock.Schedule(new OrderMisinterpreted(minute, order.Id, effective.Misinterpretation), minute, EventPhase.Understanding);

        if (unit.IsOnEdge)
        {
            unit.PendingOrder = order;
            return;
        }

        s.Clock.Schedule(new OrderAccepted(minute, order.Id), minute, EventPhase.Understanding);
    }

    private Report BuildReport(
        GameState s,
        Unit unit,
        int minute,
        ReportKind kind,
        string text,
        string factKey)
    {
        var delivery = minute + ReportDeliveryResolver.ResolveLegBackMinutes(s, unit);
        return _reports.CreateWithHonesty(
            minute,
            delivery,
            unit,
            ConfidenceFor(kind),
            kind,
            text,
            factKey,
            honesty: unit.Traits.ReportHonesty,
            observedZoneId: ConflictResolver.CurrentZone(unit),
            observedEnemies: EnemiesInZone(s, unit));
    }

    private static int ConfidenceFor(ReportKind kind) => kind switch
    {
        ReportKind.Impossible or ReportKind.Request => 3,
        _ => 2
    };

    private static IReadOnlyCollection<Unit> EnemiesInZone(GameState s, Unit unit)
    {
        var zoneId = ConflictResolver.CurrentZone(unit);
        if (!s.Zones.TryGetValue(zoneId, out var zone)) return Array.Empty<Unit>();

        var enemies = new List<Unit>();
        foreach (var id in zone.PresentUnitIds)
        {
            if (id == unit.Id) continue;
            if (!s.Units.TryGetValue(id, out var other)) continue;
            if (other.Strength > 0 && !other.Captured && unit.IsEnemyOf(other.Faction))
                enemies.Add(other);
        }
        return enemies;
    }

    private static string AppendNote(string? current, string? addition) =>
        string.IsNullOrWhiteSpace(addition)
            ? current ?? string.Empty
            : string.IsNullOrWhiteSpace(current) ? addition : current + "; " + addition;
}
