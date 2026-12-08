# Отчёт задачи T-72 — закрытие W8-1 (residual `fact key`/противоречия, `ReportKind`/`GameEvent`/конфигурация, `VictoryThreshold`)

- **T-72:** закрытие W8-1 (Wave 8, корректирующая после `wave_failed`); карточка `docs/projectDocs/todo.md` r11 (`wave/8-cleanup-docs@c8f0391`).
- **Волна / ветка волны:** Wave 8 — `wave/8-cleanup-docs` (база волны `master@c613f50`; база задачи `wave/8-cleanup-docs@8a8818b`, план r9; ownership-дельта r11 на `c8f0391`).
- **Ветка задачи / MR:** `task/T-72-v04-residuals@4fbbcd7` (code `d8c4d01`); handoff `docs/projectDocs/reports/handoffs/implementer-T-72-r1.md`.
- **Раунды:** r1 — `verifier/T-72-r1@e6fe322`, `changes_requested` только по ownership (review `docs/projectDocs/reports/handoffs/verifier-T-72-r1-review.md`); r11 — architect расширил ownership 3 файлов; r2 — настоящая верификация.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** ветка `verifier/T-72-r2`, затем wave ff-advance до этого report-commit (хэши — Status Envelope).

## Выполнено (по пунктам «Что сделать» 1–7)

1. Удалена механика `fact key`/противоречий: `Report.FactKey`/`factKey` в `Create`/`IReportFactory.CreateWithHonesty`, `KnowledgeClaim`, `PlayerKnowledge.Facts`, `ZoneKnowledge.Versions/Conflicting`; `PlayerKnowledge.Apply` пишет в `ZoneKnowledge` напрямую (без слияния/приоритизации); `LegBackFactKey` → `LegBackKey`.
2. Удалены UI-поверхности противоречий (`SituationCommand`, `ReportRenderer`, `MapRenderer`/`MapCommand`); доставленные донесения и сигналы Impossible/QueryAnswer/Silence сохранены.
3. `ReportKind` сужен до v0.4-набора: `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon`.
4. Удалены residual `GameEvent`-типы: `EdgeDestroyed, CamouflageRevealed, GuardRelieved, OrderSuperseded, ZoneControlChanged` (домен, `GameEventDto`, `JournalRenderer`, тесты).
5. Конфигурация приведена к канону: `FrictionTable` — только `Hq.{couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,courierLossBase,reportLossBase}` и `Combat.{position.{march,attack,defense},terrainDefenseFactor}`; `ContentLoader` валидирует только их; `Content/friction.json` — точный key-set. `ExecutionResolver.StatusReport` считает `deliveryMinute = eventMinute + ReportDeliveryResolver.ResolveLegBackMinutes(...)` (`rules.md:82`); `reports.baseDelayMinutes/jitterMinutes` удалены; `QueryCommand` не показывает non-canonical окно тишины.
6. `TD-003` закрыт: `Scenario.VictoryThreshold`/`Objective.VictoryThreshold` и присваивание `ContentLoader` удалены; источник истины — `Scenario.WinThreshold`.
7. Тесты переписаны на v0.4-инвариант (knowledge без версий/слияния; exact `ReportKind`/config key-set; доставка `eventMinute + T_leg_back`; round-trip persistence без `FactKey`/`Versions`/residual event-типов).

## Изменённые/созданные файлы (ownership)

`git diff --name-status c8f0391...4fbbcd7`: 38 продуктовых/тестовых/Content-файлов + process-handoff `implementer-T-72-r1.md`.

- Все 38 файлов входят в «Владеет файлами» `T-72` r11. Ранее спорные 3 файла теперь явно owned с ограниченными участками; фактический diff совпадает с разрешёнными участками (проверено `git diff -U0`):
  - `Kriegsspiel.Core/Contracts/IGameRules.cs` — только default-members `CourierReplacementMinutes`/`QuerySilenceMinutes` (base `:18-19`).
  - `Kriegsspiel.Core/Persistence/GameStateMapper.cs` — только перенос `target.Knowledge.Facts` (base `:144-146`).
  - `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs` — только fixups base `:175,203,222,269`; прочие assertions не тронуты.
