# Implementer handoff — T-65 (round 1)

- **Target:** `T-65` — Удаление временного extended-scaffolding
- **Wave:** Wave 8 (G1)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-65-r1`
- **Branch:** `task/T-65-extended-scaffolding-removal` (от `wave/8-cleanup-docs@06e8603ff555d71d222f15a592bffc3908f60e5a`)
- **MR target:** `wave/8-cleanup-docs` (implementer не мержит)
- **Карточка:** `docs/projectDocs/todo.md` (Wave 8, `T-65`, `:768-812`); launch plan r8 (`:846`, `:855`); сценарий волны `:179-190`; gate r2 `docs/projectDocs/reports/handoffs/verifier-gate-wave8-r2.md` @ `verifier/wave8-gate-r2@c3052c8`.
- **Канон:** `docs/gameDocs/rules.md` v0.4 (не менялся); `AGENTS.md`/`todo.md` не менялись.

## Дельта (round 1, первичная реализация)

Удалён временный extended-scaffolding v0.4-чистки: extended-типы/enum-значения, их поля и потребители (Core/Console/Persistence/Tests), очищены `Content/friction.json` и `Content/reports.json`. Production-резолверы используют только unit-aware `IReportFactory.CreateWithHonesty`; legacy string-based `IReportFactory.Create` удалён. Сборка и полный набор тестов зелёные, обязательные grep/pathspec-проверки карточки пусты.

## Что сделано (по пунктам «Что сделать»)

1. **Удалены extended-типы/enum-значения:** `Cargo`/`CargoType`, `CivilianGroup`, `ContactGeometry`/`ContactClass`, `PendingCasualty`, `OrderBranch`/`BranchCondition`/`BranchAction`/`BranchEvaluationContext`/`OrderBranchRules`, `MovementMode`, `OrderConstraint`, `MovableObject`/`MovableObjectState`/`PrisonerStatus`; удалён extended-only `Arbitration/ContactGeometryResolver.cs`. Также удалены extended-значения `OrderIntent` (оставлены move/hold/recon), `Misinterpretation` (None/ShiftZone/ChangeIntent), `Posture` (March/Defend/Attack), `ObjectiveType.EvacuateCivilians`/`BlockEvacuation`.
2. **Упрощены доменные типы:** `Unit` (убраны `Morale`, `Fatigue`, `Captured`, `PoorControl`, `AttentionEdgeId`, `MoveEdgeId`); `Order`/`EffectiveOrder` (убраны `MovementMode`, `Constraints`, `Branches`, `SelectedBranch`, `PoorControlInducing`); `Zone` (убраны `Cargo`, `Civilians`, `HasCargo`, `CargoAmount`); `GameState` (убраны `PendingCasualties`); `GameEvent` (убраны `PendingCasualties`, `PoorControlEntered`, `PoorControlExited`); `Objective` (убраны `SafeZone`, `CivilianGroupId`). `HasValidStructure` сохранён (упрощён до проверки `ToUnitId`), чтобы не ломать cross-task тест.
3. **`ContactGeometryResolver` удалён**; ссылок из DI/резолверов/рендеров не осталось. `CombatResolver` больше не сбрасывает contact-geometry поля.
4. **Тесты:** удалены/переписаны проверки удалённых механик (morale/fatigue/captured/pending casualties/PoorControl metrics/legacy `IReportFactory.Create`); добавленных типов нет; v0.4-инварианты зелёные.
5. **Единый путь создания донесений:** `IReportFactory` содержит только `CreateWithHonesty`; legacy `Create` удалён из контракта и `ReportFactory`. Все production-резолверы (`ExecutionResolver`, `UnderstandingResolver`, `ReconResolver`, `CombatResolver`, `CourierPool`/`TransmissionResolver`) используют `CreateWithHonesty`; прямых `Report.Create(`/`_reports.Create(`/`_factory.Create(` в `Kriegsspiel.Core/Arbitration` нет. `DeterministicRandomSource` сохранён.
6. **Конфигурация:** `Content/friction.json` очищен от `movement.*` (все режимы), `combat.collision`/`combat.moraleLossPerTenPercentStrength`/`combat.combatEffective`/`combat.capture*`/`combat.entrenchment*`/`combat.poorControl`/`combat.flank|rearMoralePenalty`, `supply`, `capture`, `civilians`, `llm`, `difficultyProfiles`, `orders.maxBranches`. `Content/reports.json` — убраны placeholders `morale`/`fatigue`. `FrictionTable`/`ContentLoader`/`ReportTemplates` приведены в соответствие; v0.4-значения (hq/orders/combat.position/recon/reports) сохранены; `ContentLoaderTests` зелёные. `UnmappedMemberHandling.Skip` остаётся, но остаточных extended-ключей нет (grep пуст).

## Изменённые/удалённые файлы (ownership)

Изменены (все в пределах `Владеет файлами` T-65):
- `Kriegsspiel.Core/Domain/{Unit,Order,EffectiveOrder,GameState,Zone,GameEvent}.cs`
- `Kriegsspiel.Core/Orders/{ConflictResolver,Misinterpretation}.cs`
- `Kriegsspiel.Core/Arbitration/{Arbiter,CombatResolver,CourierPool,ExecutionResolver,ReconResolver,UnderstandingResolver}.cs`
- `Kriegsspiel.Core/Assessment/MetricCalculator.cs`
- `Kriegsspiel.Core/Content/{FrictionTable,ContentLoader,Objective,ReportTemplates}.cs`
- `Kriegsspiel.Core/Contracts/{IGameRules,IReportFactory}.cs`
- `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
- `Kriegsspiel.Core/Persistence/{UnitDtos,OrderDtos,ZoneDtos,CourierDtos,GameStateDto,GameStateMapper,GameEventDto}.cs`
- `Kriegsspiel.Console/Commands/JournalRenderer.cs`
- `Kriegsspiel.Core.Tests/{ArbiterIntegrationTests,CombatResolverTests,DomainInvariantsTests,ExecutionResolverTests,ObjectiveEvaluatorTests,PersistenceTests,ReportTests,TransmissionResolverTests,Fixtures/TestContent}.cs`
- `Content/friction.json`, `Content/reports.json`
- `docs/projectDocs/reports/handoffs/implementer-T-65-r1.md` (process-артефакт)

Удалены:
- `Kriegsspiel.Core/Domain/{Cargo,CivilianGroup,ContactGeometry,PendingCasualty,MovableObject}.cs`
- `Kriegsspiel.Core/Orders/OrderBranch.cs`
- `Kriegsspiel.Core/Arbitration/ContactGeometryResolver.cs`

Вне ownership не менялись: `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md`, `Kriegsspiel.Console/{Program.cs,Startup/**,Persistence/**}`, `Content/scenarios/**`. Новых проектов/типов не добавлено.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Passed! Failed: 0, Passed: 209, Skipped: 0, Total: 209**.
- `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` → **пусто (exit 0)**.
- `git diff wave/8-cleanup-docs...HEAD -- '*.cs'` + `grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → **пусто (exit 1)**, добавленных объявлений типов нет (только удаления/изменения).
- `grep -R "ContactGeometry\|OrderBranch\|MovementMode\|OrderConstraint\|PendingCasualt\|Cargo\|CivilianGroup\|Morale\|Fatigue\|PoorControl\|Captured" -n --include='*.cs' Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.Core.Tests` → **пусто (exit 1)**.
- `grep -R "Report.Create(\|_reports.Create(\|_factory.Create(" -n --include='*.cs' Kriegsspiel.Core/Arbitration` → **пусто (exit 1)**.
- `grep -nE '"timeMultiplier"|"detectability"|"fatigueDelta"|"poorControl"|"moraleLossPerTenPercentStrength"|"flankMoralePenalty"|"rearMoralePenalty"|"captureBaseChance"|"captureEncircledBonus"|"captureInitiativePenalty"|"entrenchmentRatePerStep"|"entrenchmentCap"|"supply"|"capture"|"civilians"|"llm"|"difficultyProfiles"|"morale"|"fatigue"' Content/friction.json Content/reports.json` → **пусто (exit 1)**.
- `git status --short` → только owned-файлы + handoff; `AGENTS.md`/`rules.md`/`todo.md` не изменены.

## Учтённые наблюдения gate r2

- Наблюдение 1 (grep-токены не покрывали под-ключи `combat.combatEffective`/`readinessDelta`): блоки удалены **целиком**, поэтому остаток невозможен; regex карточки не расширялся (scope не менялся).
- Наблюдение 4 (`'*.cs'` diff требует ручного просмотра): выполнена машинная проверка `git diff ... -- '*.cs' | grep '^\+.*\b(class|record|...)\b'` — пусто.

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/8-cleanup-docs`. Задача `T-66` не начиналась, merge не выполнялся, `main`/wave-ветка не трогались.

## TD-* предложения

- Новых `TD-*` не выявлено. Расширенные, но не входящие в обязательный список `T-65` поля/события (например `CommanderLost`, `Training`, `Concealed`, `ZoneControlChanged`, `CamouflageRevealed`, `GuardRelieved`, `EdgeDestroyed`, `OrderSuperseded`, `ReportKind`-значения `CivilianRumor`/`Interrogation`/`Loss`/`Contradiction`) оставлены, т.к. не входят в перечень расширения/формальные grep-токены карточки и используются persistence-тестами; отдельный `TD-*` не требуется.

## Процесс (трение)

- Низкое: часть extended-членов (`Morale`/`Fatigue`/`Captured`/`PoorControl`) широко использовалась в тестовых фикстурах разных задач; правки ограничены ownership T-65 (`Kriegsspiel.Core.Tests/**`).
- Низкое: `IReportFactory.Create` использовался в `ReportTests`/`PersistenceTests`; удаление legacy-контракта потребовало перевести тесты на `CreateWithHonesty`/`NormalizeConfidence`.
