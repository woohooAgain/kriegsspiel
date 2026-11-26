using Kriegsspiel.Core.Content;

namespace Kriegsspiel.Core.Orders;

public sealed record OrderScoringContext(
    string? CurrentZoneId = null,
    string? ReserveZoneId = null,
    string? GuardObjectId = null,
    string? ResolvedTargetId = null,
    IReadOnlyCollection<string>? KnownZoneIds = null);

public sealed record AmbiguityBreakdown(
    double MissingTarget,
    double Vague,
    double MissingDeadline,
    double MissingReportBy,
    double Branches,
    double Total);

public static class AmbiguityScorer
{
    private const double MissingTargetWeight = 0.70;
    private const double MissingDeadlineWeight = 0.15;

    public static double Score(Order order) => Breakdown(order, null, null).Total;

    public static double Score(Order order, FrictionTable friction) => Breakdown(order, null, friction).Total;

    public static double Score(Order order, OrderScoringContext? context) => Breakdown(order, context, null).Total;

    public static double Score(Order order, OrderScoringContext? context, FrictionTable? friction) =>
        Breakdown(order, context, friction).Total;

    public static AmbiguityBreakdown Breakdown(
        Order order,
        OrderScoringContext? context = null,
        FrictionTable? friction = null)
    {
        ArgumentNullException.ThrowIfNull(order);

        var missingTarget = IsMissingTarget(order) ? MissingTargetWeight : 0.0;
        var missingDeadline = order.Deadline is null && order.Intent == OrderIntent.Move ? MissingDeadlineWeight : 0.0;
        var total = Math.Clamp(missingTarget + missingDeadline, 0.0, 1.0);

        return new AmbiguityBreakdown(missingTarget, 0.0, missingDeadline, 0.0, 0.0, total);
    }

    public static bool HasTarget(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return !string.IsNullOrWhiteSpace(order.TargetZoneId);
    }

    private static bool IsMissingTarget(Order order) =>
        string.IsNullOrWhiteSpace(order.TargetZoneId) && order.Intent != OrderIntent.Hold;
}
