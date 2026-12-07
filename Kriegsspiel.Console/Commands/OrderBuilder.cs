using Kriegsspiel.Core.Arbitration;
using Kriegsspiel.Core.Domain;
using Kriegsspiel.Core.Orders;
using Spectre.Console;

namespace Kriegsspiel.Console.Commands;

public sealed class OrderBuilder
{
    public Order? Build(GameState state)
    {
        var recipient = SelectRecipient(state);
        if (recipient is null) return null;

        var intent = SelectIntent();
        var targetZone = SelectTargetZone(state);
        var deadline = SelectDeadline(state);
        var forbiddenZone = SelectForbiddenZone(state);
        var orderId = $"player:{state.Clock.Now}:{recipient.Id}:{state.Orders.Count + 1}";

        var draft = new Order
        {
            Id = orderId,
            ToUnitId = recipient.Id,
            Intent = intent,
            TargetZoneId = targetZone,
            Deadline = deadline,
            ForbiddenZoneId = forbiddenZone,
            CreatedMinute = state.Clock.Now,
            IssuedAt = state.Clock.Now
        };

        var ambiguity = AmbiguityScorer.Score(draft);
        var probability = UnderstandingResolver.Probability(ambiguity, recipient.Traits);
        AnsiConsole.MarkupLine($"[yellow]Предпросмотр:[/] A = {ambiguity:0.00}; P = {probability:0.00}");

        var order = new Order
        {
            Id = draft.Id,
            ToUnitId = draft.ToUnitId,
            Intent = draft.Intent,
            TargetZoneId = draft.TargetZoneId,
            Deadline = draft.Deadline,
            ForbiddenZoneId = draft.ForbiddenZoneId,
            CreatedMinute = draft.CreatedMinute,
            IssuedAt = draft.IssuedAt,
            AmbiguityScore = ambiguity
        };
        AnsiConsole.MarkupLine($"[green]Приказ {order.Id} принят в CommandPhase.[/]");
        return order;
    }

    private static Unit? SelectRecipient(GameState state)
    {
        var units = state.Units.Values
            .Where(u => u.Faction == Faction.Blue)
            .OrderBy(u => u.Name, StringComparer.Ordinal)
            .ToList();
        if (units.Count == 0)
        {
            AnsiConsole.MarkupLine("[red]Нет доступных подразделений для приказа.[/]");
            return null;
        }

        return AnsiConsole.Prompt(
            new SelectionPrompt<Unit>()
                .Title("Кому приказ?")
                .UseConverter(u => $"{u.Name} ({u.Id}, зона {u.LocationZoneId})")
                .AddChoices(units));
    }

    private static OrderIntent SelectIntent() =>
        AnsiConsole.Prompt(
            new SelectionPrompt<OrderIntent>()
                .Title("Намерение (v0.4: move/hold/recon)")
                .UseConverter(IntentLabel)
                .AddChoices(OrderIntent.Move, OrderIntent.Hold, OrderIntent.Recon));

    private static string IntentLabel(OrderIntent intent) => intent switch
    {
        OrderIntent.Move => "move — идти в целевую зону",
        OrderIntent.Hold => "hold — удерживать целевую зону",
        OrderIntent.Recon => "recon — наблюдать целевую зону",
        _ => intent.ToString()
    };

    private static string? SelectTargetZone(GameState state)
    {
        var zones = state.Zones.Values
            .OrderBy(z => z.Id, StringComparer.Ordinal)
            .ToList();
        if (zones.Count == 0)
        {
            AnsiConsole.MarkupLine("[grey]На карте нет зон; цель не задана.[/]");
            return null;
        }

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<Zone>()
                .Title("Целевая зона (targetZone)")
                .UseConverter(z => $"{z.Id} — {z.Name}")
                .AddChoices(zones));
        return selected.Id;
    }

    private static int? SelectDeadline(GameState state)
    {
        var now = state.Clock.Now;
        var options = new List<(string Label, int? Minute)>
        {
            ("Без дедлайна", null),
            ($"через 30 мин ({Format(now + 30)})", now + 30),
            ($"через 60 мин ({Format(now + 60)})", now + 60),
            ($"через 90 мин ({Format(now + 90)})", now + 90)
        };

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Дедлайн приказа (deadline)")
                .AddChoices(options.Select(o => o.Label)));
        return options.First(o => o.Label == selected).Minute;
    }

    private static string? SelectForbiddenZone(GameState state)
    {
        const string none = "Нет";
        var choices = new List<string> { none };
        choices.AddRange(state.Zones.Values
            .OrderBy(z => z.Id, StringComparer.Ordinal)
            .Select(z => $"{z.Id} — {z.Name}"));

        var selected = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Запрещённая зона (forbiddenZone)")
                .AddChoices(choices));
        if (selected == none)
            return null;
        return selected.Split('—', 2)[0].Trim();
    }

    private static string Format(int minute) => $"{minute / 60:00}:{minute % 60:00}";
}
