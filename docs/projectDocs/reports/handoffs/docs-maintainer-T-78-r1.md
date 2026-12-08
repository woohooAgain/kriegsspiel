# Handoff docs-maintainer — T-78 (документация штабной карты FS-027), раунд 1

- **Роль:** docs-maintainer
- **Target:** `T-78` — Документация FS-027 (structure/readme), Wave 12
- **Волна / ветка волны:** Wave 12 `wave/12-fs027-docs` @ `fc78fe6` (база плана `master@fc78fe6`)
- **Ветка задачи / worktree:** `task/T-78-staff-map-docs`; worktree `/tmp/opencode/ks-docs-T-78-r1`; точка ветвления — `fc78fe6`.
- **Коммиты:** docs-изменения — `04a99a6`; handoff — отдельный процессный коммит в этой же ветке.
- **Карточка:** `docs/projectDocs/todo.md` r13 (`T-78`, строки 1343–1368; проверки Wave 12 — строка 1205).
- **Источники фактов:** `FS-027-staff-map-console.md`; отчёты `task-T-74-map-layout.md`, `task-T-75-map-grid.md`, `task-T-76-staff-panel.md`, `task-T-77-map-compact.md`; фактическое дерево (`git ls-files`) и `MapRenderer`/`GameLoop`/`MapCommand`/`JournalRenderer` @ `fc78fe6`.
- **Статус:** `done` (docs-проверки и build/test выполнены; см. «Процессная неоднозначность» про handoff в diff).

## Закрытые замечания / дельта

Раунд 1 — дельты нет.

## Выполнено (по пунктам «Что сделать»)

1. **`structure.md` актуализирован:**
   - `Content/scenarios/`: добавлены `fs027_staff_map_30.json` (30 зон, раскладка 12×12) и `fs027_staff_map_partial.json` (частичная раскладка, `P4` не размещена); `crossing_01.json` помечен как сценарий с раскладкой `staffMap` 2×2, `test_01.json` — без раскладки (fallback);
   - `Kriegsspiel.Console/Fixtures/`: добавлены `fs027_map_grid.stdin`, `fs027_unplaced.stdin`, `fs027_scale_narrow.stdin` с назначением;
   - ответственность: `MapRenderer` — сетка `ШТАБНАЯ КАРТА`/легенда/деталь клетки/`Не размещено на карте`/секторы/компактный fallback; `MapCommand` — полный вид `FS-005` и выбор зоны по `zoneId`; `GameLoop` — штабная панель (сетка, compact-журнал, warnings, перерисовка); `JournalRenderer` — полный и компактный журнал;
   - `ContentLoader`/`Scenario`/`ScenarioBundle` — валидация `extensions.staffMap`, runtime-раскладка `StaffMapLayout`, `Warnings` (ошибка раскладки — warning, не падение);
   - `featureSpecs/` — добавлена `FS-027-staff-map-console.md`; диапазоны отчётов обновлены до волн 0–11 (`T-01…T-77`);
   - примечание: раскладка — presentation-метаданные, движок/pathfinding/валидация игровых данных её не читают; fallback/`Не размещено`/компакт/секторы 9×12.
2. **`readme.md` актуализирован:** запуск `--Scenario fs027_staff_map_30`/`fs027_staff_map_partial` (и существующие `test_01`/`crossing_01`); контент-список; раздел «Штабная карта (FS-027)» — панель перед меню, только знание (`?`/`!`/`.`/`·`), деталь по `zoneId`, presentation-раскладка и fallback без неё, warning-и раскладки, `Не размещено на карте`, секторы/компактный режим; TTY-прогоны через `script` + fixtures (`fs027_map_grid`/`fs027_unplaced`/`fs027_scale_narrow`), ожидаемый результат; краткая структура обновлена.
3. **`instructions.md`:** в конвенцию TTY-прогонов добавлены fixtures штабной карты (`fs027_map_grid`/`fs027_unplaced`/`fs027_scale_narrow`). Других правок не требовалось.

## Изменённые/созданные файлы (ownership T-78)

- `docs/projectDocs/structure.md` (M)
- `readme.md` (M)
- `docs/projectDocs/instructions.md` (M)
- `docs/projectDocs/reports/handoffs/docs-maintainer-T-78-r1.md` (A, процессный артефакт)

Вне ownership не менялись: код/тесты/`Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `docs/projectDocs/tech-debt.md`; новые типы/проекты не создавались.

## Проверки (worktree `/tmp/opencode/ks-docs-T-78-r1`)

| Проверка | Команда | Результат |
|---|---|---|
| Сборка | `dotnet build Kriegsspiel.slnx` | `Build succeeded. 0 Warning(s), 0 Error(s)` |
| Тесты | `dotnet test Kriegsspiel.slnx --no-build` | `Failed: 0, Passed: 221, Skipped: 0, Total: 221` |
| Артефакты упомянуты | `grep -n "fs027_staff_map_30\|fs027_staff_map_partial\|fs027_map_grid.stdin\|fs027_unplaced.stdin\|fs027_scale_narrow.stdin\|ШТАБНАЯ КАРТА" docs/projectDocs/structure.md readme.md` | все 6 токенов присутствуют в обоих файлах (structure: сценарии/fixtures/`MapRenderer`; readme: запуск/раздел/TTY) |
| Diff docs от базы | `git diff wave/12-fs027-docs...HEAD --name-only` (до handoff-коммита) | ровно `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md` |
| Канон/AGENTS не тронуты | `git diff wave/12-fs027-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` | пусто (exit 0) |
| Код/контент не менялись | `git diff wave/12-fs027-docs...HEAD -- '*.cs' '*.json' '*.slnx' '*.csproj'` | пусто (exit 0) |
| Сверка с фактами | `git ls-files` + чтение `MapRenderer.cs`, `GameLoop.cs`, `MapCommand.cs`, `JournalRenderer.cs`, fixtures | описания соответствуют фактическим файлам/поведению @ `fc78fe6` |

TTY-прогоны в scope `T-78` не выполнялись (docs-only); команды/ожидаемые результаты в `readme.md` взяты из verified-отчётов `T-75`/`T-76`/`T-77` и фактического кода.

## Процессная неоднозначность (для verifier)

- Карточка `T-78` требует `git diff wave/12-fs027-docs...HEAD --name-only` = только `structure.md`/`readme.md` (при необходимости `instructions.md`); при этом процесс (`file-first-handoff`, `process-contract` §7) и запуск orchestrator'а требуют file-first handoff в собственной ветке. Handoff добавлен отдельным процессным коммитом (прецедент — `docs-maintainer-T-66-r1.md`).
- Для строгого docs-контроля: `git diff wave/12-fs027-docs...HEAD --name-only -- ':!docs/projectDocs/reports/handoffs/**'` → ровно 3 файла. Handoff проверять как процессный артефакт, не как docs-изменение фичи.

## Статус / TD

- Статус: `done`.
- Новые `TD-*` не создавались; вне-scope продуктовых находок нет.
