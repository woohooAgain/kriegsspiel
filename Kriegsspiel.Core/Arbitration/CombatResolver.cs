using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Arbitration;

public sealed class CombatResolver : ICombatResolver
{
    private const int CombatIntervalMinutes = 30;
    private const int ContactConfidence = 2;
    private const double RetreatStrengthRatio = 0.30;
    private const double LossCoefficient = 0.25;
    private const int AmmoCostPerCombat = 1;
    private const int ReadinessCostPerCombat = 10;

    private readonly IReportFactory _reports;

    public CombatResolver(IReportFactory reports)
    {
        _reports = reports ?? throw new ArgumentNullException(nameof(reports));
    }

    public IEnumerable<Report> Resolve(CombatTick e, GameState s, FrictionTable f, Random rng)
    {
        if (e.Minute % CombatIntervalMinutes != 0) yield break;
        if (!s.Zones.TryGetValue(e.ZoneId, out var zone)) yield break;

        var present = zone.PresentUnitIds
            .Where(s.Units.ContainsKey)
            .Select(id => s.Units[id])
            .Where(u => u.LocationZoneId == zone.Id && !u.IsOnEdge)
            .ToList();

        foreach (var destroyed in present.Where(u => u.Strength <= 0).ToList())
            RemoveUnit(destroyed, zone, s);

        var combatants = present
            .Where(u => u.Strength > 0 && !u.Captured)
            .ToList();

        var player = combatants.Where(u => u.Faction == Faction.Blue).ToList();
        var enemy = combatants.Where(u => u.Faction == Faction.Red).ToList();
        if (player.Count == 0 || enemy.Count == 0) yield break;

        var contacts = BuildContactReports(player, enemy, zone, e.Minute, s).ToList();

        double playerPower = player.Sum(u => ComputePower(u, zone, f));
        double enemyPower = enemy.Sum(u => ComputePower(u, zone, f));
        double totalPower = playerPower + enemyPower;

        if (totalPower > 0)
        {
            ApplySideLosses(player, enemyPower, totalPower, e.Minute);
            ApplySideLosses(enemy, playerPower, totalPower, e.Minute);

            foreach (var destroyed in combatants.Where(u => u.Strength <= 0).ToList())
                RemoveUnit(destroyed, zone, s);

            foreach (var survivor in combatants.Where(u => u.Strength > 0 && IsBelowRetreatThreshold(u)).ToList())
            {
                Retreat(survivor, zone, s);
                if (survivor.Strength <= 0)
                    RemoveUnit(survivor, zone, s);
            }
        }

        foreach (var report in contacts)
            yield return report;
    }

    private static double ComputePower(Unit unit, Zone zone, FrictionTable f)
    {
        double posture = unit.Posture switch
        {
            Posture.March => f.Combat.Position.March,
            Posture.Attack => f.Combat.Position.Attack,
            Posture.Defend => f.Combat.Position.Defense,
            _ => f.Combat.Position.Attack
        };

        double terrain = unit.Posture == Posture.Defend
            ? 1.0 + f.Combat.TerrainDefenseFactor * zone.DefenseBonus
            : 1.0;

        double ammo = unit.Ammo > 0 ? 1.0 : 0.5;

        return unit.Strength * (unit.Readiness / 100.0) * posture * terrain * ammo;
    }

    private static void ApplySideLosses(
        IReadOnlyList<Unit> side,
        double opposingPower,
        double totalPower,
        int minute)
    {
        foreach (var unit in side)
        {
            double rawLoss = LossCoefficient * (opposingPower / totalPower) * unit.Strength;
            int loss = (int)Math.Round(rawLoss, MidpointRounding.AwayFromZero);

            unit.Strength = Math.Max(0, unit.Strength - loss);
            unit.Ammo = Math.Max(0, unit.Ammo - AmmoCostPerCombat);
            unit.Readiness = Math.Max(0, unit.Readiness - ReadinessCostPerCombat);
            unit.LastFoughtMinute = minute;
        }
    }

    private static bool IsBelowRetreatThreshold(Unit unit)
    {
        int initial = unit.InitialStrengthSnapshot;
        return initial > 0 && unit.Strength < RetreatStrengthRatio * initial;
    }

    private static void Retreat(Unit unit, Zone zone, GameState state)
    {
        var destination = FindRetreatZone(unit, zone, state);
        if (destination is null)
        {
            unit.Strength = 0;
            return;
        }

        zone.PresentUnitIds.Remove(unit.Id);
        if (state.Zones.TryGetValue(destination, out var target) && !target.PresentUnitIds.Contains(unit.Id))
            target.PresentUnitIds.Add(unit.Id);

        unit.LocationZoneId = destination;
        unit.IsOnEdge = false;
        unit.EdgeFromZoneId = null;
        unit.EdgeToZoneId = null;
        unit.RemainingMinutes = 0;
        unit.MoveEdgeId = null;
        unit.AttentionEdgeId = null;
        unit.EffectiveOrder = null;
        unit.Posture = Posture.Defend;
    }

    private static string? FindRetreatZone(Unit unit, Zone zone, GameState state)
    {
        string? best = null;
        int bestTravelTime = int.MaxValue;

        foreach (var (neighborId, travelTime) in zone.TravelMinutes)
        {
            if (!state.Zones.TryGetValue(neighborId, out var neighbor)) continue;
            if (HasEnemy(unit, neighbor, state)) continue;

            if (travelTime < bestTravelTime ||
                (travelTime == bestTravelTime && string.CompareOrdinal(neighborId, best) < 0))
            {
                best = neighborId;
                bestTravelTime = travelTime;
            }
        }

        return best;
    }

    private static bool HasEnemy(Unit unit, Zone zone, GameState state) =>
        zone.PresentUnitIds.Any(id =>
            id != unit.Id &&
            state.Units.TryGetValue(id, out var other) &&
            other.Strength > 0 &&
            !other.Captured &&
            unit.IsEnemyOf(other.Faction));

    private static void RemoveUnit(Unit unit, Zone zone, GameState state)
    {
        zone.PresentUnitIds.Remove(unit.Id);
        state.Units.Remove(unit.Id);
    }

    private IEnumerable<Report> BuildContactReports(
        IReadOnlyList<Unit> player,
        IReadOnlyList<Unit> enemy,
        Zone zone,
        int minute,
        GameState state)
    {
        foreach (var unit in player)
            yield return BuildContactReport(unit, enemy, zone, minute, state);
    }

    private Report BuildContactReport(
        Unit unit,
        IReadOnlyList<Unit> opponents,
        Zone zone,
        int minute,
        GameState state)
    {
        int delivery = minute + ReportDeliveryResolver.ResolveLegBackMinutes(state, unit);
        return _reports.CreateWithHonesty(
            minute,
            delivery,
            unit,
            ContactConfidence,
            ReportKind.Contact,
            text: "",
            honesty: unit.Traits.ReportHonesty,
            observedZoneId: zone.Id,
            observedEnemies: opponents);
    }
}
