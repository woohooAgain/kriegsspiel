using Kriegsspiel.Core.Domain;
using Spectre.Console;

namespace Kriegsspiel.Console.Rendering;

public sealed class ReportRenderer
{
    public void Render(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        RenderReports(state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue), state.Clock.Now);
    }

    public void RenderReports(IEnumerable<Report> reports, int now, string title = "Доставленные донесения")
    {
        ArgumentNullException.ThrowIfNull(reports);
        var table = new Table().Border(TableBorder.Rounded).Title(title);
        table.AddColumn("Событие");
        table.AddColumn("Доставка");
        table.AddColumn("Источник");
        table.AddColumn("Уверен.");
        table.AddColumn("Тип");
        table.AddColumn("Возраст");
        table.AddColumn("Текст / факты");

        var ordered = reports
            .Where(r => r.SourceFaction == Faction.Blue)
            .OrderBy(r => r.DeliveryMinute)
            .ThenBy(r => r.EventMinute)
            .ToList();

        if (ordered.Count == 0)
        {
            table.AddRow("—", "—", "—", "—", "—", "—", "Донесений нет.");
            AnsiConsole.Write(table);
            return;
        }

        foreach (var report in ordered)
            table.AddRow(
                FormatMinute(report.EventMinute),
                FormatMinute(report.DeliveryMinute),
                SourceCell(report),
                ConfidenceCell(report.Confidence),
                KindCell(report.Kind),
                AgeCell(report.EventMinute, report.DeliveryMinute, now),
                BodyCell(report));

        AnsiConsole.Write(table);
    }

    public static string KindLabel(ReportKind kind) => kind switch
    {
        ReportKind.Impossible => "НЕВОЗМОЖНО",
        ReportKind.QueryAnswer => "Ответ на запрос",
        ReportKind.Silence => "Молчание",
        ReportKind.Recon => "Разведка",
        ReportKind.Arrival => "Прибытие",
        ReportKind.Contact => "Контакт",
        ReportKind.Request => "Запрос",
        ReportKind.Status => "Статус",
        _ => kind.ToString()
    };

    public static string ConfidenceCell(int confidence) => confidence switch
    {
        3 => "[bold green]3/3[/]",
        2 => "[yellow]2/3[/]",
        1 => "[grey]1/3[/]",
        _ => "[red]0/3[/]"
    };

    public static string AgeCell(int eventMinute, int deliveryMinute, int now)
    {
        var deliveryAge = Math.Max(0, now - deliveryMinute);
        var eventAge = Math.Max(0, now - eventMinute);
        return $"{deliveryAge} мин с доставки\n{eventAge} мин с события";
    }

    public static string FormatMinute(int minute) =>
        $"{minute} ({minute / 60:00}:{minute % 60:00})";

    public static string FormatMinute(int? minute) =>
        minute is null ? "—" : FormatMinute(minute.Value);

    private static string SourceCell(Report report)
    {
        var source = string.IsNullOrWhiteSpace(report.SourceId) ? "—" : report.SourceId;
        var cell = Markup.Escape(source);
        if (!string.IsNullOrWhiteSpace(report.ReportedBy) &&
            !string.Equals(report.ReportedBy, report.SourceId, StringComparison.Ordinal))
            cell += $"\nчерез {Markup.Escape(report.ReportedBy)}";
        return cell;
    }

    private static string KindCell(ReportKind kind) => kind switch
    {
        ReportKind.Impossible => "[bold red]НЕВОЗМОЖНО[/]",
        ReportKind.QueryAnswer => "[bold cyan]Ответ на запрос[/]",
        ReportKind.Silence => "[bold yellow]Молчание[/]",
        _ => Markup.Escape(KindLabel(kind))
    };

    private static string BodyCell(Report report)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(report.Text))
            parts.Add(Markup.Escape(report.Text.Trim()));
        foreach (var (key, value) in report.Facts.OrderBy(kv => kv.Key, StringComparer.Ordinal))
            parts.Add($"{Markup.Escape(key)}={Markup.Escape(value)}");
        if (report.Kind == ReportKind.Silence)
            parts.Add("[yellow]Нет ответа в срок — это не «факта нет»[/]");
        if (parts.Count == 0)
            parts.Add("—");
        return string.Join("\n", parts);
    }
}
