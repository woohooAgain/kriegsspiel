# Implementer handoff — T-60 (round 1)

- **Target:** `T-60` — Скриптовый противник
- **Wave:** Wave 6 (G3)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-60-r1`
- **Branch:** `task/T-60-scripted-enemy` (от `wave/6-v04-core-mechanics@eb8e201`)
- **Base / sync:** `eb8e201` (= `wave/6-v04-core-mechanics`, влиты T-56a/T-55/T-56/T-57/T-58/T-59, план r7).
- **MR target:** `wave/6-v04-core-mechanics` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` r7, `T-60` (`:487-509`); сценарий волны `:131-132`; compile/integration seam `:123-124`; канон `rules.md §2 P-01` (`:16-21`), §7 победа (`:96-106`).
- **Решения Wave 6:** A1 (`AmbiguityScorer.Score(Order)`, `Order` не мутируется) — `EnemyDoctrine` `AmbiguityScore` не проставляет; A2 (единый `"FailedRejected"`) — `EnemyDoctrine` статусы не пишет; T-56a/`CreateWithHonesty` — `EnemyDoctrine` донесений не создаёт, только `Order`.

## Что сделано

1. **`EnemyDoctrine` → детерминированный скриптовый контроллер enemy (без LLM).** На CommandPhase (`Author(EnemyDoctrineInput)`) возвращает enemy-приказы в том же `Order`-формате v0.4: только `Move`/`Hold`/`Recon`, `TargetZoneId`, `Deadline` (= `minute + 2*TurnMinutes` с клампом к `EndMinute`), `ForbiddenZoneId`, детерминированные `Id = "enemy:<minute>:<unitId>"`, `CreatedMinute`/`IssuedAt` = минута фазы. `Minute % TurnMinutes != 0` → `ArgumentException` (только CommandPhase).
2. **Детерминизм по seed/минуте.** Тай-брейк равновесных целей через `IRandomSource.NextInt`; сортировка юнитов по `Id` (`StringComparer.Ordinal`); никакой зависимости от `System.Random`/времени. Одинаковый seed+input → одинаковые приказы; в сквозном прогоне одинаковый seed → одинаковый summary.
3. **Только знание/топология, не скрытая истина.** `EnemyDoctrineInput` принимает собственные `EnemyUnitView` (фильтр по `Faction`), `EnemyZoneView` (топология), `EnemyObservation` (из `Report`: `ObservedZoneId`, `ReportedEnemyStrength`, `Confidence`) и `EnemyObjectiveView`. Нет свойств `GameState`/`Unit`/`Zone`. `EnemyObservation.FromReport` не читает extended `Facts`.
4. **Удалён LLM/ extended-view scaffolding в существующем файле (без новых типов).** Удалены `IEnemyOrderCompiler`, `EnemyZoneObjectView`, `Resolve`/`UsesDoctrine`/`Fallback`, `FrictionTable`-вход, extended-поля (`MovementMode`/`Constraints`/`Branches`/`AmbiguityScore`/`Concealed`/`Objects`) и private `WeightedZone`/`TargetChoice`. Существующие view-типы (`EnemyUnitView`/`EnemyZoneView`/`EnemyObservation`/`EnemyObjectiveView`/`EnemyDoctrineInput`/`EnemyDoctrine`) переделаны/упрощены. Новых типов/проектов нет.
5. **`EnemyDoctrineTests` переписаны под v0.4.** Валидные Move/Hold/Recon приказы; детерминизм; независимость от скрытой истины; запрет не-CommandPhase; `EnemyObservation.FromReport`; типовая защита входа; **сквозной прогон `test_01` до `endMinute`** через `Arbiter` и реальные резолверы (`TransmissionResolver`/`UnderstandingResolver`/`ExecutionResolver`/`CombatResolver`, `IReportFactory.CreateWithHonesty`-путь T-56a), враг подчиняется тем же резолверам; победа/поражение считается `ObjectiveEvaluator`; два прогона с одинаковым seed совпадают.
6. **Детерминированный `Order` без мутаций `Order`-контракта.** `Order.Id` задаётся явно (устраняет `Guid`-недетерминизм в EventLog для enemy-приказов); `AmbiguityScore` не пишется.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
- `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-60-r1.md` (process-артефакт)

