# Implementer handoff — T-62 (round 1)

- **Task:** T-62 — Консоль, DI и игровой цикл (Wave 7, group G3)
- **Target:** Wave branch `wave/7-v04-integration-console-persistence` (base `c537298`)
- **Branch:** `task/T-62-console-game-loop`
- **Worktree:** `/tmp/opencode/ks-implementer-T-62-r1`
- **Code commit:** `37dee15`
- **MR:** task branch → `wave/7-v04-integration-console-persistence` (implementer не мержит)
- **Status:** `ready_for_verifier`

## Дельта
Первый раунд (initial implementation).

## Что сделано (по карточке)
1. **DI (`Startup/ServiceRegistration.cs`)** — только v0.4-типы: `ContentLoader`, `ScenarioBundle`, `FrictionTable`, `DeterministicRandomSource` (как `IRandomSource`) + `Random(seed)`, `IGameRules`, `TransmissionResolver`/`CourierPool`, `UnderstandingResolver`, `ExecutionResolver`, `CombatResolver`, `ReconResolver`, `ReportFactory`, `KnowledgeUpdater`, `ObjectiveEvaluator`, `EnemyDoctrine`, `Arbiter` (через актуальный ctor `T-61`, с `Scenario` для `ObjectiveEvaluator`), renderers/save-load/commands. Удалены `using Kriegsspiel.AI` и все LLM/AI-регистрации (`ILlmClient`, `LlmReportNarrator`, `LlmOrderCompiler`, `AiReplayLog`, etc.).
2. **`appsettings.json`** — удалены `UseLlm` и весь блок `Llm`; остаются `ContentRoot`/`Scenario`/`Seed`.
3. **`Startup/GameLoop.cs`** — меню из 9 действий; `ПРИКАЗ` только в CommandPhase (`now % 30 == 0`); `ВРЕМЯ` → `Arbiter.AdvanceTo(now+30)`; вывод доставленных донесений и результата `Evaluation`; на каждом CommandPhase enemy-приказы через `EnemyDoctrine` (`EnemyDoctrineInput` из состояния/сценария); dual-engine/`Engine`-флага нет; `ВЫЙТИ` завершает цикл с сообщением `Сценарий завершён.`.
4. **`Commands/OrderBuilder.cs`** — только `Move/Hold/Recon`; целевая зона (targetZone), deadline, forbiddenZone; предпросмотр `A`/`P` (`AmbiguityScorer` + `UnderstandingResolver.Probability`); без ветвей/ограничений/режимов движения/7 слотов; цели — только топология/свои юниты, скрытая истина enemy не читается. Id приказа детерминированный (`player:<minute>:<unit>:<seq>`).
5. **Fixtures** — `Kriegsspiel.Console/Fixtures/test_01.stdin` и `crossing_01.stdin`: байтовые keystroke-последовательности (`\x1b[B` вниз, `\r` Enter), подаются в stdin `script`. `test_01`: ОБСТАНОВКА → КАРТА (вход/выход) → ПРИКАЗ (defaults) → ВРЕМЯ×2 → СОХРАНИТЬ → ЗАГРУЗИТЬ → ВЫЙТИ. `crossing_01`: ОБСТАНОВКА → ЖУРНАЛ → ВЫЙТИ.
6. `Program.cs` не менялся (уже только DI + `GameLoop.Run()`); новых типов/проектов нет.

## Изменённые файлы (ownership)
- `Kriegsspiel.Console/Startup/ServiceRegistration.cs`
- `Kriegsspiel.Console/Startup/GameLoop.cs`
- `Kriegsspiel.Console/Commands/OrderBuilder.cs`
- `Kriegsspiel.Console/appsettings.json`
- `Kriegsspiel.Console/Fixtures/test_01.stdin` (новый)
- `Kriegsspiel.Console/Fixtures/crossing_01.stdin` (новый)

Другие файлы не трогались (в т.ч. `Kriegsspiel.Console.csproj` — ссылка на `Kriegsspiel.AI` остаётся для `T-64`).

## Проверки (команды → результат)
- `dotnet build Kriegsspiel.slnx` → **succeeded**, 0 warnings/0 errors.
- `dotnet test Kriegsspiel.slnx` → **210 passed**, 0 failed.
- `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/mvp-smoke-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` → exit **0**; лог содержит `Сценарий завершён.`, `Сохранение загружено.`, `Предпросмотр: A = …; P = …`.
- `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/mvp-smoke-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` → exit **0**; лог содержит `Сценарий завершён.`, таблицу `Журнал`, `ОБСТАНОВКА`.
- `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → пусто (exit 1).
- `grep -rn "UseLlm|Engine|Kriegsspiel.AI" Kriegsspiel.Console --include=*.cs` → пусто (exit 1).
- Логи: `/tmp/opencode/mvp-smoke-test_01.log`, `/tmp/opencode/mvp-smoke-crossing_01.log`.
- В saved JSON игрока: `intent=Move`, `targetZoneId=OBJ`, `forbiddenZoneId=null`, `id=player:360:1IR:1`.

## Наблюдение вне scope (для verifier/architect)
- **Wave-детерминизм (todo.md:162) не достигается из-за Core:** два прогона `test_01` с одинаковым seed дают разные `saves/*.json`. Diff (44 строки) — только `Report.Id` (и производные `reportId`/`factKey "report:<id>"`). Причина: `Kriegsspiel.Core/Domain/Report.cs` инициализирует `Id = Guid.NewGuid()` при создании донесений (`ReportFactory`/`Resolution`), ownership `T-50`/`T-61`, вне файлов `T-62`.
- Предложение **TD/T-***: сделать `Report.Id` детерминированным (например, от `eventMinute`+`sourceId`+`factKey`+seq) в Core — иначе wave-критерий «saved JSON совпадает» невыполним независимо от TTY-фикстур. Эскалация: `architect`/owning `T-*`.
- Игровой `Order.Id` для игрока сделан детерминированным в `OrderBuilder` (в рамках ownership), чтобы уменьшить diff.

## TD-предложения
- `TD (candidate): deterministic Report.Id in Core` — см. выше (вне scope T-62).

## Процесс (трение)
- **Низко/средне:** поведение `script`-pty при длинных сериях подряд идущих Enter перед блоком стрелок нестабильно (потеря/«фантомное» дублирование стрелок). Обход в фикстуре — разделять Enter-серии игнорируемым `SelectionPrompt`-ом `\x1b[C` (right arrow). Стоит зафиксировать в скилле `scenario-evidence` как рекомендацию для keystroke-fixtures.
- **Средне:** `dotnet run` берёт cwd из оболочки — `Content/` и `saves/` резолвятся от корня репозитория; это ок для smoke-команд из карточки.
