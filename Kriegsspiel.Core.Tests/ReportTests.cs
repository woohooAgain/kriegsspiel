using Kriegsspiel.Core.Ai;
using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Kriegsspiel.Core.Reporting;

namespace Kriegsspiel.Core.Tests;

public class ReportTests
{
    [Fact]
    public void Confidence_MapsToRulesV04()
    {
        Assert.Equal(3, ReportFactory.NormalizeConfidence(ReportKind.Arrival, 1));
        Assert.Equal(3, ReportFactory.NormalizeConfidence(ReportKind.Impossible, 1));
        Assert.Equal(3, ReportFactory.NormalizeConfidence(ReportKind.Request, 1));
        Assert.Equal(2, ReportFactory.NormalizeConfidence(ReportKind.Contact, 3));
        Assert.Equal(2, ReportFactory.NormalizeConfidence(ReportKind.QueryAnswer, 9));
        Assert.Equal(1, ReportFactory.NormalizeConfidence(ReportKind.QueryAnswer, 1));
        Assert.Equal(3, ReportFactory.NormalizeConfidence(ReportKind.Recon, 3));
        Assert.Equal(1, ReportFactory.NormalizeConfidence(ReportKind.Recon, 2));
        Assert.Equal(3, ReportFactory.NormalizeConfidence(ReportKind.Status, 9));
        Assert.Equal(1, ReportFactory.NormalizeConfidence(ReportKind.Status, 0));
    }

    [Fact]
    public void Factory_SetsRequiredFieldsAndRejectsOutOfRangeConfidence()
    {
        var factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", honesty: 3);

        var report = factory.CreateWithHonesty(
            100, 130, source, 2, ReportKind.Contact, "контакт", reportedBy: "XO");

        Assert.True(report.HasRequiredFields);
        Assert.Equal(100, report.EventMinute);
        Assert.Equal(130, report.DeliveryMinute);
        Assert.Equal("U1", report.SourceId);
        Assert.Equal(2, report.Confidence);
        Assert.Equal(Faction.Blue, report.SourceFaction);
        Assert.Equal("XO", report.ReportedBy);

        Assert.Throws<ArgumentOutOfRangeException>(() => Report.Create(100, 130, "U1", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Report.Create(100, 130, "U1", 4));
    }

    [Fact]
    public void Factory_ReconResultHasNoReportedOwnStrength()
    {
        var factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", honesty: 3);

        var recon = factory.CreateWithHonesty(
            100, 0, source, 3, ReportKind.Recon, observedZoneId: "B");
        var contact = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact, observedZoneId: "B");

        Assert.Null(recon.ReportedOwnStrength);
        Assert.Equal(100, contact.ReportedOwnStrength);
    }

    [Theory]
    [InlineData(0, 136, 64)]
    [InlineData(1, 124, 76)]
    [InlineData(2, 112, 88)]
    [InlineData(3, 100, 100)]
    public void Factory_HonestyDistortsStrengthsByTwelvePercent(int honesty, int expectedOwn, int expectedEnemy)
    {
        var factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", honesty, 100);
        var enemies = new[] { NewUnit("E1", 3, 100, Faction.Red) };

        var report = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact,
            observedZoneId: "B", observedEnemies: enemies);

