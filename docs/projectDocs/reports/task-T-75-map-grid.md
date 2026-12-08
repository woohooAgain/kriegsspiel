# Отчёт задачи T-75 — сеточный рендер, легенда и деталь клетки (FS-027, Wave 10)

- **T-75:** сетка по `Scenario.StaffMapLayout`, легенда, деталь клетки (B3/B4), «нет данных»/«пусто», `Не размещено на карте`, `zoneId`-only.
- **Волна / ветка волны:** Wave 10 / `wave/10-fs027-map-foundation` (база `master@c8f1b9e`, tip `e60cc04` до merge).
- **Ветка задачи / MR:** `task/T-75-map-grid@2d58a5a` → merge `--no-ff` в волну (merge-коммит `0cb6f54`, родители `e60cc04`+`2d58a5a`); worktree implementer `/tmp/opencode/ks-implementer-T-75-r1`.
- **Worktree/ветка verifier:** `/tmp/opencode/ks-verifier-T-75-r1`, `verifier/T-75-r1`.
- **Раунды:** r1 — handoff `docs/projectDocs/reports/handoffs/implementer-T-75-r1.md` (в ветке задачи).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-75-r1`.

## Выполнено (по пунктам «Что сделать»)

1. `MapRenderer` получил `MapRenderer(ScenarioBundle? bundle)` и сохранён `MapRenderer()`; layout читается только из `Scenario.StaffMapLayout`/`StaffMapRows`/`StaffMapColumns`; существующие `Render`/`RenderOverview`/`RenderDetail`/`RenderUnitSummary`/`BuildPage`/`BuildDetail`/`BuildUnitSummary` сохранены.
2. Добавлены (без новых типов) `RenderStaffMap`/`BuildGridMap`/`BuildLegend`/`BuildUnplacedZones`/`RenderCellDetail`/`BuildCellDetail`; `RenderStaffMap` печатает `ШТАБНАЯ КАРТА: <scenario> (ХОД <turn> | HH:MM)`, сетку, `ЛЕГЕНДА:`, `Не размещено на карте`.
3. Глифы: местность `..`/`♣♣`/`⌂⌂`/`~~`/`==`; свои `[I]`/`[A]`/`[R]`/`[*]`; знание `?`(занято)/`!`(устарело `>30` мин)/`.`(нет данных)/`·`(пусто). Легенда расшифровывает все глифы (символ+текст).
4. Знание о противнике — только из `state.Knowledge`; `state.Units` читается лишь для `Faction.Blue`. Скрытая истина (Red/сила) не читается/не выводится.
5. `RenderOverview` при непустой раскладке печатает панель+`Не размещено` над таблицей `FS-005` (таблица/фильтры/поиск/страницы/сводка сохранены); `RenderDetail` печатает `КАРТА — ДЕТАЛЬ КЛЕТКИ` + существующую деталь; `SelectZone`/ручной ввод — только `zoneId`/название (B5); `MapCommand.cs` не изменён.
6. `fs027_map_grid.stdin` (`crossing_01`, detail B3→B4, финал `ВЫЙТИ`) и `fs027_unplaced.stdin` (`fs027_staff_map_partial`, unplaced `P4`, detail `P4`, `ВЫЙТИ`).

## Изменённые/созданные файлы (только ownership)

- `Kriegsspiel.Console/Commands/MapRenderer.cs` (M)
- `Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` (A)
- `Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` (A)
- `docs/projectDocs/reports/handoffs/implementer-T-75-r1.md` (A, handoff)

`MapCommand.cs` — без изменений (owned, поведение через `MapRenderer`). Вне ownership ничего не менялось.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-75-r1` (merged state `0cb6f54`):

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
- `dotnet test Kriegsspiel.slnx --no-build` → 221/221 passed, 0 failed.
- TTY `crossing_01`: `timeout 150 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t75-verify-crossing.log < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` → EXIT=0, `Сценарий завершён.`.
  - Лог: `ШТАБНАЯ КАРТА: Переправа у Мельницы (ХОД 0 | 06:00)`, строки `01`/`02`, `A │ B2 ..[I].`, `B │ B3 ==   .  B4 ♣♣   .`; легенда `.. Поле`/`♣♣ Лес`/`== Мост/переправа`/`[I] Пехота`/`? Занято`/`! Устаревшее`/`. Нет данных`; `Не размещено на карте: нет`.
  - Деталь B3 (`КЛЕТКА: B1 — ЗОНА: B3 — Мост у Мельницы`): `Местность:`, `Оборона/наблюдение: 2/2`, `Соседи:`, `Свои: нет`, `Знание: нет данных`; существующая деталь (`ЗОНА: B3`, `ТОПОЛОГИЯ`/`ПРОТИВНИК`) сохранена.
  - **Hidden truth (B4):** grid B4 — `.`; деталь B4 (`КЛЕТКА: B2 — ЗОНА: B4`) `Знание: нет данных (нет донесений)`, `ПРОТИВНИК: нет донесений о занятии`; `grep -naE '3-й батальон|батальон|сила|численность|ENEMY|Red'` по нормализованному логу — пусто; `занято` встречается только как агрегат `занято: 0` и легенда `? Занято`.
