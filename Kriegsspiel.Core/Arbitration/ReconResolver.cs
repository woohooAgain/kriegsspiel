using System.Runtime.CompilerServices;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Arbitration;

public sealed class ReconResolver
{
    private const double DetectionBase = 0.25;
    private const double DetectionObservabilityWeight = 0.15;
    private const double EdgePenalty = 0.15;
    private const double DetectionMin = 0.10;
    private const double DetectionMax = 0.95;
    private const int ReconWindowMinutes = 30;
    private const int ReconSuccessConfidence = 3;
    private const int ReconFailureConfidence = 1;
    private const int ContactConfidence = 2;

    private readonly IReportFactory _reports;
    private readonly IRandomSource _random;
    private readonly ConditionalWeakTable<GameState, Dictionary<string, (string OrderId, int DeliverAt, bool Completed)>> _trackers = new();

    public ReconResolver(IReportFactory reports, IRandomSource random)
    {
        _reports = reports ?? throw new ArgumentNullException(nameof(reports));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public ReconResolver(IReportFactory reports, Random random)
        : this(reports, new RandomSourceAdapter(random))
    {
    }

    public static double DetectionProbability(int observability, bool edgePenalty)
    {
        var probability = DetectionBase +
                          DetectionObservabilityWeight * observability -
                          (edgePenalty ? EdgePenalty : 0.0);
        return Math.Clamp(probability, DetectionMin, DetectionMax);
    }

    public Report? ResolveRecon(Unit observer, GameState state, int minute)
    {
        ArgumentNullException.ThrowIfNull(observer);
        ArgumentNullException.ThrowIfNull(state);

        var trackers = _trackers.GetValue(
            state,
            _ => new Dictionary<string, (string OrderId, int DeliverAt, bool Completed)>(StringComparer.Ordinal));

        var order = observer.EffectiveOrder;
        if (order is null ||
            order.Intent != OrderIntent.Recon ||
            observer.IsOnEdge ||
            string.IsNullOrWhiteSpace(order.TargetZoneId) ||
            !state.Zones.TryGetValue(observer.LocationZoneId, out var observerZone) ||
            !state.Zones.TryGetValue(order.TargetZoneId, out var targetZone))
        {
            trackers.Remove(observer.Id);
            return null;
        }

        var deliverAt = order.DeliverAt ?? order.EffectiveAtMinute;
        if (minute < deliverAt) return null;

        if (!trackers.TryGetValue(observer.Id, out var progress) ||
            !string.Equals(progress.OrderId, order.SourceOrderId, StringComparison.Ordinal) ||
            progress.DeliverAt != deliverAt)
        {
            progress = (order.SourceOrderId, deliverAt, false);
            trackers[observer.Id] = progress;
        }

        if (progress.Completed) return null;

        var targetId = order.TargetZoneId;
        var enemies = EnemiesInZone(state, targetZone, observer.Faction);

        if (minute >= deliverAt + ReconWindowMinutes)
        {
            trackers[observer.Id] = (order.SourceOrderId, deliverAt, true);
            return BuildRecon(observer, state, targetZone, enemies, minute, ReconFailureConfidence, "наблюдение не дало результата");
        }

        if (!observerZone.TravelMinutes.ContainsKey(targetId)) return null;

        var edgePenalty = observerZone.EdgeTypeFor(targetId) == EdgeType.Offroad;
        var probability = DetectionProbability(targetZone.Observability, edgePenalty);
        if (!_random.Chance(probability)) return null;

        trackers[observer.Id] = (order.SourceOrderId, deliverAt, true);
        return BuildRecon(observer, state, targetZone, enemies, minute, ReconSuccessConfidence, "наблюдение успешно");
    }

    public Report? ResolveContact(Unit unit, GameState state, int minute)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(state);
        if (unit.IsOnEdge) return null;
        if (!state.Zones.TryGetValue(unit.LocationZoneId, out var zone)) return null;

        var enemies = EnemiesInZone(state, zone, unit.Faction);
        if (enemies.Count == 0) return null;

        var delivery = minute + ReportDeliveryResolver.ResolveLegBackMinutes(state, unit);
        return _reports.CreateWithHonesty(
            minute,
            delivery,
            unit,
            ContactConfidence,
            ReportKind.Contact,
            $"{unit.Name}: контакт в {zone.Id}.",
            "contact:" + zone.Id,
            honesty: unit.Traits.ReportHonesty,
            observedZoneId: zone.Id,
            observedEnemies: enemies);
    }

    private Report BuildRecon(
        Unit observer,
        GameState state,
        Zone zone,
        IReadOnlyCollection<Unit> enemies,
        int minute,
        int confidence,
        string text)
    {
        var value = confidence >= ReconSuccessConfidence
            ? enemies.Count > 0 ? enemies.First().Faction.ToString() : KnowledgeClaim.EmptyValue
            : "UNKNOWN";
        var facts = new Dictionary<string, string>
        {
            ["zoneId"] = zone.Id,
            ["value"] = value
        };
        var delivery = minute + ReportDeliveryResolver.ResolveLegBackMinutes(state, observer);
        return _reports.CreateWithHonesty(
            minute,
            delivery,
            observer,
            confidence,
            ReportKind.Recon,
            text,
            "recon:" + zone.Id,
            facts,
            honesty: observer.Traits.ReportHonesty,
            observedZoneId: zone.Id,
            observedEnemies: enemies);
    }

    private static List<Unit> EnemiesInZone(GameState state, Zone zone, Faction observerFaction)
    {
        var enemies = new List<Unit>();
        foreach (var id in zone.PresentUnitIds)
        {
            if (!state.Units.TryGetValue(id, out var other)) continue;
            if (other.Strength > 0 && !other.Captured && other.IsEnemyOf(observerFaction))
                enemies.Add(other);
        }
        return enemies;
    }
}
