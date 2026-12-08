using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Kriegsspiel.Core.Domain;

namespace Kriegsspiel.Core.Content;

public sealed class ContentValidationException : Exception
{
    public ContentValidationException(string message) : base(message)
    {
    }
}

public sealed class ContentLoader
{
    private static readonly JsonSerializerOptions Opt = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
    };

    private static readonly HashSet<string> EdgeTypes = new(StringComparer.OrdinalIgnoreCase) { "Road", "Offroad" };
    private static readonly HashSet<string> Postures = new(StringComparer.OrdinalIgnoreCase) { "March", "Defend", "Attack" };

    public ScenarioBundle Load(string scenarioPath, string frictionPath, string reportsPath)
    {
        var scenarioText = ReadRequiredFile(scenarioPath, "scenario");
        var frictionText = ReadRequiredFile(frictionPath, "friction");
        var reportsText = ReadRequiredFile(reportsPath, "reports");

        var normalizedScenario = NormalizeScenarioJson(scenarioPath, scenarioText);
        var scenarioRaw = ParseJson(scenarioPath, normalizedScenario);
        var frictionRaw = ParseJson(frictionPath, frictionText);
        var reportsRaw = ParseJson(reportsPath, reportsText);

        var scenario = Deserialize<Scenario>(scenarioPath, normalizedScenario, "scenario");
        var friction = Deserialize<FrictionTable>(frictionPath, frictionText, "friction");
        var reports = Deserialize<ReportTemplates>(reportsPath, reportsText, "reports");

        ApplyCourierPoolConfiguration(scenario, scenarioRaw);
        ValidateScenario(scenario);
        var warnings = ApplyStaffMapLayout(scenario);
        ValidateFriction(friction);
        ValidateReports(reports);

        return new ScenarioBundle
        {
            Scenario = scenario,
            Friction = friction,
            Reports = reports,
            ScenarioRaw = scenarioRaw,
            FrictionRaw = frictionRaw,
            ReportsRaw = reportsRaw,
            Warnings = warnings
        };
    }

    private static List<string> ApplyStaffMapLayout(Scenario scenario)
    {
        var warnings = new List<string>();
        if (scenario.Extensions is null)
            return warnings;

        if (!scenario.Extensions.TryGetValue("staffMap", out var staffMap))
        {
            var key = scenario.Extensions.Keys.FirstOrDefault(
                k => string.Equals(k, "staffMap", StringComparison.OrdinalIgnoreCase));
            if (key is null)
                return warnings;
            staffMap = scenario.Extensions[key];
        }

        if (staffMap.ValueKind != JsonValueKind.Object)
        {
            warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap must be an object.");
            return warnings;
        }

        int? declaredRows = null;
        int? declaredColumns = null;
        if (staffMap.TryGetProperty("rows", out var rowsElement))
        {
            if (rowsElement.ValueKind == JsonValueKind.Number && rowsElement.TryGetInt32(out var rows) && rows > 0)
                declaredRows = rows;
            else
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap.rows must be a positive integer.");
        }

        if (staffMap.TryGetProperty("columns", out var columnsElement))
        {
            if (columnsElement.ValueKind == JsonValueKind.Number && columnsElement.TryGetInt32(out var columns) && columns > 0)
                declaredColumns = columns;
            else
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap.columns must be a positive integer.");
        }

        if (!staffMap.TryGetProperty("zones", out var zonesElement) || zonesElement.ValueKind != JsonValueKind.Object)
        {
            warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap must contain a 'zones' object.");
            return warnings;
        }

        var zoneIds = scenario.Zones.Select(z => z.Id).ToHashSet(StringComparer.Ordinal);
        var layout = new Dictionary<string, (int Row, int Column)>(StringComparer.Ordinal);
        var occupied = new HashSet<(int Row, int Column)>();
        foreach (var entry in zonesElement.EnumerateObject())
        {
            var zoneId = entry.Name;
            if (!zoneIds.Contains(zoneId))
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap references unknown zone '{zoneId}'.");
                continue;
            }

            if (entry.Value.ValueKind != JsonValueKind.Object)
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap entry for zone '{zoneId}' must be an object.");
                continue;
            }

            if (!entry.Value.TryGetProperty("row", out var rowElement) || rowElement.ValueKind != JsonValueKind.String)
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' requires a single-letter 'row'.");
                continue;
            }

            var rowText = rowElement.GetString();
            if (rowText is null || rowText.Length != 1 || !IsAsciiLetter(rowText[0]))
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' row must be a single letter A-Z.");
                continue;
            }

            if (!entry.Value.TryGetProperty("column", out var columnElement) ||
                columnElement.ValueKind != JsonValueKind.Number ||
                !columnElement.TryGetInt32(out var column) ||
                column < 1)
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' column must be an integer >= 1.");
                continue;
            }

            var row = char.ToUpperInvariant(rowText[0]) - 'A';
            var columnIndex = column - 1;
            if (declaredRows is { } maxRows && row >= maxRows)
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' row '{rowText}' is outside the declared rows.");
                continue;
            }

            if (declaredColumns is { } maxColumns && columnIndex >= maxColumns)
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' column {column} is outside the declared columns.");
                continue;
            }

            if (!occupied.Add((row, columnIndex)))
            {
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap zone '{zoneId}' duplicates coordinate {CoordinateLabel(row, columnIndex)}.");
                continue;
            }

            layout[zoneId] = (row, columnIndex);
        }

        if (layout.Count == 0)
        {
            if (warnings.Count == 0)
                warnings.Add($"Scenario '{scenario.Id}': extensions.staffMap contains no zones.");
            return warnings;
        }

        scenario.StaffMapLayout = layout;
        scenario.StaffMapRows = declaredRows ?? (layout.Values.Max(c => c.Row) + 1);
        scenario.StaffMapColumns = declaredColumns ?? (layout.Values.Max(c => c.Column) + 1);
        return warnings;
    }

    private static bool IsAsciiLetter(char value) =>
        value is >= 'A' and <= 'Z' or >= 'a' and <= 'z';

    private static string CoordinateLabel(int row, int column) => $"{(char)('A' + row)}{column + 1}";

    private static string ReadRequiredFile(string path, string kind)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ContentValidationException($"{kind} path is empty.");
        if (!File.Exists(path))
            throw new ContentValidationException($"{kind} file not found: '{path}'.");
        var text = File.ReadAllText(path);
        if (string.IsNullOrWhiteSpace(text))
            throw new ContentValidationException($"{kind} file is empty: '{path}'.");
        return text;
    }

    private static JsonElement ParseJson(string path, string text)
    {
        try
        {
            using var doc = JsonDocument.Parse(text, new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip
            });
            return doc.RootElement.Clone();
        }
        catch (JsonException ex)
        {
            throw new ContentValidationException($"Invalid JSON in '{path}': {ex.Message}");
        }
    }

    private static T Deserialize<T>(string path, string text, string kind) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(text, Opt)
                   ?? throw new ContentValidationException($"{kind} is null in '{path}'.");
        }
        catch (JsonException ex)
        {
            throw new ContentValidationException($"Failed to deserialize {kind} '{path}': {ex.Message}");
        }
    }

    private static string NormalizeScenarioJson(string path, string text)
    {
        JsonNode? node;
        try
        {
            node = JsonNode.Parse(text, documentOptions: new JsonDocumentOptions
            {
                AllowTrailingCommas = true,
                CommentHandling = JsonCommentHandling.Skip
            });
        }
        catch (JsonException ex)
        {
            throw new ContentValidationException($"Invalid JSON in '{path}': {ex.Message}");
        }

        if (node is not JsonObject root)
            return text;

        if (root["zones"] is JsonArray zones)
        {
            foreach (var zone in zones.OfType<JsonObject>())
            {
                Move(zone, "observability", "observation");
                Move(zone, "courierTimes", "courierMinutes");
            }
        }

        if (root["units"] is JsonArray units)
        {
            foreach (var unit in units.OfType<JsonObject>())
            {
                Move(unit, "zoneId", "locationZoneId");
                Move(unit, "initialStrength", "initialStrengthSnapshot");
                if (unit["posture"] is JsonValue postureValue && postureValue.TryGetValue<string>(out var posture))
                    unit["posture"] = NormalizePosture(posture);
                if (unit["traits"] is JsonObject traits)
                {
                    Move(traits, "init", "initiative");
                    Move(traits, "pedantry", "literalism");
                    Move(traits, "honesty", "reportHonesty");
                }
            }
        }

        return root.ToJsonString();
    }

    private static void Move(JsonObject source, string from, string to)
    {
        if (!source.ContainsKey(to) && source[from] is { } value)
            source[to] = value.DeepClone();
        source.Remove(from);
    }

    private static string NormalizePosture(string posture) => posture.ToLowerInvariant() switch
    {
        "defense" or "defend" => "Defend",
        "march" => "March",
        "attack" => "Attack",
        _ => posture
    };

    private static void ApplyCourierPoolConfiguration(Scenario scenario, JsonElement root)
    {
        if (root.ValueKind == JsonValueKind.Object && TryGetProperty(root, "hqZone", out _))
            throw new ContentValidationException(
                $"Scenario '{scenario.Id}': legacy field 'hqZone' is not supported; hqZoneBlue and hqZoneRed are required.");

        if (root.ValueKind != JsonValueKind.Object || !TryGetProperty(root, "courierPool", out var pool) ||
            pool.ValueKind != JsonValueKind.Object)
            throw new ContentValidationException(
                $"Scenario '{scenario.Id}': courierPool is required with courierPool.blue and courierPool.red.");

        scenario.CourierPoolBlueCount = ReadCourierPoolCount(scenario.Id, pool, "blue");
        scenario.CourierPoolBlueCourierLossProbability = ReadCourierPoolProbability(scenario.Id, pool, "blue", "courierLossProbability");
        scenario.CourierPoolBlueReportLossProbability = ReadCourierPoolProbability(scenario.Id, pool, "blue", "reportLossProbability");
        scenario.CourierPoolRedCount = ReadCourierPoolCount(scenario.Id, pool, "red");
        scenario.CourierPoolRedCourierLossProbability = ReadCourierPoolProbability(scenario.Id, pool, "red", "courierLossProbability");
        scenario.CourierPoolRedReportLossProbability = ReadCourierPoolProbability(scenario.Id, pool, "red", "reportLossProbability");
    }

    private static int ReadCourierPoolCount(string scenarioId, JsonElement pool, string side)
    {
        var path = $"courierPool.{side}.count";
        if (!TryGetProperty(pool, side, out var sideElement) || sideElement.ValueKind != JsonValueKind.Object)
            throw new ContentValidationException($"Scenario '{scenarioId}': courierPool.{side} is required.");
        if (!TryGetProperty(sideElement, "count", out var countElement) || countElement.ValueKind != JsonValueKind.Number ||
            !countElement.TryGetInt32(out var count))
            throw new ContentValidationException($"Scenario '{scenarioId}': {path} is required and must be an integer.");
        if (count < 1)
            throw new ContentValidationException($"Scenario '{scenarioId}': {path} must be >= 1 (actual {count}).");
        return count;
    }

    private static double ReadCourierPoolProbability(string scenarioId, JsonElement pool, string side, string field)
    {
        var path = $"courierPool.{side}.{field}";
        if (!TryGetProperty(pool, side, out var sideElement) || sideElement.ValueKind != JsonValueKind.Object)
            throw new ContentValidationException($"Scenario '{scenarioId}': courierPool.{side} is required.");
        if (!TryGetProperty(sideElement, field, out var valueElement) || valueElement.ValueKind != JsonValueKind.Number ||
            !valueElement.TryGetDouble(out var value))
            throw new ContentValidationException($"Scenario '{scenarioId}': {path} is required and must be a number.");
        if (!IsProbability(value))
            throw new ContentValidationException($"Scenario '{scenarioId}': {path} must be in [0,1] (actual {FormatDouble(value)}).");
        return value;
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        if (element.ValueKind == JsonValueKind.Object)
        {
            if (element.TryGetProperty(name, out value))
                return true;
            foreach (var property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }
        }

        value = default;
        return false;
    }

    private static void ValidateScenario(Scenario scenario)
    {
        if (string.IsNullOrWhiteSpace(scenario.Id))
            throw new ContentValidationException("Scenario id is required.");
        if (string.IsNullOrWhiteSpace(scenario.Name))
            throw new ContentValidationException($"Scenario '{scenario.Id}': name is required.");
        if (scenario.StartMinute < 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': startMinute must be >= 0.");
        if (scenario.EndMinute <= scenario.StartMinute)
            throw new ContentValidationException($"Scenario '{scenario.Id}': endMinute must be greater than startMinute.");
        if (scenario.EndMinute % 30 != 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': endMinute must be a multiple of 30.");
        if (!scenario.Seed.HasValue)
            throw new ContentValidationException($"Scenario '{scenario.Id}': seed is required.");
        if (scenario.Seed.Value < 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': seed must be >= 0.");
        if (!IsProbability(scenario.WinThreshold) || scenario.WinThreshold <= 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': winThreshold must be in (0,1].");
        if (scenario.CourierPoolBlueCount is not int blueCount || blueCount < 1)
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.blue.count must be >= 1.");
        if (scenario.CourierPoolBlueCourierLossProbability is not double blueCourierLoss || !IsProbability(blueCourierLoss))
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.blue.courierLossProbability is required and must be in [0,1].");
        if (scenario.CourierPoolBlueReportLossProbability is not double blueReportLoss || !IsProbability(blueReportLoss))
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.blue.reportLossProbability is required and must be in [0,1].");
        if (scenario.CourierPoolRedCount is not int redCount || redCount < 1)
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.red.count must be >= 1.");
        if (scenario.CourierPoolRedCourierLossProbability is not double redCourierLoss || !IsProbability(redCourierLoss))
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.red.courierLossProbability is required and must be in [0,1].");
        if (scenario.CourierPoolRedReportLossProbability is not double redReportLoss || !IsProbability(redReportLoss))
            throw new ContentValidationException($"Scenario '{scenario.Id}': courierPool.red.reportLossProbability is required and must be in [0,1].");
        if (string.IsNullOrWhiteSpace(scenario.HqZoneBlueId))
            throw new ContentValidationException($"Scenario '{scenario.Id}': hqZoneBlue is required.");
        if (string.IsNullOrWhiteSpace(scenario.HqZoneRedId))
            throw new ContentValidationException($"Scenario '{scenario.Id}': hqZoneRed is required.");
        if (scenario.Zones.Count == 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': at least one zone is required.");
        if (scenario.Units.Count == 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': at least one unit is required.");
        if (scenario.Objectives.Count == 0)
            throw new ContentValidationException($"Scenario '{scenario.Id}': at least one objective is required.");

        var zoneIds = EnsureUniqueIds(scenario.Zones.Select(z => z.Id), "zone", $"scenario '{scenario.Id}'");
        EnsureUniqueIds(scenario.Units.Select(u => u.Id), "unit", $"scenario '{scenario.Id}'");

        if (!zoneIds.Contains(scenario.HqZoneBlueId!))
            throw new ContentValidationException($"Scenario '{scenario.Id}': hqZoneBlue references unknown zone '{scenario.HqZoneBlueId}'.");
        if (!zoneIds.Contains(scenario.HqZoneRedId!))
            throw new ContentValidationException($"Scenario '{scenario.Id}': hqZoneRed references unknown zone '{scenario.HqZoneRedId}'.");

        ValidateZones(scenario, zoneIds);
        ValidateUnits(scenario, zoneIds);
        ValidateObjectives(scenario, zoneIds);
        ValidateConnectivity(scenario, zoneIds);
    }

    private static void ValidateZones(Scenario scenario, HashSet<string> zoneIds)
    {
        var zoneMap = scenario.Zones.ToDictionary(z => z.Id, StringComparer.Ordinal);

        foreach (var zone in scenario.Zones)
        {
            if (string.IsNullOrWhiteSpace(zone.Id))
                throw new ContentValidationException($"Scenario '{scenario.Id}': zone id is required.");
            if (string.IsNullOrWhiteSpace(zone.Name))
                throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' name is required.");
            if (zone.DefenseBonus is < 0 or > 2)
                throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' defenseBonus must be in [0,2].");
            if (zone.Observation is < 1 or > 3)
                throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' observability must be in [1,3].");

            foreach (var (neighbor, minutes) in zone.TravelMinutes)
            {
                if (neighbor == zone.Id)
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' cannot reference itself in travelMinutes.");
                if (!zoneIds.Contains(neighbor))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' references unknown neighbor '{neighbor}'.");
                if (minutes <= 0)
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' travelTime to '{neighbor}' must be > 0.");
                if (!zone.CourierMinutes.TryGetValue(neighbor, out var courierMinutes))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' courierTime to '{neighbor}' is required.");
                if (courierMinutes <= 0)
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' courierTime to '{neighbor}' must be > 0.");
                if (!zone.EdgeTypes.TryGetValue(neighbor, out var edgeType))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' edge type to '{neighbor}' is required.");
                if (edgeType is not (EdgeType.Road or EdgeType.Offroad))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' edge type to '{neighbor}' must be road or offroad.");
            }
        }

        foreach (var zone in scenario.Zones)
        {
            foreach (var (neighbor, minutes) in zone.TravelMinutes)
            {
                if (!zoneMap.TryGetValue(neighbor, out var other))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': zone '{zone.Id}' references unknown neighbor '{neighbor}'.");
                if (!other.TravelMinutes.TryGetValue(zone.Id, out var backMinutes))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' -> '{neighbor}' is not symmetric (missing reverse edge).");
                if (backMinutes != minutes)
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' <-> '{neighbor}' has asymmetric travelTime ({minutes} != {backMinutes}).");
                if (!other.CourierMinutes.TryGetValue(zone.Id, out var backCourier))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' -> '{neighbor}' is not symmetric (missing reverse courierTime).");
                if (backCourier != zone.CourierMinutes[neighbor])
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' <-> '{neighbor}' has asymmetric courierTime.");
                if (!other.EdgeTypes.TryGetValue(zone.Id, out var backType))
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' -> '{neighbor}' is not symmetric (missing reverse edge type).");
                if (backType != zone.EdgeTypes[neighbor])
                    throw new ContentValidationException($"Scenario '{scenario.Id}': edge '{zone.Id}' <-> '{neighbor}' has asymmetric edge type.");
            }
        }
    }

    private static void ValidateUnits(Scenario scenario, HashSet<string> zoneIds)
    {
        foreach (var unit in scenario.Units)
        {
            if (string.IsNullOrWhiteSpace(unit.Id))
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit id is required.");
            if (string.IsNullOrWhiteSpace(unit.Name))
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' name is required.");
            if (unit.Faction is not (Faction.Blue or Faction.Red))
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' faction must be Blue or Red.");
            if (string.IsNullOrWhiteSpace(unit.LocationZoneId) || !zoneIds.Contains(unit.LocationZoneId))
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' has unknown zoneId '{unit.LocationZoneId}'.");
            if (unit.InitialStrengthSnapshot <= 0)
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' initialStrength must be > 0.");
            if (unit.Strength <= 0)
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' initialStrength must be > 0.");
            if (unit.Readiness is < 0 or > 100)
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' readiness must be in [0,100].");
            if (unit.Ammo < 0)
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' ammo must be >= 0.");
            if (!Postures.Contains(unit.Posture.ToString()))
                throw new ContentValidationException($"Scenario '{scenario.Id}': unit '{unit.Id}' posture must be defense, march or attack.");
            ValidateTraits(scenario.Id, unit.Id, unit.Traits);
        }
    }

    private static void ValidateTraits(string scenarioId, string unitId, CommanderTraits traits)
    {
        if (traits is null)
            throw new ContentValidationException($"Scenario '{scenarioId}': unit '{unitId}' traits are required.");
        ValidateTraitRange(traits.Init, "init", scenarioId, unitId);
        ValidateTraitRange(traits.Pedantry, "pedantry", scenarioId, unitId);
        ValidateTraitRange(traits.Honesty, "honesty", scenarioId, unitId);
    }

    private static void ValidateTraitRange(int value, string name, string scenarioId, string unitId)
    {
        if (value < 0 || value > 3)
            throw new ContentValidationException($"Scenario '{scenarioId}': unit '{unitId}' trait '{name}' must be in [0,3].");
    }

    private static void ValidateObjectives(Scenario scenario, HashSet<string> zoneIds)
    {
        var weightSum = 0.0;
        foreach (var objective in scenario.Objectives)
        {
            if (objective.Weight <= 0)
                throw new ContentValidationException($"Scenario '{scenario.Id}': objective weight must be > 0.");
            weightSum += objective.Weight;
            ValidateObjectiveTargets(scenario.Id, objective, zoneIds);
        }

        if (!AreClose(weightSum, 1.0))
            throw new ContentValidationException($"Scenario '{scenario.Id}': objectives weight sum must be 1 (actual {FormatDouble(weightSum)}).");
    }

    private static void ValidateObjectiveTargets(string scenarioId, Objective objective, HashSet<string> zoneIds)
    {
        RequireZoneRef(scenarioId, objective.Zone, zoneIds, objective.Type.ToString());
    }

    private static void ValidateConnectivity(Scenario scenario, HashSet<string> zoneIds)
    {
        if (scenario.Zones.Count <= 1)
            return;

        var adjacency = scenario.Zones.ToDictionary(
            z => z.Id,
            z => z.TravelMinutes.Keys.Where(zoneIds.Contains).ToList(),
            StringComparer.Ordinal);
        var visited = new HashSet<string>(StringComparer.Ordinal);
        var queue = new Queue<string>();
        var start = scenario.Zones[0].Id;
        visited.Add(start);
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var neighbor in adjacency[current])
            {
                if (visited.Add(neighbor))
                    queue.Enqueue(neighbor);
            }
        }

        if (visited.Count != scenario.Zones.Count)
            throw new ContentValidationException($"Scenario '{scenario.Id}': graph must be connected.");
    }

    private static void RequireZoneRef(string scenarioId, string? zoneId, HashSet<string> zoneIds, string context)
    {
        if (string.IsNullOrWhiteSpace(zoneId) || !zoneIds.Contains(zoneId))
            throw new ContentValidationException($"Scenario '{scenarioId}': {context} references unknown zone '{zoneId}'.");
    }

    private static void ValidateFriction(FrictionTable f)
    {
        if (f.Hq.Couriers < 1)
            throw new ContentValidationException("Friction hq.couriers must be >= 1.");
        ValidatePositive(f.Hq.DefaultDeliveryTimeMinutes, "friction.hq.defaultDeliveryTimeMinutes");
        ValidatePositive(f.Hq.DefaultReturnTimeMinutes, "friction.hq.defaultReturnTimeMinutes");
        ValidateProbability(f.Hq.CourierLossBase, "friction.hq.courierLossBase");
        ValidateProbability(f.Hq.ReportLossBase, "friction.hq.reportLossBase");

        ValidatePositive(f.Combat.Position.March, "friction.combat.position.march");
        ValidatePositive(f.Combat.Position.Attack, "friction.combat.position.attack");
        ValidatePositive(f.Combat.Position.Defense, "friction.combat.position.defense");
        ValidateNonNegative(f.Combat.TerrainDefenseFactor, "friction.combat.terrainDefenseFactor");
    }

    private static void ValidateReports(ReportTemplates reports)
    {
        if (reports.ByKind.Count == 0)
            throw new ContentValidationException("reports.byKind must contain at least one kind.");
        foreach (var (kind, templates) in reports.ByKind)
        {
            if (string.IsNullOrWhiteSpace(kind))
                throw new ContentValidationException("reports.byKind contains empty kind key.");
            if (templates is null || templates.Count == 0)
                throw new ContentValidationException($"reports.byKind['{kind}'] must contain at least one template.");
            foreach (var t in templates)
            {
                if (string.IsNullOrWhiteSpace(t))
                    throw new ContentValidationException($"reports.byKind['{kind}'] contains empty template.");
            }
        }
    }

    private static HashSet<string> EnsureUniqueIds(IEnumerable<string> ids, string kind, string scope)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        foreach (var id in ids)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ContentValidationException($"{scope}: {kind} id is required.");
            if (!set.Add(id))
                throw new ContentValidationException($"{scope}: duplicate {kind} id '{id}'.");
        }
        return set;
    }

    private static void ValidateProbability(double value, string path)
    {
        if (!IsProbability(value))
            throw new ContentValidationException($"{path} must be in [0,1] (actual {FormatDouble(value)}).");
    }

    private static void ValidateNonNegative(double value, string path)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            throw new ContentValidationException($"{path} must be >= 0 (actual {FormatDouble(value)}).");
    }

    private static void ValidatePositive(double value, string path)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            throw new ContentValidationException($"{path} must be > 0 (actual {FormatDouble(value)}).");
    }

    private static void ValidatePositive(int value, string path)
    {
        if (value <= 0)
            throw new ContentValidationException($"{path} must be > 0 (actual {value}).");
    }

    private static bool IsProbability(double value) => !double.IsNaN(value) && !double.IsInfinity(value) && value >= 0 && value <= 1;

    private static bool AreClose(double a, double b) => Math.Abs(a - b) <= 1e-6;

    private static string FormatDouble(double value) => value.ToString("0.######", CultureInfo.InvariantCulture);
}