        Assert.Equal(expectedOwn, report.ReportedOwnStrength);
        Assert.Equal(expectedEnemy, report.ReportedEnemyStrength);
    }

    [Fact]
    public void Factory_EnemyStrengthIsZeroForReconFailAndNoContact()
    {
        var factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", honesty: 2);
        var enemies = new[] { NewUnit("E1", 3, 100, Faction.Red) };

        var reconFail = factory.CreateWithHonesty(
            100, 0, source, 1, ReportKind.Recon,
            observedZoneId: "B", observedEnemies: enemies);
        var noContact = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact,
            observedZoneId: "B", observedEnemies: Array.Empty<Unit>());

        Assert.Null(reconFail.ReportedOwnStrength);
        Assert.Equal(0, reconFail.ReportedEnemyStrength);
        Assert.Equal(0, noContact.ReportedEnemyStrength);
    }

    [Fact]
    public void Contract_CreateWithHonesty_ReturnsV04StrengthFields()
    {
        IReportFactory factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", honesty: 2);
        var enemies = new[] { NewUnit("E1", 3, 100, Faction.Red) };

        var arrival = factory.CreateWithHonesty(100, 0, source, 1, ReportKind.Arrival);
        var contact = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact,
            observedZoneId: "B", observedEnemies: enemies);

        Assert.Equal(112, arrival.ReportedOwnStrength);
        Assert.Equal(0, arrival.ReportedEnemyStrength);
        Assert.Equal(3, arrival.Confidence);

        Assert.Equal(112, contact.ReportedOwnStrength);
        Assert.Equal(88, contact.ReportedEnemyStrength);
        Assert.Equal("B", contact.ObservedZoneId);
        Assert.Equal(2, contact.Confidence);
    }

    [Fact]
    public void Factory_ReportIdsAreDeterministicForSameSeedAndOrder()
    {
        var first = CreateReportSequence(seed: 42);
        var second = CreateReportSequence(seed: 42);

        Assert.Equal(first, second);
        Assert.All(first, id => Assert.False(string.IsNullOrWhiteSpace(id)));
    }

    [Fact]
    public void Factory_ReportIdsAreUniqueWithinRun()
    {
        var ids = CreateReportSequence(seed: 7);

        Assert.Equal(ids.Count, ids.Distinct().Count());
    }

    [Fact]
    public void ReportKind_MatchesV04Set()
    {
        Assert.Equal(
            ["Status", "Contact", "Request", "Arrival", "Impossible", "QueryAnswer", "Silence", "Recon"],
            Enum.GetNames<ReportKind>());
    }

    [Fact]
    public void Knowledge_LatestReportOverwritesZoneWithoutKeepingVersions()
    {
        var knowledge = new PlayerKnowledge();

        knowledge.Apply(Report.Create(100, 110, "S1", 2, ReportKind.Contact, "Blue", observedZoneId: "B"));
        knowledge.Apply(Report.Create(105, 120, "S2", 3, ReportKind.Contact, "Red", observedZoneId: "B"));

        var zone = knowledge.Zones["B"];
        Assert.Equal("Red", zone.ReportedOwner);
        Assert.Equal(Faction.Red, zone.ReportedFaction);
        Assert.Equal(3, zone.Confidence);
        Assert.Equal(120, zone.DeliveryMinute);
        Assert.Equal(120, knowledge.LastUpdatedMinute);
    }

    [Fact]
    public void Delivery_RecordsLostReportWhenRandomBelowProbability()
    {
        var state = NewState();
        var unit = NewUnit("U1", 3);
        var report = Report.Create(100, 0, "U1", 2, ReportKind.Contact);
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource(0.0));

        Assert.False(resolver.TryDeliver(report, state, unit));

        Assert.Single(state.LostReports);
        Assert.Empty(state.InTransitReports);
        Assert.Contains(state.EventLog, e => e is ReportLost lost && lost.ReportId == report.Id);
    }

    [Fact]
    public void Delivery_MovesReportIntoTransitWhenNotLost()
    {
        var state = NewState();
        var unit = NewUnit("U1", 3);
        var report = Report.Create(100, 0, "U1", 2, ReportKind.Contact);
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource(0.99));

        Assert.True(resolver.TryDeliver(report, state, unit));

        Assert.Single(state.InTransitReports);
        Assert.Empty(state.LostReports);
        Assert.Empty(state.EventLog.OfType<ReportLost>());
    }

    [Fact]
    public void Delivery_UsesEventMinutePlusLegBackWithMinimumFive()
    {
        var state = NewState();
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());

        var nodeReport = Report.Create(100, 0, "U1", 2, ReportKind.Contact);
        Assert.True(resolver.TryDeliver(nodeReport, state, NewUnit("U1", 3, 100, Faction.Blue, "B")));
        Assert.Equal(130, nodeReport.DeliveryMinute);

        var shortReport = Report.Create(100, 0, "U2", 2, ReportKind.Contact);
        Assert.True(resolver.TryDeliver(shortReport, state, NewUnit("U2", 3, 100, Faction.Blue, "C")));
        Assert.Equal(105, shortReport.DeliveryMinute);

        var onEdge = NewUnit("U3", 3, 100, Faction.Blue, "HQ");
        onEdge.IsOnEdge = true;
        onEdge.EdgeFromZoneId = "HQ";
        onEdge.EdgeToZoneId = "B";
        var edgeReport = Report.Create(100, 0, "U3", 2, ReportKind.Contact);
        Assert.True(resolver.TryDeliver(edgeReport, state, onEdge));
        Assert.Equal(130, edgeReport.DeliveryMinute);
    }

    [Fact]
    public void Delivery_FixesLegBackAtEventAndDoesNotRecompute()
    {
        var state = NewState();
        var unit = NewUnit("U1", 3, 100, Faction.Blue, "B");
        var report = Report.Create(100, 0, "U1", 2, ReportKind.Contact);
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());

        Assert.True(resolver.TryDeliver(report, state, unit));
        Assert.Equal(130, report.DeliveryMinute);
        Assert.Equal("30", report.Facts["tLegBack"]);

        unit.LocationZoneId = "C";
        Assert.True(resolver.TryDeliver(report, state, unit));
        Assert.Equal(130, report.DeliveryMinute);
        Assert.Single(state.InTransitReports);
        Assert.Equal(5, ReportDeliveryResolver.ResolveLegBackMinutes(state, unit));
    }

    [Fact]
    public void Delivery_ArrivesAt_EqualsEventMinutePlusLegBack_ToOwnSideHq()
    {
        var state = NewPerSideState();
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());
        var blue = NewUnit("UB", 3, 100, Faction.Blue, "B");
        var red = NewUnit("UR", 3, 100, Faction.Red, "B");
        var shortBlue = NewUnit("UB2", 3, 100, Faction.Blue, "C");

        Assert.Equal(30, ReportDeliveryResolver.ResolveLegBackMinutes(state, blue));
        Assert.Equal(15, ReportDeliveryResolver.ResolveLegBackMinutes(state, red));
        Assert.Equal(5, ReportDeliveryResolver.ResolveLegBackMinutes(state, shortBlue));

        var blueReport = Report.Create(100, 0, "UB", 2, ReportKind.Contact, sourceFaction: Faction.Blue);
        var redReport = Report.Create(100, 0, "UR", 2, ReportKind.Contact, sourceFaction: Faction.Red);
        var shortReport = Report.Create(100, 0, "UB2", 2, ReportKind.Contact, sourceFaction: Faction.Blue);

        Assert.True(resolver.TryDeliver(blueReport, state, blue));
        Assert.True(resolver.TryDeliver(redReport, state, red));
        Assert.True(resolver.TryDeliver(shortReport, state, shortBlue));

        Assert.Equal(blueReport.EventMinute + 30, blueReport.ArrivesAt);
        Assert.Equal(redReport.EventMinute + 15, redReport.ArrivesAt);
        Assert.Equal(shortReport.EventMinute + 5, shortReport.ArrivesAt);
        Assert.NotEqual(
            blueReport.ArrivesAt - blueReport.EventMinute,
            redReport.ArrivesAt - redReport.EventMinute);
    }

    [Fact]
    public void Delivery_RedReport_KeepsSourceFaction_AndUsesRedHqLegBack()
    {
        var state = NewPerSideState();
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());
        var red = NewUnit("UR", 3, 100, Faction.Red, "B");
        var blue = NewUnit("UB", 3, 100, Faction.Blue, "B");

        var redReport = Report.Create(100, 0, "UR", 2, ReportKind.Contact, sourceFaction: Faction.Red);
        redReport.Id = "RED1";

        Assert.True(resolver.TryDeliver(redReport, state, red));

        var redLeg = ReportDeliveryResolver.ResolveLegBackMinutes(state, red);
        var blueLeg = ReportDeliveryResolver.ResolveLegBackMinutes(state, blue);

        Assert.Equal(Faction.Red, redReport.SourceFaction);
        Assert.Equal(15, redLeg);
        Assert.Equal(redLeg, redReport.ArrivesAt - redReport.EventMinute);
        Assert.NotEqual(blueLeg, redLeg);
        Assert.Equal("15", redReport.Facts["tLegBack"]);
        Assert.Same(redReport, Assert.Single(state.InTransitReports));
    }

    [Fact]
    public void Delivery_ReportLoss_UsesPerSideProbability()
    {
        var state = NewPerSideState();
        state.CourierPoolBlueReportLossProbability = 0.0;
        state.CourierPoolRedReportLossProbability = 1.0;
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());
        var blue = NewUnit("UB", 3, 100, Faction.Blue, "B");
        var red = NewUnit("UR", 3, 100, Faction.Red, "B");

        var redReport = Report.Create(100, 0, "UR", 2, ReportKind.Contact, sourceFaction: Faction.Red);
        redReport.Id = "RED1";
        var blueReport = Report.Create(100, 0, "UB", 2, ReportKind.Contact, sourceFaction: Faction.Blue);
        blueReport.Id = "BLUE1";

        Assert.False(resolver.TryDeliver(redReport, state, red));
        Assert.True(resolver.TryDeliver(blueReport, state, blue));

        Assert.Contains(state.LostReports, report => report.Id == "RED1");
        Assert.DoesNotContain(state.LostReports, report => report.Id == "BLUE1");
        Assert.Contains(state.InTransitReports, report => report.Id == "BLUE1");
        Assert.DoesNotContain(state.InTransitReports, report => report.Id == "RED1");
    }

    [Fact]
    public void Delivery_RedReport_DoesNotMergeWithBlue_AndKeepsConfidence()
    {
        var state = NewPerSideState();
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());
        var blue = NewUnit("UB", 3, 100, Faction.Blue, "B");
        var red = NewUnit("UR", 3, 100, Faction.Red, "B");

        var blueReport = Report.Create(100, 0, "UB", 2, ReportKind.Contact, sourceFaction: Faction.Blue);
        blueReport.Id = "BLUE1";
        var redReport = Report.Create(100, 0, "UR", 3, ReportKind.Contact, sourceFaction: Faction.Red);
        redReport.Id = "RED1";

        Assert.True(resolver.TryDeliver(blueReport, state, blue));
        Assert.True(resolver.TryDeliver(redReport, state, red));

        Assert.Equal(2, state.InTransitReports.Count);
        Assert.Equal(2, state.InTransitReports.Select(report => report.Id).Distinct().Count());

        var storedBlue = Assert.Single(state.InTransitReports, report => report.Id == "BLUE1");
        var storedRed = Assert.Single(state.InTransitReports, report => report.Id == "RED1");
        Assert.Equal(Faction.Blue, storedBlue.SourceFaction);
        Assert.Equal(2, storedBlue.Confidence);
        Assert.Equal(Faction.Red, storedRed.SourceFaction);
        Assert.Equal(3, storedRed.Confidence);
    }

    [Fact]
    public void Delivery_KeepsEveryReportInTransitWithoutMerging()
    {
        var state = NewState();
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new SequenceRandomSource());
        var factory = new ReportFactory(new FrictionTable());
        var source = NewUnit("U1", 3);
        var facts = new Dictionary<string, string> { ["zoneId"] = "B", ["value"] = "Red" };

        var first = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact, "v1", facts,
            observedZoneId: "B", honesty: 3);
        var second = factory.CreateWithHonesty(
            100, 0, source, 2, ReportKind.Contact, "v2", facts,
            observedZoneId: "B", honesty: 0);

        Assert.True(resolver.TryDeliver(first, state, source));
        Assert.True(resolver.TryDeliver(second, state, source));

        Assert.Equal(2, state.InTransitReports.Count);
        Assert.Equal(2, state.InTransitReports.Select(report => report.Id).Distinct().Count());
        Assert.NotEqual(first.ReportedOwnStrength, second.ReportedOwnStrength);
    }

    [Fact]
    public void Delivery_IsDeterministicForSameSeed()
    {
        Assert.Equal(RunDelivery(42), RunDelivery(42));
    }

    [Fact]
    public void Narrator_PreservesV04Structure()
    {
        var templates = new ReportTemplates
        {
            ByKind = new Dictionary<string, List<string>>
            {
                ["Contact"] = ["{sourceId}|{eventMinute}|{deliveryMinute}|{confidence}"]
            }
        };
        var fact = Report.Create(
            90, 130, "REAL_SOURCE", 2, ReportKind.Contact, "",
            Faction.Blue, null,
            new Dictionary<string, string>
            {
                ["sourceId"] = "FAKE_SOURCE",
                ["confidence"] = "9"
            },
            observedZoneId: "B",
            reportedOwnStrength: 77,
            reportedEnemyStrength: 33);
        var ctx = new ReportContext
        {
            Fact = fact,
            Unit = NewUnit("U1", 3),
            Templates = templates,
            Rng = new Random(1)
        };

        var narrated = new TemplateReportNarrator().Narrate(ctx);

        Assert.Equal("REAL_SOURCE|90|130|2", narrated.Text);
        Assert.Equal(fact.Id, narrated.Id);
        Assert.Equal("B", narrated.ObservedZoneId);
        Assert.Equal(77, narrated.ReportedOwnStrength);
        Assert.Equal(33, narrated.ReportedEnemyStrength);
    }

    [Fact]
    public void EffectiveOrder_FromIsDeterministicFromOrderIdAndVersion()
    {
        var order = NewOrder("O1", orderVersion: 2);

        var first = EffectiveOrder.From(order);
        var second = EffectiveOrder.From(order);
        var bumped = EffectiveOrder.From(NewOrder("O1", orderVersion: 3));

        Assert.Equal("O1:v2", first.Id);
        Assert.Equal(first.Id, second.Id);
        Assert.NotEqual(first.Id, bumped.Id);
    }

    [Fact]
    public void CourierPool_EnsureCouriersAssignsDeterministicIds()
    {
        var friction = new FrictionTable
        {
            Hq = new FrictionTable.HqParameters { Couriers = 3 }
        };
        var pool = new CourierPool();

        var first = NewState();
        var second = NewState();
        pool.EnsureCouriers(first, friction);
        pool.EnsureCouriers(second, friction);

        Assert.Equal(new[] { "B01", "B02", "B03" }, first.Couriers.Select(courier => courier.Id));
        Assert.All(first.Couriers, courier => Assert.Equal(Faction.Blue, courier.Faction));
        Assert.Equal(first.Couriers.Select(courier => courier.Id), second.Couriers.Select(courier => courier.Id));
    }

    [Fact]
    public void CourierPool_LostCourierReplacementReusesSlotId()
    {
        var pool = new CourierPool();
        var state = NewState();
        state.Couriers.Add(new Courier { Id = "B01", Faction = Faction.Blue, State = CourierState.Lost, ReplacementMinute = 10 });

        pool.UpdateTo(state, 20);

        var courier = Assert.Single(state.Couriers);
        Assert.Equal("B01", courier.Id);
        Assert.Equal(Faction.Blue, courier.Faction);
        Assert.Equal(CourierState.Idle, courier.State);
    }

    private static Order NewOrder(string id, int orderVersion) => new()
    {
        Id = id,
        ToUnitId = "U1",
        Intent = OrderIntent.Move,
        TargetZoneId = "B",
        OrderVersion = orderVersion,
        CreatedMinute = 100,
        IssuedAt = 100
    };

    private static List<string> CreateReportSequence(int seed)
    {
        var factory = new ReportFactory(new FrictionTable(), new DeterministicRandomSource(seed));
        var source = NewUnit("U1", honesty: 3);
        return Enumerable.Range(0, 5)
            .Select(index => factory.CreateWithHonesty(100 + index, 130, source, 2, ReportKind.Contact).Id)
            .ToList();
    }

    private static List<bool> RunDelivery(int seed)
    {
        var state = NewState();
        var unit = NewUnit("U1", 3);
        var resolver = new ReportDeliveryResolver(new FrictionTable(), new DeterministicRandomSource(seed));
        var delivered = new List<bool>();

        for (var minute = 100; minute < 120; minute++)
        {
            var report = Report.Create(minute, 0, unit.Id, 2, ReportKind.Contact);
            delivered.Add(resolver.TryDeliver(report, state, unit, reportLossProbability: 0.5));
        }

        return delivered;
    }

    private static Unit NewUnit(
        string id,
        int honesty,
        int strength = 100,
        Faction faction = Faction.Blue,
        string zone = "B") => new()
    {
        Id = id,
        Name = id,
        Faction = faction,
        LocationZoneId = zone,
        InitialStrengthSnapshot = strength,
        Strength = strength,
        Traits = new CommanderTraits(1, 1, 1, honesty)
    };

    private static GameState NewPerSideState() => new()
    {
        ScenarioId = "per-side",
        HqZoneBlueId = "HB",
        HqZoneRedId = "HR",
        CourierPoolBlueReportLossProbability = 0.0,
        CourierPoolRedReportLossProbability = 0.0,
        Clock = new Clock(0),
        Zones = new Dictionary<string, Zone>
        {
            ["HB"] = new Zone
            {
                Id = "HB",
                Name = "HB",
                CourierMinutes = { ["B"] = 30 }
            },
            ["HR"] = new Zone
            {
                Id = "HR",
                Name = "HR",
                CourierMinutes = { ["B"] = 15 }
            },
            ["B"] = new Zone
            {
                Id = "B",
                Name = "B",
                CourierMinutes = { ["HB"] = 30, ["HR"] = 15 }
            },
            ["C"] = new Zone
            {
                Id = "C",
                Name = "C",
                CourierMinutes = { ["HB"] = 2, ["HR"] = 2 }
            }
        },
        Units = new Dictionary<string, Unit>(),
        Knowledge = new PlayerKnowledge()
    };

    private static GameState NewState() => new()
    {
        ScenarioId = "s",
        HqZoneBlueId = "HQ",
        HqZoneRedId = "HQ",
        Clock = new Clock(0),
        Zones = new Dictionary<string, Zone>
        {
            ["HQ"] = new Zone
            {
                Id = "HQ",
                Name = "HQ",
                CourierMinutes = { ["B"] = 30, ["C"] = 2 }
            },
            ["B"] = new Zone
            {
                Id = "B",
                Name = "B",
                CourierMinutes = { ["HQ"] = 30 }
            },
            ["C"] = new Zone
            {
                Id = "C",
                Name = "C",
                CourierMinutes = { ["HQ"] = 2 }
            }
        },
        Units = new Dictionary<string, Unit>(),
        Knowledge = new PlayerKnowledge()
    };
}
