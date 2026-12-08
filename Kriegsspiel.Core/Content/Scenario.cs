using System.Text.Json;
using System.Text.Json.Serialization;
using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Content;

public sealed class Scenario
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public int StartMinute { get; init; }
    public int EndMinute { get; init; }
    public int? Seed { get; init; }

    [JsonPropertyName("hqZoneBlue")]
    public string? HqZoneBlueId { get; set; }

    [JsonPropertyName("hqZoneRed")]
    public string? HqZoneRedId { get; set; }

    [JsonPropertyName("winThreshold")]
    public double WinThreshold { get; set; } = 0.7;

    [JsonIgnore]
    public int? CourierPoolBlueCount { get; set; }

    [JsonIgnore]
    public double? CourierPoolBlueCourierLossProbability { get; set; }

    [JsonIgnore]
    public double? CourierPoolBlueReportLossProbability { get; set; }

    [JsonIgnore]
    public int? CourierPoolRedCount { get; set; }

    [JsonIgnore]
    public double? CourierPoolRedCourierLossProbability { get; set; }

    [JsonIgnore]
    public double? CourierPoolRedReportLossProbability { get; set; }

    public List<Zone> Zones { get; init; } = new();
    public List<Unit> Units { get; init; } = new();
    public List<Objective> Objectives { get; init; } = new();
    public Dictionary<string, JsonElement> Extensions { get; init; } = new();

    [JsonIgnore]
    public IReadOnlyDictionary<string, (int Row, int Column)>? StaffMapLayout { get; set; }

    [JsonIgnore]
    public int StaffMapRows { get; set; }

    [JsonIgnore]
    public int StaffMapColumns { get; set; }
}
