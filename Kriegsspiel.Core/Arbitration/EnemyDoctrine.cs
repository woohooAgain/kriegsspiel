using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

namespace Kriegsspiel.Core.Arbitration;

public sealed record EnemyUnitView(
    string Id,
    UnitType Type,
    string LocationZoneId,
    Faction Faction,
    CommanderTraits Traits,
    bool CombatEffective)
{
    public OrderIntent? CurrentIntent { get; init; }
    public string? CurrentTargetZoneId { get; init; }
    public string? CurrentForbiddenZoneId { get; init; }
    public int? CurrentDeadline { get; init; }
    public string? CurrentOutcome { get; init; }

    public static EnemyUnitView From(Unit unit, IGameRules rules)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(rules);
        var effective = unit.EffectiveOrder;
        return new EnemyUnitView(
            unit.Id,
            unit.Type,
            unit.LocationZoneId,
            unit.Faction,
            unit.Traits,
            rules.IsCombatEffective(unit))
        {
            CurrentIntent = effective?.Intent,
            CurrentTargetZoneId = effective?.TargetZoneId,
            CurrentForbiddenZoneId = effective?.ForbiddenZoneId,
            CurrentDeadline = effective?.Deadline,
            CurrentOutcome = effective?.Outcome
        };
    }
}

public sealed record EnemyZoneView(
    string Id,
    TerrainType Terrain,
    int DefenseBonus,
    int Observability,
    IReadOnlyDictionary<string, int> TravelMinutes,
    IReadOnlyDictionary<string, EdgeType> EdgeTypes)
{
    public static EnemyZoneView From(Zone zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        return new EnemyZoneView(
            zone.Id,
            zone.Terrain,
            zone.DefenseBonus,
            zone.Observability,
            new Dictionary<string, int>(zone.TravelMinutes),
            new Dictionary<string, EdgeType>(zone.EdgeTypes));
    }
}

public sealed record EnemyObservation(
    string ZoneId,
    Faction ObservedFaction,
    int EstimatedStrength,
    int Minute,
    int Confidence,
    string SourceId)
{
    public Faction SourceFaction { get; init; } = Faction.Blue;
    public ReportKind ReportKind { get; init; } = ReportKind.Status;
    public int DeliveryMinute { get; init; }

    public KnowledgePresence Presence =>
        EstimatedStrength > 0
            ? KnowledgePresence.Occupied
            : Confidence >= 2 ? KnowledgePresence.Empty : KnowledgePresence.NoData;

    public int Age(int currentMinute) => Math.Max(0, currentMinute - Minute);

    public static EnemyObservation? FromReport(Report report, Faction observerFaction)
    {
        ArgumentNullException.ThrowIfNull(report);
        if (string.IsNullOrWhiteSpace(report.ObservedZoneId))
            return null;

        var observed = observerFaction == Faction.Red ? Faction.Blue : Faction.Red;
        return new EnemyObservation(
            report.ObservedZoneId,
            observed,
            Math.Max(0, report.ReportedEnemyStrength ?? 0),
            report.Minute,
            report.Confidence,
            report.SourceId)
        {
            SourceFaction = report.SourceFaction,
            ReportKind = report.Kind,
            DeliveryMinute = report.DeliveryMinute
        };
    }
}

public sealed record EnemyObjectiveView(
    ObjectiveType Type,
    string? Zone,
    double Weight)
{
    public static EnemyObjectiveView From(Objective objective)
    {
        ArgumentNullException.ThrowIfNull(objective);
        return new EnemyObjectiveView(objective.Type, objective.Zone, objective.Weight);
    }
}

public sealed class EnemyDoctrineInput
{
    public required Faction Faction { get; init; }
    public required int Minute { get; init; }
    public int? EndMinute { get; init; }
    public required IReadOnlyList<EnemyUnitView> Units { get; init; }
    public required IReadOnlyList<EnemyZoneView> Zones { get; init; }
    public IReadOnlyList<EnemyObservation> Observations { get; init; } = [];
    public IReadOnlyList<EnemyObjectiveView> Objectives { get; init; } = [];
}

public sealed class EnemyDoctrine
{
    private readonly IGameRules _rules;

