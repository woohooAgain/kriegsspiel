# Отчёт задачи T-82 — Фильтрация enemy-донесений в экранах игрока (Wave 14)

- **T-82:** `docs/projectDocs/todo.md` r15, `:1718-1741` (Wave 14 G3, FS-028 C5/C6, §1; impact-list M6).
- **Волна / ветка волны:** Wave 14 / `wave/14-fs028-ai-doctrine@fcf7a49` (план r15, база `master@8353b0b`).
- **Ветка задачи / MR:** `task/T-82-enemy-report-filtering@6f3ba1c` (код `2c8c867`, handoff `6f3ba1c`); handoff `docs/projectDocs/reports/handoffs/implementer-T-82-r1.md`.
- **Раунды:** r1 — handoff `implementer-T-82-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-82-r1` (база `fcf7a49`, merge `--no-ff` task-ветки `bafdb33`, отчёт — коммит на этой ветке; ветка волны fast-forward до неё).
- **Спека/канон:** FS-028 v0.5 `C5/C6`, §1 (изоляция знания/видимости), PI-024; `rules.md` v0.5 §2/§4/§6; impact-list M6; gate `verifier-gate-fs028-r2.md` (`gate_passed`); наблюдение предыдущего `verifier` (остаточная утечка Red в compact-журнале, `T-81`).

## Выполнено (по пунктам «Что сделать»)

1. **`ReportRenderer`.** `Render(state)` вызывает `RenderReports` только с `state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue)`; `RenderReports` дополнительно фильтрует входной набор по `SourceFaction == Faction.Blue` («фильтр и на входе, и в вызове»), поэтому даже нефильтрованный набор не печатает Red-текст/факты/ID.
2. **`JournalRenderer`.** `BuildEntries` до разбора `state.EventLog` отбрасывает событие при `ResolveEventSide(state, evt) == Faction.Red`. `ResolveEventSide` определяет сторону по `state`: order-события → `Order.ToUnitId` → `Unit.Faction`; `CourierLost`/`CourierReturned` → `Courier.Faction`; `ReportDelivered` → `Payload.SourceFaction` (payload всегда задаётся продюсерами); `ReportLost` → поиск report; `QueryAnswered` → `Report.SourceFaction`/fallback `SourceId`; `ReportDue`/`UnitMoved`/`UnitArrived`/`QuerySent`/`QuerySilence` → `Unit.Faction` с fallback по `Report.FromUnitId`. `InTransitReports` ETA, `AppendCourierDerivedEntries` и таблица «Курьёры и очередь» ограничены Blue (`Courier.Faction == Blue`); compact-счётчик (`последние X из Y`) считает только player-visible записи. `CombatTick` сохранён (сторона по событию не выводится; бой возникает только при наличии Blue-юнитов, скрытой Red-only истины не несёт).
3. **`SituationCommand.RenderSignals`.** `Impossible`/`QueryAnswer`/`Silence` считаются только по `state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue)`; `RenderKnowledge` продолжает читать `state.Knowledge` (уже отфильтровано `T-80`); счётчиков курьеров/логистики в `SituationCommand` нет.
4. **`MapRenderer`.** Не менялся (вне ownership). Не читает `state.DeliveredReports`/`EventLog`/`state.Couriers`; карта строится из `state.Knowledge`/`state.Zones`. Утечки Red report-текста/логистики нет; правок не требуется.

## Изменённые/созданные файлы (только ownership)

`git diff --name-status fcf7a49...6f3ba1c` (task-база → task-tip):

- `Kriegsspiel.Console/Commands/JournalRenderer.cs` (M)
- `Kriegsspiel.Console/Commands/ReportRenderer.cs` (M)
- `Kriegsspiel.Console/Commands/SituationCommand.cs` (M)
- `docs/projectDocs/reports/handoffs/implementer-T-82-r1.md` (A, процессный file-first артефакт)

Все три продуктовых файла входят в `Владеет файлами` T-82. Вне ownership (`GameLoop.cs`, `MapRenderer.cs`, `MapCommand.cs`, `OrderBuilder.cs`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `*.slnx`/`*.csproj`) не тронуто. Новых типов/проектов нет.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-82-r1`, ветка `verifier/T-82-r1` (дерево merge-коммита `bafdb33` = `wave/14-fs028-ai-doctrine@fcf7a49` + `task/T-82-enemy-report-filtering@6f3ba1c`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` (post-merge) → **Failed: 0, Passed: 287, Skipped: 0, Total: 287**.
- **TTY `fs028_ai_doctrine` ×2** (`script -qec "stty cols 140 rows 45; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" < Kriegsspiel.Console/Fixtures/fs028_ai.stdin`, одинаковый seed/конфиг; логи `/tmp/opencode/fs028-t82-verify-a.log`, `/tmp/opencode/fs028-t82-verify-b.log`):
  - оба прогона: `COMMAND_EXIT_CODE="0"`, финал `Сценарий завершён.` (по 1 вхождению);
  - grep Red-токенов по каждому логу — **0** для всех: `2-й батальон противника`, `разъезд противника`, `R0000`, `R_REC`, `R1_INF`, `R2_INF`, `R01`, `R02`, `Курьер R`, `Потеря курьера`;
  - `ЖУРНАЛ (последние 0 из 0)` / `Нет записей` на 06:00/06:30/07:00 — compact-журнал без Red (до фикса T-81 показывал Red-донесения `R000002`/`R000003`, Red-логистику `R01`/`R02`, Red-`UnitMoved`/`UnitArrived`);
  - `ОБСТАНОВКА` (06:00) и `КАРТА` не содержат Red-донесений/logistics; обстановка строится из `state.Knowledge` (зоны `нет данных`, `0/3`; HQ-зоны — данные штабной карты);
  - **Blue-логистика видна:** таблица «Курьёры и очередь» показывает `B01`/`B02`/`B03` (по 1 вхождению в каждом логе), Red-курьеров нет;
  - **детерминизм:** после нормализации (снятие ANSI/`\r`, удаление строк `Script started/done on …` и баннера `Console`/`Using launch settings`) тела логов a/b **идентичны** (`diff -q` = 0, по 414 значащих строк).
