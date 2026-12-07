using Kriegsspiel.Console.Commands;
using Kriegsspiel.Console.Persistence;
using Kriegsspiel.Console.Rendering;
using Kriegsspiel.Core.Ai;
using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Reporting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kriegsspiel.Console.Startup;

public static class ServiceRegistration
{
    public static IServiceProvider Build(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddCommandLine(args)
            .Build();

        var contentRoot = config["ContentRoot"] ?? "Content";
        var scenarioId = config["Scenario"] ?? "test_01";
        var bundle = new ContentLoader().Load(
            $"{contentRoot}/scenarios/{scenarioId}.json",
            $"{contentRoot}/friction.json",
            $"{contentRoot}/reports.json");

        var friction = bundle.Friction;
        var seed = config.GetValue<int?>("Seed") ?? bundle.Scenario.Seed ?? 1;

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(config);
        services.AddSingleton(bundle);
        services.AddSingleton(friction);
        services.AddSingleton(bundle.Reports);
        services.AddSingleton<ContentLoader>();
        services.AddSingleton<IRandomSource>(new DeterministicRandomSource(seed));
        services.AddSingleton(new Random(seed));
        services.AddSingleton<IGameRules, ShellGameRules>();
        services.AddSingleton<IKnowledgeUpdater, KnowledgeUpdater>();
        services.AddSingleton<IReportFactory>(sp => new ReportFactory(
            sp.GetRequiredService<FrictionTable>(),
            sp.GetRequiredService<IRandomSource>()));
        services.AddSingleton<ITransmissionResolver>(sp => new TransmissionResolver(
            sp.GetRequiredService<IReportFactory>()));
        services.AddSingleton<IUnderstandingResolver>(sp => new UnderstandingResolver(
            sp.GetRequiredService<IReportFactory>()));
        services.AddSingleton<IExecutionResolver>(sp => new ExecutionResolver(
            sp.GetRequiredService<IGameRules>(),
            sp.GetRequiredService<IReportFactory>()));
        services.AddSingleton<ICombatResolver>(sp => new CombatResolver(
            sp.GetRequiredService<IReportFactory>()));
        services.AddSingleton(sp => new ReconResolver(
            sp.GetRequiredService<IReportFactory>(),
            sp.GetRequiredService<IRandomSource>()));
        services.AddSingleton(_ => new ObjectiveEvaluator(Faction.Blue));
        services.AddSingleton(sp => new EnemyDoctrine(
            sp.GetRequiredService<IGameRules>(),
            sp.GetRequiredService<IRandomSource>()));
        services.AddSingleton(sp => new Arbiter(
            sp.GetRequiredService<FrictionTable>(),
            sp.GetRequiredService<Random>(),
            sp.GetRequiredService<ITransmissionResolver>(),
            sp.GetRequiredService<IUnderstandingResolver>(),
            sp.GetRequiredService<IExecutionResolver>(),
            sp.GetRequiredService<ICombatResolver>(),
            sp.GetRequiredService<IKnowledgeUpdater>(),
            sp.GetRequiredService<IReportFactory>(),
            sp.GetRequiredService<ScenarioBundle>().Scenario));

        services.AddSingleton<ReportRenderer>();
        services.AddSingleton<MapRenderer>();
        services.AddSingleton<JournalRenderer>();
        services.AddSingleton<JsonSaveStore>();

        services.AddSingleton<SituationCommand>();
        services.AddSingleton<MapCommand>();
        services.AddSingleton<OrderCommand>();
        services.AddSingleton<QueryCommand>();
        services.AddSingleton<JournalCommand>();
        services.AddSingleton<SaveCommand>();
        services.AddSingleton(sp => new LoadCommand(sp.GetRequiredService<JsonSaveStore>()));

        services.AddSingleton<GameLoop>();
        return services.BuildServiceProvider();
    }

    private sealed class ShellGameRules : IGameRules
    {
        public bool IsCombatEffective(Unit unit) => unit.IsCombatEffective;
    }
}
