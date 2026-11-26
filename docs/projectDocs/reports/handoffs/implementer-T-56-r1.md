# Implementer handoff — T-56 (round 1)

- **Target:** `T-56` — Интерпретация приказа: `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver`
- **Wave:** Wave 6 (G1)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-56-r1`
- **Branch:** `task/T-56-ambiguity-understanding`
- **Base:** `wave/6-v04-core-mechanics@04ae55b`
- **Code commit:** `1bf22c0` (feat T-56); handoff commit follows on the same branch
- **MR target:** `wave/6-v04-core-mechanics` (not merged by implementer)

## Дельта / закрытые замечания
- Первый раунд, замечаний verifier нет. Реализация v0.4 §5 с нуля вместо extended-логики.

## Что сделано (по карточке)
1. `AmbiguityScorer`: `A = 0`; `+0.70` при `TargetZoneId == null && Intent != Hold`; `+0.15` при `Deadline == null && Intent == Move`; `P = clamp(0.03 + A*(1 + 0.15*Pedantry - 0.10*Init), 0.03, 0.90)` (в `UnderstandingResolver.Probability`). Расчёт `A` не зависит от legacy `FrictionTable`/`OrderScoringContext`; публичные перегрузки `Score`/`Breakdown` сохранены для compile seam (`OrderBuilder`, `Kriegsspiel.AI`).
2. `ConflictResolver`: Шаг 1 (forbidden) — если `target != null` и (`target == forbidden` или путь до target с фильтром forbidden не существует): при `Pedantry >= Init` → `Impossible`; иначе `DropForbidden` (сброс forbidden и переход к Шагу 2). Для плана используется фактический узел (`EdgeToZoneId` на ребре).
3. `UnderstandingResolver`: Шаг 2 — ровно один `rng.NextDouble()`; `triggered = A > 0 && roll < P`; при `Pedantry >= 2` → `EffectiveOrder = null`, defense, `ClarificationRequest` (`ReportKind.Request`); иначе `target == null` → случайный смежный узел (recon — узел через ребро от смежного), `target != null` → swap move/hold.
4. Deadline: `t > Deadline`, цель не достигнута, `Pedantry >= 2 && Init <= 1` → `EffectiveOrder = null`, defense, `ImpossibleOrder`.
5. `PendingOrder`: на ребре приказ не исполняется сразу (`Commit` пишет `EffectiveOrder` и `unit.PendingOrder`, без `OrderAccepted`); новый приказ перезаписывает pending; подготовленный `EffectiveOrder` будет применён `ExecutionResolver.OnMove` по завершении ребра (`s.EffectiveOrders[pending.Id]`).
6. `Order.Outcome`/`EffectiveOrder.Outcome`: `Executed`, `Distorted`, `Failed/Rejected`; искажение помечается существующим `Misinterpretation` + `OrderMisinterpreted`; новых event/record-типов нет.
7. Донесения (`Impossible`, `Request`, `Status` при искажении) создаются только через `IReportFactory.CreateWithHonesty` с `honesty = unit.Traits.ReportHonesty`, `ObservedZoneId = текущий узел`, `observedEnemies` узла → `ReportedOwnStrength` по §6, `ReportedEnemyStrength` 0/сумма.
8. Тесты переписаны под v0.4: `AmbiguityScorerTests`, `UnderstandingResolverTests`; удалены проверки extended-ветвей/ограничений/режимов; добавлены проверки §5/§6 и pendingOrder.

## Изменённые файлы (ownership)
- `Kriegsspiel.Core/Orders/AmbiguityScorer.cs`
- `Kriegsspiel.Core/Orders/ConflictResolver.cs`
- `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs`
- `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs`
- `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs`

`Kriegsspiel.Core/Orders/Misinterpretation.cs` и `Kriegsspiel.Core/Arbitration/IUnderstandingResolver.cs` — в ownership, но не изменялись: существующих значений/формы достаточно (сохранён compile seam).

## Проверки (команды → результат)
- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 warnings, 0 errors.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests"` → Passed 20/20.
- `dotnet test Kriegsspiel.slnx --no-build` → Passed 179/179 (полный набор, включая `EnemyDoctrineTests`/`ArbiterIntegrationTests` compile seam).
- Constraint (PI-025): `git diff --name-only 04ae55b -- '*.slnx' '*.csproj'` → пусто (новых проектов нет).
- Constraint (PI-025): `git diff 04ae55b -- '*.cs' | grep -E '^\+.*(class|record|struct|interface|enum) [A-Za-z_]'` → пусто (новых объявлений типов нет; `ConflictOutcome`/`ConflictResolution` — изменения существующих типов).
- Integration seam (PI-023): `grep -n "CreateWithHonesty" Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs` → `_reports.CreateWithHonesty(...)` (строка 209); `grep -E 'Report\.Create|_reports\.Create\(|new Report\('` по production-файлам T-56 → пусто.
- Compile seam (PI-023): `IUnderstandingResolver` (4- и 5-арг `Resolve`) и `new UnderstandingResolver()` сохранены; добавлен `UnderstandingResolver(IReportFactory)` (DI-совместим, `IReportFactory` зарегистрирован).

## Статус
`ready_for_verifier`.

## TD-* предложения (не правил `tech-debt.md` — вне ownership)
- **TD (improvement):** `Order.AmbiguityScore` объявлен `init`-only, поэтому `A` нельзя сохранить в исходный `Order` после доставки (карточка п.5 «A сохранять в Order»); сейчас `A` фиксируется только в `EffectiveOrder.AmbiguityScore`. Предлагается сделать поле `set`/переносить `A` при декомпозиции Wave 8 (`T-65`).

## Процесс (трение)
- **Неоднозначность:** карточка требует «случайный смежный узел» и одновременно «ровно один roll» (сценарий волны). Совмещено детерминированно: индекс смежного узла вычисляется из значения единственного `roll` (`(int)(roll * count)`), без дополнительных вызовов PRNG. Стоимость: низко.
- **Неоднозначность/ownership:** требование «A сохранять в `Order`» конфликтует с `init`-only `Order.AmbiguityScore` (файл не в ownership T-56). Сохранено в `EffectiveOrder`; зафиксировано как TD. Стоимость: низко.
