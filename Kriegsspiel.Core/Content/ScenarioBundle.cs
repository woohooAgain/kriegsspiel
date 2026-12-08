using System.Text.Json;

namespace Kriegsspiel.Core.Content;

using Kriegsspiel.Core.Domain;

public sealed class ScenarioBundle
{
    public required Scenario Scenario { get; init; }
    public required FrictionTable Friction { get; init; }
    public required ReportTemplates Reports { get; init; }
    public JsonElement? ScenarioRaw { get; init; }
    public JsonElement? FrictionRaw { get; init; }
    public JsonElement? ReportsRaw { get; init; }
    public List<string> Warnings { get; init; } = new();
}

public static class GameStateFactory
{
    public static GameState FromBundle(ScenarioBundle b)
    {
        var scenario = b.Scenario;
        var state = new GameState
        {
            ScenarioId = scenario.Id,
            HqZoneBlueId = scenario.HqZoneBlueId,
            HqZoneRedId = scenario.HqZoneRedId,
            CourierPoolBlueCount = scenario.CourierPoolBlueCount,
            CourierPoolRedCount = scenario.CourierPoolRedCount,
            CourierPoolBlueCourierLossProbability = scenario.CourierPoolBlueCourierLossProbability,
            CourierPoolBlueReportLossProbability = scenario.CourierPoolBlueReportLossProbability,
            CourierPoolRedCourierLossProbability = scenario.CourierPoolRedCourierLossProbability,
            CourierPoolRedReportLossProbability = scenario.CourierPoolRedReportLossProbability,
            Clock = new Clock(scenario.StartMinute),
            Zones = scenario.Zones.ToDictionary(z => z.Id),
            Units = scenario.Units.ToDictionary(u => u.Id),
            Knowledge = new PlayerKnowledge(),
            Orders = new(),
            DeliveredReports = new(),
            EventLog = new(),
            EndMinute = scenario.EndMinute,
            Seed = scenario.Seed ?? 0,
            RngState = scenario.Seed ?? 0
        };

        foreach (var unit in state.Units.Values)
        {
            if (state.Zones.TryGetValue(unit.LocationZoneId, out var zone) && !zone.PresentUnitIds.Contains(unit.Id))
                zone.PresentUnitIds.Add(unit.Id);
        }

        AddCouriers(state, Faction.Blue, scenario.CourierPoolBlueCount ?? 0, "B");
        AddCouriers(state, Faction.Red, scenario.CourierPoolRedCount ?? 0, "R");

        return state;
    }

    private static void AddCouriers(GameState state, Faction faction, int count, string prefix)
    {
        for (var i = 0; i < count; i++)
            state.Couriers.Add(new Courier
            {
                Id = $"{prefix}{i + 1:00}",
                Faction = faction,
                State = CourierState.Idle
            });
    }
}
