# Handoff implementer — T-82 (Wave 14, FS-028)

- **Раунд:** 1.
- **Target:** `T-82` — Фильтрация enemy-донесений в экранах игрока (`docs/projectDocs/todo.md` r15, `:1718-1741`; Wave 14 G3).
- **Волна / база:** Wave 14 / `wave/14-fs028-ai-doctrine@fcf7a49` (T-79–T-81 влиты; план r15; база плана `master@8353b0b`).
- **Ветка задачи / коммит (код):** `task/T-82-enemy-report-filtering@2c8c867` (+ handoff-коммит в этой же ветке).
- **Worktree:** `/tmp/opencode/ks-implementer-T-82-r1` (только эта ветка).
- **MR:** ветка задачи → `wave/14-fs028-ai-doctrine` (merge выполняет `verifier`, не `implementer`).
- **Спека/канон:** FS-028 v0.5 C5/C6, §1 (изоляция знания/видимости), PI-024; `rules.md` v0.5 §2/§4/§6; impact-list M6.
- **Закрывает наблюдение `verifier` T-81:** остаточная утечка Red в compact-журнале (Red-донесения `R000002`/`R000003`, Red-логистика `R01`/`R02`, ETA, Red-`UnitMoved`/`UnitArrived`) — owning `T-82`; закрыто в scope.

## Что сделано (по пунктам «Что сделать»)

1. **`ReportRenderer`.**
   - `Render(state)` передаёт в `RenderReports` только `state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue)`.
   - `RenderReports(reports, now, title)` дополнительно фильтрует входной набор по `SourceFaction == Faction.Blue` («фильтр на входе или в вызове»): даже при нефильтрованном наборе Red-текст/факты/ID не печатаются.
2. **`JournalRenderer`.**
   - `BuildEntries` перед разбором `state.EventLog` отбрасывает событие, если `ResolveEventSide(state, evt) == Faction.Red`.
   - `ResolveEventSide` определяет сторону из `state`: order-события → `Order.ToUnitId` → `Unit.Faction`; `CourierLost`/`CourierReturned` → `Courier.Faction`; `ReportDelivered` → `Payload.SourceFaction` / поиск report по `Id` (`DeliveredReports`/`InTransitReports`/`LostReports`); `QueryAnswered` → `Report.SourceFaction`/`SourceId`; `ReportDue`/`UnitMoved`/`UnitArrived`/`QuerySent`/`QuerySilence` → `Unit.Faction` (с fallback по `Report.FromUnitId` для удалённых из `state.Units` юнитов).
   - `InTransitReports` ETA и `AppendCourierDerivedEntries` / `RenderCouriers` («Курьёры и очередь») ограничены Blue-курьерами (`Courier.Faction == Blue`); счётчик compact-журнала (`последние X из Y`) считает только player-visible записи.
   - `CombatTick` (сторону по событию определить нельзя) сохраняется, т.к. бой по `Arbiter.HasBothSides` возникает только при наличии Blue-юнитов; скрытой Red-only истины не несёт.
3. **`SituationCommand.RenderSignals`.** `Impossible`/`QueryAnswer`/`Silence` считаются только по `state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue)`; `RenderKnowledge` без изменений читает `state.Knowledge` (уже отфильтровано `T-80`). Счётчиков курьеров/логистики в `SituationCommand` нет — отдельной правки не требуется.
4. **`MapRenderer`.** Не менялся. Проверено grep: `MapRenderer.cs` не читает `state.DeliveredReports`/`EventLog`/`state.Couriers`; карта строится из `state.Knowledge`/`state.Zones`. Red report text/логистика не печатаются. Статические имена зон (`R_HQ` и т.п.) — данные штабной карты (`state.Zones`), не report-derived; в scope `T-82` не входят и правки не требуют (MapRenderer вне ownership).

## Изменённые/созданные файлы (только ownership)

`git diff --name-only fcf7a49...2c8c867`:

- `Kriegsspiel.Console/Commands/ReportRenderer.cs`
- `Kriegsspiel.Console/Commands/JournalRenderer.cs`
- `Kriegsspiel.Console/Commands/SituationCommand.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-82-r1.md` (этот процессный артефакт, отдельный коммит)

