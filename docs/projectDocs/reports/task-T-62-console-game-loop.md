# Отчёт задачи T-62 — консоль, DI и игровой цикл

- **T-62:** `rules.md §2` (цикл/CommandPhase), §4 (Query), §5 (move/hold/recon), §6 (карта/журнал/обстановка); трассы D/K.
- **Волна / ветка волны:** Wave 7 (G3), `wave/7-v04-integration-console-persistence` (база `c537298`).
- **Ветка задачи / MR:** `task/T-62-console-game-loop` @ `b6c4144` (code `37dee15`; worktree implementer `/tmp/opencode/ks-implementer-T-62-r1`); MR не создавался (передача по refs), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-62-r1.md` (`b6c4144`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в ветке `wave/7-v04-integration-console-persistence` (worktree `/tmp/opencode/ks-verifier-T-62-r1`).

## Выполнено (по пунктам «Что сделать»)
1. **DI (`Startup/ServiceRegistration.cs`).** Регистрация только на существующих v0.4-типах: `ContentLoader`/`ScenarioBundle`/`FrictionTable`, `DeterministicRandomSource` (`IRandomSource`) + `Random(seed)`, `IGameRules`, `ITransmissionResolver`/`CourierPool`, `IUnderstandingResolver`, `IExecutionResolver`, `ICombatResolver`, `ReconResolver`, `ReportFactory`, `KnowledgeUpdater`, `ObjectiveEvaluator`, `EnemyDoctrine`, `Arbiter` (актуальный ctor `T-61` с `Scenario`), renderers/commands/save-load. Удалены `using Kriegsspiel.AI` и LLM/AI-регистрации (`ILlmClient`, `LlmReportNarrator`, `LlmOrderCompiler`, `AiReplayLog` и др.).
2. **`appsettings.json`.** Удалены `UseLlm` и блок `Llm`; остаются `ContentRoot`/`Scenario`/`Seed`.
3. **`GameLoop`.** Меню из 9 действий; `ПРИКАЗ` только в CommandPhase (`Now % 30 == 0`); `ВРЕМЯ` → `Arbiter.AdvanceTo(Now + 30)`; вывод доставленных донесений и `Evaluation`; enemy-приказы на CommandPhase через `EnemyDoctrine` (`EnemyDoctrineInput` из состояния/сценария); отображение результата `Evaluation`; dual-engine/`Engine`-флага нет; `ВЫЙТИ` завершает цикл сообщением `Сценарий завершён.`.
4. **`OrderBuilder`/`OrderCommand`.** Только `Move/Hold/Recon`, targetZone, deadline, forbiddenZone; предпросмотр `A`/`P` (`AmbiguityScorer` + `UnderstandingResolver.Probability`); цели — топология/свои юниты, скрытая истина enemy не читается; детерминированный `Order.Id` (`player:<minute>:<unit>:<seq>`).
5. **Renderers/commands.** Не менялись; используют доставленные донесения/`Knowledge` и топологию (`Situation`/`Map`/`Journal`/`Report`), читают `state.Units` только для `Faction.Blue`; скрытая истина enemy не выводится.
6. **`Program.cs`** не менялся (DI + `GameLoop.Run()`); новых типов/проектов нет.
7. **Fixtures.** `Kriegsspiel.Console/Fixtures/test_01.stdin`, `crossing_01.stdin` — байтовые keystroke-последовательности (`\x1b[B` вниз, `\r` Enter); `test_01` покрывает ОБСТАНОВКА→КАРТА→ПРИКАЗ→ВРЕМЯ×2→СОХРАНИТЬ→ЗАГРУЗИТЬ→ВЫЙТИ, `crossing_01` — ОБСТАНОВКА→ЖУРНАЛ→ВЫЙТИ.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Console/Program.cs` — не менялся.
- `Kriegsspiel.Console/Startup/ServiceRegistration.cs`
- `Kriegsspiel.Console/Startup/GameLoop.cs`
- `Kriegsspiel.Console/Commands/OrderBuilder.cs`
- `Kriegsspiel.Console/appsettings.json`
- `Kriegsspiel.Console/Fixtures/test_01.stdin` (новый)
- `Kriegsspiel.Console/Fixtures/crossing_01.stdin` (новый)
- `docs/projectDocs/reports/handoffs/implementer-T-62-r1.md` (process-артефакт)
- Вне ownership не менялись: `git diff --name-status c537298..b6c4144` = ровно эти файлы. Новых `.cs`/проектов нет.

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-62-r1`, `task/T-62-console-game-loop@b6c4144`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test Kriegsspiel.slnx` → **210/210 passed**, 0 failed, 0 skipped.
  - `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → пусто (exit 1).
  - `grep -rn` по `Kriegsspiel.Console --include=*.cs --include=*.json` для `Kriegsspiel.AI|UseLlm|Llm|Engine|ContactGeometry|Cargo|Civilian|OrderBranch|MovementMode|OrderConstraint` → живых ссылок нет; единственное совпадение в исходниках — метка `ReportKind.CivilianRumor` в `ReportRenderer.cs` (legacy enum-значение Core, вне scope T-62; см. tech-debt).
  - `test_01`: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" ... < Fixtures/test_01.stdin` → exit **0**, лог содержит `Сценарий завершён.`, `Сохранение загружено.`, `Предпросмотр: A = …; P = …`.
  - `crossing_01`: аналогично → exit **0**, лог содержит `Сценарий завершён.`, таблицы `Журнал`/`Курьеры`, `ОБСТАНОВКА`.
- **Seam `Arbiter`(T-61) ↔ `ServiceRegistration`(T-62):** `new Arbiter(friction, Random, ITransmissionResolver, IUnderstandingResolver, IExecutionResolver, ICombatResolver, IKnowledgeUpdater, IReportFactory, ScenarioBundle.Scenario)` соответствует ctor из `T-61`; `dotnet build` зелёный после merge `T-61`→`T-63`→`T-62`.
- Post-merge (worktree `/tmp/opencode/ks-verifier-T-62-r1`, ветка волны @ merge `580ccdb`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test Kriegsspiel.slnx` → **210/210 passed**.
  - `test_01` TTY-прогон → exit **0**, `Сценарий завершён.` ×1, `Сохранение загружено.` ×1.
  - `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → пусто (exit 1).

## Верификация (verifier)
- **Вердикт: verified.**
- DI поднимает v0.4-стек на существующих типах без LLM; `new Arbiter(...)` соответствует актуальному ctor (seam подтверждён сборкой).
- `GameLoop`: меню 9 действий; `ПРИКАЗ` только на `%30==0`; `ВРЕМЯ` → `AdvanceTo(now+30)`; enemy-приказы через `EnemyDoctrine`; dual-engine/`Engine`-ветки нет.
- UI: `Situation`/`Map`/`Journal`/`Report` на доставленных донесениях/`Knowledge`/топологии; enemy-истина не выводится (Map рендерит `state.Units` только для `Faction.Blue`, прочие зоны — из `Knowledge`).
- TTY `test_01`/`crossing_01` из закоммиченных fixtures: код 0, `Сценарий завершён.`; `СОХРАНИТЬ`→`ЗАГРУЗИТЬ` проходит TTY-путь (`Сохранение загружено.`).
- `appsettings.json` без `UseLlm`/`Llm` (grep пуст).
- Ownership: diff `c537298..b6c4144` — ровно ownership-файлы + handoff; новых типов/проектов/`Engine`-ветки нет.
- Атрибуция: коммиты task-ветки — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет; task-ветка изолирована в собственном worktree.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-62-console-game-loop` → `wave/7-v04-integration-console-persistence` `--no-ff` (merge `580ccdb`).
- **Post-merge в контексте волны:** build / full suite / TTY `test_01` → PASS.

## Процесс (трение)
- Низко: `script`-pty нестабилен при длинных сериях подряд идущих Enter перед блоком стрелок; в fixtures вставлены игнорируемые `SelectionPrompt`-ом `\x1b[C`. Кандидат в скилл `scenario-evidence` (рекомендация по keystroke-fixtures).
- Средне: `dotnet run` резолвит `Content/`/`saves/` от cwd (корень репозитория/worktree); для smoke-команд из карточки — ок.

## Заметки / tech-debt
- **TD (подтверждён независимо, не блок T-62):** сохранённый JSON не побайтно воспроизводим — два прогона `test_01` с одинаковым seed дают расхождение только в `Report.Id`/`reportId`/`factKey` (`report:<guid>`). Источник — `Kriegsspiel.Core/Domain/Report.cs` (`Id = Guid.NewGuid()`), ownership `T-50`/`T-61`. Критерий детерминизма saved JSON — сценарий волны (`todo.md:162`), не «Готово» T-62; эскалация `architect` на owning `T-*` (по PI-024 волна не может закрыть детерминизм этой заметкой). Уже зафиксировано в `task-T-61` (TD Report-детерминизм).
- **TD (candidate, cleanup Wave 8/T-65):** `ReportRenderer` сохраняет метки legacy enum `ReportKind` (`CivilianRumor`, `Interrogation`, `Loss`, `Contradiction`, `Request`/`Status` и др.), которые не генерируются в v0.4. Не влияет на вывод (мёртвые ветви), вне acceptance T-62; удаление — `T-65`.
