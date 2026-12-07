namespace Kriegsspiel.Core.Contracts;

using Kriegsspiel.Core.Domain;

public interface IReportFactory
{
    Report CreateWithHonesty(
        int eventMinute,
        int deliveryMinute,
        Unit source,
        int confidence,
        ReportKind kind = ReportKind.Status,
        string text = "",
        string? factKey = null,
        Dictionary<string, string>? facts = null,
        string? reportedBy = null,
        int? honesty = null,
        string? observedZoneId = null,
        IReadOnlyCollection<Unit>? observedEnemies = null);
}
