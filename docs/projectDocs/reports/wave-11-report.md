# Отчёт волны Wave 11 — FS-027: штабной экран (staff screen)

- **Дата:** 2026-12-08
- **Ветка волны / target:** `wave/11-fs027-staff-screen@c27bb5a3930ba7d30a1bbc81fc2e5da1aae8ef33` (база волны `master@a9f58e30ea8fd30bb6d2d334c5326573bfb6447c`)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r13 — карта волн `:1141`, сценарий/критерий Wave 11 `:1184-1199`, карточки `T-76` `:1286-1314` / `T-77` `:1315-1342`, launch-план.
- **Спека:** `docs/gameDocs/featureSpecs/FS-027-staff-map-console.md`; **Gate:** `verifier/fs027-gate-r2@31f5ce2` (`gate_passed`).
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave11-r1`, `verifier/wave11-merge-r1` (от `master@a9f58e3`; merge-коммит `5ef6cce`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave11-merge-r1`.
- **Вердикт волны:** `wave_passed` — все обязательные проверки Wave 11 зелёные; дополнительно устранён артефактный пробел (см. §«Восстановление T-76 отчёта»).

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-76` — штабная панель, компактный журнал, перерисовка | merged per-task | `task/T-76-staff-panel@254eaec` → `wave@cea73a9` | verified | `task-T-76-staff-panel.md` (восстановлен из `verifier/T-76-r1@7b9741c`, см. ниже) | `GameLoop`/`JournalRenderer`: панель+`RenderCompact` перед каждым меню, warnings, перерисовка, подсказка `Полный вид: КАРТА`. |
| `T-77` — fallback, компактный режим, масштабирование (секторы/видовое окно) | merged per-task | `task/T-77-map-compact@5850127` → `wave@541e6fc` | verified | `task-T-77-map-compact.md` | `MapRenderer`: видовое окно 9×12 + `Сектор r/c`, компакт-режим <100×<30; `fs027_scale_narrow.stdin`. |

## Параллелизм и ownership

- G1=`T-76`,`T-77` — параллельно (нет пересечения ownership). `T-76`: `Console/Startup/GameLoop.cs`, `Console/Commands/JournalRenderer.cs`. `T-77`: `Console/Commands/MapRenderer.cs`, `Console/Fixtures/fs027_scale_narrow.stdin`. Пересечений нет; `MapCommand.cs` **не изменён** (интеграция панели/сетки через `MapRenderer`, который вызывается `MapCommand`); `OrderBuilder.cs`/persistence/engine не тронуты.
- Атрибуция §8: `a9f58e3..wave` — `implementer` (`254eaec`, `5850127` + handoffs), `verifier` (merge/report-коммиты `cea73a9`, `541e6fc`, `c27bb5a`). Коммитов в `master`/чужие ветки из волны нет (`master`=`a9f58e3`).

## Post-merge проверки по задачам (в контексте ветки волны)

- `T-76`/`T-77` merged `--no-ff` (`cea73a9`, `541e6fc`); post-merge сборка/тесты зелёные (`221/221`). `T-77` report-коммит `c27bb5a` — на ветке волны.

## Wave-проверка (по сценарию architect r13; worktree `/tmp/opencode/ks-verifier-wave11-r1`, содержимое == `wave@c27bb5a`)

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 221, Skipped: 0, Total: 221** |
| 3 | Нет новых объявлений типов (PI-025) | `git diff a9f58e3..HEAD -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | **пусто (exit 1)** |
| 4 | `AGENTS.md`/`rules.md` не изменены | `git diff a9f58e3..HEAD --name-only -- AGENTS.md docs/gameDocs/rules.md` | **пусто (exit 0)** |
| 5 | `test_01.json`/config/проекты не изменены | `git diff … --name-only -- Content/scenarios/test_01.json Content/friction.json Content/reports.json '*.slnx' '*.csproj'` | **пусто (exit 0)** |
| 6 | `OrderBuilder.cs` не изменён | `git diff a9f58e3..HEAD --name-only -- …/OrderBuilder.cs` | **пусто (exit 0)** |
| 7 | `MapCommand` не изменён / action arrays | `git diff a9f58e3..HEAD -- MapCommand.cs`; grep `OverviewActions\|DetailActions` | пусто; arrays не изменены |
| 8 | `test_01.stdin`/`crossing_01.stdin` не изменены | `git diff … --name-only -- Fixtures/{test_01,crossing_01}.stdin` | **пусто (exit 0)** |
| 9 | TTY `test_01` (fallback) | `timeout 150 script -qec "dotnet run --no-build … -- --Scenario test_01" … < test_01.stdin` | **EXIT=0**, `Сценарий завершён.`; `ШТАБНАЯ КАРТА`×8, `Раскладка не задана`×8, `Полный вид`×8, компактный журнал, все 9 пунктов меню; панель на `06:00`/`06:30`/`07:00` (3 разных времени, перерисовка после двух `ВРЕМЯ`); `Сохранение загружено.` присутствует |
| 10 | TTY `crossing_01` (layout, panel before menu) | `stty cols 160 rows 50; … -- --Scenario crossing_01` + `crossing_01.stdin` | **EXIT=0**; `ШТАБНАЯ КАРТА`/`ЛЕГЕНДА`, сетка `A │`/`B │`, `B4`; hidden truth `3-й батальон` — **0** |
| 11 | TTY `fs027_staff_map_partial` (регрессия B3) | `… -- --Scenario fs027_staff_map_partial … < fs027_unplaced.stdin` | **EXIT=0**; `Не размещено на карте`×4, `P4`×12 |
| 12 | Wide scale TTY (30 зон, секторы) | `stty cols 200 rows 50; … -- --Scenario fs027_staff_map_30 … < fs027_scale_narrow.stdin` | **EXIT=0**; `Зон: 30`×2; `Сектор 1/2`+`Сектор 2/2`; строки `A`…`L` (A–I ×3, J–L ×1); **все 30 `zoneId` присутствуют** (missing=0); detail `Z30` (клетка `K10`); ввода координат нет |
| 13 | Narrow scale TTY (compact) | `stty cols 60 rows 24; … -- --Scenario fs027_staff_map_30 …` | **EXIT=0**, `Сценарий завершён.`; `Компактный режим (60x24): сетка скрыта, полный вид доступен`; сетка не рисуется (A│/K│ = 0), `КАРТА ЗНАНИЯ` таблица работает; detail `Z30` (`K10`) по `zoneId`; исключений нет |
| 14 | Детерминизм панели/легенды | два прогона `crossing_01` (нормализация ANSI/`Script`) | **IDENTICAL** (непустые строки) |
| 15 | B5: ввод координат отсутствует | grep по логам scale (`ввод координат`/`координата`) | **0**; detail по `zoneId` `Z30` |

