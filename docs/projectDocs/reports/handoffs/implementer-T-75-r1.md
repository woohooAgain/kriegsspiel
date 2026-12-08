# Implementer handoff — T-75 (Wave 10, FS-027)

- **Роль:** implementer
- **Раунд:** 1
- **Target:** `T-75` — сеточный рендер, легенда и деталь клетки в `MapRenderer`/`MapCommand`
- **Ветка волны (MR target):** `wave/10-fs027-map-foundation@e60cc04`
- **Ветка задачи / MR source:** `task/T-75-map-grid` (см. commit в конце)
- **Worktree:** `/tmp/opencode/ks-implementer-T-75-r1`
- **База:** создана от `wave/10-fs027-map-foundation@e60cc04` (T-74 влит); план — `todo.md` r13, gate r2.
- **Статус:** `ready_for_verifier`
- **Покрывает:** `FS-027` §2/§3/§4/§6; `rules.md §5` (приказы по `zoneId`), `§6` (только знание); PI-024/PI-025/PI-038. `rules.md`/`AGENTS.md`/`todo.md` не менялись.

## Что сделано (по пунктам карточки)

1. `MapRenderer` получил конструктор `MapRenderer(ScenarioBundle? bundle)` (и сохранён `new MapRenderer()`); layout/размеры читаются только из `Scenario.StaffMapLayout`/`StaffMapRows`/`StaffMapColumns`. Существующие `Render`/`RenderOverview`/`RenderDetail`/`RenderUnitSummary`/`BuildPage`/`BuildDetail`/`BuildUnitSummary` сохранены.
2. Добавлены методы без новых типов: `RenderStaffMap(GameState)`, `BuildGridMap(GameState)`, `BuildLegend()`, `BuildUnplacedZones(GameState)`, `RenderCellDetail(GameState, string zoneId)` (+ `BuildCellDetail`). `RenderStaffMap` печатает `ШТАБНАЯ КАРТА: <scenario> (ХОД <turn> | HH:MM)`, сетку, `ЛЕГЕНДА:`, глифы и `Не размещено на карте`.
3. Глифы: местность `..`/`♣♣`/`⌂⌂`/`~~`/`==`; свои `[I]`/`[A]`/`[R]`/`[*]`; знание `?` (занято по донесению), `!` (устарело: `Clock.Now - DeliveryMinute > 30`), `.` (нет данных), `·` (пусто по донесению). В ячейке — `zoneId`, глиф местности, маркер своих, маркер знания. Легенда — «символ + текст» для каждого глифа.
4. Знание о противнике берётся только из `state.Knowledge` (`Presence`/`ReportedFaction`/`ReportedOwner`/`Confidence`/`EventMinute`/`DeliveryMinute`); `state.Units` читается только для своих (`Faction.Blue`). Скрытая истина (Red-юнит/сила) не читается.
5. `RenderOverview` при непустой раскладке печатает сеточную панель + `Не размещено на карте` над существующей таблицей `FS-005` (таблица/фильтры/поиск/страницы/сводка сохранены). `RenderDetail` при раскладке печатает панель `КАРТА — ДЕТАЛЬ КЛЕТКИ` (местность, оборона/наблюдение, объекты, `Соседи:` с типом/временем, `Свои:`, `Знание:`) + существующую деталь. `SelectZone`/ручной ввод — только `zoneId`/название; координатного ввода нет (B5). Массивы `OverviewActions`/`DetailActions` не менялись; `MapCommand.cs` не изменён (поведение реализовано в рендерере, ownership соблюдён).
6. Fixtures (новые, бинарные keystrokes):
   - `fs027_map_grid.stdin` (`crossing_01`): `КАРТА` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `B3` → `К ОБЗОРУ` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `B4` → `К ОБЗОРУ` → `ВЫХОД` → `ВЫЙТИ`.
   - `fs027_unplaced.stdin` (`fs027_staff_map_partial`): `КАРТА` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `P4` → `К ОБЗОРУ` → `ВЫХОД` → `ВЫЙТИ`.
7. Поведение без раскладки (`test_01`) не ломается: `RenderStaffMap` печатает `Раскладка не задана — доступен топологический вид (КАРТА)`; `RenderOverview`/`RenderDetail` в этом режиме работают как раньше.

