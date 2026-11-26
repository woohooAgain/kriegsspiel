using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Orders;

public enum ConflictOutcome
{
    None,
    Impossible,
    DropForbidden
}

public sealed record ConflictResolution(
    ConflictOutcome Outcome,
    OrderConstraint? ConflictingConstraint,
    bool ConcealViolation,
    string? Note)
{
    public bool HasConflict => Outcome != ConflictOutcome.None;
}

public static class ConflictResolver
{
    public static ConflictResolution Resolve(GameState state, Order order, Unit unit)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(unit);

        var target = order.TargetZoneId;
        var forbidden = order.ForbiddenZoneId;
        if (string.IsNullOrWhiteSpace(target) || string.IsNullOrWhiteSpace(forbidden))
            return new ConflictResolution(ConflictOutcome.None, null, false, null);

        var startZone = CurrentZone(unit);
        var blocked = string.Equals(target, forbidden, StringComparison.Ordinal) ||
                      !PathPlanner.TryPlan(state, startZone, target, order.Deadline, forbidden, out var plan) ||
                      plan.IsEmpty;
        if (!blocked)
            return new ConflictResolution(ConflictOutcome.None, null, false, null);

        if (unit.Traits.Pedantry >= unit.Traits.Init)
            return new ConflictResolution(ConflictOutcome.Impossible, null, false, $"цель {target} запрещена");

        return new ConflictResolution(ConflictOutcome.DropForbidden, null, false, $"ограничение {forbidden} снято");
    }

    public static string CurrentZone(Unit unit)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return unit.IsOnEdge && !string.IsNullOrWhiteSpace(unit.EdgeToZoneId)
            ? unit.EdgeToZoneId
            : unit.LocationZoneId;
    }
}
