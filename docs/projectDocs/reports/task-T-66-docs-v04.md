# Отчёт задачи T-66 — документация и структура v0.4

- **T-66:** документация и структура v0.4 (`structure.md`, `readme.md`, `instructions.md`).
- **Волна / ветка волны:** Wave 8 (cleanup/docs), `wave/8-cleanup-docs`; база волны `master@c613f50`, точка ветвления задачи `2a9520d` (после merge T-65).
- **Ветка задачи / MR:** `task/T-66-docs-v04@8f77179` (worktree `/tmp/opencode/ks-docs-T-66-docs-v04-r1`).
- **Раунды:** r1 — handoff `docs/projectDocs/reports/handoffs/docs-maintainer-T-66-r1.md` (docs-maintainer).
- **Карточка:** `docs/projectDocs/todo.md` (r8, `:788-812`).
- **Верификация:** `verifier`, ветка `verifier/T-66-r1` (worktree `/tmp/opencode/ks-verifier-T-66-r1`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-66-r1`.

## Выполнено (по пунктам «Что сделать»)

1. **`structure.md` актуализирован под v0.4:** дерево Core/Console/Tests соответствует фактическому `git ls-files` (все 16 Arbitration-, 12 Domain-, 13 Persistence-файлов и т.д. перечислены без выдуманных сущностей); `Content/scenarios/` — только `test_01.json`/`crossing_01.json`; добавлены `Console/Fixtures/{test_01,crossing_01}.stdin`; нет `Kriegsspiel.AI`/AI-адаптеров (в `Core/Ai/` только `DeterministicRandomSource.cs`); нет extended-типов (`Cargo`, `CivilianGroup`, `ContactGeometry`, `PendingCasualty`, `MovableObject`, `OrderBranch`, `ContactGeometryResolver`) — зафиксировано явно в «Примечаниях»; отчёты/handoff описаны шаблонами путей, а не выдуманными файлами.
2. **`readme.md` актуализирован:** три проекта без AI; `test_01`/`crossing_01`; `dotnet build/test` и точечный фильтр; запуск `--Scenario`, конфигурация `ContentRoot`/`Scenario`/`Seed` (совпадает с `appsettings.json` и `ServiceRegistration`); меню и командные фазы; ограничения v0.4 (3 интента, `EnemyDoctrine`, Blue/Red, детерминизм, отсутствие LLM/dual-engine).
3. **`instructions.md` актуализирован:** 3 проекта и зависимости, версии пакетов, команды + TTY-fixtures, жёсткие ограничения v0.4, namespace-конвенции и известные расхождения, моделирование (`Faction`, `IsCombatEffective`/`InitialStrengthSnapshot`, `ScheduledAt`, `CreateWithHonesty`, детерминированные id `R000001`/`<orderId>:v<N>`/`C01…`), валидация `ContentLoader` (включая нормализацию `courierPool`/`observability`/`courierTimes`), DI/`AddCommandLine`, persistence schema v2, стиль, ссылка на живой `tech-debt.md`.
4. **Сверка с фактической структурой:** описания сопоставлены с кодом/конфигом (`slnx` Solution Items `appsettings.json`, `Directory.Build.props`, `.csproj`-пакеты, меню `GameLoop`, seed-логика `ServiceRegistration`), расхождений не выявлено.

## Изменённые/созданные файлы (только ownership)

- `docs/projectDocs/structure.md` (M)
- `readme.md` (M)
- `docs/projectDocs/instructions.md` (M)
- `docs/projectDocs/reports/handoffs/docs-maintainer-T-66-r1.md` (A, процессный file-first handoff вне docs-ownership)

`AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, код, тесты и `Content/` не изменялись.

## Проверки (evidence refs)

Выполнены `verifier` в worktree задачи `/tmp/opencode/ks-docs-T-66-docs-v04-r1` (ветка `task/T-66-docs-v04`).

| Проверка | Команда | Результат |
|---|---|---|
| Diff от точки ветвления (bare) | `git diff wave/8-cleanup-docs...HEAD --name-only` | 3 docs + `handoffs/docs-maintainer-T-66-r1.md` |
| Docs-only diff (pathspec) | `git diff wave/8-cleanup-docs...HEAD --name-only -- ':!docs/projectDocs/reports/handoffs/**'` | ровно 3 файла: `instructions.md`, `structure.md`, `readme.md` |
| Канон не тронут | `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` | пусто (exit 0) |
| Сценарии/нет AI | `grep -n "test_01\|crossing_01\|Kriegsspiel.AI" docs/projectDocs/structure.md readme.md docs/projectDocs/instructions.md` | оба сценария во всех трёх файлах; `Kriegsspiel.AI` — только в контексте «отсутствует» |
| Фактический состав | `git ls-files Kriegsspiel.Console Kriegsspiel.Core Kriegsspiel.Core.Tests Content` | только `test_01.json`/`crossing_01.json`; нет AI/extended-файлов; дерево совпадает с `structure.md` |
| Сборка (ветка задачи) | `dotnet build Kriegsspiel.slnx` | `Build succeeded. 0 Warning(s), 0 Error(s)` |
| Тесты (ветка задачи) | `dotnet test Kriegsspiel.slnx --no-build` | `Passed: 209, Failed: 0, Skipped: 0, Total: 209` |
| Атрибуция коммитов | `git log --format='%ae' wave/8-cleanup-docs..HEAD \| sort -u` | `docs-maintainer@kriegsspiel.local` (оба коммита) |

## Верификация (verifier)

- **Вердикт:** verified.
- **Замечания/раунды (дельта):** замечаний нет; r1 принят.
- **Трактовка ownership/diff:** карточка требует `git diff --name-only` = только docs; при этом процесс (`file-first-handoff`, `process-contract` §5.1/§7) требует handoff в ветке задачи. Handoff `docs-maintainer-T-66-r1.md` принят как процессный артефакт (прецедент T-65); docs-only критерий проверен через pathspec-исключение `handoffs/**` — ровно 3 файла, нарушения ownership нет.
- **Merge в ветку волны:** выполнен `--no-ff`: merge-commit `aebd892` (`verifier <verifier@kriegsspiel.local>`, trailer `Made-by-Agent: verifier`) в `wave/8-cleanup-docs`.
- **Post-merge сборка/старт:** в контексте ветки волны (`/tmp/opencode/ks-verifier-T-66-r1` после merge) `dotnet build` — 0 warning / 0 error; `dotnet test` — 209/209 passed.
- **Итоговое состояние wave-ветки:** tip включает T-65 (`cfa35e8`) и T-66 (`aebd892`); diff волны от `master@c613f50` — docs/handoff T-66 и предыдущие изменения T-65.

## Процесс (трение)

- Роль `verifier`, per-task T-66, раунд 1: критерий карточки «только docs» буквально конфликтует с обязательным file-first handoff в ветке задачи. Итог: разрешено pathspec-исключением `handoffs/**` по указанию orchestrator'а. Доп. затраты — низко; предложение: в шаблон карточек добавить формулировку «docs-файлы + разрешённый handoff» для ролей, коммитящих handoff в task-ветку.
- При merge в `wave/8-cleanup-docs` ветка была занята worktree другого запуска (`/tmp/opencode/ks-arch-wave8-sync-r1`, HEAD `2a9520d`); merge выполнен на собственной ветке `verifier/T-66-r1` с последующим fast-forward ветки волны (`merge --ff-only` из отдельного временного worktree, затем удалён). Артефакт: в worktree `/tmp/opencode/ks-arch-wave8-sync-r1` ref ветки уже указывает на `57aa804`, а index/worktree остались на `2a9520d` (stale, `git status` показывает обратные T-66-дельты). Требуется prune/пересоздание worktree владельцем/`orchestrator` до следующего использования ветки волны.

## Заметки / tech-debt

- Вне scope T-66 (из handoff, не блокирует): `docs/projectDocs/tech-debt.md` содержит устаревшие после T-65 ссылки — `TD-007` (`Domain/MovableObject.cs:23`) и `TD-008` (`FrictionTable.LlmParameters`/валидация `Llm`, `ContentLoader.cs:544`). Маршрутизация — `architect`/`process-master`.
- Вне scope T-66 (из handoff): в `Unit` остаются поля `Training`, `Experience`, `CommandLossResilient`, `CommanderLost`, `Concealed`, `GuardOfObjectId`, `NoPrisonersPolicy` (+DTO) — возможный кандидат `TD-*`, решение вне docs-scope.
- Новые `TD-*` в этой задаче не создавались.
