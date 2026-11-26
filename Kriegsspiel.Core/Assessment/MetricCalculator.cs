using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

namespace Kriegsspiel.Core.Assessment;

public sealed record MetricOptions
{
    public int? LostOrderPenaltyMinutes { get; init; }
    public Func<int, Objective?, double>? ObjectiveProgressAt { get; init; }
    public int InitiativeWindowMinutes { get; init; } = 30;
}

public sealed record OrderDelayMetrics(
    double AverageMinutes,
    int DeliveredOrders);

public sealed record AmbiguityMetrics(int TotalOrders, int AmbiguousOrders, double Share);

public sealed record ReactionRecord(int ShownMinute, int? ReactionMinute, int? Segment, double DelayMinutes);

public sealed record ReactionMetrics(
    int Contradictions,
    int Reacted,
    double Share,
    double AverageDelayMinutes,
    IReadOnlyList<ReactionRecord> Details);

public sealed record PoorControlMetrics(
    int ImmediateLosses,
    int PendingLosses,
    int TotalLosses,
    IReadOnlyList<string> Sources);

public sealed record InitiativeRecord(
    string UnitId,
    int Minute,
    int EvaluationMinute,
    double ProgressAtStart,
    double ProgressAtEnd,
    bool UnitAlive,
    bool ToBetter);

public sealed record InitiativeMetrics(
    int Count,
    int BetterCount,
    double BetterShare,
    IReadOnlyList<InitiativeRecord> Details);

public sealed record LiteralismMetrics(int Count, IReadOnlyList<string> OrderIds);

public sealed record IntentDiscrepancy(
    string OrderId,
    string? OriginalIntent,
    string? EffectiveIntent,
    IReadOnlyList<string> Changes,
    int? Confidence,
    string? SourceId);

public sealed record IntentDiscrepancyMetrics(int Count, IReadOnlyList<IntentDiscrepancy> Details);

public sealed record CivilianMetrics(
    int Casualties,
    int TotalGroups,
    int EvacuatedGroups,
    int Tasks,
    int CompletedTasks,
    double TaskCompletionShare);

public sealed record MetricSnapshot(
    OrderDelayMetrics OrderDelay,
    AmbiguityMetrics Ambiguity,
    AmbiguityMetrics Failures);

public sealed class MetricCalculator
{
    public MetricCalculator(
        Scenario scenario,
        MetricOptions? options = null,
        ObjectiveEvaluator? evaluator = null)
    {
        ArgumentNullException.ThrowIfNull(scenario);
    }

    public MetricSnapshot Calculate(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        return new MetricSnapshot(
            OrderDelay(state),
            Ambiguity(state),
            Failures(state));
    }

    public OrderDelayMetrics OrderDelay(GameState state)
    {
        var delays = new List<double>();
        foreach (var order in state.Orders)
        {
            if (order.DeliverAt is int deliverAt && order.CreatedMinute is int createdMinute)
                delays.Add(deliverAt - createdMinute);
        }

        return new OrderDelayMetrics(
            delays.Count == 0 ? 0 : delays.Average(),
            delays.Count);
    }

    public AmbiguityMetrics Ambiguity(GameState state)
    {
        int total = state.Orders.Count;
        int ambiguous = state.Orders.Count(order => AmbiguityScorer.Score(order) > 0);
        return new AmbiguityMetrics(total, ambiguous, Share(ambiguous, total));
    }

    public AmbiguityMetrics Failures(GameState state)
    {
        int total = state.Orders.Count;
        int failed = state.Orders.Count(order =>
            string.Equals(order.Outcome, "Distorted", StringComparison.Ordinal) ||
            string.Equals(order.Outcome, "FailedRejected", StringComparison.Ordinal));
        return new AmbiguityMetrics(total, failed, Share(failed, total));
    }

    private static double Share(int count, int total) =>
        total == 0 ? 0 : (double)count / total;
}