Все три продуктовых файла входят в `Владеет файлами` T-82. Вне ownership (`GameLoop.cs`, `MapRenderer.cs`, `MapCommand.cs`, `OrderBuilder.cs`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `*.slnx`/`*.csproj`) не тронуто. Новых типов/проектов нет.

## Проверки (команды → результаты, refs)

Worktree `/tmp/opencode/ks-implementer-T-82-r1`, ветка `task/T-82-enemy-report-filtering@2c8c867` (+ handoff-коммит):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Failed: 0, Passed: 287, Skipped: 0, Total: 287**.
- **TTY `fs028_ai_doctrine` ×2** (`script -qec "stty cols 140 rows 45; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine"`, fixture `Kriegsspiel.Console/Fixtures/fs028_ai.stdin`, логи `/tmp/opencode/fs028-t82-a.log`, `/tmp/opencode/fs028-t82-b.log`):
  - оба прогона: `COMMAND_EXIT_CODE="0"`, финал `Сценарий завершён.`;
  - grep по логам (`2-й батальон противника`, `разъезд противника`, `R0000`, `R_REC`, `R1_INF`, `R2_INF`, `R01`, `R02`, `Курьер R`, `Потеря курьера`) → **0 совпадений** в обоих прогонах;
  - compact-журнал staff panel на 06:30/07:00: `ЖУРНАЛ (последние 0 из 0)`, `Нет записей` — Red-события скрыты (до фильтра T-81 показывал `последние 5 из 34` и `5 из 67` с Red-донесениями/логистикой/перемещениями);
  - Blue-логистика видна: таблица «Курьёры и очередь» показывает `B01`/`B02`/`B03`;
  - `ОБСТАНОВКА` (06:00) и `КАРТА` не содержат Red-донесений/logistics; `state.Knowledge` — единственный источник обстановки.
- **Constraint/pathspec (PI-025):**
  - `git diff --unified=0 fcf7a49...2c8c867 -- '*.cs'` — **нет** новых объявлений `class|record|struct|interface|enum` (только тела/приватные методы);
  - `git diff --name-only fcf7a49...2c8c867 -- '*.slnx' '*.csproj'` — **пусто**;
  - `git diff --name-only fcf7a49...2c8c867 -- Kriegsspiel.Console/Startup/GameLoop.cs Kriegsspiel.Console/Commands/MapRenderer.cs Kriegsspiel.Console/Orders/OrderBuilder.cs Kriegsspiel.Core AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` — **пусто**.
- **Атрибуция:** коммит `2c8c867` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; handoff-коммит — та же identity. Коммитов в чужие ветки/`main`/ветку волны нет.

## Статус

`ready_for_verifier`. Замечаний предыдущего раунда нет (r1). Merge в `wave/14-fs028-ai-doctrine` — `verifier`.

## Заметки / TD

- Новых `TD-*` нет: всё в scope `T-82`. TD-005 (`ResolveContact`) не расширялся; TD-007/TD-010 не затрагивались (UI/RNG-порядок не меняется — фильтрация только на этапе рендера `EventLog`/`DeliveredReports`, не в модели).
- Расширение фильтра на `UnitMoved`/`UnitArrived` (скрытие Red-перемещений) сделано осознанно: это скрытая истина, которую показывал compact-журнал; поведение Blue не меняется, ownership — тот же `JournalRenderer.cs`.

## Процесс (трение)

- **Низкое.** Карточка перечисляет `ReportRenderer`/`JournalRenderer`/`SituationCommand`; полностью закрыть «остаточную утечку Red в compact-журнале» без скрытия Red-`UnitMoved`/`UnitArrived` нельзя (они тоже протекали в staff panel). Сделано в ownership без правок Core/MapRenderer; отражено в «Что сделано» п.2.
- **Низкое.** Проверка «нет новых типов» выполнена через `git diff --unified=0 … -- '*.cs'` (pathspec), а не несфильтрованным diff; grep-ы по логам — через файловый поиск, без перебора репозитория.
