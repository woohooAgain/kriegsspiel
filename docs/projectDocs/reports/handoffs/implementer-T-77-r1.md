# Implementer handoff — T-77 (Wave 11, FS-027)

- **Роль:** implementer
- **Раунд:** 1
- **Target:** `T-77` — fallback, компактный режим и масштабирование (сектора/видовое окно)
- **Ветка волны (MR target):** `wave/11-fs027-staff-screen@cea73a9`
- **Ветка задачи:** `task/T-77-map-compact`
- **Worktree:** `/tmp/opencode/ks-implementer-T-77-r1`
- **База:** `wave/11-fs027-staff-screen@cea73a9` (T-76 влит; план r13, gate r2)
- **Статус:** `ready_for_verifier`
- **Покрывает:** `FS-027` §4 (fallback/узкий терминал), §5 (масштаб ≥30, секторы/видовое окно, ни одна зона не исчезает), §1 (полный вид), §2 (легенда/читаемость); `rules.md §2`/`§6`; PI-025/PI-038. `rules.md`/`AGENTS.md`/`todo.md` не менялись.

## Что сделано (по пунктам карточки)

1. Видовое окно `MapRenderer.BuildGridMap`: максимум 9 строк × 12 столбцов. При раскладке больше окна печатается `Сектор <текущий>/<всего> (строки <A>–<B>, столбцы <01>–<12>)`, рендерятся только строки/столбцы окна. `RenderStaffMap`/`RenderOverview` принимают номер сектора; `MapCommand` передаёт существующий `page`, поэтому штатные `ДАЛЬШЕ`/`НАЗАД ПО СТРАНИЦАМ` листают секторы ( для сценариев без раскладки поведение прежнее — постраничность зон). Зоны вне окна доступны в следующем секторе, зоны без координат — в `Не размещено на карте`.
2. Компактный режим: при `AnsiConsole.Profile.Width < 100` или `Height < 30` `RenderStaffMap` не печатает широкую сетку, выводит `Компактный режим (<W>x<H>): сетка скрыта, полный вид доступен пунктом КАРТА`, сводку (`Зон: N`) и `Не размещено на карте`; исключений нет. Без раскладки сохранён текст `Раскладка не задана — доступен топологический вид (КАРТА)`. Полный вид `КАРТА` (таблица/фильтры/поиск/страницы/сводка) работает.
3. `MapCommand` при раскладке по-прежнему печатает сетку над таблицей через `RenderOverview`; `OverviewActions`/`DetailActions` и их порядок не менялись, таблица/фильтры/поиск/сводка не менялись, выбор клетки — по `zoneId`/названию (`Z30` — `zoneId`, не координата).
4. Создан `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` для TTY `fs027_staff_map_30`: `КАРТА` → `ДАЛЬШЕ` (сектор 2, строки `J`–`L`) → `ДЕТАЛЬ ЗОНЫ` → `ВВЕСТИ ID/НАЗВАНИЕ` → `Z30` → `ВЫХОД` → `ВЫЙТИ` (главное меню).

## Изменённые/созданные файлы (только ownership)

- `Kriegsspiel.Console/Commands/MapRenderer.cs` (M) — видовое окно/секторы, компактный режим, `RowLabel`/`IsCompactTerminal`.
- `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` (A).
- `docs/projectDocs/reports/handoffs/implementer-T-77-r1.md` (A, handoff).

`MapCommand.cs` не изменён: сетка над таблицей и передача номера страницы уже реализованы в `MapRenderer`/`MapCommand`; action arrays и табличное поведение `FS-005` сохранены. Вне ownership ничего не менялось.

## Проверки (команды → результат, refs на логи)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
- `dotnet test Kriegsspiel.slnx` → 221/221 passed, 0 failed.
- Wide TTY (эквивалент команды карточки; `timeout` заменён таймаутом инструмента):
  `script -qec "stty cols 200 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-t77-scale.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin`
  → exit 0, `Сценарий завершён.`; лог: `Зон: 30`, `Сектор 1/2 (строки A–I...)`, строки `A`…`I`; после `ДАЛЬШЕ` — `Сектор 2/2 (строки J–L...)`, строки `J`/`K`/`L`, `Z28`/`Z30`/`Z29`; detail `Z30` (`КЛЕТКА: K10 — ЗОНА: Z30 — Участок 30`); легенда и `Не размещено на карте: нет`; все 30 `zoneId` присутствуют в сетке секторов.
- Narrow TTY:
  `script -qec "stty cols 60 rows 24; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-t77-scale-narrow.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin`
  → exit 0, `Сценарий завершён.`; `Компактный режим (60x24)`, `Зон: 30`, без исключений; полный вид `КАРТА` достижим (таблица отрисована), detail `Z30` открыт, `ВЫЙТИ`.
- Регрессия fallback `test_01` (без layout): `/tmp/opencode/fs027-t77-test_01.log` → exit 0, `Сценарий завершён.`; `ШТАБНАЯ КАРТА`, `Раскладка не задана`, панель перерисована (06:00 → 06:30 → 07:00).
- Регрессия `crossing_01`: `/tmp/opencode/fs027-t77-crossing.log` → exit 0, `Сценарий завершён.`; сетка `A │ B2 ..[I].`/`B │ B3 ==   .  B4 ♣♣   .`; detail B3/B4; скрытая истина B4 не выводится (`нет данных (нет донесений)`, `3-й батальон`/сила отсутствуют).
- Регрессия `fs027_staff_map_partial` (B3): `/tmp/opencode/fs027-t77-partial.log` → exit 0, `Сценарий завершён.`; `Не размещено на карте: P4 — Позиция 4`, detail `P4` (`КЛЕТКА: не размещено на карте — ЗОНА: P4`), `P1`/`P2`/`P3` в сетке.
- Constraint (база `wave/10-fs027-map-foundation...HEAD`):
  - `git diff wave/10-fs027-map-foundation...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (новых типов нет).
  - `git diff --name-only wave/10-fs027-map-foundation...HEAD -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` → пусто.
  - `git diff --name-only wave/11-fs027-staff-screen...HEAD` → только `Kriegsspiel.Console/Commands/MapRenderer.cs`, `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin`, handoff; `MapCommand.cs`/`OrderBuilder.cs` отсутствуют.

## TD / эскалации

- `TD-*` предложений нет. Расхождений требований/правил не обнаружено; `rules.md` не менялся.

## Процесс (трение)

- Низкое: `timeout` не входит в разрешённый bash-набор роли; TTY-команды карточки выполнены через `script` с таймаутом инструмента (поведение/логи эквивалентны).
- Низкое: `MapCommand.cs` не потребовал правок — номер страницы уже передаётся в `RenderOverview`, поэтому сектор вычисляется в `MapRenderer`; карточка владеет файлом, но изменение не обязательно.
