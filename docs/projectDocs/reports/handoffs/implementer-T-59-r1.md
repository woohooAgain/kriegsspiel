# Implementer handoff — T-59 (round 1)

- **Target:** `T-59` — Победа, AAR и метрики
- **Wave:** Wave 6 (G2)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-59-r1`
- **Branch:** `task/T-59-victory-aar-metrics` (от `wave/6-v04-core-mechanics@dbdaaa5`)
- **Base / sync:** `dbdaaa5` (= `wave/6-v04-core-mechanics`, влиты T-55/T-56/T-57/T-58/T-56a, план r7).
- **Code commit:** `94ca0bb`
- **MR target:** `wave/6-v04-core-mechanics` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` r7, `T-59` (`:500-527`); сценарий `:143`; канон `rules.md §7` (`:96-106`).
- **Решения:** A1 `architect-T-56-a1-resolution-r1.md`; A2 `rules-auditor-A2-status-string-r1.md` + `T-56a`.

## Что сделано

1. **`ObjectiveEvaluator` → §7.** В `EndMinute` считается `Score = Σ W_v * StateScore(v)` без нормализации; `StateScore(v)`: Achieved=1.0 (есть player-юниты с `IsCombatEffective==true`, нет боеспособного enemy), Contested=0.5 (боеспособные с обеих сторон), Failed=0.0 (player-боеспособных нет). Победа — `Score >= WinThreshold` (`Scenario.WinThreshold`, fallback `0.7`; `VictoryThreshold` больше не читается). Юниты на ребре (`IsOnEdge`) в контроль узла не входят.
2. **`AfterActionReport` → per-order срез.** Добавлены `Orders` (исходные `Order`) и `EffectiveOrders` (снимок `GameState.EffectiveOrders`); `CreatedMinute`/`SentMinute`/`DeliverAt`/`Outcome` читаются как есть (движок уже выставляет `SentMinute/DeliverAt = null` для неотправленных/потерянных). `Order` не мутируется; `A` в AAR не кэшируется и не пересчитывается в `Order`.
3. **`MetricCalculator` → ровно 3 метрики §7** (`MetricSnapshot`, 3 свойства):
   - `OrderDelay`: `avg(DeliverAt - CreatedMinute)` по приказам с непустым `DeliverAt` (+ `DeliveredOrders`);
   - `Ambiguity`: `state.Orders.Count(o => AmbiguityScorer.Score(o) > 0) / state.Orders.Count` — из исходных `Order`, включая недоставленные/отклонённые, без `EffectiveOrder` и без чтения кэша `Order.AmbiguityScore`;
   - `Failures`: доля `Outcome` строго `"Distorted"` или `"FailedRejected"` (единый токен, alias `"Failed/Rejected"` не учитывается; enum не вводился).
   - Расширенные вычисления `MetricCalculator` (Reaction/PoorControl/Initiative/Literalism/Discrepancies/Civilians) удалены из MVP-пути; их record-типы оставлены как scaffolding — удаление `T-65`. `MetricOptions`/ctor-сигнатура сохранены для compile seam.
