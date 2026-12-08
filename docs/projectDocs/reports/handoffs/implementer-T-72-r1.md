# Handoff: implementer T-72 (Wave 8, корректирующая W8-1) — r1

- **Роль:** `implementer`
- **Target:** `T-72` — закрытие W8-1: residual `fact key`/противоречий, extended `ReportKind`/`GameEvent`/конфигурации, `VictoryThreshold`.
- **Ветка / коммит кода:** `task/T-72-v04-residuals` @ `d8c4d01` (база `wave/8-cleanup-docs@8a8818b`, план r9).
- **Worktree:** `/tmp/opencode/ks-implementer-T-72-r1`.
- **Merge base волны:** `master@c613f50` (не менялся). MR → `wave/8-cleanup-docs` (merge выполняет `verifier`).
- **Раунд:** `1`.

## Дельта / что сделано (по «Что сделать» 1–7)

1. **`fact key`/противоречия удалены.** `Report.FactKey` и параметр `factKey` в `Report.Create`/`IReportFactory.CreateWithHonesty` удалены; внутренние `Report.Facts` оставлены (`zoneId`/`value`/`tLegBack`). Литералы `contact:`/`recon:`/`impossible:`/`clarify:`/`distorted:`/`query:` удалены из `ExecutionResolver`/`UnderstandingResolver`/`ReconResolver`/`CourierPool`. `KnowledgeClaim`, `PlayerKnowledge.Facts`, `ZoneKnowledge.Versions`/`Conflicting` удалены; `PlayerKnowledge.Apply` пишет прямо в `ZoneKnowledge` (зона из `ObservedZoneId`/`Facts["zoneId"]`, значение из `Facts["value"]`/`Text`), без слияния/приоритизации. `ReportDeliveryResolver.LegBackFactKey` → `LegBackKey`.
2. **UI противоречий удалён.** `SituationCommand` (счётчик/колонка «Версии»/`RenderContradictions`), `ReportRenderer` (`RenderClaims`/`IsConflicting`/`ClaimValueCell`/`factKey` в `BodyCell`), `MapRenderer`/`MapCommand` (`OnlyConflicting`, «Только противоречия», колонка/`Versions`/`VersionSummary`, стат «противоречия»). Доставленные донесения и сигналы Impossible/QueryAnswer/Silence сохранены.
3. **`ReportKind` = v0.4.** Осталось ровно `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon`; удалены `CombatResult, CivilianRumor, Interrogation, Loss, Contradiction` (рендер/фикстуры/`reports.json`).
4. **Residual `GameEvent` удалены:** `EdgeDestroyed, CamouflageRevealed, GuardRelieved, OrderSuperseded, ZoneControlChanged` (домен, `GameEventDto`, `JournalRenderer`, тесты).
5. **Конфигурация приведена к production/канону.** `FrictionTable` — только `Hq.{couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,courierLossBase,reportLossBase}` и `Combat.{position.{march,attack,defense},terrainDefenseFactor}`; `Content/friction.json` — точный key-set. `ContentLoader` валидирует только эти поля. `AmbiguityScorer` — удалены перегрузки `Score/Breakdown` с `FrictionTable` и тест `LegacyScoringParameters_DoNotChangeV04Score`. `ExecutionResolver.StatusReport` считает `deliveryMinute = eventMinute + ReportDeliveryResolver.ResolveLegBackMinutes(...)` (`rules.md:82`); `reports.baseDelayMinutes/jitterMinutes` удалены. `QueryCommand` больше не показывает non-canonical окно тишины; DI-сигнатура (`FrictionTable` в ctor) сохранена.
6. **`TD-003` закрыт:** `Scenario.VictoryThreshold`/`Objective.VictoryThreshold` и присваивание `ContentLoader` удалены; источник истины — `Scenario.WinThreshold`.
7. **Тесты переписаны на v0.4-инвариант:** knowledge без versions/merging; `ReportKind_MatchesV04Set`; точные key-set `Content/friction.json`/`Content/reports.json`; доставка `eventMinute + T_leg_back` (Arrival/Status/Contact); persistence round-trip без `FactKey`/`Versions`/residual event-типов.

## Изменённые файлы (ownership)

38 файлов; все из `Владеет файлами` T-72, **кроме трёх вынужденных** (см. ниже). Полный список: `git diff wave/8-cleanup-docs...HEAD --name-only`.