Вне ownership не менялись: `rules.md`, `AGENTS.md`, `todo.md`, `Arbiter.cs`, резолверы T-55/T-56/T-57/T-58/T-59/T-56a, `Order.cs`/`EffectiveOrder.cs`, `ServiceRegistration`/`Arbiter` (Wave 7). Новых типов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests"` → **7/7 passed**.
- `dotnet test Kriegsspiel.slnx` → **196/196 passed** (без регрессий влитых T-55/T-56/T-56a/T-57/T-58/T-59).
- Wave 6 scenario filter (`TransmissionResolverTests|AmbiguityScorerTests|UnderstandingResolverTests|CombatResolverTests|FogOfWarTests|ObjectiveEvaluatorTests|EnemyDoctrineTests`) → **79/79 passed**.
- Constraint (PI-025): `git diff --name-only eb8e201 -- '*.slnx' '*.csproj'` → **пусто**; `git diff --name-only eb8e201 | grep -E '(^|/)Mvp/'` → **NO_MVP_PATHS**.
- Constraint (PI-025/027): `git diff eb8e201 -- '*.cs' | grep -E '^\+[^+].*\b(class|record|struct|interface|enum)\b'` → **пусто** (новых объявлений типов нет; в diff только удаления `EnemyZoneObjectView`/`IEnemyOrderCompiler`/`WeightedZone`/`TargetChoice` и правки существующих).
- LLM/legacy: `grep -niE 'llm|compiler|Resolve\(|Fallback|UsesDoctrine'` по `EnemyDoctrine.cs` → **NO_LLM_REFERENCES**; `grep -E 'CreateWithHonesty|\.Create\(|new Report|Report\.Create|MovementMode|OrderConstraint|OrderBranch|FrictionTable'` → **NO_LEGACY_EXTENDED_REFERENCES**.
- Seam: `EnemyDoctrineTests` используют только публичные `EnemyDoctrine(IGameRules, IRandomSource)`, `Author`, `IsValidOrder`, view-типы; `ArbiterIntegrationTests` (T-61) и `ServiceRegistration`/`Arbiter` не менялись и не зависят от удалённых членов (build/test зелёные).

## Покрытие утверждений карточки (тесты)

- `Author_OnCommandPhase_ProducesOnlyV04IntentsWithValidTargets` — Move/Hold/Recon, targetZone, deadline, forbiddenZone; валидность `IsValidOrder`; детерминированные id/минуты.
- `Author_SameSeed_IsDeterministic` — одинаковый seed+input → идентичные приказы.
- `Author_DoesNotDependOnHiddenTruth` — изменение скрытой позиции Blue-юнита не меняет enemy-приказы.
- `Author_RejectsNonCommandPhase` — не-CommandPhase отклоняется.
- `EnemyObservation_FromReport_ExposesOnlyReportedKnowledge` — наблюдение только из полей донесения, скрытой истины нет.
- `Input_DoesNotExposeHiddenTruthTypes` — `EnemyDoctrineInput` без `GameState`/`Unit`/`Zone`.
- `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated` — сквозной прогон до `endMinute` воспроизводим; enemy-приказы доставлены/исполнены; донесения доставлены; `ObjectiveEvaluator` считает Score/победу; одинаковый seed → одинаковый summary.

## Остаточное наблюдение (не блок)

- Сквозной тест `T-60` использует публичный `Arbiter.AdvanceTo` как драйвер цикла (Arbiter — ownership `T-61`, Wave 7). `EnemyDoctrine` от Arbiter не зависит; если `T-61` изменит форму `Arbiter`, тестовый драйвер может потребовать адаптации в рамках `T-61` (compile seam, PI-023). Продуктовый код `T-60` стабилен.

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/6-v04-core-mechanics`.

## TD-* предложения

Нет. Новых продуктовых/кодовых находок вне scope нет.

## Процесс (трение)

- «Полный прогон до endMinute» при ownership только `EnemyDoctrine.cs`/`EnemyDoctrineTests.cs`: использован существующий `Arbiter` как драйвер (без правок), резолверы — как зависимости. Стоимость: низко.
- Детерминизм EventLog: `Order.Id` задан явно у enemy-приказов; `Report.Id` (Guid внутри `ReportFactory`) в summary не сравнивается — проекция события/донесения без случайных id. Стоимость: низко.
- Запрет новых типов в тестах: вместо нового `record RunOutcome` использован `ValueTuple`; существующий `OrderShape`/`RulesStub` сохранены (правки, не добавления). Стоимость: низко.
