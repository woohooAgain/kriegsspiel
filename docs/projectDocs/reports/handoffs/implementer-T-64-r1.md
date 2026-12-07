# Implementer handoff — T-64 (round 1)

- **Target:** `T-64` — Удаление LLM/AI-проекта
- **Wave:** Wave 7 (G4)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-64-r1`
- **Branch:** `task/T-64-remove-llm-ai-project` (от `wave/7-v04-integration-console-persistence@b953cbb`)
- **Base / sync:** `b953cbbd06f3741fc9c5bc5702cb91d8ff00eb80` (= `wave/7-v04-integration-console-persistence`, включает merge `T-61`+`T-63`+`T-62`).
- **MR target:** `wave/7-v04-integration-console-persistence` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` (Wave 7, `T-64`, `:672-711`); launch plan `:821-832`; сценарий волны `:147-163` (T-64 assertions `:155`); канон `rules.md` (v0.4 исключает LLM; не редактировался).

## Дельта (round 1, первичная реализация)

Проект `Kriegsspiel.AI` удалён из решения и из ссылок `Kriegsspiel.Console`; удалены LLM-адаптеры, промпты/схемы, AI-пайплайны и `AIAdapterTests`. `DeterministicRandomSource` (владелец `T-51`) сохранён. Console собирается на v0.4-стеке без AI; сборка и полный набор тестов зелёные.

## Что сделано (по пунктам «Что сделать»)

1. **Удаление проекта из решения/ссылок.** `Kriegsspiel.slnx` больше не содержит `Kriegsspiel.AI/Kriegsspiel.AI.csproj`; `Kriegsspiel.Console/Kriegsspiel.Console.csproj` ссылается только на `Kriegsspiel.Core`.
2. **Удаление LLM/scaffolding.** Удалён каталог `Kriegsspiel.AI/` (`Kriegsspiel.AI.csproj`, `LlmAmbiguityInterpreter.cs`, `LlmOrderCompiler.cs`, `LlmReportNarrator.cs`, `StateQueryTools.cs`, `Prompts/`); удалены `Kriegsspiel.Core/Ai/AiPipelines.cs`, `AiPromptBuilder.cs`, `AiReplayLog.cs`, `AiSchemas.cs`, `AiStableId.cs`, `AiWorldView.cs`, `DoctrineOrderFallback.cs`, `ILLmClient.cs`, `NarrationFallback.cs`; удалён `Kriegsspiel.Core.Tests/AIAdapterTests.cs`. Сохранён `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs`.
3. **Отсутствие LLM/AI-регистраций.** После удаления нет ссылок на `Kriegsspiel.AI`, `UseLlm`, LLM-классы и `Engine` (см. проверки). `Kriegsspiel.Console/appsettings.json` уже без `UseLlm`/`Llm` (удаление ключей — ownership `T-62`; проверено read-only). `ServiceRegistration` использует из `Kriegsspiel.Core.Ai` только сохранённый `DeterministicRandomSource`.

## Изменённые/удалённые файлы (ownership)

Изменены:
- `Kriegsspiel.slnx`
- `Kriegsspiel.Console/Kriegsspiel.Console.csproj`
- `docs/projectDocs/reports/handoffs/implementer-T-64-r1.md` (process-артефакт)

Удалены:
- `Kriegsspiel.AI/Kriegsspiel.AI.csproj`
- `Kriegsspiel.AI/LlmAmbiguityInterpreter.cs`
- `Kriegsspiel.AI/LlmOrderCompiler.cs`
- `Kriegsspiel.AI/LlmReportNarrator.cs`
- `Kriegsspiel.AI/StateQueryTools.cs`
- `Kriegsspiel.AI/Prompts/AmbiguityPrompt.txt`
- `Kriegsspiel.AI/Prompts/NarrationPrompt.txt`
- `Kriegsspiel.AI/Prompts/NarrationSchema.json`
- `Kriegsspiel.AI/Prompts/OrderPrompt.txt`
- `Kriegsspiel.AI/Prompts/OrderSchema.json`
- `Kriegsspiel.Core/Ai/AiPipelines.cs`
- `Kriegsspiel.Core/Ai/AiPromptBuilder.cs`
- `Kriegsspiel.Core/Ai/AiReplayLog.cs`
- `Kriegsspiel.Core/Ai/AiSchemas.cs`
- `Kriegsspiel.Core/Ai/AiStableId.cs`
- `Kriegsspiel.Core/Ai/AiWorldView.cs`
- `Kriegsspiel.Core/Ai/DoctrineOrderFallback.cs`
- `Kriegsspiel.Core/Ai/ILLmClient.cs`
- `Kriegsspiel.Core/Ai/NarrationFallback.cs`
- `Kriegsspiel.Core.Tests/AIAdapterTests.cs`

