# Implementer handoff — T-56 (round 2)

- **Target:** `T-56` — Интерпретация приказа: `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver`
- **Wave:** Wave 6 (G1)
- **Round:** 2 — исправление блокеров ревью r1 (B1, B2) и реализация решения A1; A2 учтён.
- **Worktree:** `/tmp/opencode/ks-implementer-T-56-r1`
- **Branch:** `task/T-56-ambiguity-understanding` (продолжение r1)
- **Base / sync:** влит `wave/6-v04-core-mechanics@7e0b051` (план r7 + аудит A2) merge-коммитом `6096509`; затем код r2.
- **Предыдущий раунд:** `docs/projectDocs/reports/handoffs/implementer-T-56-r1.md` (`3d83021`); код r1 `1bf22c0`.
- **MR target:** `wave/6-v04-core-mechanics` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` редакция r7 (T-56 усилена: `FailedOutcome == "FailedRejected"`, `A` — снимок в `EffectiveOrder.AmbiguityScore`).

## Дельта r2 (закрытые замечания)

### B1 — `ConflictResolver` Шаг 1: ложный конфликт при `start == target`
- Убрано условие `|| plan.IsEmpty` из `blocked`. `PathPlanner.TryPlan` при `fromZoneId == toZoneId` возвращает `true` с пустым планом (пустой путь существует — §5), поэтому `plan.IsEmpty` ошибочно трактовал «уже в цели» как «путь не существует».
- Теперь конфликт = (`target == forbidden`) ИЛИ (`!TryPlan(...)`, т.е. путь реально не существует). `out _` (план не нужен).
- Регресс-тест `ForbiddenConflict_StartEqualsTarget_IsNotConflict`: юнит в `B`, `hold targetZone=B`, `forbidden=C (≠B)`, `Pedantry>=Init` → нет `Impossible`, `EffectiveOrder` создан, `Outcome == "Executed"`.

### A1 — `A` снимком в `EffectiveOrder.AmbiguityScore`; `Order` не мутируется
- Код уже соответствовал решению A1 (`effective.AmbiguityScore = AmbiguityScorer.Score(order)`; `Order.AmbiguityScore`/структурные поля не меняются, только `Order.Outcome`). Подтверждено и покрыто тестами:
  - `Ambiguity_IsRecordedOnEffectiveOrder`: `EffectiveOrder.AmbiguityScore == AmbiguityScorer.Score(order)`.
  - `Ambiguity_IsSnapshotOnEffectiveOrder_SourceOrderNotMutated`: `Order.AmbiguityScore=0.42` при создании → после доставки `EffectiveOrder.AmbiguityScore == Score(order) == 0.70`, `Order.AmbiguityScore` остаётся `0.42`.
  - `Resolve_LeavesSourceOrderStructureIntact_OnlyOutcomeChanges`: `Intent`/`TargetZoneId`/`Deadline`/`ForbiddenZoneId` исходного `Order` не меняются; изменился только `Outcome`.
  - `AmbiguityScorerTests.Score_IsPublicContract_MatchingBreakdownTotal`: публичный `AmbiguityScorer.Score(Order)` доступен и равен `Breakdown(order).Total` (контракт для `T-59`).
- `Order.cs`/`EffectiveOrder.cs` не трогались (вне ownership).

### B2 / A2 — канонический статус-токен `"FailedRejected"`
- `UnderstandingResolver.FailedOutcome` = `"FailedRejected"` (было `"Failed/Rejected"`).
- Обновлены 3 ожидания в `UnderstandingResolverTests` (`ForbiddenConflict_PedantryAtLeastInit_SendsImpossible`, `Distortion_PedantryAtLeastTwo_SendsClarification`, `DeadlineExpired_PedantryTwoAndLowInit_SendsImpossible`).
- `Executed`/`Distorted` не менялись. `ExecutionResolver.cs:304` (`"Failed/Rejected"`) — **не трогал** (вне ownership T-56; отдельная `T-56a` по решению A2). `rules.md` не менялся.

## Изменённые файлы (ownership, r2)
- `Kriegsspiel.Core/Orders/ConflictResolver.cs` (B1)
- `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs` (B2)
- `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs` (B1/A1/B2 тесты)
- `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs` (A1 — публичный `Score(Order)`)
- `docs/projectDocs/reports/handoffs/implementer-T-56-r2.md` (process-артефакт)

Вне ownership не менялись: `ExecutionResolver.cs`/`ExecutionResolverTests.cs`, `Order.cs`, `EffectiveOrder.cs`, `rules.md`, `AGENTS.md`, `opencode.json`, `todo.md`, чужие ownership-файлы. Merge `6096509` внёс только доки волны (`todo.md` r7, отчёты A1/A2).

## Проверки (команды → результат) — все в worktree r1
- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests"` → **24/24 passed** (было 20 в r1; +1 `AmbiguityScorerTests`, +3 в `UnderstandingResolverTests`).
- `dotnet test Kriegsspiel.slnx --no-build` → **183/183 passed** (r1: 179; +4 новых теста).
- Wave 6 scenario filter (`TransmissionResolverTests|AmbiguityScorerTests|UnderstandingResolverTests|ExecutionResolverTests|CombatResolverTests|FogOfWarTests|ObjectiveEvaluatorTests|EnemyDoctrineTests`) → **86/86 passed**.
- Constraint (PI-025): `git diff --name-only 7e0b051..HEAD -- '*.slnx' '*.csproj'` → пусто; пути `*/Mvp/*` → пусто.
- Constraint (PI-025/027): `git diff 7e0b051..HEAD -- '*.cs' | grep '^+' | grep -E '\b(class|record|struct|interface|enum)\b'` → **NONE** (новых типов нет; только изменения существующих).
- Integration seam (PI-023): `grep -E 'Report\.Create|new Report\(|_reports\.Create\(|_factory\.Create\('` по production-файлам T-56 → **NONE**; донесения идут через `_reports.CreateWithHonesty`.
- Compile seam (PI-023): `IUnderstandingResolver` и `new UnderstandingResolver()` сохранены; full build компилирует чужие тестовые файлы без правок.

## Статус
`ready_for_verifier` — после per-task проверки и merge в `wave/6-v04-core-mechanics`.

## TD-* предложения (не правил `tech-debt.md`, вне ownership)
- Унаследовано из r1: `Order.AmbiguityScore` `init`-only → `A` нельзя сохранить в исходный `Order`; метрика T-59 должна считать `AmbiguityScorer.Score(order)` (уже закреплено решением A1/планом r7).
- Вне T-56: `ExecutionResolver.cs:304` (`"Failed/Rejected"`) требует приведения к `"FailedRejected"` — вынесено в `T-56a` (решение A2).

## Процесс (трение)
- Merge wave@7e0b051 → task был без конфликтов (волна добавила только доки: `todo.md` r7 + отчёты A1/A2).
- Тест A1: `A(target==null, deadline==null)==0.85`, а не `0.70` (0.70 — только missing target). Ориентир из handoff architect («target==null & Move → 0.70») уточнён: тест использует `deadline=450` для изоляции веса missing target. Стоимость: низко.