**Все обязательные проверки Wave 11 — PASS.** Диф волны (`a9f58e3..wave`): `Console/Startup/GameLoop.cs`, `Console/Commands/JournalRenderer.cs`, `Console/Commands/MapRenderer.cs`, `Console/Fixtures/fs027_scale_narrow.stdin`, task-отчёты/handoffs.

## Согласованность T-76 + T-77 + Wave 10 (задача верификатора)

- Дублей типов/контрактов нет: новых `class/record/struct/interface/enum` не добавлено (#3). `T-76` **переиспользует** `MapRenderer.RenderStaffMap`/`JournalRenderer.BuildEntries` (не дублирует рендер); `T-77` **расширяет** тот же `MapRenderer.BuildGridMap` видовым окном/компакт-режимом (один «дом» на сетку). `MapCommand.cs` не изменён — сетка/панель подключаются через `MapRenderer.RenderOverview/RenderDetail` (Wave 10 integration seam сохранён).
- Wave 10 → Wave 11 seam (PI-023): `T-75 RenderStaffMap` → `T-76 GameLoop` (панель перед меню, TTY `crossing_01` #10); `T-75 grid` → `T-77` viewport/compact (TTY scale wide+narrow #12–#13).
- Hidden truth не раскрывается: панель/деталь читают только `state.Knowledge`; `3-й батальон` в логах отсутствует (#10); grid `B4` — нет данных.

## Восстановление T-76 отчёта (артефактный пробел per-task merge)

- `task-T-76-staff-panel.md` был создан per-task verifier'ом в `verifier/T-76-r1@7b9741c`, но этот report-коммит **не попал в ветку волны**: merge `T-76` (`cea73a9`) влил только код-коммит `254eaec` (`7b9741c.parents = cea73a9`, не предок `c27bb5a`). В `wave/11` отчёт отсутствовал.
- Для полноты канонического набора отчётов этот docs-only коммит восстановлен в ветку запуска verifier (`cherry-pick 7b9741c` → `3a9d832`, author `verifier`, `(cherry picked from 7b9741c)`), чтобы `master` получил `task-T-76-staff-panel.md` вместе с волной. Продукт-код не затронут.
- Процессное трение (для `process-master`): per-task verifier закоммитил report **после** merge в ветку волны и не влил report-коммит в `wave`; критерий «отчёт в ветке волны» стоит проверять при per-task merge (precedent: Wave 10 report-коммиты `e60cc04`/`c27bb5a` были в ветке волны корректно).

## Merge ветки волны в основную

- **Подготовлено:** merge `wave/11-fs027-staff-screen@c27bb5a` → `master@a9f58e3` на `verifier/wave11-merge-r1`, merge-коммит **`5ef6ccea127e66892ac88cdaf5cffe7722f6c23a`** (parents `a9f58e3` + `c27bb5a`; author/committer `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`), затем recovery `3a9d832` (T-76 отчёт) и report-коммит.
- `master` на момент проверки = `a9f58e3`; merge чистый, fast-forward возможен (первый родитель = `a9f58e3`).
- **Применение ff к `master`:** см. Status Envelope. Ограничение окружения: primary checkout `master` содержит предсуществующие незакоммиченные правки, пересекающиеся с диффом волны (`Kriegsspiel.Console/Commands/{JournalRenderer,MapRenderer}.cs`, `Kriegsspiel.Console/Startup/GameLoop.cs` и др.); по `process-contract §5.1` primary — read-only (stash/reset запрещены), ff — на чистом `master`-checkout (`git merge --ff-only verifier/wave11-merge-r1`).

## Ретро процесса (вклад process-master, waves10-12-retro-r1)

- **Потерянный task-отчёт (`T-76`):** `task-T-76-staff-panel.md` создан per-task `verifier`'ом (`verifier/T-76-r1@7b9741c`), но report-коммит не попал в ветку волны (merge `cea73a9` влил только код `254eaec`); восстановлен cherry-pick `3a9d832`. Мера — `PI-043` (проверять наличие task-отчёта в wave-tip до wave-merge).
- **UI без unit-тестов:** `T-76`/`T-77` без новых unit-тестов (Console не покрыт `Core.Tests`, новый test-проект запрещён); acceptance — TTY `test_01`/`crossing_01`/`fs027_staff_map_30` wide/narrow + детерминизм. Проверено репро-командами; формализация — `PI-042`.
- **Merge/primary:** `T-76`/`T-77` merged `--no-ff` (`cea73a9`, `541e6fc`); ветка волны занята arch-worktree, ff отложен; primary грязный (`JournalRenderer`/`MapRenderer`/`GameLoop`) — `PI-005`/`PI-041`.
- **Положительное:** seam `T-75→T-76`/`T-75→T-77` подтверждён TTY; hidden truth не раскрыт; 30 `zoneId` не теряются (секторы+unplaced); атрибуция §8 чистая.

## Итоги

- **Build/test:** `0/0`; `221/221`.
- **Панель/журнал/перерисовка (`T-76`):** fallback `Раскладка не задана`, компактный журнал, 3 времени (`06:00/06:30/07:00`), save/load, 9 пунктов меню — подтверждены.
- **Compact/viewport/масштаб (`T-77`):** wide — секторы 1/2→2/2, строки `A`–`L`, все 30 `zoneId`, detail `Z30`; narrow — `Компактный режим (60x24)`, без исключения.
- **Pathspec/negative-list:** нет новых типов/проектов/конфиг-ключей; `AGENTS.md`/`rules.md` не изменены; ownership соблюдён (`MapCommand`/`OrderBuilder` не тронуты).
- **PI-024:** известных нарушений `rules.md` на production-пути нет (hidden truth не раскрыт).
- **Вердикт:** `wave_passed`; merge-коммит `5ef6cce` (ff-цель `master`); `master` финализируется ff на чистой сессии.