Сохранено (вне scope удаления): `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs`.

Вне ownership не менялись: `rules.md`, `AGENTS.md`, `todo.md`, `FrictionTable.cs`, `ContentLoader.cs`, `ArbiterIntegrationTests.cs`, `appsettings.json`, `Content/**`. Новых проектов/типов не добавлено.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx` → **Passed! Failed: 0, Passed: 200, Skipped: 0, Total: 200**.
- `grep -R "Kriegsspiel.AI\|UseLlm\|Llm" -n --include='*.cs' --include='*.csproj' --include='*.slnx' --include='*.json' .` → совпадения **только** в не-owned файлах, см. «Остаточные ссылки»:
  - `Kriegsspiel.Core/Content/FrictionTable.cs:14` (`LlmParameters Llm`)
  - `Kriegsspiel.Core/Content/FrictionTable.cs:192` (`class LlmParameters`)
  - `Kriegsspiel.Core/Content/ContentLoader.cs:544` (`f.Llm.FallbackMode`)
  - `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340` (`FrictionTable.LlmParameters`)
- `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → **пусто (exit 1)**, `appsettings.json` без LLM-ключей.
- `grep -RIn "Kriegsspiel.AI" Kriegsspiel.slnx Kriegsspiel.Console/Kriegsspiel.Console.csproj` → **пусто (exit 1)** — проект удалён из решения/ссылок.
- `grep -RIn "Engine" Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.Core.Tests --include='*.cs'` → **пусто (exit 1)**.
- `grep -RIn "AiPipelines|AiPromptBuilder|AiReplayLog|AiSchemas|AiStableId|AiWorldView|DoctrineOrderFallback|ILLmClient|NarrationFallback|LlmOrderCompiler|LlmReportNarrator|LlmAmbiguityInterpreter|AIAdapterTests|StateQueryTools"` по `Core`/`Console`/`Core.Tests` → **пусто (exit 1)** — удалённые типы нигде не живые.
- `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` → присутствует.

## Остаточные ссылки `Llm` (не блок; вне ownership T-64)

После удаления AI-проекта буквальный repo-wide grep `Llm` находит только `FrictionTable.Llm`/`LlmParameters` + их потребителей (`ContentLoader` validation, инициализация в `ArbiterIntegrationTests`). Это legacy-скэффолдинг `FrictionTable`, **не** ссылки на удалённый `Kriegsspiel.AI`; по отчёту `T-52` (`task-T-52-content-v04.md:63`) `FrictionTable` и потребители явно отложены до удаления в `T-65` (`Kriegsspiel.Core/Content/**` + `Kriegsspiel.Core.Tests/**`, Wave 8). Файлы вне ownership `T-64`, поэтому не менялись; эскалация не требуется (план уже содержит `T-65`).

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/7-v04-integration-console-persistence` (после `T-62`). Остаточные `Llm`-токены — не-owned, отложены в `T-65`; verifier может трактовать их как известный вне-scope остаток (PI-024 — «закрытие» не шире фактического покрытия).

## TD-* предложения

- Новых `TD-*` не выявлено. Остаточный `FrictionTable.Llm`/`LlmParameters` — плановый cleanup `T-65`, отдельный `TD-*` не требуется.

## Процесс (трение)

- `FrictionTable.Llm`/`LlmParameters` (Content) и `ArbiterIntegrationTests.Llm` (T-61) остаются после удаления AI, т.к. их ownership — `T-65`/`T-61`; пришлось не трогать, чтобы не нарушить ownership. Стоимость: низко.
- Буквальный grep карточки по `Llm` не может стать пустым без правок вне ownership (до `T-65`); зафиксировано как известный вне-scope остаток. Стоимость: низко.
- `.slnx`/`csproj` правки тривиальны; удаление файлов и полный прогон сборки/тестов заняли один цикл. Стоимость: низко.
