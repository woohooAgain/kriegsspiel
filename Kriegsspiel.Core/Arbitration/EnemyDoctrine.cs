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
    public static EnemyUnitView From(Unit unit, IGameRules rules)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(rules);
        return new EnemyUnitView(
            unit.Id,
            unit.Type,
            unit.LocationZoneId,
            unit.Faction,
            unit.Traits,
            rules.IsCombatEffective(unit));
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
            report.SourceId);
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
    private readonly IRandomSource _random;

    public EnemyDoctrine(IGameRules rules, IRandomSource random)
    {
        _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public IReadOnlyList<Order> Author(EnemyDoctrineInput input)
    {
        ValidateInput(input);
        var orders = new List<Order>();

        foreach (var unit in input.Units.OrderBy(u => u.Id, StringComparer.Ordinal))
        {
            var objective = PrimaryObjective(input);
            var intent = ChooseIntent(unit, objective, input);
            var target = ChooseTarget(unit, intent, objective, input);
            var forbidden = ChooseForbidden(unit, intent, target, input);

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
        if (input.Units is null || input.Zones is null)
            throw new ArgumentException("Enemy doctrine requires unit and zone views.", nameof(input));
        if (input.Units.Any(u => u.Faction != input.Faction || u.Faction == Faction.Neutral))
            throw new ArgumentException("Enemy doctrine accepts only own non-neutral units.", nameof(input));
        if (input.Units.Select(u => u.Id).Distinct(StringComparer.Ordinal).Count() != input.Units.Count ||
            input.Zones.Select(z => z.Id).Distinct(StringComparer.Ordinal).Count() != input.Zones.Count)
            throw new ArgumentException("Enemy doctrine requires unique unit and zone ids.", nameof(input));
    }

    private EnemyObjectiveView? PrimaryObjective(EnemyDoctrineInput input)
    {
        var candidates = input.Objectives
            .Where(o => !string.IsNullOrWhiteSpace(o.Zone) && input.Zones.Any(z => z.Id == o.Zone))
            .ToArray();
        if (candidates.Length == 0)
            return null;

        var best = candidates.Max(o => o.Weight);
        var top = candidates
            .Where(o => o.Weight == best)
            .OrderBy(o => o.Zone, StringComparer.Ordinal)
            .ToArray();
        return top.Length == 1 ? top[0] : top[_random.NextInt(top.Length)];
    }

    private static OrderIntent ChooseIntent(
        EnemyUnitView unit,
        EnemyObjectiveView? objective,
        EnemyDoctrineInput input)
    {
        if (unit.Type == UnitType.HQ)
            return OrderIntent.Hold;
        if (unit.Type == UnitType.Recon)
        {
            if (objective?.Zone is null || unit.LocationZoneId == objective.Zone)
                return OrderIntent.Hold;
            var local = input.Zones.FirstOrDefault(z => z.Id == unit.LocationZoneId);
            return local is not null && local.TravelMinutes.ContainsKey(objective.Zone)
                ? OrderIntent.Recon
                : OrderIntent.Move;
        }
        if (!unit.CombatEffective || objective?.Zone is null)
            return OrderIntent.Hold;
        return unit.LocationZoneId == objective.Zone ? OrderIntent.Hold : OrderIntent.Move;
    }

    private static string ChooseTarget(
        EnemyUnitView unit,
        OrderIntent intent,
        EnemyObjectiveView? objective,
        EnemyDoctrineInput input)
    {
        if ((intent is OrderIntent.Recon or OrderIntent.Move) && objective?.Zone is not null)
            return objective.Zone;
        return unit.LocationZoneId;
    }

    private static string? ChooseForbidden(
        EnemyUnitView unit,
        OrderIntent intent,
        string target,
        EnemyDoctrineInput input)
    {
        if (intent != OrderIntent.Move)
            return null;

        var opponent = Opponent(input.Faction);
        var threats = input.Observations
            .Where(o => o.ObservedFaction == opponent &&
                        o.EstimatedStrength > 0 &&
                        o.ZoneId != target &&
                        o.ZoneId != unit.LocationZoneId &&
                        input.Zones.Any(z => z.Id == o.ZoneId))
            .GroupBy(o => o.ZoneId, StringComparer.Ordinal)
            .Select(g => (ZoneId: g.Key, Strength: g.Max(o => o.EstimatedStrength)))
            .OrderByDescending(t => t.Strength)
            .ThenBy(t => t.ZoneId, StringComparer.Ordinal)
            .ToArray();

        return threats.Length == 0 ? null : threats[0].ZoneId;
    }

    private int Deadline(int minute, int? endMinute)
    {
        var proposed = minute + _rules.TurnMinutes * 2;
        return endMinute is int end && end >= minute ? Math.Min(proposed, end) : proposed;
    }

    private static Faction Opponent(Faction faction) =>
        faction == Faction.Red ? Faction.Blue : Faction.Red;
}
