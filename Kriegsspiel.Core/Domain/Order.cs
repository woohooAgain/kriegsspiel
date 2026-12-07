namespace Kriegsspiel.Core.Orders;

public enum OrderIntent
{
    Move = 0,
    Hold = 1,
    Recon = 2
}

public sealed class Order
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N")[..8];
    public required string ToUnitId { get; init; }
    public OrderIntent Intent { get; init; }
    public string? TargetZoneId { get; init; }
    public int? Deadline
    {
        get => NotLaterThan;
        init => NotLaterThan = value;
    }
    public string? ForbiddenZoneId { get; init; }
    public string Outcome { get; set; } = "";
    public int? CreatedMinute { get; init; }
    public int? SentMinute { get; set; }
    public int? DeliverAt { get; set; }
    public string? TargetObjectId { get; init; }
    public string? TargetUnitId { get; init; }
    public string? TargetEdgeId { get; init; }
    public int? NotLaterThan { get; init; }
    public int? ReportBy { get; init; }
    public int IssuedAt { get; init; }
    public double AmbiguityScore { get; init; }
    public int OrderVersion { get; init; } = 1;
    public string? OriginalText { get; init; }
    public string? Explanation { get; init; }
    public string? IssuerId { get; init; }
    public List<string> VaguePatterns { get; init; } = new();
    public int? DeliveredMinute { get; set; }
    public bool Lost { get; set; }

    public bool HasValidStructure => !string.IsNullOrWhiteSpace(ToUnitId);
}
