# Отчёт задачи T-77 — fallback, компактный режим и масштабирование (FS-027, Wave 11)

- **T-77:** видовое окно сетки 9×12 и секторы, компактный режим (<100×<30), fallback табличного вида, fixture `fs027_scale_narrow.stdin` (`docs/projectDocs/todo.md` r13, `:1315-1341`).
- **Волна / ветка волны:** Wave 11 / `wave/11-fs027-staff-screen@cea73a9` (план r13, gate r2).
- **Ветка задачи / MR:** `task/T-77-map-compact@5850127` (код `5850127`), handoff `docs/projectDocs/reports/handoffs/implementer-T-77-r1.md` (в task-ветке).
- **Раунды:** r1 — handoff `implementer-T-77-r1.md`, без замечаний.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-77-r1` (база `wave/11-fs027-staff-screen@cea73a9`).

## Выполнено (по пунктам «Что сделать»)

1. Видовое окно `MapRenderer.BuildGridMap`: константы `ViewportRows=9`, `ViewportColumns=12`; при `totalSectors>1` печатается `Сектор <i>/<n> (строки <A>–<B>, столбцы <01>–<12>)`, рендерятся только строки/столбцы сектора (`rowStart/rowEnd/columnStart/columnEnd`); `RenderStaffMap(state, sector=0)` и `RenderOverview` передают туда существующий `page`, поэтому штатные `ДАЛЬШЕ`/`НАЗАД ПО СТРАНИЦАМ` листают секторы. Для сценариев без раскладки `RenderStaffMap` возвращает прежний текст `Раскладка не задана` (постраничность зон не меняется); зоны вне окна доступны в следующем секторе, зоны без координат — в `Не размещено на карте`.
2. Компактный режим: `IsCompactTerminal()` при `AnsiConsole.Profile.Width < 100 || Height < 30`; `RenderStaffMap` печатает `Компактный режим (<W>x<H>): сетка скрыта, полный вид доступен пунктом КАРТА`, сводку (`Зон: N`) и `Не размещено`, без широкой сетки и без исключения. Полный `КАРТА` (таблица/фильтры/поиск/страницы/сводка) работает.
3. `MapCommand.cs` не изменён: `OverviewActions`/`DetailActions` и их порядок, таблица/фильтры/поиск/сводка сохранены; выбор клетки — по `zoneId`/названию (`Z30`), координатного ввода нет (B5).
4. Создан `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` для `fs027_staff_map_30`: `КАРТА` → `ДАЛЬШЕ` (сектор 2, строки `J`–`L`) → `ДЕТАЛЬ ЗОНЫ` → `ВВЕСТИ ID/НАЗВАНИЕ` → `Z30` → `ВЫХОД` → `ВЫЙТИ`; последовательность зафиксирована в handoff.

## Изменённые/созданные файлы (только ownership)

`git diff --name-status cea73a9...HEAD`:

- `Kriegsspiel.Console/Commands/MapRenderer.cs` (M) — viewport/секторы, компактный режим, `RowLabel`/`IsCompactTerminal`.
- `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` (A).
- `docs/projectDocs/reports/handoffs/implementer-T-77-r1.md` (A, handoff).

`MapCommand.cs` — не изменён (owned, поведение через `MapRenderer`). Навигация по секторам использует существующий `page` (не новая механика) и не дублирует T-75: изменения аддитивны к grid/legend/detail T-75. Вне ownership ничего не изменено.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-77-r1`, дерево merge-коммита `541e6fc` (= `wave/11-fs027-staff-screen@cea73a9` + `task/T-77-map-compact@5850127`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **`Failed: 0, Passed: 221, Skipped: 0, Total: 221`**. Новых unit-тестов нет обоснованно: `Kriegsspiel.Core.Tests.csproj` ссылается только на `Kriegsspiel.Core`; проверяемый код — `MapRenderer` в `Kriegsspiel.Console`, тест-проекта Console нет; плановая проверка T-77 — TTY-сценарии (аналогично T-75); тест-проекты не создавались (negative-list).
- **Wide TTY** (`stty cols 200 rows 50`, fixture `fs027_scale_narrow.stdin`), лог `/tmp/opencode/fs027-t77-verify-scale.log`: EXIT=0, `Сценарий завершён.`; `Зон: 30`; `Сектор 1/2 (строки A–I, столбцы 01–12)`, строки `A`…`I`; после `ДАЛЬШЕ` — `Сектор 2/2 (строки J–L, столбцы 01–12)`, строки `J`/`K`/`L`, `Z28`/`Z30`/`Z29`; деталь `Z30`: `КЛЕТКА: K10 — ЗОНА: Z30 — Участок 30`; `Не размещено на карте: нет`; все `Z1`…`Z30` встречаются в секторах; завершение `ВЫЙТИ`.
- **Narrow TTY** (`stty cols 60 rows 24`), лог `/tmp/opencode/fs027-t77-verify-scale-narrow.log`: EXIT=0, `Сценарий завершён.`; `Компактный режим (60x24)`, `Зон: 30`, `Не размещено на карте: нет`; без исключения; полный вид `КАРТА` (таблица) отрисован, деталь `Z30` открыта, `ВЫЙТИ`.
- **Регрессия fallback `test_01`** (без layout), лог `/tmp/opencode/fs027-t77-verify-test_01.log`: EXIT=0, `Сценарий завершён.`; `ШТАБНАЯ КАРТА`, `Раскладка не задана — доступен топологический вид (КАРТА)`, перерисовка после `ВРЕМЯ` (06:00 → 06:30 → 07:00).
- **Регрессия `crossing_01`**, лог `/tmp/opencode/fs027-t77-verify-crossing.log`: EXIT=0, `Сценарий завершён.`; сетка `A │ B2 ..[I].` / `B │ B3 ==   .  B4 ♣♣   .` (без сектора, layout 2×2 в окне); деталь B3/B4 сохранена.
  - **Hidden truth:** `grep -anE '3-й батальон|батальон|сила|численность|ENEMY|Red'` по логу — пусто; деталь B4 — `КЛЕТКА: B2 — ЗОНА: B4`, `нет данных (нет донесений)`, `ПРОТИВНИК: нет донесений о занятии`; скрытая истина не выводится.
- **Регрессия `fs027_staff_map_partial`**, лог `/tmp/opencode/fs027-t77-verify-partial.log`: EXIT=0, `Сценарий завершён.`; `A │ P1 ..[I].  P2 ♣♣   .`, `B │ P3 ..   .`, `Не размещено на карте: P4 — Позиция 4`; деталь `P4`: `КЛЕТКА: не размещено на карте — ЗОНА: P4`.
- **Детерминизм:** повторный wide-прогон `/tmp/opencode/fs027-t77-verify-scale2.log`; `diff` отличается только строками wrapper `script` (`Script started/done` с разным временем), содержимое панели/секторов/таблицы идентично.
- **Constraint (pathspec, база `cea73a9...HEAD`):**
  - `git diff --unified=0 ... -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (новых типов нет).
  - `git diff --name-only cea73a9...HEAD -- AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md Content/scenarios/test_01.json Kriegsspiel.Console/Commands/MapCommand.cs Kriegsspiel.Console/Commands/OrderBuilder.cs '*.slnx' '*.csproj' 'Kriegsspiel.Core/**' 'Kriegsspiel.Core.Tests/**'` → пусто.
  - `git diff --name-only cea73a9...HEAD` → только `MapRenderer.cs`, `fs027_scale_narrow.stdin`, handoff.
- **Атрибуция:** `5850127` — author/committer `implementer@kriegsspiel.local`, trailer `Made-by-Agent: implementer`; merge-коммит `541e6fc` — `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`; коммитов в чужие ветки нет.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует.
- **Ownership:** соблюдён — `MapRenderer.cs` + `fs027_scale_narrow.stdin` + handoff; `MapCommand.cs` owned и не изменён; `Startup/**`, `JournalRenderer.cs`, `OrderBuilder.cs`, `Core/**`, `Core.Tests/**`, `Content/**`, `AGENTS.md`, `rules.md`, `todo.md` не тронуты.
- **Merge в ветку волны:** выполнен `--no-ff`: merge-коммит `541e6fc` (родители `cea73a9` + `5850127`) на `verifier/T-77-r1`; атрибуция — `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier`.
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0, test 221/221, TTY scale wide/narrow + regressions `test_01`/`crossing_01`/partial — exit 0, `Сценарий завершён.`.

## Процесс (трение)

- Низкое: `timeout` вне разрешённого bash-набора implementer — выполнение через `script` с таймаутом инструмента эквивалентно карточке (тот же эффект/логи).
- Низкое: `MapCommand.cs` не потребовал правок — номер страницы уже передавался в `RenderOverview`, сектор вычисляется в `MapRenderer`; файл owned, но изменение не обязательно.
- Низкое: ветка волны занята worktree `/tmp/opencode/ks-wave11-fs027-staff-screen` (clean, `@cea73a9`) — merge выполнен на `verifier/T-77-r1` с последующим ff ветки волны.

## Заметки / tech-debt

- Новых `TD-*` нет. Расхождений с `rules.md §2/§6` не выявлено; `rules.md`/`AGENTS.md` не менялись.
