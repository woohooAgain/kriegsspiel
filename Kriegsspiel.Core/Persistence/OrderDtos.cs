using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;

namespace Kriegsspiel.Core.Persistence;

public sealed class OrderDto
{
    public string Id { get; init; } = "";
    public string ToUnitId { get; init; } = "";
    public OrderIntent Intent { get; init; }
    public string? TargetZoneId { get; init; }
    public string? ForbiddenZoneId { get; init; }
    public string Outcome { get; init; } = "";
    public int? CreatedMinute { get; init; }
    public int? SentMinute { get; init; }
    public int? DeliverAt { get; init; }
    public string? TargetObjectId { get; init; }
    public string? TargetUnitId { get; init; }
    public string? TargetEdgeId { get; init; }
    public int? NotLaterThan { get; init; }
    public int? ReportBy { get; init; }
    public int IssuedAt { get; init; }
    public double AmbiguityScore { get; init; }
    public int OrderVersion { get; init; }
    public string? OriginalText { get; init; }
    public string? Explanation { get; init; }
    public string? IssuerId { get; init; }
    public List<string> VaguePatterns { get; init; } = new();
    public int? DeliveredMinute { get; init; }
    public bool Lost { get; init; }

    public static OrderDto From(Order order) => new()
    {
        Id = order.Id,
        ToUnitId = order.ToUnitId,
        Intent = order.Intent,
        TargetZoneId = order.TargetZoneId,
        ForbiddenZoneId = order.ForbiddenZoneId,
        Outcome = order.Outcome,
        CreatedMinute = order.CreatedMinute,
        SentMinute = order.SentMinute,
        DeliverAt = order.DeliverAt,
        TargetObjectId = order.TargetObjectId,
        TargetUnitId = order.TargetUnitId,
        TargetEdgeId = order.TargetEdgeId,
        NotLaterThan = order.NotLaterThan,
        ReportBy = order.ReportBy,
        IssuedAt = order.IssuedAt,
        AmbiguityScore = order.AmbiguityScore,
        OrderVersion = order.OrderVersion,
        OriginalText = order.OriginalText,
        Explanation = order.Explanation,
        IssuerId = order.IssuerId,
        VaguePatterns = new List<string>(order.VaguePatterns),
        DeliveredMinute = order.DeliveredMinute,
        Lost = order.Lost
    };

    public Order ToDomain() => new()
    {
        Id = Id,
        ToUnitId = ToUnitId,
        Intent = Intent,
        TargetZoneId = TargetZoneId,
        ForbiddenZoneId = ForbiddenZoneId,
        Outcome = Outcome,
        CreatedMinute = CreatedMinute,
        SentMinute = SentMinute,
        DeliverAt = DeliverAt,
        TargetObjectId = TargetObjectId,
        TargetUnitId = TargetUnitId,
        TargetEdgeId = TargetEdgeId,
        NotLaterThan = NotLaterThan,
        ReportBy = ReportBy,
        IssuedAt = IssuedAt,
        AmbiguityScore = AmbiguityScore,
        OrderVersion = OrderVersion,
        OriginalText = OriginalText,
        Explanation = Explanation,
        IssuerId = IssuerId,
        VaguePatterns = new List<string>(VaguePatterns),
        DeliveredMinute = DeliveredMinute,
        Lost = Lost
    };
}

public sealed class EffectiveOrderDto
{
    public string Id { get; init; } = "";
    public string SourceOrderId { get; init; } = "";
    public int OrderVersion { get; init; }
    public string ToUnitId { get; init; } = "";
    public OrderIntent Intent { get; init; }
    public string? TargetZoneId { get; init; }
    public string? ForbiddenZoneId { get; init; }
    public string Outcome { get; init; } = "";
    public int? CreatedMinute { get; init; }
    public int? SentMinute { get; init; }
    public int? DeliverAt { get; init; }
    public string? TargetObjectId { get; init; }
    public string? TargetUnitId { get; init; }
    public string? TargetEdgeId { get; init; }
    public int? NotLaterThan { get; init; }
    public int? ReportBy { get; init; }
    public double AmbiguityScore { get; init; }
    public int EffectiveAtMinute { get; init; }
    public Misinterpretation Misinterpretation { get; init; }
    public bool IsClarification { get; init; }
    public string? OriginalText { get; init; }
    public string? Note { get; init; }

    public static EffectiveOrderDto From(EffectiveOrder order) => new()
    {
        Id = order.Id,
        SourceOrderId = order.SourceOrderId,
        OrderVersion = order.OrderVersion,
        ToUnitId = order.ToUnitId,
        Intent = order.Intent,
        TargetZoneId = order.TargetZoneId,
        ForbiddenZoneId = order.ForbiddenZoneId,
        Outcome = order.Outcome,
        CreatedMinute = order.CreatedMinute,
        SentMinute = order.SentMinute,
        DeliverAt = order.DeliverAt,
        TargetObjectId = order.TargetObjectId,
        TargetUnitId = order.TargetUnitId,
        TargetEdgeId = order.TargetEdgeId,
        NotLaterThan = order.NotLaterThan,
        ReportBy = order.ReportBy,
        AmbiguityScore = order.AmbiguityScore,
        EffectiveAtMinute = order.EffectiveAtMinute,
        Misinterpretation = order.Misinterpretation,
        IsClarification = order.IsClarification,
        OriginalText = order.OriginalText,
        Note = order.Note
    };

    public EffectiveOrder ToDomain() => new()
    {
        Id = Id,
        SourceOrderId = SourceOrderId,
        OrderVersion = OrderVersion,
        ToUnitId = ToUnitId,
        Intent = Intent,
        TargetZoneId = TargetZoneId,
        ForbiddenZoneId = ForbiddenZoneId,
        Outcome = Outcome,
        CreatedMinute = CreatedMinute,
        SentMinute = SentMinute,
        DeliverAt = DeliverAt,
        TargetObjectId = TargetObjectId,
        TargetUnitId = TargetUnitId,
        TargetEdgeId = TargetEdgeId,
        NotLaterThan = NotLaterThan,
        ReportBy = ReportBy,
        AmbiguityScore = AmbiguityScore,
        EffectiveAtMinute = EffectiveAtMinute,
        Misinterpretation = Misinterpretation,
        IsClarification = IsClarification,
        OriginalText = OriginalText,
        Note = Note
    };
}