## Изменённые/созданные файлы (ownership)

- `Kriegsspiel.Console/Commands/MapRenderer.cs` (M)
- `Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` (A)
- `Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` (A)
- `docs/projectDocs/reports/handoffs/implementer-T-75-r1.md` (A, handoff)

`Kriegsspiel.Console/Commands/MapCommand.cs` — без изменений (ownership, поведение через `MapRenderer`). Файлы вне ownership не трогались.

## Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 warnings, 0 errors.
- `dotnet test Kriegsspiel.slnx --no-build` → 221/221 passed, 0 failed.
- TTY `crossing_01` (в task-worktree): `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t75-crossing.log < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` → exit 0, `Сценарий завершён.`; fixture открывает detail B3 и B4, завершается `ВЫЙТИ`.
- TTY `fs027_staff_map_partial`: аналогичная команда с `--Scenario fs027_staff_map_partial` и `fs027_unplaced.stdin` → `/tmp/opencode/fs027-t75-partial.log`, exit 0, `Сценарий завершён.`, `Не размещено на карте: P4 — Позиция 4`, detail `P4`.
- Повторный `crossing_01` → `/tmp/opencode/fs027-t75-crossing-2.log`; `git diff --no-index` показывает только 2 строки `script` (started/done timestamps), строки панели/легенды идентичны.
- `git diff c8f1b9e...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (exit 1; новых типов нет).
- `git diff --name-only c8f1b9e...HEAD -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` → пусто.
- `git diff --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core/Domain/**' 'Kriegsspiel.Core/Persistence/*' 'Kriegsspiel.Console/Persistence/*'` → пусто.
- `git diff --diff-filter=A --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core.Tests/*.cs'` → пусто (новых тестовых классов нет).
- `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` → пусто (exit 1).

## Утверждения (machine-checkable, по логам)

- `crossing_01` лог содержит `ШТАБНАЯ КАРТА`, `01`, `A │`, `B │`, `B2`/`B3`/`B4`, `ЛЕГЕНДА`, `.. Поле`, `♣♣ Лес`, `== Мост/переправа`, `[I] Пехота`, `? Занято`, `! Устаревшее`, `. Нет данных`; сетка: `A │ B2 ..[I].`, `B │ B3 ==   .  B4 ♣♣   .`.
- Деталь B3: `КЛЕТКА: B1 — ЗОНА: B3 — Мост у Мельницы`, `Местность:`, `Оборона/наблюдение: 2/2`, `Соседи:`, `Свои: нет`, `Знание:`; существующая деталь (`ЗОНА: B3 — Мост у Мельницы`, `ТОПОЛОГИЯ`, `ПРОТИВНИК`) сохранена.
- Hidden truth (detail B4): grid B4 — `.`; detail B4 содержит `нет данных (нет донесений)` и `нет донесений о занятии`; grep по логу `3-й батальон|сила|ENEMY_3BN` — пусто. `занято` встречается только в агрегате `занято: 0` и легенде `? Занято`, не как факт о B4.
- `fs027_staff_map_partial`: `Не размещено на карте: P4 — Позиция 4`, grid содержит `P1`/`P2`/`P3` (P4 отсутствует в сетке как unplaced), detail P4 открывается, exit 0.
- B5: ввод координат отсутствует; `B3`/`B4`/`P4` разрешены как `zoneId` через ручной ввод; в коде нет `TryResolveCoordinate`.
- Детерминизм: два прогона `crossing_01` с одним seed дают идентичные строки панели/легенды (различаются только timestamps обёртки `script`).

## TD / эскалации

- `TD-*` предложений нет. Расхождений требований/правил не обнаружено; `rules.md` не менялся.

## Процесс (трение)

- Низкое: gate r2 физически лежит не на ветке волны, а на `verifier/fs027-gate-r2@31f5ce2`; прочитан по этому ref (как в T-74 handoff).
- Низкое: инструмент `write` не передаёт управляющие символы как байты (`\u001b` остаётся текстом), поэтому бинарные `.stdin` fixtures созданы через разрешённый `script -qec "printf ... > <fixture>"`; содержимое проверено `grep -E '\x1B\[B'` и TTY-прогонами.
- Низкое: `master@c8f1b9e` — label, не git-ревизия; для проверок использован `c8f1b9e...HEAD`.
