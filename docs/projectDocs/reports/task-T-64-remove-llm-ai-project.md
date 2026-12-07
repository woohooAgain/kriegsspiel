# Отчёт задачи T-64 — удаление LLM/AI-проекта

- **T-64:** `rules.md` (v0.4 исключает LLM; внешний контроллер enemy — `T-60`); ограничение «не добавлять новые проекты».
- **Волна / ветка волны:** Wave 7 (G4), `wave/7-v04-integration-console-persistence` (база `b953cbb` = merge `T-61`+`T-63`+`T-62`).
- **Ветка задачи / MR:** `task/T-64-remove-llm-ai-project` @ `9ff6b64` (worktree implementer `/tmp/opencode/ks-implementer-T-64-r1`); MR не создавался (передача по refs), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-64-r1.md` (`9ff6b64`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в ветке `wave/7-v04-integration-console-persistence` (worktree `/tmp/opencode/ks-verifier-T-64-r1`).

## Выполнено (по пунктам «Что сделать»)
1. **Удаление проекта из решения/ссылок.** `Kriegsspiel.slnx` без `Kriegsspiel.AI/Kriegsspiel.AI.csproj`; `Kriegsspiel.Console/Kriegsspiel.Console.csproj` содержит единственный `ProjectReference` на `Kriegsspiel.Core` (ref на `Kriegsspiel.AI` удалён).
2. **Удаление LLM/scaffolding.** Удалён каталог `Kriegsspiel.AI/` (`Kriegsspiel.AI.csproj`, `LlmAmbiguityInterpreter.cs`, `LlmOrderCompiler.cs`, `LlmReportNarrator.cs`, `StateQueryTools.cs`, `Prompts/`); удалены `Kriegsspiel.Core/Ai/AiPipelines.cs`, `AiPromptBuilder.cs`, `AiReplayLog.cs`, `AiSchemas.cs`, `AiStableId.cs`, `AiWorldView.cs`, `DoctrineOrderFallback.cs`, `ILLmClient.cs`, `NarrationFallback.cs`; удалён `Kriegsspiel.Core.Tests/AIAdapterTests.cs`. `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` сохранён (единственный файл в `Core/Ai`).
3. **Отсутствие LLM/AI-регистраций.** `Kriegsspiel.Console/appsettings.json` без `UseLlm`/`Llm` (проверено read-only; удаление ключей — ownership `T-62`); в `.cs` нет ссылок на `Engine` и удалённые AI-типы; Console собирается на v0.4-стеке без AI.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.slnx` (M)
- `Kriegsspiel.Console/Kriegsspiel.Console.csproj` (M)
- `Kriegsspiel.AI/**` — удаление проекта, адаптеров и `Prompts/` (D)
- `Kriegsspiel.Core/Ai/**` (кроме `DeterministicRandomSource.cs`) — удаление (D)
- `Kriegsspiel.Core.Tests/AIAdapterTests.cs` (D)
- `docs/projectDocs/reports/handoffs/implementer-T-64-r1.md` (A, process-артефакт)
- `git diff --name-status b953cbb..9ff6b64` = ровно перечисленные файлы (удаления + 2 правки `.slnx`/`.csproj` + handoff). Вне ownership не менялись `rules.md`, `AGENTS.md`, `todo.md`, `FrictionTable.cs`, `ContentLoader.cs`, `ArbiterIntegrationTests.cs`, `appsettings.json`, `Content/**`. Новых проектов/типов нет (`git ls-files '*.csproj'` = Console/Core.Tests/Core).

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-64-r1`, `task/T-64-remove-llm-ai-project@9ff6b64`; независимо пере-выполнено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s) (собираются только Core/Core.Tests/Console).
  - `dotnet test Kriegsspiel.slnx` → **200/200 passed**, 0 failed, 0 skipped.
  - `grep -R "Kriegsspiel.AI\|UseLlm\|Llm" -n --include='*.cs' --include='*.csproj' --include='*.slnx' --include='*.json' .` → живые совпадения только 4 (все в не-owned файлах, см. «Заметки»): `Kriegsspiel.Core/Content/FrictionTable.cs:14`, `FrictionTable.cs:192`, `Kriegsspiel.Core/Content/ContentLoader.cs:544`, `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340`. Ни одной ссылки на `Kriegsspiel.AI`/`UseLlm` нет.
  - `grep -RIn "Kriegsspiel.AI" Kriegsspiel.slnx Kriegsspiel.Console/Kriegsspiel.Console.csproj` → пусто (exit 1).
  - `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → пусто (exit 1); `appsettings.json` = `ContentRoot`/`Scenario`/`Seed`.
  - `grep` по `Core`/`Console`/`Core.Tests --include='*.cs'` для `Engine|AiPipelines|…|StateQueryTools|AIAdapterTests` → нет совпадений.
  - `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` → присутствует (сохранён).
