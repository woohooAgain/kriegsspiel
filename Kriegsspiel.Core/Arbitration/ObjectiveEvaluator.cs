using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Arbitration;

public sealed record ObjectiveCheck(int Minute, ControlState Control, double Score);

public sealed record ObjectiveEvaluation(
    int Index,
    Objective Objective,
    double Weight,
    double Fraction,
    bool Achieved,
    double Threshold,
    IReadOnlyList<ObjectiveCheck> Checks);

public sealed record ScenarioObjectiveEvaluation(
    IReadOnlyList<ObjectiveEvaluation> Objectives,
    double WeightSum,
    bool WeightsValid,
    double Score,
    double WinThreshold,
    bool IsVictory);

public sealed class ObjectiveEvaluator
{
    public const double DefaultWinThreshold = 0.7;

    private const double Tolerance = 1e-9;

    private readonly Faction _friendlyFaction;

    public ObjectiveEvaluator(Faction? friendlyFaction = null)
    {
        _friendlyFaction = friendlyFaction ?? Faction.Blue;
    }

    public Faction FriendlyFaction => _friendlyFaction;

    public ScenarioObjectiveEvaluation Evaluate(Scenario scenario, GameState state)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(state);

        var minute = EndMinute(scenario, state);
        var objectives = new List<ObjectiveEvaluation>(scenario.Objectives.Count);
        for (var index = 0; index < scenario.Objectives.Count; index++)
            objectives.Add(EvaluateObjective(scenario.Objectives[index], state, scenario, index, minute));

        double weightSum = objectives.Sum(o => o.Weight);
        double score = objectives.Sum(o => o.Weight * o.Fraction);
        double threshold = scenario.WinThreshold > 0
            ? scenario.WinThreshold
            : DefaultWinThreshold;

        return new ScenarioObjectiveEvaluation(
            objectives,
            weightSum,
            Math.Abs(weightSum - 1.0) <= Tolerance,
            score,
            threshold,
            score >= threshold - Tolerance);
    }

    public ObjectiveEvaluation EvaluateObjective(
        Objective objective,
        GameState state,
        Scenario? scenario = null,
        int index = 0,
        int? minute = null)
    {
        ArgumentNullException.ThrowIfNull(objective);
        ArgumentNullException.ThrowIfNull(state);

        var evaluatedMinute = minute
            ?? (scenario is not null ? EndMinute(scenario, state) : state.EndMinute ?? state.Clock.Now);
        var (control, fraction) = StateScore(objective, state);

        return new ObjectiveEvaluation(
            index,
            objective,
            objective.Weight,
            fraction,
            fraction >= 1.0 - Tolerance,
            1.0,
            [new ObjectiveCheck(evaluatedMinute, control, fraction)]);
    }

    private (ControlState Control, double Fraction) StateScore(Objective objective, GameState state)
    {
        if (!string.IsNullOrWhiteSpace(objective.Zone))
            return ZoneControl(objective.Zone, state);

        if (objective.Type == ObjectiveType.PreserveStrength && !string.IsNullOrWhiteSpace(objective.Unit))
            return StrengthState(objective, state);

        return (ControlState.Failed, 0.0);
    }

    private (ControlState Control, double Fraction) ZoneControl(string zoneId, GameState state)
    {
        bool friendly = false;
        bool hostile = false;

        foreach (var unit in state.Units.Values)
        {
            if (unit.IsOnEdge || unit.LocationZoneId != zoneId || !unit.IsCombatEffective)
                continue;

            if (unit.Faction == _friendlyFaction)
                friendly = true;
            else if (unit.IsEnemyOf(_friendlyFaction))
                hostile = true;
        }

        if (friendly && hostile)
            return (ControlState.Contested, 0.5);
        if (friendly)
            return (ControlState.Achieved, 1.0);
        return (ControlState.Failed, 0.0);
    }

    private static (ControlState Control, double Fraction) StrengthState(Objective objective, GameState state)
    {
        if (!state.Units.TryGetValue(objective.Unit!, out var unit))
            return (ControlState.Failed, 0.0);

        int required = objective.MinPercent ?? 50;
        bool preserved = unit.IsCombatEffective &&
            unit.StrengthSnapshot > 0 &&
            100.0 * unit.Strength / unit.StrengthSnapshot >= required;

        return preserved
            ? (ControlState.Achieved, 1.0)
            : (ControlState.Failed, 0.0);
    }

    private static int EndMinute(Scenario scenario, GameState state)
    {
        if (scenario.EndMinute > 0)
            return scenario.EndMinute;
        if (state.EndMinute is int end)
            return end;
        return state.Clock.Now;
    }
}