- Domain/Content/Contracts/Orders/Reporting/Arbitration/Persistence (Core), `Console/Commands/*` (6), `Core.Tests/*` (9) + `Fixtures/TestContent.cs`, `Content/friction.json`, `Content/reports.json`.

### Отклонения от `Владеет файлами` (ownership gap карточки; нужен вердикт `verifier`/`architect`)

Эти файлы **не перечислены** в карточке, но без них невозможно выполнить собственный machine-check «Как проверить» / компиляцию:

- `Kriegsspiel.Core/Contracts/IGameRules.cs` — удалены мёртвые default-members `QuerySilenceMinutes` (токен входит в negative-list grep карточки) и `CourierReplacementMinutes` (удалённый ключ `hq.courierReplacementMinutes`). Без этого negative-list #5 непуст.
- `Kriegsspiel.Core/Persistence/GameStateMapper.cs` — удалён перенос `Knowledge.Facts` (требование карточки «удалить `PlayerKnowledge.Facts`»); без этого не компилируется.
- `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs` — удалена инициализация `Scenario.VictoryThreshold` (иначе не компилируется после удаления поля).

## Проверки (evidence)

Worktree `/tmp/opencode/ks-implementer-T-72-r1`, commit `d8c4d01`:

| # | Команда | Результат |
|---|---|---|
| 1 | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 210, Skipped: 0, Total: 210** |
| 3 | `git grep -nE 'FactKey|factKey|Conflicting|OnlyConflicting|KnowledgeClaim|\.Versions\b|Contradiction' -- '*.cs' '*.json'` | пусто |
| 4 | `git grep -nE 'ReportKind\.(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)|"(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)"'` | пусто |
| 5 | `git grep -nE 'EdgeDestroyed|CamouflageRevealed|GuardRelieved|OrderSuperseded|ZoneControlChanged'` | пусто |
| 6 | `git grep -nE '<removed config keys>...' -- Content/friction.json Content/reports.json` | пусто |
| 7 | `git grep -nE 'OrderParameters|...|VictoryThreshold' -- '*.cs' '*.json'` | пусто |
| 8 | `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` | пусто |
| 9 | `git diff wave/8-cleanup-docs...HEAD -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | пусто (нет новых типов) |
| 10 | `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` | пусто |
| 11 | exact tests (`--filter ...ReportKind_MatchesV04Set|ExactV04|Knowledge_LatestReport|Delivery_...|OnMove...|OnArrive...|StatusReport...`) | **9/9 passed** |
| 12 | TTY smoke `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/w8-t72-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` | exit 0, `Сценарий завершён.` |
| 13 | Два TTY-прогона (логи `/tmp/opencode/w8-t72-test_01.log`, `...-run2.log`); `diff saves/*.json` | **идентичны** (регрессия T-67) |

Логи/сейвы: `/tmp/opencode/w8-t72-test_01.log`, `/tmp/opencode/w8-t72-test_01-run2.log`, diff — пусто.

## Статус

`ready_for_verifier`. Остаточных нарушений W8-1 на production-пути и в конфигурации не обнаружено machine-проверками карточки. `TD-001` (non-zone `PreserveStrength`/`ObjectiveType`) сознательно не тронут — вне scope, остаётся блокером `wave_passed` до решения `rules-auditor`.

## `TD-*` предложения

Не создавались. `TD-003` закрыт в рамках T-72; `TD-001` не менялся.

## Процесс (трение)

- **Среднее:** `Владеет файлами` карточки неполон для собственных критериев: `IGameRules.cs` (negative-list `QuerySilenceMinutes`), `GameStateMapper.cs` (удаление `PlayerKnowledge.Facts`), `ObjectiveEvaluatorTests.cs` (удаление `VictoryThreshold`). Пришлось выйти за ownership. Предложение `architect`: при cleanup-задачах включать транзитивные call-site файлы или явно разрешать «файлы, необходимые для компиляции/negative-check».
- **Низкое:** negative-list `git diff ... -- '*.cs' | grep '^+... class'` дал ложное срабатывание на `+public sealed class ZoneKnowledge` из-за перестановки класса после удаления `KnowledgeClaim`; устранено переносом `const EmptyValue` (diff снова видит класс как контекст). Хрупкость проверки стоит учесть (PI-кандидат: сверять добавленные типы по `git diff -U0 --diff-filter=A`/семантике).