- `docs/projectDocs/reports/handoffs/implementer-T-72-r1.md` — процессный артефакт (не продуктовый ownership).
- `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `Content/scenarios/**` — не изменены.

## Проверки (evidence refs)

Все команды — в `/tmp/opencode/ks-verifier-T-72-r2` (дерево merge-коммита `0d152ee`, = `c8f0391` + `task/T-72-v04-residuals@4fbbcd7`).

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 210, Skipped: 0, Total: 210** |
| 3 | `fact key`/противоречия | `git grep -nE 'FactKey\|factKey\|Conflicting\|OnlyConflicting\|KnowledgeClaim\|\.Versions\b\|Contradiction' -- '*.cs' '*.json'` | пусто (exit 1) |
| 4 | Residual `ReportKind` | `git grep -nE 'ReportKind\.(CivilianRumor\|Interrogation\|Loss\|Contradiction\|CombatResult)\|"(...)"'` | пусто (exit 1); `ReportKind_MatchesV04Set` зелёный |
| 5 | Residual `GameEvent` | `git grep -nE 'EdgeDestroyed\|CamouflageRevealed\|GuardRelieved\|OrderSuperseded\|ZoneControlChanged' -- '*.cs' '*.json'` | пусто (exit 1) |
| 6 | Extended config keys (JSON) | grep из карточки по `Content/friction.json Content/reports.json` | пусто (exit 1) |
| 7 | Extended identifiers (code+json) | grep из карточки (`OrderParameters|...|VictoryThreshold`) | пусто (exit 1) |
| 8 | Exact key-set/kind tests | `ContentLoaderTests` (`Load_RepositoryFriction_ExactV04KeySet`, `Load_RepositoryReports_ExactV04KindsWithoutLegacyPlaceholders`) | зелёные |
| 9 | Проекты/типы | `git diff c8f0391...HEAD --name-only -- '*.slnx' '*.csproj'`; `git diff ... -- '*.cs' \| grep -E '^\+\s*(...)?\s*(class\|record\|struct\|interface\|enum)\b'` | пусто |
| 10 | `AGENTS.md`/`rules.md`/сценарии | `git diff c8f0391...HEAD -- AGENTS.md docs/gameDocs/rules.md Content/scenarios` | пусто |
| 11 | `TD-001` не тронут | `git diff ... -- '*.cs' '*.json' \| grep -E '^[+-].*(ObjectiveType\|PreserveStrength\|DelayEnemy\|DisableEnemyStrength\|NoEnemyCombatEffectiveInZone)'`; нет `crossing_01`/`ObjectiveEvaluator.cs`/`rules.md` | пусто (exit 1); `Objective.cs` — только удаление `VictoryThreshold` |
| 12 | Доставка `eventMinute + T_leg_back` | diff `ExecutionResolver.StatusReport` | `delivery = minute + ReportDeliveryResolver.ResolveLegBackMinutes(s, unit)`; `reports.baseDelayMinutes/jitterMinutes` отсутствуют |
| 13 | TTY smoke (2 прогона) | `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" < Kriegsspiel.Console/Fixtures/test_01.stdin` (логи `/tmp/opencode/w8-t72-verifier-r2-run{1,2}.log`) | оба exit 0, `Сценарий завершён.` |
| 14 | Детерминизм save | `diff saves/20261208_083352.json saves/20261208_083359.json`; `sha256sum` | идентичны (`bd64af12…bf962f`), `DIFF_EXIT=0` |
| 15 | Атрибуция задачи | `git log --format='%ae' c8f0391..HEAD \| sort -u` | `implementer@kriegsspiel.local`, `verifier@kriegsspiel.local`; merge `0d152ee` — author/committer `verifier` + trailer |

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды (дельта):** r1 — `changes_requested` только по ownership (3 вынужденных файла, функционально всё зелёное). r11 расширил ownership с точными участками; r2 — diff строго в разрешённых участках, сверх ownership файлов нет, все критерии зелёные.
- **Merge в ветку волны:** выполнен `--no-ff` в `verifier/T-72-r2` (commit `0d152ee`, parents `c8f0391` + `4fbbcd7`); wave `wave/8-cleanup-docs` ff-advance до report-commit этой ветки (ветка волны была checkout'нута в arch-worktree, обновление `--ff-only` выполнено в её каноническом checkout; отдельных коммитов в чужом worktree нет).
- **Post-merge в контексте ветки волны:** сборка/тесты — `0/0`, `210/210`; TTY `test_01` — exit 0; два save идентичны.
- **PI-024:** остаток W8-1 закрыт owning-задачей (не «Заметками»); закрытие не шире фактического покрытия. `TD-001` (non-zone `PreserveStrength`/`ObjectiveType`) — вне scope, не менялся, остаётся блокером `wave_passed` до решения `rules-auditor`.

## Процесс (трение)

- **Средне (r1 → r11):** ownership карточки не покрывал транзитивные compile-fixup файлы при удалении публичных членов; потребовался дополнительный раунд только по ownership. Предложение: в cleanup-карточках явно перечислять транзитивные call-sites или разрешать compile-fixup вне ownership.
- **Низко:** ветка волны удерживалась checkout'ом arch-worktree; merge/ff пришлось выполнять в этом каноническом checkout, чтобы не оставить чужой worktree устаревшим. Предложение: architect освобождает/prune'ит свой wave-worktree перед передачей на merge.
- **Низко:** TTY-прогоны пишут save в `saves/` (gitignored); для диффа использованы имена файлов.

## Заметки / tech-debt

- `TD-003` (`VictoryThreshold`) — закрыт в рамках T-72.
- `TD-001` — не менялся (вне scope `T-72`), эскалация `rules-auditor` в силе.
- Новые `TD-*` не создавались.