- **Seam (отсутствие AI-зависимости):** `Kriegsspiel.Console.csproj` ссылается только на `Kriegsspiel.Core`; `dotnet build Kriegsspiel.slnx` зелёный на ветке волны после merge (Console собирается без AI-проекта).
- Post-merge (worktree `/tmp/opencode/ks-verifier-T-64-r1`, ветка волны @ merge `0601c52`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test Kriegsspiel.slnx` → **200/200 passed**.
  - repo-wide grep (те же `--include`) → те же 4 не-owned `Llm`-совпадения; `appsettings.json` пуст; `Kriegsspiel.AI`/`UseLlm` не найдены.

## Верификация (verifier)
- **Вердикт: verified.**
- Все пункты «Готово» T-64 выполнены: `Kriegsspiel.AI` удалён из решения/ссылок; LLM-адаптеры/промпты/схемы/пайплайны/`AIAdapterTests` удалены; `DeterministicRandomSource` сохранён; `appsettings.json` без `UseLlm`/`Llm`; сборка/тесты зелёные; новых проектов/типов нет.
- Ownership: diff `b953cbb..9ff6b64` — ровно ownership-файлы T-64 + handoff; deletion-only для AI-scaffolding; правки `.slnx`/Console `.csproj` минимальны.
- Атрибуция: task-коммит — `implementer <implementer@kriegsspiel.local>` (+ trailer `Made-by-Agent: implementer`); merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); `git log --format='%ae' b953cbb..HEAD | sort -u` = {implementer, verifier}; коммитов в `master`/чужие ветки нет; task-ветка изолирована в собственном worktree.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-64-remove-llm-ai-project` → `wave/7-v04-integration-console-persistence` `--no-ff` (merge `0601c52`).
- **Post-merge в контексте волны:** build / full suite → PASS.

## Процесс (трение)
- Низко: буквальный repo-wide `Llm`-grep не может стать пустым в пределах ownership `T-64`: остаточные `FrictionTable.Llm`/`LlmParameters` (Content) и их потребители (`ContentLoader`, `ArbiterIntegrationTests`) принадлежат `T-65`/`T-61`. Отложено осознанно; см. «Заметки».
- Низко: ветка волны была занята в worktree прошлой верификации (`/tmp/opencode/ks-verifier-T-62-r1`, чистый, @ `b953cbb`). Потреблённый ref снят (`git worktree remove`), создан собственный worktree `/tmp/opencode/ks-verifier-T-64-r1` от `wave/7-v04-integration-console-persistence`.

## Заметки / tech-debt
- **Наблюдение для `architect` (план-несогласованность, не дефект T-64):** карточка T-64 (`todo.md:704`) и сценарий волны (`todo.md:155`) требуют, чтобы repo-wide grep `Kriegsspiel.AI\|UseLlm\|Llm` не находил «живых ссылок (кроме истории git и docs)». После удаления AI-проекта остаются 4 живых токена `Llm` в **не-owned** файлах: `Kriegsspiel.Core/Content/FrictionTable.cs:14,192` (`LlmParameters Llm`), `Kriegsspiel.Core/Content/ContentLoader.cs:544` (валидация `f.Llm.FallbackMode`), `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340` (инициализация `LlmParameters`). Это мёртвый config-scaffolding (значение в `Content/*.json` не задаётся, `Enabled`/`FallbackMode` не читаются для поведения), не ссылка на удалённый `Kriegsspiel.AI` и не production-путь LLM; `T-52` (`task-T-52-content-v04.md:63`) явно отложил `FrictionTable` и потребителей до `T-65` (ownership `Kriegsspiel.Core/Content/**` + `Kriegsspiel.Core.Tests/**`). Вывод: acceptance «Готово» T-64 выполнен, production-путь без LLM (rules.md не нарушен on-path); но буквальная grep-строка сценария волны требует, чтобы `T-65` удалил `LlmParameters` + валидацию + инициализацию в тесте (или `architect` скорректировал grep-скоуп сценария, исключив отложенный `FrictionTable`-scaffolding). Не блокирует per-task merge T-64; необходимо учесть на Wave-7/wave-verification и в `T-65`.
- Новых `TD-*` не оформлялось (остаток покрыт плановым `T-65`).
