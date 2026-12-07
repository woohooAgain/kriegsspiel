# Handoff docs-maintainer — T-66 (документация и структура v0.4), раунд 1

- **Роль:** docs-maintainer
- **Target:** `T-66` — Документация и структура v0.4 (Wave 8, группа 2)
- **Волна / ветка волны:** Wave 8 (cleanup/docs), `wave/8-cleanup-docs` @ `2a9520d` (база волны `master@c613f50`)
- **Ветка задачи / worktree:** `task/T-66-docs-v04`; worktree `/tmp/opencode/ks-docs-T-66-docs-v04-r1`; точка ветвления — `2a9520d`.
- **Коммиты:** `cfd6654` — docs-изменения (`structure.md`, `readme.md`, `instructions.md`); handoff — отдельный процессный коммит в этой же ветке.
- **Карточка:** `docs/projectDocs/todo.md` (r8, `:816-841`); сценарий волны `:191`; T-65 — `docs/projectDocs/reports/task-T-65-extended-scaffolding-removal.md`.
- **Статус:** `done` (docs-проверки и build/test выполнены; см. «Процессная неоднозначность» про handoff в diff).

## Закрытые замечания / дельта

Раунд 1 — дельты нет.

## Выполнено (по пунктам «Что сделать»)

1. **`structure.md` актуализирован под v0.4:**
   - удалены `Kriegsspiel.AI` и AI-адаптеры/промпты; в `Kriegsspiel.Core/Ai/` остаётся только `DeterministicRandomSource.cs`;
   - удалены extended-файлы `Domain/{Cargo,CivilianGroup,ContactGeometry,MovableObject,PendingCasualty}.cs`, `Orders/OrderBranch.cs`, `Arbitration/ContactGeometryResolver.cs`; `Domain/` и `Orders/` приведены к фактическому составу;
   - `Content/scenarios/` — только `test_01.json` и `crossing_01.json`; добавлены `Kriegsspiel.Console/Fixtures/{test_01,crossing_01}.stdin`;
   - обновлены фактические Core/Console/Test-файлы, описания DTO (без «ветвей/грузов/отложенных потерь»), `Reporting/IReportNarrator.cs` (нарратор + `ReportFactory` + доставка), `slnx` (Core/Console/Tests + Solution Items);
   - `docs/projectDocs/reports/` описан шаблонами (`task-T-XX-<slug>.md`, `wave-<N>-report.md`, `handoffs/<role>-<target>-r<N>.md`) — без выдумывания отсутствующих файлов;
   - примечания фиксируют namespace-расхождение рендеров (`Commands/` ↔ `Rendering`) и отсутствие live `Kriegsspiel.AI`.
2. **`readme.md` актуализирован:** три проекта без AI; `test_01`/`crossing_01`; команды build/test и точечный фильтр; запуск `--Scenario`, `--ContentRoot`, `--Seed`; конфигурация без `UseLlm`/`Llm`; меню и командные фазы; ограничения v0.4 (3 интента, скриптовый противник, Blue/Red, детерминизм).
3. **`instructions.md` актуализирован:** фактические 3 проекта и зависимости; пакеты/версии; команды и TTY-fixtures; жёсткие ограничения v0.4 (запрет новых типов/проектов, no legacy/dual-engine, тесты не контракт); namespace-конвенции и известные расхождения; моделирование (Faction, `IsCombatEffective`, `ScheduledAt`, `CreateWithHonesty`, детерминированные id); валидация `ContentLoader`; DI/`AddCommandLine`; persistence schema v2; стиль; ссылка на живой `tech-debt.md`.
4. **Сверка с фактической структурой:** дерево сверено по `git ls-files`; описания даны по реальным файлам, без выдуманных сущностей.

## Изменённые/созданные файлы (ownership T-66)

- `docs/projectDocs/structure.md` (M)
- `readme.md` (M)
- `docs/projectDocs/instructions.md` (M)
- `docs/projectDocs/reports/handoffs/docs-maintainer-T-66-r1.md` (A, процессный артефакт)

Вне ownership не менялись: `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, код/контент/тесты.

## Проверки (worktree `/tmp/opencode/ks-docs-T-66-docs-v04-r1`)

| Проверка | Команда | Результат |
|---|---|---|
| Сборка | `dotnet build Kriegsspiel.slnx` | `Build succeeded. 0 Warning(s), 0 Error(s)` |
| Тесты | `dotnet test Kriegsspiel.slnx --no-build` | `Passed: 209, Failed: 0, Skipped: 0, Total: 209` |
| Сценарии упомянуты | `grep -n "test_01\|crossing_01" docs/projectDocs/structure.md readme.md docs/projectDocs/instructions.md` | оба сценария присутствуют во всех трёх файлах |
| `Kriegsspiel.AI` только как отсутствие | `grep -n "Kriegsspiel.AI" docs/projectDocs/structure.md readme.md docs/projectDocs/instructions.md` | только контекст «отсутствует/закрыто», live-проекта нет |
| Diff docs от точки ветвления | `git diff wave/8-cleanup-docs...HEAD --name-only` | 3 docs-файла (после handoff-коммита — + handoff, см. ниже) |
| Канон не тронут | `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` | пусто (exit 0) |
| Код не менялся | diff содержит только docs/handoff | подтверждено |

## Процессная неоднозначность (для verifier)

- Карточка T-66 требует `git diff wave/8-cleanup-docs...HEAD --name-only` = **только** `structure.md`, `readme.md`, `instructions.md`; при этом процесс (`file-first-handoff`, §5.1) и запуск orchestrator'а требуют file-first handoff в собственной ветке. Handoff добавлен отдельным процессным коммитом.
- Для строгого docs-контроля: `git diff wave/8-cleanup-docs...HEAD --name-only -- ':!docs/projectDocs/reports/handoffs/**'` → ровно 3 файла. Handoff не является docs-изменением v0.4; его можно проверить/принять как процессный артефакт (прецедент — handoff `T-65`).

## Наблюдения вне scope (не блокируют T-66; кандидаты для architect/process)

1. В `docs/projectDocs/tech-debt.md` есть устаревшие ссылки после T-65: `TD-007` указывает на удалённый `Domain/MovableObject.cs:23`; `TD-008` описывает уже удалённый `FrictionTable.LlmParameters`/валидацию `Llm` и строку `ContentLoader.cs:544`. Требуется triage `architect`/`process-master` (файл не в ownership T-66).
2. В `Unit` остаются поля `Training`, `Experience`, `CommandLossResilient`, `CommanderLost`, `Concealed`, `GuardOfObjectId`, `NoPrisonersPolicy` (и DTO-маппинг), не входившие в явный перечень T-65; возможный кандидат `TD-*` — решение вне docs-scope T-66.

## Статус / TD

- Статус: `done`.
- Новые `TD-*` не создавались (находки — в «Наблюдениях», маршрутизация `architect`/`process-master`).
