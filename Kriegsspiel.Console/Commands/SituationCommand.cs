using Kriegsspiel.Console.Rendering;
using Kriegsspiel.Core.Domain;
using Spectre.Console;

namespace Kriegsspiel.Console.Commands;

public sealed class SituationCommand(ReportRenderer renderer) : ICommand
{
    public void Execute(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        var now = state.Clock.Now;
        AnsiConsole.MarkupLine($"[bold]ОБСТАНОВКА[/] на {ReportRenderer.FormatMinute(now)}");
        RenderKnowledge(state);
        AnsiConsole.WriteLine();
        renderer.Render(state);
        RenderSignals(state);
    }

    private static void RenderKnowledge(GameState state)
    {
        var table = new Table().Border(TableBorder.Simple).Title("Обстановка по донесениям");
        table.AddColumn("Зона");
        table.AddColumn("Состояние");
        table.AddColumn("Кто по донесениям");
        table.AddColumn("Уверенность");

        var zones = state.Knowledge.Zones
            .OrderBy(kv => kv.Key, StringComparer.Ordinal)
            .ToList();

        foreach (var (id, knowledge) in zones)
        {
            var name = state.Zones.TryGetValue(id, out var zone) ? zone.Name : id;
            table.AddRow(
                Markup.Escape(name),
                PresenceCell(knowledge),
                OwnerCell(knowledge),
                ReportRenderer.ConfidenceCell(knowledge.Confidence));
        }

        var noData = state.Zones.Keys.Count(id => !state.Knowledge.HasZoneData(id));
        if (noData > 0)
            table.AddRow(
                $"[grey]прочие зоны ({noData})[/]",
                "[grey]нет данных[/]",
                "—",
                ReportRenderer.ConfidenceCell(0));
        if (zones.Count == 0 && noData == 0)
            table.AddRow("—", "[grey]нет данных[/]", "—", ReportRenderer.ConfidenceCell(0));

        AnsiConsole.Write(table);
    }

    private static void RenderSignals(GameState state)
    {
        var blueReports = state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue).ToList();
        var impossible = blueReports.Count(r => r.Kind == ReportKind.Impossible);
        var answers = blueReports.Count(r => r.Kind == ReportKind.QueryAnswer);
        var silences = blueReports.Count(r => r.Kind == ReportKind.Silence);

        if (impossible + answers + silences == 0)
            return;

        var parts = new List<string>();
        if (impossible > 0) parts.Add($"[bold red]НЕВОЗМОЖНО: {impossible}[/]");
        if (answers > 0) parts.Add($"[bold cyan]Ответы на запросы: {answers}[/]");
        if (silences > 0) parts.Add($"[bold yellow]Молчание: {silences} (не «факта нет»)[/]");
        AnsiConsole.MarkupLine($"[bold]Сигналы:[/] {string.Join("; ", parts)}");
    }

    private static string PresenceCell(ZoneKnowledge knowledge) => knowledge.Presence switch
    {
        KnowledgePresence.Empty => "[green]пусто[/]",
        KnowledgePresence.Occupied => "[yellow]занято[/]",
        _ => "[grey]нет данных[/]"
    };

    private static string OwnerCell(ZoneKnowledge knowledge)
    {
        if (!knowledge.HasData)
            return "неизвестно";
        if (knowledge.ReportedFaction is { } faction)
            return Markup.Escape(FactionLabel(faction));
        return string.IsNullOrEmpty(knowledge.ReportedOwner)
            ? "неизвестно"
            : Markup.Escape(knowledge.ReportedOwner);
    }

    private static string FactionLabel(Faction faction) => faction switch
    {
        Faction.Blue => "синие",
        Faction.Red => "красные",
        Faction.Neutral => "нейтральные",
        _ => "неизвестно"
    };
}
