using System.Text.Json;
using System.Text.Json.Nodes;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Tests.Fixtures;

namespace Kriegsspiel.Core.Tests;

public sealed class ContentLoaderTests : IDisposable
{
    private readonly string _tempRoot;

    public ContentLoaderTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "kriegsspiel-content-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempRoot);
    }

    [Fact]
    public void Load_RepositoryScenarios_V05_MapsBothSides()
    {
        var test = LoadRepository("test_01");
        Assert.Equal("test_01", test.Scenario.Id);
        Assert.Equal("START", test.Scenario.HqZoneBlueId);
        Assert.Equal("OBJ", test.Scenario.HqZoneRedId);
        Assert.Equal(2, test.Scenario.CourierPoolBlueCount);
        Assert.Equal(2, test.Scenario.CourierPoolRedCount);
        Assert.Equal(0.05, test.Scenario.CourierPoolBlueCourierLossProbability!.Value, 6);
        Assert.Equal(0.05, test.Scenario.CourierPoolRedCourierLossProbability!.Value, 6);
        Assert.Equal(0.03, test.Scenario.CourierPoolBlueReportLossProbability!.Value, 6);
        Assert.Equal(0.03, test.Scenario.CourierPoolRedReportLossProbability!.Value, 6);
        Assert.Equal(0.7, test.Scenario.WinThreshold, 6);
        Assert.False(string.IsNullOrWhiteSpace(test.Scenario.Name));
        Assert.DoesNotContain(test.Scenario.Units, u => u.Type == UnitType.HQ);
        Assert.All(test.Scenario.Units, u => Assert.True(u.Faction is Faction.Blue or Faction.Red));
        Assert.All(test.Scenario.Zones, z =>
        {
            Assert.InRange(z.DefenseBonus, 0, 2);
            Assert.InRange(z.Observation, 1, 3);
            Assert.All(z.CourierMinutes.Values, c => Assert.True(c > 0));
            Assert.All(z.EdgeTypes.Values, e => Assert.True(e is EdgeType.Road or EdgeType.Offroad));
        });
        Assert.Equal(1.0, test.Scenario.Objectives.Sum(o => o.Weight), 6);
        Assert.All(test.Scenario.Objectives, objective =>
        {
            Assert.Equal(ObjectiveType.HoldZone, objective.Type);
            Assert.False(string.IsNullOrWhiteSpace(objective.Zone));
        });

        var crossing = LoadRepository("crossing_01");
        Assert.Equal("crossing_01", crossing.Scenario.Id);
        Assert.Equal("B2", crossing.Scenario.HqZoneBlueId);
        Assert.Equal("B4", crossing.Scenario.HqZoneRedId);
        Assert.DoesNotContain(crossing.Scenario.Units, u => u.Type == UnitType.HQ);
        var east = crossing.Scenario.Zones.Single(z => z.Id == "B4");
        Assert.Equal(2, east.DefenseBonus);
        Assert.Equal(1, east.Observation);
        Assert.Equal(EdgeType.Road, crossing.Scenario.Zones.Single(z => z.Id == "B3").EdgeTypes["B4"]);
        Assert.Equal(1.0, crossing.Scenario.Objectives.Sum(o => o.Weight), 6);
        var objective = Assert.Single(crossing.Scenario.Objectives);
        Assert.Equal(ObjectiveType.HoldZone, objective.Type);
        Assert.Equal("B3", objective.Zone);
        Assert.Equal(1.0, objective.Weight, 6);
        Assert.Contains(crossing.Scenario.Zones, z => z.Id == objective.Zone);
    }

    [Fact]
    public void Load_Fs028AiDoctrineScenario_IsValidV05Acceptance()
    {
        var bundle = LoadRepository("fs028_ai_doctrine");
        var scenario = bundle.Scenario;

        Assert.Equal("fs028_ai_doctrine", scenario.Id);
        Assert.Empty(bundle.Warnings);
        Assert.False(string.IsNullOrWhiteSpace(scenario.HqZoneBlueId));
        Assert.False(string.IsNullOrWhiteSpace(scenario.HqZoneRedId));
        Assert.NotEqual(scenario.HqZoneBlueId, scenario.HqZoneRedId);
        Assert.Contains(scenario.Zones, z => z.Id == scenario.HqZoneBlueId);
        Assert.Contains(scenario.Zones, z => z.Id == scenario.HqZoneRedId);
        Assert.InRange(scenario.Zones.Count, 6, 8);
        Assert.InRange(scenario.CourierPoolBlueCount!.Value, 1, int.MaxValue);
        Assert.InRange(scenario.CourierPoolRedCount!.Value, 1, int.MaxValue);
        Assert.InRange(scenario.CourierPoolBlueCourierLossProbability!.Value, 0, 1);
        Assert.InRange(scenario.CourierPoolBlueReportLossProbability!.Value, 0, 1);
        Assert.InRange(scenario.CourierPoolRedCourierLossProbability!.Value, 0, 1);
        Assert.InRange(scenario.CourierPoolRedReportLossProbability!.Value, 0, 1);
        Assert.Equal(0, scenario.EndMinute % 30);
        Assert.All(scenario.Objectives, objective => Assert.Equal(ObjectiveType.HoldZone, objective.Type));
        Assert.Equal(1.0, scenario.Objectives.Sum(o => o.Weight), 6);
        Assert.Contains(scenario.Units, u => u.Faction == Faction.Blue && u.Type == UnitType.Infantry);
        Assert.Contains(scenario.Units, u => u.Faction == Faction.Blue && u.Type == UnitType.Recon);
        Assert.Contains(scenario.Units, u => u.Faction == Faction.Blue && u.Type == UnitType.Artillery);
        Assert.Contains(scenario.Units, u => u.Faction == Faction.Red && u.Type == UnitType.Infantry);
        Assert.Contains(scenario.Units, u => u.Faction == Faction.Red && u.Type == UnitType.Recon);
        Assert.DoesNotContain(scenario.Units, u => u.Type == UnitType.HQ);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenarios_AllFiveHaveMandatoryV05Fields(string id)
    {
        var bundle = LoadRepository(id);

        Assert.False(string.IsNullOrWhiteSpace(bundle.Scenario.HqZoneBlueId));
        Assert.False(string.IsNullOrWhiteSpace(bundle.Scenario.HqZoneRedId));
        Assert.Contains(bundle.Scenario.Zones, z => z.Id == bundle.Scenario.HqZoneBlueId);
        Assert.Contains(bundle.Scenario.Zones, z => z.Id == bundle.Scenario.HqZoneRedId);
        Assert.InRange(bundle.Scenario.CourierPoolBlueCount!.Value, 1, int.MaxValue);
        Assert.InRange(bundle.Scenario.CourierPoolRedCount!.Value, 1, int.MaxValue);
        Assert.InRange(bundle.Scenario.CourierPoolBlueCourierLossProbability!.Value, 0, 1);
        Assert.InRange(bundle.Scenario.CourierPoolBlueReportLossProbability!.Value, 0, 1);
        Assert.InRange(bundle.Scenario.CourierPoolRedCourierLossProbability!.Value, 0, 1);
        Assert.InRange(bundle.Scenario.CourierPoolRedReportLossProbability!.Value, 0, 1);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_MissingHqZoneRed_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root.AsObject().Remove("hqZoneRed")));

        Assert.Contains("hqZoneRed", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_MissingRedCourierPool_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["courierPool"]!.AsObject().Remove("red")));

        Assert.Contains("courierPool.red", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_MissingBlueCourierPool_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["courierPool"]!.AsObject().Remove("blue")));

        Assert.Contains("courierPool.blue", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_LegacyHqZoneAlias_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root =>
            {
                var value = root["hqZoneBlue"];
                root.AsObject().Remove("hqZoneBlue");
                root["hqZone"] = value;
            }));

        Assert.Contains("hqZone", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_HqZoneRedOutsideGraph_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["hqZoneRed"] = "UNKNOWN_ZONE"));

        Assert.Contains("hqZoneRed", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_CourierCountBelowOne_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["courierPool"]!["red"]!["count"] = 0));

        Assert.Contains("courierPool.red.count", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_ProbabilityOutOfRange_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["courierPool"]!["blue"]!["reportLossProbability"] = 1.5));

        Assert.Contains("courierPool.blue.reportLossProbability", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("crossing_01")]
    [InlineData("test_01")]
    [InlineData("fs027_staff_map_10x10")]
    [InlineData("fs027_staff_map_30")]
    [InlineData("fs027_staff_map_partial")]
    public void Load_RepositoryScenario_PartialCourierPool_Throws(string id)
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadRepositoryWithMutation(id, root => root["courierPool"]!["blue"]!.AsObject().Remove("courierLossProbability")));

        Assert.Contains("courierPool.blue.courierLossProbability", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Load_RepositoryScenarios_StaffMapLayout()
    {
        var crossing = LoadRepository("crossing_01");
        Assert.Empty(crossing.Warnings);
        Assert.NotNull(crossing.Scenario.StaffMapLayout);
        var crossingLayout = crossing.Scenario.StaffMapLayout!;
        Assert.Equal(3, crossingLayout.Count);
        Assert.Equal((0, 0), crossingLayout["B2"]);
        Assert.Equal((1, 0), crossingLayout["B3"]);
        Assert.Equal((1, 1), crossingLayout["B4"]);
        Assert.Equal(2, crossing.Scenario.StaffMapRows);
        Assert.Equal(2, crossing.Scenario.StaffMapColumns);

        var test = LoadRepository("test_01");
        Assert.Empty(test.Warnings);
        Assert.Null(test.Scenario.StaffMapLayout);

        var scale = LoadRepository("fs027_staff_map_30");
        Assert.Empty(scale.Warnings);
        Assert.True(scale.Scenario.Zones.Count >= 30);
        Assert.NotNull(scale.Scenario.StaffMapLayout);
        var scaleLayout = scale.Scenario.StaffMapLayout!;
        Assert.Equal(scale.Scenario.Zones.Count, scaleLayout.Count);
        Assert.Equal(12, scale.Scenario.StaffMapRows);
        Assert.Equal(12, scale.Scenario.StaffMapColumns);
        Assert.All(scaleLayout.Values, cell =>
        {
            Assert.InRange(cell.Row, 0, scale.Scenario.StaffMapRows - 1);
            Assert.InRange(cell.Column, 0, scale.Scenario.StaffMapColumns - 1);
        });
        Assert.Equal((10, 9), scaleLayout["Z30"]);

        var partial = LoadRepository("fs027_staff_map_partial");
        Assert.Empty(partial.Warnings);
        Assert.Equal(4, partial.Scenario.Zones.Count);
        Assert.NotNull(partial.Scenario.StaffMapLayout);
        var partialLayout = partial.Scenario.StaffMapLayout!;
        Assert.Equal(3, partialLayout.Count);
        Assert.False(partialLayout.ContainsKey("P4"));
        Assert.Equal((0, 0), partialLayout["P1"]);
        Assert.Equal((0, 1), partialLayout["P2"]);
        Assert.Equal((1, 0), partialLayout["P3"]);
        Assert.Equal(2, partial.Scenario.StaffMapRows);
        Assert.Equal(2, partial.Scenario.StaffMapColumns);
    }

    [Fact]
    public void Load_StaffMapDuplicateCoordinate_WarnsAndKeepsFirst()
    {
        var bundle = LoadWith(scenarioMutator: root => StaffMap(root, staffMap => staffMap["zones"] = new JsonObject
        {
            ["A"] = new JsonObject { ["row"] = "A", ["column"] = 1 },
            ["B"] = new JsonObject { ["row"] = "A", ["column"] = 1 }
        }));

        Assert.NotEmpty(bundle.Warnings);
        Assert.NotNull(bundle.Scenario.StaffMapLayout);
        var layout = bundle.Scenario.StaffMapLayout!;
        Assert.Single(layout);
        Assert.Equal((0, 0), layout["A"]);
        Assert.False(layout.ContainsKey("B"));
    }

    [Fact]
    public void Load_StaffMapUnknownZone_WarnsAndKeepsValidEntries()
    {
        var bundle = LoadWith(scenarioMutator: root => StaffMap(root, staffMap => staffMap["zones"] = new JsonObject
        {
            ["A"] = new JsonObject { ["row"] = "A", ["column"] = 1 },
            ["X"] = new JsonObject { ["row"] = "B", ["column"] = 2 }
        }));

        Assert.NotEmpty(bundle.Warnings);
        Assert.NotNull(bundle.Scenario.StaffMapLayout);
        var layout = bundle.Scenario.StaffMapLayout!;
        Assert.True(layout.ContainsKey("A"));
        Assert.False(layout.ContainsKey("X"));
    }

    [Fact]
    public void Load_StaffMapCoordinateOutsideDeclaredGrid_WarnsAndFallsBack()
    {
        var bundle = LoadWith(scenarioMutator: root => StaffMap(root, staffMap =>
        {
            staffMap["rows"] = 1;
            staffMap["columns"] = 1;
            staffMap["zones"] = new JsonObject
            {
                ["A"] = new JsonObject { ["row"] = "A", ["column"] = 1 },
                ["B"] = new JsonObject { ["row"] = "B", ["column"] = 1 }
            };
        }));

        Assert.NotEmpty(bundle.Warnings);
        Assert.NotNull(bundle.Scenario.StaffMapLayout);
        var layout = bundle.Scenario.StaffMapLayout!;
        Assert.Single(layout);
        Assert.True(layout.ContainsKey("A"));
        Assert.False(layout.ContainsKey("B"));
        Assert.Equal(1, bundle.Scenario.StaffMapRows);
        Assert.Equal(1, bundle.Scenario.StaffMapColumns);
    }

    [Fact]
    public void Load_StaffMapInvalid_WarnsAndFallsBackWithoutThrowing()
    {
        var invalidZones = LoadWith(scenarioMutator: root => StaffMap(root, staffMap => staffMap["zones"] = "broken"));
        Assert.NotEmpty(invalidZones.Warnings);
        Assert.Null(invalidZones.Scenario.StaffMapLayout);

        var notObject = LoadWith(scenarioMutator: root =>
            root["extensions"] = new JsonObject { ["staffMap"] = "broken" });
        Assert.NotEmpty(notObject.Warnings);
        Assert.Null(notObject.Scenario.StaffMapLayout);
    }

    [Fact]
    public void Load_StaffMapInvalidRowOrColumn_WarnsAndSkipsEntry()
    {
        var bundle = LoadWith(scenarioMutator: root => StaffMap(root, staffMap => staffMap["zones"] = new JsonObject
        {
            ["A"] = new JsonObject { ["row"] = "1", ["column"] = 1 },
            ["B"] = new JsonObject { ["row"] = "B", ["column"] = 0 }
        }));

        Assert.NotEmpty(bundle.Warnings);
        Assert.Null(bundle.Scenario.StaffMapLayout);
    }

    [Fact]
    public void Load_StaffMapDoesNotChangeGameData()
    {
        var withoutLayout = LoadWith();
        var withLayout = LoadWith(scenarioMutator: root => StaffMap(root, staffMap => staffMap["zones"] = new JsonObject
        {
            ["A"] = new JsonObject { ["row"] = "A", ["column"] = 1 },
            ["B"] = new JsonObject { ["row"] = "A", ["column"] = 2 }
        }));

        Assert.True(withoutLayout.Scenario.StaffMapLayout is null);
        Assert.NotNull(withLayout.Scenario.StaffMapLayout);
        Assert.Equal(withoutLayout.Scenario.Zones.Count, withLayout.Scenario.Zones.Count);
        Assert.Equal(withoutLayout.Scenario.Units.Count, withLayout.Scenario.Units.Count);
        Assert.Equal(withoutLayout.Scenario.Objectives.Count, withLayout.Scenario.Objectives.Count);
        Assert.Equal(
            withoutLayout.Scenario.Zones.Single(z => z.Id == "A").TravelMinutes["B"],
            withLayout.Scenario.Zones.Single(z => z.Id == "A").TravelMinutes["B"]);
        Assert.Equal(
            withoutLayout.Scenario.Zones.Single(z => z.Id == "A").EdgeTypes["B"],
            withLayout.Scenario.Zones.Single(z => z.Id == "A").EdgeTypes["B"]);
        Assert.Equal(withoutLayout.Scenario.Objectives.Single().Zone, withLayout.Scenario.Objectives.Single().Zone);
        Assert.Equal(withoutLayout.Scenario.Units.Single().LocationZoneId, withLayout.Scenario.Units.Single().LocationZoneId);
    }

    [Fact]
    public void Load_HoldZoneWithoutZone_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Objective(root, 0).Remove("zone")));
        Assert.Contains("zone", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_NonZoneObjectiveType_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Objective(root, 0)["type"] = "PreserveStrength"));
        Assert.Contains("ObjectiveType", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_LegacyScenariosRemoved()
    {
        var root = FindRepoRoot();
        Assert.False(File.Exists(Path.Combine(root, "Content", "scenarios", "fs005_scale_demo.json")));
        Assert.False(File.Exists(Path.Combine(root, "Content", "scenarios", "river_line_10x10.json")));
    }

    [Fact]
    public void Load_V05Schema_MapsFields()
    {
        var bundle = LoadWith();
        Assert.Equal("valid_scenario", bundle.Scenario.Id);
        Assert.Equal("A", bundle.Scenario.HqZoneBlueId);
        Assert.Equal("B", bundle.Scenario.HqZoneRedId);
        Assert.Equal(2, bundle.Scenario.CourierPoolBlueCount);
        Assert.Equal(2, bundle.Scenario.CourierPoolRedCount);
        Assert.Equal(0.05, bundle.Scenario.CourierPoolBlueCourierLossProbability!.Value, 6);
        Assert.Equal(0.05, bundle.Scenario.CourierPoolRedCourierLossProbability!.Value, 6);
        Assert.Equal(0.03, bundle.Scenario.CourierPoolBlueReportLossProbability!.Value, 6);
        Assert.Equal(0.03, bundle.Scenario.CourierPoolRedReportLossProbability!.Value, 6);
        Assert.Equal(0.7, bundle.Scenario.WinThreshold, 6);
        Assert.Single(bundle.Scenario.Units);
        var unit = bundle.Scenario.Units[0];
        Assert.Equal(Faction.Blue, unit.Faction);
        Assert.Equal(50, unit.InitialStrengthSnapshot);
        Assert.Equal(Posture.Defend, unit.Posture);
        Assert.Equal(1, unit.Traits.Init);
        Assert.Equal(1, unit.Traits.Pedantry);
        Assert.Equal(1, unit.Traits.Honesty);
        Assert.Equal(2, bundle.Scenario.Zones.Single(z => z.Id == "A").Observation);
        Assert.Equal(10, bundle.Scenario.Zones.Single(z => z.Id == "A").CourierMinutes["B"]);
        Assert.NotNull(bundle.ScenarioRaw);
        Assert.Empty(bundle.Warnings);
        Assert.Null(bundle.Scenario.StaffMapLayout);
    }

    [Fact]
    public void Load_RepositoryFriction_ExactV04KeySet()
    {
        var root = FindRepoRoot();
        var node = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "Content", "friction.json")))!.AsObject();
        var keys = FlattenKeys(node).OrderBy(k => k, StringComparer.Ordinal).ToArray();

        Assert.Equal(
            new[]
            {
                "combat.position.attack",
                "combat.position.defense",
                "combat.position.march",
                "combat.terrainDefenseFactor",
                "hq.courierLossBase",
                "hq.couriers",
                "hq.defaultDeliveryTimeMinutes",
                "hq.defaultReturnTimeMinutes",
                "hq.reportLossBase"
            },
            keys);
    }

    [Fact]
    public void Load_RepositoryReports_ExactV04KindsWithoutLegacyPlaceholders()
    {
        var root = FindRepoRoot();
        var node = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "Content", "reports.json")))!.AsObject();
        var kinds = node["byKind"]!.AsObject()
            .Select(kv => kv.Key)
            .OrderBy(k => k, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[] { "Arrival", "Contact", "Impossible", "Request", "Status" }, kinds);
        var text = node.ToJsonString();
        Assert.DoesNotContain("fact" + "Key", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Combat" + "Result", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Load_HqUnitDoesNotReplaceExplicitHqZone()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root =>
            {
                root.AsObject().Remove("hqZoneBlue");
                root["units"]!.AsArray().Add(new JsonObject
                {
                    ["id"] = "HQ",
                    ["name"] = "HQ",
                    ["type"] = "HQ",
                    ["faction"] = "Blue",
                    ["strength"] = 5,
                    ["initialStrength"] = 5,
                    ["readiness"] = 100,
                    ["ammo"] = 0,
                    ["zoneId"] = "A",
                    ["posture"] = "defense",
                    ["traits"] = new JsonObject { ["init"] = 1, ["pedantry"] = 1, ["honesty"] = 3 }
                });
            }));

        Assert.Contains("hqZoneBlue", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Load_GameStateFactory_BuildsInitialState()
    {
        var bundle = LoadRepository("test_01");
        var state = GameStateFactory.FromBundle(bundle);

        Assert.Equal("START", state.HqZoneBlueId);
        Assert.Equal("OBJ", state.HqZoneRedId);
        Assert.Equal(480, state.EndMinute);
        Assert.Equal(2001, state.Seed);
        Assert.Equal(2, state.Couriers.Count(c => c.Faction == Faction.Blue));
        Assert.Equal(2, state.Couriers.Count(c => c.Faction == Faction.Red));
        Assert.All(state.Couriers, c => Assert.Equal(CourierState.Idle, c.State));
        Assert.Equal(2, state.Units.Count);
        Assert.Contains("1IR", state.Units.Keys);
        Assert.DoesNotContain("HQ", state.Units.Keys);
        Assert.Contains("1IR", state.Zones["START"].PresentUnitIds);
        Assert.Contains("ENEMY_1", state.Zones["OBJ"].PresentUnitIds);
    }

    [Fact]
    public void Load_DefenseBonusOutOfRange_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "A")["defenseBonus"] = 3));
        Assert.Contains("defenseBonus", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_ObservabilityOutOfRange_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "B")["observability"] = 0));
        Assert.Contains("observability", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_NonPositiveTravelTime_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "A")["travelMinutes"]!["B"] = 0));
        Assert.Contains("travelTime", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_NonPositiveCourierTime_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "A")["courierTimes"]!["B"] = 0));
        Assert.Contains("courierTime", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_CourierPoolBelowOne_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Pool(root, "blue")["count"] = 0));
        Assert.Contains("courierPool.blue.count", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_ProbabilitiesOutOfRange_Throws()
    {
        var exCourier = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Pool(root, "blue")["courierLossProbability"] = 1.5));
        Assert.Contains("courierPool.blue.courierLossProbability", exCourier.Message, StringComparison.OrdinalIgnoreCase);

        var exReport = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Pool(root, "red")["reportLossProbability"] = -0.1));
        Assert.Contains("courierPool.red.reportLossProbability", exReport.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_DuplicateIds_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root =>
            {
                var zones = root["zones"]!.AsArray();
                zones.Add(zones[0]!.DeepClone());
            }));
        Assert.Contains("duplicate", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_AsymmetricEdge_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "B")["travelMinutes"]!.AsObject().Remove("A")));
        Assert.Contains("symmetric", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_InvalidEdgeType_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Zone(root, "A")["edgeTypes"]!["B"] = "Crossing"));
        Assert.Contains("edge type", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_EndMinuteNotMultipleOf30_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => root["endMinute"] = 481));
        Assert.Contains("multiple of 30", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_MissingSeed_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => root.AsObject().Remove("seed")));
        Assert.Contains("seed", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_InitialStrengthNonPositive_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Unit(root, "U1")["initialStrength"] = 0));
        Assert.Contains("initialStrength", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_ReadinessOutOfRange_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Unit(root, "U1")["readiness"] = 101));
        Assert.Contains("readiness", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_NegativeAmmo_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Unit(root, "U1")["ammo"] = -1));
        Assert.Contains("ammo", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_TraitsOutOfRange_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => Unit(root, "U1")["traits"]!["pedantry"] = 4));
        Assert.Contains("pedantry", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_ScenarioWithoutCourierPool_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root => root.AsObject().Remove("courierPool")));
        Assert.Contains("courierPool", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_ScenarioWithLegacyHqZoneAlias_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root =>
            {
                var value = root["hqZoneBlue"];
                root.AsObject().Remove("hqZoneBlue");
                root["hqZone"] = value;
            }));
        Assert.Contains("hqZone", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Load_DisconnectedGraph_Throws()
    {
        var ex = Assert.Throws<ContentValidationException>(() =>
            LoadWith(scenarioMutator: root =>
            {
                root["zones"]!.AsArray().Add(new JsonObject
                {
                    ["id"] = "C",
                    ["name"] = "C",
                    ["terrain"] = "Open",
                    ["travelMinutes"] = new JsonObject(),
                    ["courierTimes"] = new JsonObject(),
                    ["edgeTypes"] = new JsonObject(),
                    ["defenseBonus"] = 0,
                    ["observability"] = 1
                });
            }));
        Assert.Contains("connected", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private ScenarioBundle LoadRepository(string id)
    {
        var root = FindRepoRoot();
        return new ContentLoader().Load(
            Path.Combine(root, "Content", "scenarios", id + ".json"),
            Path.Combine(root, "Content", "friction.json"),
            Path.Combine(root, "Content", "reports.json"));
    }

    private ScenarioBundle LoadRepositoryWithMutation(string id, Action<JsonNode> mutate)
    {
        var root = FindRepoRoot();
        var node = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "Content", "scenarios", id + ".json")))!;
        mutate(node);
        var path = WriteTemp("scenario-" + id + ".json", node.ToJsonString());
        return new ContentLoader().Load(
            path,
            Path.Combine(root, "Content", "friction.json"),
            Path.Combine(root, "Content", "reports.json"));
    }

    private ScenarioBundle LoadWith(Action<JsonNode>? scenarioMutator = null, Action<JsonNode>? frictionMutator = null, Action<JsonNode>? reportsMutator = null)
    {
        var scenario = CreateBaseScenarioNode();
        var friction = CreateBaseFrictionNode();
        var reports = CreateBaseReportsNode();
        scenarioMutator?.Invoke(scenario);
        frictionMutator?.Invoke(friction);
        reportsMutator?.Invoke(reports);

        var scenarioPath = WriteTemp("scenario.json", scenario.ToJsonString());
        var frictionPath = WriteTemp("friction.json", friction.ToJsonString());
        var reportsPath = WriteTemp("reports.json", reports.ToJsonString());
        return new ContentLoader().Load(scenarioPath, frictionPath, reportsPath);
    }

    private static JsonObject Zone(JsonNode root, string id) =>
        root["zones"]!.AsArray().OfType<JsonObject>().Single(z => (string?)z["id"] == id);

    private static JsonObject Unit(JsonNode root, string id) =>
        root["units"]!.AsArray().OfType<JsonObject>().Single(u => (string?)u["id"] == id);

    private static JsonObject Pool(JsonNode root, string side) =>
        root["courierPool"]!.AsObject()[side]!.AsObject();

    private static JsonObject StaffMap(JsonNode root, Action<JsonObject>? mutator = null)
    {
        var extensions = root["extensions"] as JsonObject;
        if (extensions is null)
        {
            extensions = new JsonObject();
            root["extensions"] = extensions;
        }

        var staffMap = new JsonObject();
        extensions["staffMap"] = staffMap;
        mutator?.Invoke(staffMap);
        return staffMap;
    }

    private static JsonObject Objective(JsonNode root, int index) =>
        root["objectives"]!.AsArray()[index]!.AsObject();

    private static JsonNode CreateBaseScenarioNode()
    {
        return new JsonObject
        {
            ["id"] = "valid_scenario",
            ["name"] = "Valid",
            ["startMinute"] = 360,
            ["endMinute"] = 480,
            ["seed"] = 1,
            ["hqZoneBlue"] = "A",
            ["hqZoneRed"] = "B",
            ["winThreshold"] = 0.7,
            ["courierPool"] = new JsonObject
            {
                ["blue"] = new JsonObject
                {
                    ["count"] = 2,
                    ["courierLossProbability"] = 0.05,
                    ["reportLossProbability"] = 0.03
                },
                ["red"] = new JsonObject
                {
                    ["count"] = 2,
                    ["courierLossProbability"] = 0.05,
                    ["reportLossProbability"] = 0.03
                }
            },
            ["zones"] = new JsonArray
            {
                new JsonObject
                {
                    ["id"] = "A",
                    ["name"] = "A",
                    ["terrain"] = "Open",
                    ["travelMinutes"] = new JsonObject { ["B"] = 30 },
                    ["courierTimes"] = new JsonObject { ["B"] = 10 },
                    ["edgeTypes"] = new JsonObject { ["B"] = "Road" },
                    ["defenseBonus"] = 0,
                    ["observability"] = 2
                },
                new JsonObject
                {
                    ["id"] = "B",
                    ["name"] = "B",
                    ["terrain"] = "Forest",
                    ["travelMinutes"] = new JsonObject { ["A"] = 30 },
                    ["courierTimes"] = new JsonObject { ["A"] = 10 },
                    ["edgeTypes"] = new JsonObject { ["A"] = "Road" },
                    ["defenseBonus"] = 1,
                    ["observability"] = 1
                }
            },
            ["units"] = new JsonArray
            {
                new JsonObject
                {
                    ["id"] = "U1",
                    ["name"] = "U1",
                    ["type"] = "Infantry",
                    ["faction"] = "Blue",
                    ["strength"] = 50,
                    ["initialStrength"] = 50,
                    ["readiness"] = 80,
                    ["ammo"] = 100,
                    ["zoneId"] = "A",
                    ["posture"] = "defense",
                    ["traits"] = new JsonObject { ["init"] = 1, ["pedantry"] = 1, ["honesty"] = 1 }
                }
            },
            ["objectives"] = new JsonArray
            {
                new JsonObject { ["type"] = "HoldZone", ["zone"] = "B", ["weight"] = 1.0 }
            }
        };
    }

    private static JsonNode CreateBaseFrictionNode() => JsonNode.Parse(SerializeFriction(new FrictionTable()))!;
    private static JsonNode CreateBaseReportsNode() => JsonNode.Parse(SerializeReports(TestContent.Bundle().Reports))!;

    private static IEnumerable<string> FlattenKeys(JsonNode node, string prefix = "")
    {
        if (node is not JsonObject obj)
        {
            if (!string.IsNullOrEmpty(prefix)) yield return prefix;
            yield break;
        }

        foreach (var (key, value) in obj)
        {
            var path = string.IsNullOrEmpty(prefix) ? key : prefix + "." + key;
            if (value is JsonObject)
            {
                foreach (var nested in FlattenKeys(value, path))
                    yield return nested;
            }
            else
            {
                yield return path;
            }
        }
    }

    private string WriteTemp(string name, string content)
    {
        var path = Path.Combine(_tempRoot, name);
        File.WriteAllText(path, content);
        return path;
    }

    private static string SerializeFriction(FrictionTable friction) => JsonSerializer.Serialize(friction, JsonOptions());
    private static string SerializeReports(ReportTemplates reports) => JsonSerializer.Serialize(reports, JsonOptions());

    private static JsonSerializerOptions JsonOptions() => new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "Content", "scenarios", "crossing_01.json");
            if (File.Exists(candidate))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException("Could not locate repository root containing Content/scenarios/crossing_01.json");
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempRoot))
                Directory.Delete(_tempRoot, recursive: true);
        }
        catch
        {
        }
    }
}
