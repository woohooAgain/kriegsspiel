# Отчёт задачи T-78 — документация FS-027 (structure/readme) (Wave 12)

- **T-78:** актуализация `structure.md`/`readme.md` (и `instructions.md` при необходимости) под штабную карту FS-027 (`docs/projectDocs/todo.md` r13, `:1343-1368`).
- **Волна / ветка волны:** Wave 12 / `wave/12-fs027-docs@fc78fe6` (план r13; база плана `master@fc78fe6`).
- **Ветка задачи / MR:** `task/T-78-staff-map-docs@e298215` (docs `04a99a6`, handoff `e298215`); handoff `docs/projectDocs/reports/handoffs/docs-maintainer-T-78-r1.md`.
- **Раунды:** r1 — handoff `docs-maintainer-T-78-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-78-r1` (база `wave/12-fs027-docs@fc78fe6`, merge `6fd23e6`).
- **Роль исполнителя:** `docs-maintainer` (не `implementer`) — согласно карточке.

## Выполнено (по пунктам «Что сделать»)

1. `structure.md` — отражены `Content/scenarios/fs027_staff_map_30.json` (30 зон, раскладка 12×12), `fs027_staff_map_partial.json` (частичная раскладка, `P4` не размещена), fixtures `fs027_map_grid.stdin`/`fs027_unplaced.stdin`/`fs027_scale_narrow.stdin`; ответственность `MapRenderer`/`MapCommand`/`GameLoop`/`JournalRenderer`; validation `extensions.staffMap` в `ContentLoader`/`Scenario`/`ScenarioBundle`; `FS-027-staff-map-console.md` в featureSpecs; диапазоны отчётов обновлены до волн 0–11 (`T-01…T-77`); добавлено примечание о presentation-природе раскладки, fallback/`Не размещено`/компакте/секторах 9×12.
2. `readme.md` — запуск `--Scenario fs027_staff_map_30`/`fs027_staff_map_partial` (+ существующие `test_01`/`crossing_01`); контент-список; раздел «Штабная карта (FS-027)» (панель, только знание `?`/`!`/`.`/`·`, деталь по `zoneId`, presentation-раскладка/fallback, warning-и раскладки, `Не размещено на карте`, секторы/компакт); TTY-прогоны через `script` + fixtures с ожидаемым результатом; краткая структура обновлена.
3. `instructions.md` — в конвенцию TTY-прогонов добавлены fixtures штабной карты (`fs027_map_grid`/`fs027_unplaced`/`fs027_scale_narrow`); иных правок не требовалось.

## Изменённые/созданные файлы (только ownership)

`git diff --name-status wave/12-fs027-docs...HEAD`:

- `docs/projectDocs/structure.md` (M)
- `readme.md` (M)
- `docs/projectDocs/instructions.md` (M)
- `docs/projectDocs/reports/handoffs/docs-maintainer-T-78-r1.md` (A, процессный артефакт)

Строгий docs-контроль `git diff wave/12-fs027-docs...HEAD --name-only -- ':!docs/projectDocs/reports/handoffs/**'` → ровно `structure.md`, `readme.md`, `instructions.md`. Handoff — процессный file-first артефакт (прецедент `T-66`), не docs-изменение фичи. Вне ownership (код/тесты/`Content/**`/`AGENTS.md`/`rules.md`/`todo.md`/`tech-debt.md`) не менялось.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-78-r1`, дерево merge-коммита `6fd23e6` (= `wave/12-fs027-docs@fc78fe6` + `task/T-78-staff-map-docs@e298215`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **`Failed: 0, Passed: 221, Skipped: 0, Total: 221`** (без изменения поведения; docs-only).
- **Machine-checkable токены карточки:** `grep -n "fs027_staff_map_30\|fs027_staff_map_partial\|fs027_map_grid.stdin\|fs027_unplaced.stdin\|fs027_scale_narrow.stdin\|ШТАБНАЯ КАРТА" docs/projectDocs/structure.md readme.md` — все 6 токенов присутствуют в обоих файлах.
- **Факты vs docs:** фактическое дерево `git ls-files` содержит `fs027_staff_map_30.json`, `fs027_staff_map_partial.json`, `fs027_map_grid.stdin`, `fs027_unplaced.stdin`, `fs027_scale_narrow.stdin`, `FS-027-staff-map-console.md`. Парсинг JSON: `fs027_staff_map_30` — 30 зон, `staffMap` 12×12; `fs027_staff_map_partial` — 4 зоны, `staffMap` 2×2, `P4` не размещена; `crossing_01` — `staffMap` 2×2 (`B2`/`B3`/`B4`).
- **Код vs docs:** `MapRenderer.cs` содержит `ШТАБНАЯ КАРТА`, `Раскладка не задана — доступен топологический вид (КАРТА)`, `Компактный режим`, `ЛЕГЕНДА:`, `Сектор i/n`, `Не размещено на карте`, `Зон: N`, константы `ViewportRows=9`/`ViewportColumns=12`/`CompactWidth=100`/`CompactHeight=30`/`StaleKnowledgeMinutes=30`; `GameLoop.cs` — `Предупреждение загрузки:`; `ContentLoader`/`Scenario`/`ScenarioBundle` — `extensions.staffMap`, `StaffMapLayout`/`StaffMapRows`/`StaffMapColumns`, `Warnings`. Несуществующих типов/ключей в docs нет.
- **Constraint (pathspec):**
  - `git diff wave/12-fs027-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` → пусто.
  - `git diff wave/12-fs027-docs...HEAD -- '*.cs' '*.json' '*.slnx' '*.csproj' 'Content/**'` → пусто (код/тесты/контент не менялись).
  - `git diff wave/12-fs027-docs...HEAD --name-only` → только `structure.md`, `readme.md`, `instructions.md`, handoff.
- **Атрибуция:** `04a99a6`, `e298215` — author/committer `docs-maintainer@kriegsspiel.local`, trailer `Made-by-Agent: docs-maintainer`; merge `6fd23e6` — `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier` (родители `fc78fe6` + `e298215`); коммитов в чужие ветки нет.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует.
- **Ownership:** соблюдён — `structure.md`, `readme.md`, `instructions.md` (при необходимости) + handoff. `AGENTS.md`/`rules.md`/`todo.md`/`tech-debt.md`/код/тесты/`Content/**` не тронуты.
- **Merge в ветку волны:** выполнен `--no-ff`: merge-коммит `6fd23e6` (родители `fc78fe6` + `e298215`) на `verifier/T-78-r1`; ветка `wave/12-fs027-docs` fast-forward до `verifier/T-78-r1` (см. refs в Status Envelope).
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0, test 221/221.

## Процесс (трение)

- Низкое: ветка волны `wave/12-fs027-docs` занята worktree `/tmp/opencode/ks-wave12-fs027-docs` (clean, `@fc78fe6`) — merge выполнен на `verifier/T-78-r1` с последующим ff ветки волны.
- Низкое: docs-maintainer отметил неоднозначность «handoff в diff vs docs-only критерий»; решено процессно (handoff — file-first артефакт, исключается pathspec'ом `':!docs/projectDocs/reports/handoffs/**'`, прецедент `T-66`).

## Заметки / tech-debt

- Новых `TD-*` нет. Расхождений docs с фактическими файлами/командами не выявлено; `rules.md`/`AGENTS.md` не изменялись.