- TTY `fs027_staff_map_partial`: `timeout 150 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial" /tmp/opencode/fs027-t75-verify-partial.log < Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` → EXIT=0, `Сценарий завершён.`; лог содержит `A │ P1 ..[I].  P2 ♣♣   .`, `B │ P3 ..   .`, `Не размещено на карте: P4 — Позиция 4`, detail `P4` (`КЛЕТКА: не размещено на карте — ЗОНА: P4`), `P1`/`P2`/`P3` в сетке + `P4` в списке неразмещённых.
- Детерминизм: повторный `crossing_01` (`/tmp/opencode/fs027-t75-verify-crossing2.log`) после удаления строк обёртки `script` — `diff` нормализованных логов пуст (panel/legend/detail идентичны).
- Constraint (pathspec, база `c8f1b9e...HEAD`):
  - `git diff c8f1b9e...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (новых типов нет).
  - `git diff --name-only c8f1b9e...HEAD -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` → пусто.
  - `git diff --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core/Domain/**' 'Kriegsspiel.Core/Persistence/*' 'Kriegsspiel.Console/Persistence/*'` → пусто.
  - `git diff --diff-filter=A --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core.Tests/*.cs'` → пусто.
  - `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` → пусто.
- `MapCommand` arrays (`OverviewActions`/`DetailActions`) — `MapCommand.cs` не в diff (не изменён).

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 закрыта handoff.
- **Ownership:** соблюдён — только `MapRenderer.cs` + 2 fixture + handoff; `MapCommand.cs` owned и не изменён. Запретные файлы (`Core/**`, `Core.Tests/**`, `Content/**`, `OrderBuilder`, `AGENTS.md`, `rules.md`, `todo.md`) не тронуты.
- **Merge в ветку волны:** выполнен `--no-ff`, merge-коммит `0cb6f54` (родители `e60cc04`+`2d58a5a`); атрибуция — author/committer `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier`.
- **Post-merge сборка/старт:** build 0/0, test 221/221 на merged state; TTY `crossing_01`/`fs027_staff_map_partial` exit 0.

## Процесс (трение)

- Низкое: выполнение merge/`--amend` в собственном worktree; первичный merge-коммит получил глобальную identity, исправлен `--reset-author` в `verifier@kriegsspiel.local` (до merge в волну/публикации), trailer `Made-by-Agent: verifier` сохранён.
- Низкое: ветка волны была занята в `/tmp/opencode/ks-wave10-fs027-map-foundation`; ff волны выполнен в этой рабочей копии ветки волны (clean) без переписывания истории.

## Заметки / tech-debt

- Новых `TD-*` нет. Расхождений с `rules.md §5/§6` не выявлено; `rules.md`/`AGENTS.md` не менялись.