    public EnemyDoctrine(IGameRules rules, IRandomSource random)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        ArgumentNullException.ThrowIfNull(random);
    }

    public IReadOnlyList<Order> Author(EnemyDoctrineInput input)
    {
        ValidateInput(input);
        var zonesById = input.Zones.ToDictionary(z => z.Id, StringComparer.Ordinal);
        var picture = BuildPicture(input);
        var targets = TargetZones(input, zonesById);
        var lineUnits = input.Units
            .Where(u => u.Type is not (UnitType.HQ or UnitType.Recon) && u.CombatEffective)
            .OrderBy(u => u.Id, StringComparer.Ordinal)
            .ToArray();
        var assignments = AssignTargets(lineUnits, targets, picture);

        var orders = new List<Order>();
        foreach (var unit in input.Units.OrderBy(u => u.Id, StringComparer.Ordinal))
        {
            var (intent, target) = ChooseAction(unit, picture, targets, assignments, zonesById);
            var forbidden = ChooseForbidden(unit, intent, target, picture);
            if (IsEquivalentToCurrent(unit, intent, target, forbidden, input.Minute))
                continue;

            var order = new Order
            {
                Id = $"enemy:{input.Minute}:{unit.Id}",
                ToUnitId = unit.Id,
                Intent = intent,
                TargetZoneId = target,
                ForbiddenZoneId = forbidden,
                Deadline = Deadline(input.Minute, input.EndMinute),
                CreatedMinute = input.Minute,
                IssuedAt = input.Minute
            };

            if (!IsValidOrder(order, input))
                throw new InvalidOperationException($"Enemy order for {unit.Id} is not pipeline-compatible.");

            orders.Add(order);
        }

        return orders;
    }

    public bool IsValidOrder(Order order, EnemyDoctrineInput input)
    {
        ArgumentNullException.ThrowIfNull(order);
        ValidateInput(input);

        if (!Enum.IsDefined(typeof(OrderIntent), order.Intent))
            return false;
        if (order.Intent is not (OrderIntent.Move or OrderIntent.Hold or OrderIntent.Recon))
            return false;
        if (string.IsNullOrWhiteSpace(order.ToUnitId))
            return false;
        if (!input.Units.Any(u => u.Id == order.ToUnitId))
            return false;
        if (order.Intent != OrderIntent.Hold && string.IsNullOrWhiteSpace(order.TargetZoneId))
            return false;
        if (order.TargetZoneId is not null && !input.Zones.Any(z => z.Id == order.TargetZoneId))
            return false;
        if (order.ForbiddenZoneId is not null && !input.Zones.Any(z => z.Id == order.ForbiddenZoneId))
            return false;
        if (order.Deadline is int deadline && deadline < input.Minute)
            return false;
        if (order.CreatedMinute is int created && created < 0)
            return false;
        return order.IssuedAt >= 0;
    }

    private void ValidateInput(EnemyDoctrineInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (input.Faction == Faction.Neutral)
            throw new ArgumentException("Enemy doctrine requires a non-neutral faction.", nameof(input));
        if (input.Minute < 0)
            throw new ArgumentOutOfRangeException(nameof(input), "Minute must be non-negative.");
        if (input.Minute % _rules.TurnMinutes != 0)
            throw new ArgumentException("Enemy doctrine runs on command phases only.", nameof(input));
        if (input.EndMinute is int end && end < input.Minute)
            throw new ArgumentException("EndMinute must not precede the command phase.", nameof(input));
        if (input.Units is null || input.Zones is null || input.Observations is null)
            throw new ArgumentException("Enemy doctrine requires unit, zone and observation views.", nameof(input));
        if (input.Units.Any(u => u.Faction != input.Faction || u.Faction == Faction.Neutral))
            throw new ArgumentException("Enemy doctrine accepts only own non-neutral units.", nameof(input));
        if (input.Units.Select(u => u.Id).Distinct(StringComparer.Ordinal).Count() != input.Units.Count ||
            input.Zones.Select(z => z.Id).Distinct(StringComparer.Ordinal).Count() != input.Zones.Count)
            throw new ArgumentException("Enemy doctrine requires unique unit and zone ids.", nameof(input));
    }

    private Dictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)> BuildPicture(
        EnemyDoctrineInput input)
    {
        var picture = new Dictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)>(
            StringComparer.Ordinal);
        var zoneIds = input.Zones.Select(z => z.Id).ToHashSet(StringComparer.Ordinal);

        foreach (var group in input.Observations
                     .Where(o => o.SourceFaction == input.Faction)
                     .Where(o => zoneIds.Contains(o.ZoneId))
                     .GroupBy(o => o.ZoneId, StringComparer.Ordinal))
        {
            var latest = group
                .OrderByDescending(o => o.Minute)
                .ThenByDescending(o => o.Confidence)
                .ThenBy(o => o.SourceId, StringComparer.Ordinal)
                .First();
            var age = latest.Age(input.Minute);
            var presence = latest.Presence;
            var expected = presence == KnowledgePresence.Occupied
                ? latest.EstimatedStrength * latest.Confidence / (double)_rules.MaxConfidence /
                  (1.0 + age / (double)_rules.TurnMinutes)
                : 0.0;
            picture[group.Key] = (presence, expected, age, latest.Confidence);
        }

        return picture;
    }

    private static (string Zone, double Weight)[] TargetZones(
        EnemyDoctrineInput input,
        IReadOnlyDictionary<string, EnemyZoneView> zonesById)
    {
        return input.Objectives
            .Select(o => (o.Zone, o.Weight))
            .Where(x => !string.IsNullOrWhiteSpace(x.Zone) && zonesById.ContainsKey(x.Zone!))
            .GroupBy(x => x.Zone!, StringComparer.Ordinal)
            .Select(g => (Zone: g.Key, Weight: g.Max(x => x.Weight)))
            .OrderByDescending(t => t.Weight)
            .ThenBy(t => t.Zone, StringComparer.Ordinal)
            .ToArray();
    }

    private static Dictionary<string, string> AssignTargets(
        IReadOnlyList<EnemyUnitView> lineUnits,
        (string Zone, double Weight)[] targets,
        IReadOnlyDictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)> picture)
    {
        var assignments = new Dictionary<string, string>(StringComparer.Ordinal);
        if (lineUnits.Count == 0 || targets.Length == 0)
            return assignments;

        var totalWeight = targets.Sum(t => Math.Max(0.0, t.Weight));
        var assigned = targets.ToDictionary(t => t.Zone, _ => 0, StringComparer.Ordinal);
        var desired = targets.ToDictionary(
            t => t.Zone,
            t =>
            {
                var share = totalWeight > 0 ? Math.Max(0.0, t.Weight) / totalWeight : 1.0 / targets.Length;
                var threat = picture.TryGetValue(t.Zone, out var info) && info.Presence == KnowledgePresence.Occupied
                    ? 1.0
                    : 0.0;
                return share * lineUnits.Count + threat;
            },
            StringComparer.Ordinal);

        foreach (var unit in lineUnits)
        {
            var bestZone = targets
                .Select(t => (t.Zone, Gap: desired[t.Zone] - assigned[t.Zone], t.Weight))
                .OrderByDescending(x => x.Gap)
                .ThenByDescending(x => x.Weight)
                .ThenBy(x => x.Zone, StringComparer.Ordinal)
                .First()
                .Zone;
            assignments[unit.Id] = bestZone;
            assigned[bestZone]++;
        }

        return assignments;
    }

    private static (OrderIntent Intent, string Target) ChooseAction(
        EnemyUnitView unit,
        IReadOnlyDictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)> picture,
        (string Zone, double Weight)[] targets,
        IReadOnlyDictionary<string, string> assignments,
        IReadOnlyDictionary<string, EnemyZoneView> zonesById)
    {
        if (unit.Type == UnitType.HQ)
            return (OrderIntent.Hold, unit.LocationZoneId);

        if (unit.Type == UnitType.Recon)
            return ChooseRecon(unit, picture, targets, assignments, zonesById);

        if (!unit.CombatEffective)
            return (OrderIntent.Hold, unit.LocationZoneId);

        if (!assignments.TryGetValue(unit.Id, out var target))
            return (OrderIntent.Hold, unit.LocationZoneId);

        return unit.LocationZoneId == target
            ? (OrderIntent.Hold, target)
            : (OrderIntent.Move, target);
    }

    private static (OrderIntent Intent, string Target) ChooseRecon(
        EnemyUnitView unit,
        IReadOnlyDictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)> picture,
        (string Zone, double Weight)[] targets,
        IReadOnlyDictionary<string, string> assignments,
        IReadOnlyDictionary<string, EnemyZoneView> zonesById)
    {
        var adjacency = zonesById.TryGetValue(unit.LocationZoneId, out var here)
            ? here.TravelMinutes.Keys.Where(zonesById.ContainsKey).OrderBy(z => z, StringComparer.Ordinal).ToArray()
            : Array.Empty<string>();

        var assigned = assignments.TryGetValue(unit.Id, out var assignedZone)
            ? assignedZone
            : targets.Length > 0 ? targets[0].Zone : null;

        var unknown = adjacency.FirstOrDefault(z =>
            !picture.TryGetValue(z, out var info) || info.Presence == KnowledgePresence.NoData);
        if (unknown is not null && unknown != unit.LocationZoneId)
            return (OrderIntent.Recon, unknown);

        var threat = adjacency
            .Where(z => picture.TryGetValue(z, out var info) && info.Presence == KnowledgePresence.Occupied)
            .Select(z => (Zone: z, Strength: picture[z].Expected))
            .OrderByDescending(x => x.Strength)
            .ThenBy(x => x.Zone, StringComparer.Ordinal)
            .FirstOrDefault();
        if (threat.Zone is not null && threat.Zone != unit.LocationZoneId)
            return (OrderIntent.Recon, threat.Zone);

        if (assigned is not null && assigned != unit.LocationZoneId &&
            adjacency.Contains(assigned, StringComparer.Ordinal))
            return (OrderIntent.Recon, assigned);

        if (assigned is not null && assigned != unit.LocationZoneId)
            return (OrderIntent.Move, assigned);

        return (OrderIntent.Hold, unit.LocationZoneId);
    }

    private static string? ChooseForbidden(
        EnemyUnitView unit,
        OrderIntent intent,
        string target,
        IReadOnlyDictionary<string, (KnowledgePresence Presence, double Expected, int Age, int Confidence)> picture)
    {
        if (intent != OrderIntent.Move)
            return null;

        var threats = picture
            .Where(kvp => kvp.Value.Presence == KnowledgePresence.Occupied &&
                          kvp.Value.Expected > 0 &&
                          kvp.Key != target &&
                          kvp.Key != unit.LocationZoneId)
            .Select(kvp => (Zone: kvp.Key, Strength: kvp.Value.Expected))
            .OrderByDescending(t => t.Strength)
            .ThenBy(t => t.Zone, StringComparer.Ordinal)
            .ToArray();

        return threats.Length == 0 ? null : threats[0].Zone;
    }

    private static bool IsEquivalentToCurrent(
        EnemyUnitView unit,
        OrderIntent intent,
        string target,
        string? forbidden,
        int now)
    {
        if (unit.CurrentIntent is not { } currentIntent || currentIntent != intent)
            return false;
        if (!string.Equals(unit.CurrentTargetZoneId, target, StringComparison.Ordinal))
            return false;
        if (!string.Equals(unit.CurrentForbiddenZoneId, forbidden, StringComparison.Ordinal))
            return false;
        if (IsFailedOutcome(unit.CurrentOutcome))
            return false;
        if (unit.CurrentDeadline is int deadline && deadline < now)
            return false;
        return true;
    }

    private static bool IsFailedOutcome(string? outcome)
    {
        if (string.IsNullOrWhiteSpace(outcome))
            return false;
        return outcome.Contains("fail", StringComparison.OrdinalIgnoreCase) ||
               outcome.Contains("reject", StringComparison.OrdinalIgnoreCase) ||
               outcome.Contains("impossible", StringComparison.OrdinalIgnoreCase);
    }

    private int Deadline(int minute, int? endMinute)
    {
        var proposed = minute + _rules.TurnMinutes * 2;
        return endMinute is int end && end >= minute ? Math.Min(proposed, end) : proposed;
    }
}