- **Constraint-pathspec (PI-025):** `git diff --unified=0 fcf7a49...2c8c867 -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → **пусто** (новых типов нет); `git diff --name-only fcf7a49...2c8c867 -- '*.slnx' '*.csproj'` → **пусто**; `git diff --name-only fcf7a49...2c8c867 -- Kriegsspiel.Console/Startup/GameLoop.cs Kriegsspiel.Console/Commands/MapRenderer.cs Kriegsspiel.Console/Orders/OrderBuilder.cs Kriegsspiel.Core AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` → **пусто** (файлы существуют в дереве, проверка предметная).
- **Self-check фильтра (код):** все продюсеры `ReportDelivered` передают `Report` как `Payload` (`CourierPool.cs:449/457`, `Arbiter.cs:372`, `ExecutionResolver.cs:404`) — `ResolveDeliveredReportSide` всегда получает `SourceFaction`. `ResolveEventSide` покрывает все 16 подтипов `GameEvent` (`Kriegsspiel.Core/Domain/GameEvent.cs:6-22`), кроме несущего сторону-независимого `CombatTick`.
- **Атрибуция:** task-коммиты `2c8c867`/`6f3ba1c` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; merge `bafdb33` — identity `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier`. Коммитов в чужие ветки/`main`/волну нет.
- **`AGENTS.md`/`rules.md` неизменны:** не входят в task-diff (`fcf7a49...6f3ba1c`).

### Сверка критериев T-82

- [x] `ОБСТАНОВКА`/`ЖУРНАЛ`/`КАРТА` не содержат текста/имён/ID Red-донесений и Red-логистики (TTY grep = 0; compact-журнал `0 из 0`).
- [x] Сигналы/счётчики учитывают только Blue-донесения/Blue-пул (`RenderSignals` фильтр; Blue-курьеры `B01`–`B03`, Red скрыт).
- [x] `state.Knowledge` — единственный источник карты/обстановки (`RenderKnowledge`/`MapRenderer` не читают `DeliveredReports`).
- [x] `GameLoop`/`MapRenderer`/`OrderBuilder` не менялись; новых типов/проектов нет; build/test зелёные.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует. Ownership строгий (3 продуктовых файла из карточки + handoff). Расширение фильтра на `UnitMoved`/`UnitArrived` — осознанно в рамках того же `JournalRenderer.cs` и нужно для закрытия наблюдения `T-81` (Red-перемещения протекали в staff panel); поведение Blue не меняется. `CombatTick` сохранён с обоснованием изоляции (сторона невыводима, скрытой Red-only истины нет).
- **Merge в ветку волны:** `--no-ff` merge task-ветки (`6f3ba1c`) на `verifier/T-82-r1` → `bafdb33`; ветка `wave/14-fs028-ai-doctrine` fast-forward до этой ветки (refs — в Status Envelope).
- **Post-merge сборка/старт:** build 0/0; test 287/287; TTY `fs028_ai_doctrine` ×2 EXIT 0, тела логов идентичны.

## Процесс (трение)

- **Низкое:** `wave/14-fs028-ai-doctrine` занята worktree `/tmp/opencode/ks-wave14-fs028-ai-doctrine` (clean, `@fcf7a49`) — merge выполнен на `verifier/T-82-r1` с последующим fast-forward ветки волны (прецедент `T-79`/`T-80`/`T-81`/`T-87`).
- **Низкое:** TTY-логи оставлены в `/tmp/opencode` как evidence прогона (в отчёте — команда/ключевые строки/EXIT).

## Заметки / tech-debt

- Новых `TD-*` нет: всё в scope `T-82`. TD-005 (`ResolveContact`) не расширялся; UI/RNG-порядок не меняется — фильтрация только на этапе рендера `EventLog`/`DeliveredReports`, не в модели.
- Сценарий `fs028_ai.stdin` в первые 60 минут не порождает Blue-приказов/курьерских событий (только навигация меню + `ВРЕМЯ`), поэтому Blue-логистика в compact-журнале представлена пустым набором записей и таблицей Blue-курьеров; расширенная приёмка C4/C6 и save/load — owning `T-83`.
