using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Arbitration;

public sealed record TurnResult(
    IReadOnlyList<Report> NewReports,
    int Now,
    ScenarioObjectiveEvaluation? Evaluation = null);

public sealed record TransmissionResult(int DelayMinutes, bool Lost);
