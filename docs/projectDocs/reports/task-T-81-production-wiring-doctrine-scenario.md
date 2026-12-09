# Отчёт задачи T-81 — Production-wiring доктрины, приёмочный сценарий и TTY-fixture (Wave 14)

- **T-81:** `docs/projectDocs/todo.md` r15, `:1688-1716` (Wave 14, FS-028 §1–§3, C3/C6, сценарии 1–5; impact-list M1/M2/M5/M7).
- **Волна / ветка волны:** Wave 14 / `wave/14-fs028-ai-doctrine@34901b7` (план r15).
- **Ветка задачи / MR:** `task/T-81-production-wiring-doctrine-scenario@384c4f9`; handoff `docs/projectDocs/reports/handoffs/implementer-T-81-r1.md` (`384c4f9`).
- **Раунды:** r1 — handoff `implementer-T-81-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-81-r1` (база `34901b7`, merge `--no-ff` task-ветки, отчёт — коммит на этой ветке; ветка волны fast-forward до неё).
- **Спека/канон:** FS-028 v0.5 `C3/C6`, §1–§3, сценарии 1–5; `rules.md` v0.5 `§1 п.1/п.6, §2, §4, §6`; impact-list M1/M2/M5/M7; gate `verifier-gate-fs028-r2.md` (`gate_passed`).

## Выполнено (по пунктам «Что сделать»)

1. **`GameLoop.AuthorEnemyOrders` — `Observations` из Red-донесений.** Вход доктрины пополняется `_state.DeliveredReports.Where(r => r.SourceFaction == Faction.Red)`, детерминированно отсортированными `SourceId → Minute → Id` (ordinal) и сконвертированными `EnemyObservation.FromReport(r, Faction.Red)`; null-наблюдения отбрасываются. `Units` — только `Faction.Red` через `EnemyUnitView.From(u, _rules)`, `Zones`/`Objectives` — как раньше; скрытая истина (Blue-позиции/`state.Knowledge`/`GameState`/`Unit`/`Zone`) во вход не попадает.
   - Пункт карточки «текущие приказы Red-юнитов из `_state.EffectiveOrders`/`_state.Orders`» закрыт существующим seam `T-79`: `EnemyUnitView.From` заполняет `Current*` из `Unit.EffectiveOrder`, который синхронно выставляется `UnderstandingResolver.Commit` (`:184-185`) и `ExecutionResolver` (`:159-160`) и восстанавливается persistence-маппером. Поведение эквивалентно явному lookup `EffectiveOrders` в `GameLoop`; собственного знания/скрытой истины не добавлено.
2. **`GameLoop.Advance` — игроку только Blue-донесения.** Печать донесений игрока фильтруется `result.NewReports.Where(r => r.SourceFaction == Faction.Blue)`; Red-донесения остаются в `state.DeliveredReports`/`EventLog` (общий журнал модели), но не печатаются как донесения игрока. Red-логистику `GameLoop` не печатает.
3. **`Content/scenarios/fs028_ai_doctrine.json` (strict v0.5).** 7 зон, связный симметричный граф (обратные рёбра согласованы), `hqZoneBlue=B_HQ`/`hqZoneRed=R_HQ` (разные узлы, оба в графе, штабы позади исходных рубежей своих сторон), `courierPool.blue` (K=3, 0.05/0.03) и `courierPool.red` (K=2, 0.10/0.05), 2 `HoldZone`-цели `C_NORTH`/`C_SOUTH` (0.6+0.4=1.0), Blue: Infantry/Recon/Artillery (артиллерия — резерв в `B_HQ`), Red: 2×Infantry/Recon, `seed=2801`, `startMinute=360`, `endMinute=540` (`% 30 == 0`); нет `type=HQ` юнитов, нет legacy `hqZone`, нет новых полей/механик.
4. **`Kriegsspiel.Console/Fixtures/fs028_ai.stdin` (97 байт, CR + `ESC[B`).** Последовательность: `ОБСТАНОВКА (Enter) → КАРТА (↓ Enter) → ВЫХОД из подменю КАРТЫ (7×↓ Enter) → ЖУРНАЛ (4×↓ Enter) → ВРЕМЯ (5×↓ Enter) → ВРЕМЯ (5×↓ Enter) → ВЫЙТИ (8×↓ Enter)`. Зафиксирована в handoff; TTY-прогон проходит (EXIT 0).
5. **`ContentLoaderTests` (существующий класс).** Добавлен `[Fact] Load_Fs028AiDoctrineScenario_IsValidV05Acceptance`: id, пустые `Warnings`, оба HQ непусты/различны/в графе, 6–8 зон, оба пула и вероятности в диапазонах, `EndMinute % 30 == 0`, `Objectives` только `HoldZone` с суммой весов 1.0, Blue Infantry/Recon/Artillery, Red Infantry/Recon, нет `UnitType.HQ`.

## Изменённые/созданные файлы (только ownership)

`git diff --name-status 34901b7...384c4f9`:

