using Kriegsspiel.Console.Commands;
using Kriegsspiel.Console.Rendering;
using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Content;
using Kriegsspiel.Core.Contracts;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Spectre.Console;

namespace Kriegsspiel.Console.Startup;

public sealed class GameLoop
{
    private const int TurnMinutes = 30;
    private const int CompactJournalCount = 5;

    private readonly Arbiter _arbiter;
    private readonly EnemyDoctrine _doctrine;
    private readonly IGameRules _rules;
    private readonly ScenarioBundle _bundle;
    private readonly SituationCommand _sit;
    private readonly MapCommand _map;
    private readonly OrderCommand _order;
    private readonly QueryCommand _query;
    private readonly JournalCommand _journal;
    private readonly SaveCommand _save;
    private readonly LoadCommand _load;
    private readonly MapRenderer _mapRenderer;
    private readonly JournalRenderer _journalRenderer;
    private readonly List<Order> _pending = new();
    private GameState _state;

    public GameLoop(Arbiter arbiter, EnemyDoctrine doctrine, IGameRules rules, ScenarioBundle bundle,
                    IRandomSource random,
                    SituationCommand sit, MapCommand map, OrderCommand order,
                    QueryCommand query, JournalCommand journal, SaveCommand save, LoadCommand load,
                    MapRenderer mapRenderer, JournalRenderer journalRenderer)
    {
        _arbiter = arbiter;
        _doctrine = doctrine;
        _rules = rules;
        _bundle = bundle;
        _sit = sit;
        _map = map;
        _order = order;
        _query = query;
        _journal = journal;
        _save = save;
        _load = load;
        _mapRenderer = mapRenderer;
        _journalRenderer = journalRenderer;
        _state = GameStateFactory.FromBundle(bundle);
        _state.Seed = random.Seed;
        _state.RngState = random.State;
    }

    public void Run()
    {
        AnsiConsole.MarkupLine($"[bold]{_bundle.Scenario.Name}[/] — старт {Format(_state.Clock.Now)}");
        foreach (var warning in _bundle.Warnings)
            AnsiConsole.MarkupLine($"[yellow]Предупреждение загрузки: {Markup.Escape(warning)}[/]");

        var exit = false;
        while (!exit && _state.Clock.Now < _bundle.Scenario.EndMinute)
        {
            AnsiConsole.MarkupLine($"[bold]Текущее время[/]: {Format(_state.Clock.Now)}");
            RenderStaffPanel();
            var cmd = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[grey]Штаб >[/]")
                    .AddChoices("ОБСТАНОВКА", "КАРТА", "ПРИКАЗ", "ЗАПРОС", "ЖУРНАЛ",
                                "ВРЕМЯ", "СОХРАНИТЬ", "ЗАГРУЗИТЬ", "ВЫЙТИ"));

            switch (cmd)
            {
                case "ОБСТАНОВКА":
                    _sit.Execute(_state);
                    break;
                case "КАРТА":
                    _map.Execute(_state);
                    break;
                case "ПРИКАЗ":
                    IssueOrder();
                    break;
                case "ЗАПРОС":
                    _query.Execute(_state);
                    break;
                case "ЖУРНАЛ":
                    _journal.Execute(_state);
                    break;
                case "ВРЕМЯ":
                    Advance();
                    break;
                case "СОХРАНИТЬ":
                    _save.Execute(_state);
                    break;
                case "ЗАГРУЗИТЬ":
                    Reload();
                    break;
                case "ВЫЙТИ":
                    exit = true;
                    break;
            }
        }

        AnsiConsole.MarkupLine("[bold green]Сценарий завершён.[/]");
    }

    private void RenderStaffPanel()
    {
        _mapRenderer.RenderStaffMap(_state);
        AnsiConsole.MarkupLine("[grey]Полный вид: КАРТА[/]");
        _journalRenderer.RenderCompact(_state, CompactJournalCount);
        AnsiConsole.WriteLine();
    }

    private bool IsCommandPhase() => _state.Clock.Now % TurnMinutes == 0;

    private void IssueOrder()
    {
        if (!IsCommandPhase())
        {
            AnsiConsole.MarkupLine("[yellow]Приказы подаются только в CommandPhase (минуты, кратные 30).[/]");
            return;
        }

        var order = _order.Build(_state);
        if (order is not null)
            _pending.Add(order);
    }

    private void Advance()
    {
        if (_state.Clock.Now >= _bundle.Scenario.EndMinute)
            return;

        var orders = new List<Order>(_pending);
        _pending.Clear();
        if (IsCommandPhase())
            orders.AddRange(AuthorEnemyOrders());

        var result = _arbiter.AdvanceTo(_state.Clock.Now + TurnMinutes, _state, orders);
        foreach (var report in result.NewReports.Where(r => r.SourceFaction == Faction.Blue))
            AnsiConsole.MarkupLine($"[yellow]{Format(report.ArrivesAt)}[/] {Markup.Escape(report.Text)}");

        if (result.Evaluation is { } evaluation)
            AnsiConsole.MarkupLine(
                $"[bold]Итог:[/] счёт {evaluation.Score:0.00} (порог {evaluation.WinThreshold:0.00}) — " +
                (evaluation.IsVictory ? "[green]победа[/]" : "[red]поражение[/]"));
    }

    private IReadOnlyList<Order> AuthorEnemyOrders()
    {
        var observations = _state.DeliveredReports
            .Where(r => r.SourceFaction == Faction.Red)
            .OrderBy(r => r.SourceId, StringComparer.Ordinal)
            .ThenBy(r => r.Minute)
            .ThenBy(r => r.Id, StringComparer.Ordinal)
            .Select(r => EnemyObservation.FromReport(r, Faction.Red))
            .OfType<EnemyObservation>()
            .ToList();

        var input = new EnemyDoctrineInput
        {
            Faction = Faction.Red,
            Minute = _state.Clock.Now,
            EndMinute = _state.EndMinute,
            Units = _state.Units.Values
                .Where(u => u.Faction == Faction.Red)
                .OrderBy(u => u.Id, StringComparer.Ordinal)
                .Select(u => EnemyUnitView.From(u, _rules))
                .ToList(),
            Zones = _state.Zones.Values
                .OrderBy(z => z.Id, StringComparer.Ordinal)
                .Select(EnemyZoneView.From)
                .ToList(),
            Observations = observations,
            Objectives = _bundle.Scenario.Objectives
                .Select(EnemyObjectiveView.From)
                .ToList()
        };

        return _doctrine.Author(input);
    }

    private void Reload()
    {
        try
        {
            _state = _load.Load();
            _pending.Clear();
            AnsiConsole.MarkupLine("[green]Сохранение загружено.[/]");
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            AnsiConsole.MarkupLine($"[red]Сохранение не найдено: {Markup.Escape(ex.Message)}[/]");
        }
    }

    private static string Format(int minute) => $"{minute / 60:00}:{minute % 60:00}";
}