4. **`ObjectiveEvaluatorTests` переписаны** под v0.4: контроль по `IsCombatEffective`; взвешенный Score и `WinThreshold`; Contested=0.5; per-order AAR-поля; 3 метрики; A из `AmbiguityScorer.Score` без EffectiveOrder/кэша; failure-бакет без alias.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`
- `Kriegsspiel.Core/Assessment/AfterActionReport.cs`
- `Kriegsspiel.Core/Assessment/MetricCalculator.cs`
- `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-59-r1.md` (process-артефакт)

Вне ownership не менялись: `ExecutionResolver.cs`, `AmbiguityScorer.cs`, `Order.cs`, `EffectiveOrder.cs`, `rules.md`, `AGENTS.md`, `todo.md`, чужие тестовые файлы. Новых типов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ObjectiveEvaluatorTests"` → **6/6 passed**.
- `dotnet test Kriegsspiel.slnx` → **197/197 passed** (полный прогон, без регрессий T-55/T-56/T-56a/T-57/T-58).
- Wave 6 scenario filter (`TransmissionResolverTests|AmbiguityScorerTests|UnderstandingResolverTests|ExecutionResolverTests|CombatResolverTests|FogOfWarTests|ObjectiveEvaluatorTests|EnemyDoctrineTests`) → **100/100 passed**.
- Constraint (PI-025): `git diff --name-only dbdaaa5 -- '*.slnx' '*.csproj'` → **пусто**; пути `*/Mvp/*` → **пусто**.
- Constraint (PI-025/027): `git diff dbdaaa5 -- '*.cs' | grep -E '^\+[^+].*\b(class|record|struct|interface|enum)\b'` → **0** (новых типов нет; объявления существующих record-типов оставлены как контекст/изменение).
- A2/alias: `grep -E 'Failed/Rejected'` по production-файлам T-59 → **NO_ALIAS_IN_PRODUCTION**.
- A1/кэш: `grep -E '\.AmbiguityScore'` по production-файлам T-59 → **NO_CACHED_AMBIGUITY_PROPERTY_READ**.
- Seam: `grep -E 'Report\.Create|new Report\(|_factory\.Create|_reports\.Create'` по файлам T-59 → **NO_LEGACY_REPORT_PATH** (T-59 донесений не создаёт).

## Покрытие утверждений карточки (тесты)

- `ControlStates_FollowCombatEffectiveness` — Achieved/Contested/Failed по §7 на `IsCombatEffective`, а не на сыром strength.
- `Score_IsWeightedSumOfStateScores_AndUsesWinThreshold` — `Score=Σ W*StateScore`, порог из `WinThreshold` (не `VictoryThreshold`).
- `ContestedState_CountsHalfScore` — Contested=0.5 и победа при Score>=порога.
- `Metrics_ExposeExactlyThreeV04Metrics` — 3 свойства `MetricSnapshot`; avg-задержка; доля `A>0`; доля Distorted/FailedRejected; alias не считается; `Order.AmbiguityScore` не влияет.
- `AfterActionReport_CapturesOrderAndEffectiveFields` — created/sent/deliverAt/original/effective/outcome; null-поля неотправленного/потерянного; knowledge не меняется.
- `Ambiguity_UsesScorerForOriginalOrders_NotCachedScore` — A считается по исходным `Order` без `EffectiveOrder` и без кэша.

## Остаточное наблюдение (не блок)

- `crossing_01` (контент `T-52`, вне ownership) содержит non-zone цель `PreserveStrength` (weight 0.4). `ObjectiveEvaluator` оценивает её бинарно по `IsCombatEffective`/`MinPercent`, чтобы порог победы сценария оставался достижимым; zone-цели строго по §7. Если v0.4-канон требует только zone-цели — это вопрос контента к `T-52`/`T-65`, не расширение механики.

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/6-v04-core-mechanics`.

## TD-* предложения

Нет. `MetricSnapshot`/`MetricOptions` и extended record-типы оставлены как временный scaffolding (удаление — `T-65`); новых типов не добавлялось.

## Процесс (трение)

- «Ровно 3 метрики» при запрете новых типов: третья метрика переиспользует существующий `AmbiguityMetrics` (`Failures.AmbiguousOrders` = число failure-приказов). Альтернатива — новый record — запрещена. Стоимость: низко.
- Constraint «нет новых объявлений»: чтобы pathspec-проверка не давала ложных `+record` для изменённых существующих типов, первые строки объявлений `OrderDelayMetrics`/`MetricSnapshot` оставлены неизменными (менялись только внутренние поля). Стоимость: низко.
- `Scenario.VictoryThreshold` (временный alias `T-52`) больше не читается; используется `WinThreshold` (`T-59` закрывает cleanup-часть).