- `Kriegsspiel.Console/Startup/GameLoop.cs` (M)
- `Content/scenarios/fs028_ai_doctrine.json` (A)
- `Kriegsspiel.Console/Fixtures/fs028_ai.stdin` (A)
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs` (M)
- `docs/projectDocs/reports/handoffs/implementer-T-81-r1.md` (A, процессный file-first артефакт)

Все четыре продуктовых файла входят в `Владеет файлами` карточки T-81. Вне ownership (`AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, другие сценарии/fixtures, `Kriegsspiel.Core/**`, `ReportRenderer`/`JournalRenderer`/`SituationCommand`/`MapRenderer`, `*.slnx`/`*.csproj`) не тронуто. Новых типов/проектов нет.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-81-r1`, ветка `verifier/T-81-r1` (дерево merge-коммита = `wave/14-fs028-ai-doctrine@34901b7` + `task/T-81-production-wiring-doctrine-scenario@384c4f9`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` (post-merge) → **Failed: 0, Passed: 287, Skipped: 0, Total: 287**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --no-build --filter "FullyQualifiedName~ContentLoaderTests"` → **Failed: 0, Passed: 80, Skipped: 0**.
- **TTY ×2** (одинаковый seed/конфиг, `script`-pseudotty, `stty cols 140 rows 45`, fixture `fs028_ai.stdin`), логи `/tmp/opencode/fs028-t81-verify-a.log`, `/tmp/opencode/fs028-t81-verify-b.log`:
  - оба прогона: `Script done … [COMMAND_EXIT_CODE="0"]`, финал `Сценарий завершён.`;
  - нормализация (удаление строк `Script started/done`) → `cmp` a/b = **0** (тело идентично, TTY-детерминизм);
  - экраны `ОБСТАНОВКА`/`КАРТА`/`ЖУРНАЛ` открываются; на 06:30 модель доставила Red-донесения `R000002`/`R000003` (доставка 388), но строк печати донесений игрока из `Advance` нет — подтверждение фильтра `NewReports` по `SourceFaction == Blue`;
  - Red-поведение: `R2_INF` прибыл в `C_SOUTH` (06:28), `R1_INF` движется в `C_NORTH` (06:56+), `R_REC` выдал `Recon`/`Status` по `C_NORTH` — доктрина отрабатывает наблюдения.
- **Constraint-pathspec (PI-025):** `git diff 34901b7...384c4f9 -- '*.cs' | grep -E '^\+.*(class|record|struct|interface|enum)\s'` → пусто; `git diff 34901b7...384c4f9 --name-only -- '*.slnx' '*.csproj'` → пусто; `git diff 8353b0b...HEAD --name-only -- Content/scenarios/test_01.json Content/scenarios/crossing_01.json AGENTS.md docs/gameDocs/rules.md` → **пусто**.
- **Strict-схема/негативные проверки:** `git grep -n '"hqZone"' -- Content/scenarios/fs028_ai_doctrine.json` → пусто (exit 1); `git grep -n '"hqZoneRed"\|"courierPool"' …` → `:8` `"hqZoneRed": "R_HQ"`, `:10` `"courierPool": {`. Загрузка сценария без `Warnings` подтверждена `ContentLoaderTests` (80/80).
- **Атрибуция:** task-коммиты `386144e`/`384c4f9` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; коммитов в чужие ветки/`main`/волну нет. Merge/отчёт — identity `verifier`.

### Сверка критериев (C3/C6 + wiring)

- **Observations:** только Red-донесения, детерминированный порядок, скрытой истины нет (код `GameLoop.AuthorEnemyOrders`, диф `GameLoop.cs`).
- **Печать:** `Advance` печатает только `SourceFaction == Blue` (диф + TTY: Red-донесения не печатаются как игроку).
- **Сценарий:** strict v0.5, 6–8 зон, связный симметричный граф, два разных HQ, оба пула, 2 `HoldZone` суммарно 1.0, нет `type=HQ`/legacy `hqZone`, `EndMinute` кратен 30 — загрузка зелёная, `Warnings` пуст.
- **Fixture/детерминизм:** `fs028_ai.stdin` закоммичен (97 байт), TTY ×2 идентичен, код 0.
- **Ne safety:** `test_01`/`crossing_01`/`AGENTS.md`/`rules.md` не изменены; новых типов/проектов нет; build/test зелёные.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует. Ownership строгий (5 файлов: 4 продуктовых из карточки + handoff). Пункт 1 «из `_state.EffectiveOrders`/`_state.Orders`» реализован эквивалентным seam `EnemyUnitView.From` ← `Unit.EffectiveOrder` (own state, синхронизирован резолверами и persistence) — приемлемо, поведение покрыто `T-79`-тестами.
- **Merge в ветку волны:** выполнен `--no-ff` merge task-ветки (`384c4f9`) на `verifier/T-81-r1`; ветка `wave/14-fs028-ai-doctrine` fast-forward до `verifier/T-81-r1` (refs — в Status Envelope).
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0; test 287/287; `ContentLoaderTests` 80/80; TTY `fs028_ai_doctrine` ×2 EXIT 0, тела логов идентичны.

## Процесс (трение)

- Низкое: `wave/14-fs028-ai-doctrine` занята worktree `/tmp/opencode/ks-wave14-fs028-ai-doctrine` (clean, `@34901b7`) — merge выполнен на `verifier/T-81-r1` с последующим fast-forward ветки волны (прецедент `T-79`/`T-80`/`T-87`).
- Низкое: fixture учитывает подменю `КАРТА` (`ВЫХОД` 7×↓ Enter); без этого прогон зависал — отражено в handoff.
- Низкое: TTY-логи оставлены в `/tmp/opencode` как evidence прогона (в отчёте зафиксированы команда/ключевые строки/EXIT).

## Заметки / tech-debt

- **Остаточная утечка Red в экранах (не блокер T-81):** compact-журнал (`JournalRenderer`) показывает Red-донесения (`R000002`/`R000003`) и Red-логистику (`R01`/`R02`) — это ровно фильтр, который закрывает owning `T-82` (`ReportRenderer`/`JournalRenderer`/`SituationCommand`, карточка `:1718-1741`); приёмка «экраны игрока без Red-донесений/логистики» — `T-82`/`T-83` (волновой сценарий `:1562-1569`). В `T-81` не правилось (вне ownership).
- Новых `TD-*` нет: всё в scope T-81. TD-007 (`enemy:<minute>:<unitId>`) сохраняется; TD-010 — новый AI-путь не потребляет RNG (изменений в `EnemyDoctrine` нет).
