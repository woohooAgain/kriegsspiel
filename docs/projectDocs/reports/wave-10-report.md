# Отчёт волны Wave 10 — FS-027: сеточная карта (foundation)

- **Дата:** 2026-12-08
- **Ветка волны / target:** `wave/10-fs027-map-foundation@5a701a5c44eb2444fa0dbd7ee0b548ef57400f26` (база волны `master@c8f1b9ec53946562767f584102a9489948485d7e`)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r13 — карта волн `:1140`, сценарий/критерий Wave 10 `:1163-1182`, карточки `T-74`/`T-75` `:1210-1285`, launch-план.
- **Спека:** `docs/gameDocs/featureSpecs/FS-027-staff-map-console.md` (`ready_for_decomposition`).
- **Gate:** `verifier/fs027-gate-r2@31f5ce2` (`gate_passed`, B1–B5 closed); предыдущий gate r1 — `verifier/fs027-gate-r1`.
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave10-r1`, `verifier/wave10-merge-r1` (от `master@c8f1b9e`; merge-коммит `b2fbfdb`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave10-merge-r1`.
- **Вердикт волны:** `wave_passed` — все обязательные проверки Wave 10 зелёные.

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-74` — presentation-layout contract, validation, контент раскладки | merged per-task | `task/T-74-map-layout@7dfa79f` → `wave@ad4ffc9` | verified | `task-T-74-map-layout.md` | `Scenario.StaffMapLayout`/`StaffMapRows`/`StaffMapColumns`, `ScenarioBundle.Warnings`, `ContentLoader` парсинг/fallback; 2 новых сценария. |
| `T-75` — сеточный рендер, легенда, деталь клетки | merged per-task | `task/T-75-map-grid@2d58a5a` → `wave@0cb6f54` | verified | `task-T-75-map-grid.md` | `MapRenderer` grid/legend/detail/unplaced; 2 keystroke-fixtures; `MapCommand` не тронут (интеграция через `MapRenderer`). |

## Параллелизм и ownership

- Launch-план G1=`T-74` → G2=`T-75` (последовательно, `T-75` после merge `T-74`; не параллелили).
- `T-74` ownership: `Core/Content/{Scenario,ScenarioBundle,ContentLoader}.cs`, `Core.Tests/ContentLoaderTests.cs`, `Content/scenarios/{crossing_01,fs027_staff_map_30,fs027_staff_map_partial}.json` — в диффе `22f7187` ровно эти файлы. `T-75` ownership: `Console/Commands/MapRenderer.cs`, `Console/Fixtures/{fs027_map_grid,fs027_unplaced}.stdin` (+handoff) — в диффе `a569256` ровно эти файлы. Пересечений нет.
- Атрибуция §8: `c8f1b9e..wave` — `architect` (plan r13/sync), `implementer` (`T-74`/`T-75` код+handoff), `verifier` (merge/report-коммиты). Коммитов в `master`/чужие ветки из волны нет (`master` = `c8f1b9e`).

## Post-merge проверки по задачам (в контексте ветки волны)

- `T-74`/`T-75` merged `--no-ff` в `wave/10-fs027-map-foundation` (`ad4ffc9`, `0cb6f54`); post-merge сборка/тесты зелёные (см. ниже); `T-74` merge-tree `221/221`, `T-75` merge-tree `221/221`.

## Wave-проверка (по сценарию architect r13; worktree `/tmp/opencode/ks-verifier-wave10-r1`, содержимое == `wave@5a701a5`)

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (полные) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 221, Skipped: 0, Total: 221** |
| 3 | `ContentLoaderTests` (фильтр) | `dotnet test … --filter "FullyQualifiedName~ContentLoaderTests"` | **33/33 passed** |
| 4 | Движок/приказы/домен не читают раскладку | `git grep -nE 'StaffMap\|staffMap' -- Kriegsspiel.Core/{Arbitration,Orders,Domain}` | **пусто (exit 1)** |
| 5 | Нет новых объявлений типов (PI-025) | `git diff c8f1b9e..HEAD -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | **пусто (exit 1)** |
| 6 | Запрещённые файлы не изменены | `git diff c8f1b9e..HEAD --name-only -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json` | **пусто (exit 0)** |
| 7 | `AGENTS.md`/`rules.md` не изменены | `git diff c8f1b9e..HEAD --name-only -- AGENTS.md docs/gameDocs/rules.md` | **пусто (exit 0)** |
| 8 | `OrderBuilder.cs` / `MapCommand` action arrays не изменены | `git diff c8f1b9e..HEAD -- OrderBuilder.cs`; `git diff … MapCommand.cs \| grep OverviewActions\|DetailActions` | пусто; arrays не изменены |
| 9 | `T-74` layout-контракт | `ContentLoaderTests.Load_RepositoryScenarios_StaffMapLayout` | `crossing_01`: 3 коорд. `(0,0)(1,0)(1,1)`=B2/B3/B4, rows/cols 2, warnings пуст; `test_01`: `StaffMapLayout==null`, warnings пуст; `fs027_staff_map_30`: `Zones.Count==StaffMapLayout.Count`, 12×12, `Z30=(10,9)=K10`; `fs027_staff_map_partial`: 4 зоны / 3 коорд., `P4` unplaced, warnings пуст |
| 10 | `T-74` негатив/fallback | `ContentLoaderTests` (`DuplicateCoordinate`/`UnknownZone`/`CoordinateOutsideDeclaredGrid`/`Invalid`/`InvalidRowOrColumn`/`DoesNotChangeGameData`) | все зелёные: warning+fallback без `ContentValidationException`; зоны не теряются; игровые данные не меняются |
| 11 | Содержимое сценариев | `crossing_01` staffMap rows2 cols2 B2/B3/B4; partial P1–P3 + P4 unplaced; 30 — 30 зон, `Z30` cell `K10`, objective `HoldZone Z30` | соответствует карточке `T-74` |
| 12 | **Integration seam (PI-023)** `T-74→T-75` | `MapRenderer.RenderOverview/RenderDetail` вызывают `RenderStaffMap`/`RenderCellDetail` при `StaffMapLayout != null`; `MapCommand` делегирует в `MapRenderer` | подтверждено TTY (см. #13–#15) |
| 13 | TTY `crossing_01` (grid/legend/detail B3+B4) | `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build … -- --Scenario crossing_01" … < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` | **EXIT=0**, `Сценарий завершён.`; `ШТАБНАЯ КАРТА`, `ЛЕГЕНДА`, оси `A │`/`B │`, `01`, `B2`/`B3`/`B4`; глифы `.. Поле`,`♣♣ Лес`,`== Мост/переправа`,`[I] Пехота`,`? Занято`,`! Устаревшее`,`. Нет данных`; detail B3 `Мост у Мельницы`/`Соседи:`/`Свои:`/`Знание:` |
| 14 | Hidden truth B4 (§6/PI-024) | detail/grid B4 | `Знание: нет данных (нет донесений)`; `3-й батальон`/`батальон`/`сила` — **0 совпадений** в логе; grid B4 `.`/нет данных. Скрытая истина не раскрыта |
| 15 | TTY `fs027_staff_map_partial` (unplaced) | `… -- --Scenario fs027_staff_map_partial … < Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` | **EXIT=0**; `Не размещено на карте: P4 — Позиция 4`; detail `КЛЕТКА: не размещено на карте — ЗОНА: P4`; `P1`/`P2`/`P3` на сетке |
| 16 | Детерминизм панели/легенды | два прогона `crossing_01` (нормализация ANSI/`Script`-обёртки) | строки панели/легенды (непустые) **идентичны**; различие — только один пустой терминальный ретрай-перевод строки |
| 17 | B5: ввод координат отсутствует | `git grep -nE 'TryResolveCoordinate\|ParseCoordinate' -- Kriegsspiel.Console Kriegsspiel.Core`; `SelectZone` — `zoneId`/название | **пусто**; `B3`/`B4`/`P4` разрешаются как `zoneId` (detail по зоне), координатного ввода нет |
| 18 | Нет новых конфиг-ключей | (см. #6) | `Content/friction.json`/`reports.json` не изменены |

**Все обязательные проверки Wave 10 — PASS.** Непустой diff волны: `Content/scenarios/{crossing_01,fs027_staff_map_30,fs027_staff_map_partial}.json`, `Console/Commands/MapRenderer.cs`, `Console/Fixtures/{fs027_map_grid,fs027_unplaced}.stdin`, `Core/Content/{ContentLoader,Scenario,ScenarioBundle}.cs`, `Core.Tests/ContentLoaderTests.cs`, task-отчёты/handoff, `todo.md` (plan r13 architect).

## Согласованность T-74 + T-75 (задача верификатора)

- Дублирования типов/контрактов нет: раскладка хранится в существующем `Scenario` (`IReadOnlyDictionary<string,(int Row,int Column)>?` + `StaffMapRows/Columns`, `[JsonIgnore]`), предупреждения — в существующем `ScenarioBundle.Warnings`; новых `class/record/struct/interface/enum` не добавлено (#5).
- Fallback `T-74` реально используется `T-75`: `RenderStaffMap` при `StaffMapLayout == null` печатает «Раскладка не задана — доступен топологический вид» и не рисует сетку; `BuildUnplacedZones` при `layout == null` относит все зоны в `Не размещено`; partial-layout (`P4` без координаты) — `Unplaced` список + detail «не размещено на карте» (проверено #9, #15).
- Семантика знания: `BuildGridMap`/`BuildCellDetail` читают только `state.Knowledge` (сторонние units — только Blue «Свои»); скрытая истина Red не выводится (#14).

## Merge ветки волны в основную

- **Подготовлено:** merge `wave/10-fs027-map-foundation@5a701a5` → `master@c8f1b9e` на `verifier/wave10-merge-r1`, merge-коммит **`b2fbfdb6f2bccc64817796935fbf2ad054080aa7`** (parents `c8f1b9e` + `5a701a5`; author/committer `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`), затем report-коммит.
- `master` на момент проверки = `c8f1b9e`; merge чистый, fast-forward возможен (первый родитель = `c8f1b9e`).
- **Применение ff к `master`:** см. Status Envelope. Ограничение окружения: primary checkout `master` содержит предсуществующие незакоммиченные правки, пересекающиеся с диффом волны (`Content/scenarios/crossing_01.json`, `Console/Commands/MapRenderer.cs`, `Core/Content/{ContentLoader,Scenario}.cs`, `Core.Tests/ContentLoaderTests.cs`, `docs/projectDocs/todo.md`); по `process-contract §5.1` primary — read-only (stash/reset запрещены), поэтому ff выполняется на чистом `master`-checkout силами orchestrator (`git merge --ff-only verifier/wave10-merge-r1`).

## Ретро процесса (вклад process-master, waves10-12-retro-r1)

- **Gate r1 `gate_failed` B1–B5 (FS-027):** все пять блокеров — формальные/проверяемости, не продуктовые: TD cross-check (B1, `PI-039`), hidden-truth detail B4 не воспроизводился фикстурой (B2, `PI-024`/`PI-037`), partial-layout/`Не размещено` не machine-checkable (B3, `PI-037`), заголовок/self-check r12 (B4, `PI-036`), `zoneId` vs координата (B5, `PI-028`/`PI-038`). План-фикс r2 + gate r2 `gate_passed`. Меры `PI-036…PI-040` предложены ещё в ретро Wave 8, но не внедрены — цикл, см. `PI-046`.
- **Ownership/verifiability:** `T-74`/`T-75` ownership соблюдён; grid/detail проверены TTY + `ContentLoaderTests`; seam `T-74→T-75` подтверждён production-путём. `T-75` без unit-тестов обоснованно (Console вне `Core.Tests`) — `PI-042`.
- **Merge/primary:** merge `b2fbfdb` подготовлен на `verifier/wave10-merge-r1`; ветка волны checkout'нута в arch-worktree, ff отложен владельцу; primary грязный (5 файлов, включая `crossing_01`/`MapRenderer`/`ContentLoader`/`Scenario`/`todo.md`), ff выполнил пользователь — `PI-005` residual, `PI-041`.
- **Положительное:** gate r2 закоммичен (`verifier/fs027-gate-r2@31f5ce2`); hidden truth не раскрыт; детерминизм панели/легенды подтверждён; ID `T-74`/`T-75` без коллизий (`PI-040`).

## Итоги

- **Build/test:** `0/0`; `221/221`; `ContentLoaderTests` 33/33.
- **Layout-контракт/валидация/fallback (`T-74`):** подтверждены (позитив/негатив/partial/does-not-change-game-data).
- **Сетка/легенда/деталь (`T-75`):** подтверждены; hidden truth B4 не раскрыт; `Не размещено` (P4) exit 0; координатный ввод отсутствует (B5).
- **Pathspec/negative-list:** нет новых типов/проектов/конфиг-ключей; `AGENTS.md`/`rules.md` не изменены; ownership соблюдён.
- **PI-024:** известных нарушений `rules.md` на production-пути не осталось (скрытая истина не раскрыта).
- **Вердикт:** `wave_passed`; merge-коммит `b2fbfdb` (ff-цель `master`); `master` финализируется ff на чистой сессии.
