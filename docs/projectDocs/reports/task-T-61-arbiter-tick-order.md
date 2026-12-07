# Отчёт задачи T-61 — арбитр и порядок тика

- **T-61:** `rules.md §1 п.6, §2` (игровой цикл, порядок шагов, детерминизм) + интеграция §3–§7; трассы D/B/K.
- **Волна / ветка волны:** Wave 7 (G1), `wave/7-v04-integration-console-persistence` (база `4fa13a5`).
- **Ветка задачи / MR:** `task/T-61-arbiter-tick-order` @ `f5ba1de` (worktree implementer `/tmp/opencode/ks-implementer-T-61-r1`); MR не создавался (передача по refs), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-61-r1.md` (`f5ba1de`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в ветке `wave/7-v04-integration-console-persistence` (worktree `/tmp/opencode/ks-verifier-T-61-r1`).

## Выполнено (по пунктам «Что сделать»)
1. **Единая точка цикла §2.** `AdvanceTo(minute, state, newOrders)` принимает `Order` только на CommandPhase (`Now % 30 == 0 && Now < EndMinute`, иначе `InvalidOperationException`); пошаговое продвижение по минутам. Порядок шагов внутри тика: (1) отправка/возврат курьеров (`ITransmissionResolver.UpdateTo`); (2) доставка (`OrderDelivered`/`OrderLost`) и интерпретация (`OrderAccepted`/`OrderMisinterpreted`); (3) движение/обнаружение/deadline (`UnitMoved`/`UnitArrived`); (4) при `t % 30 == 0` — бой (`CombatTick`) + отдых; (5) доставка донесений (`ReportDelivered`), `QuerySilence`/`OrderLost` как события. Порядок фаз `Clock` (`Dispatch<Delivery<Understanding<Movement<Combat<ReportCreate<ReportDeliver<Scheduled`) соответствует §2.
2. **Лексикографический порядок и детерминизм.** `newOrders`/юниты/зоны/депеши перебираются по `Id` (`StringComparer.Ordinal`); единый экземпляр `Random` на арбитр; одинаковый seed+вход → одинаковая последовательность событий/состояние (`AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState`).
3. **In-transit на границе `target`.** `DeliverOrTrackReport` доставляет отчёт только при `ArrivesAt <= Clock.Now`, иначе `InTransitReports` + план `ReportDelivered`; `TurnResult.NewReports` содержит только доставленное к `Now` (`FinalizeBoundaryDeliveries` — safety-net).
4. **Интеграция резолверов без новых типов/событий.** `ITransmissionResolver`/`IUnderstandingResolver`/`IExecutionResolver`/`ICombatResolver` вызываются по фазам; LLM не задействован; новых `GameEvent` не добавлено (используется существующий `CombatTick`).
5. **Recon/Combat/Victory.** `ReconResolver` вызывается после движения/прибытия каждый 1-мин тик; бой — `CombatResolver` для спорных зон на `t % 30 == 0` (`ResolveContestedCombats` + guard `ResolvedCombat`); победа в `EndMinute` — `ObjectiveEvaluator` при переданном `Scenario` (опциональный 9-й ctor-параметр), иначе `Evaluation == null`.
6. **`ArbiterIntegrationTests` переписаны** под v0.4: порядок шагов, CommandPhase, in-transit/`TurnResult`, `OrderLost`≠доставка, `QuerySilence`≠доставка, отдых +5, бой в каждой спорной зоне на границе 30, recon-донесение, seed-детерминизм.
7. **Compile seam `Arbiter` → `ServiceRegistration` (T-62).** Сохранены 6-арг и 8-арг конструкторы, сигнатура `AdvanceTo(int, GameState, IReadOnlyList<Order>)`; 9-й параметр (`Scenario?`) опциональный.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/Arbiter.cs`
- `Kriegsspiel.Core/Arbitration/TurnResult.cs`
- `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-61-r1.md` (process-артефакт)
- Вне ownership не менялись (`git diff --name-only 4fa13a5...f5ba1de` = ровно эти 4 файла): `rules.md`, `AGENTS.md`, `todo.md`, домен/остальные резолверы/console, `ServiceRegistration`/`GameLoop`. Новых типов/проектов нет.

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-61-r1`, ветка `task/T-61-arbiter-tick-order@f5ba1de`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test ... --filter "FullyQualifiedName~ArbiterIntegrationTests"` → **9/9 passed**.
  - `dotnet test Kriegsspiel.slnx` → **202/202 passed**, 0 failed, 0 skipped.
  - Wave-фильтр (`ArbiterIntegrationTests|PersistenceTests`) → **13/13 passed**.
- Seam `Arbiter`(T-61) ↔ `ServiceRegistration`(T-62): `new Arbiter(friction, Random, ITransmissionResolver, IUnderstandingResolver, IExecutionResolver, ICombatResolver, IKnowledgeUpdater, IReportFactory)` в `Kriegsspiel.Console/Startup/ServiceRegistration.cs` соответствует 8-арг перегрузке (9-й `Scenario?` опционален); `dotnet build Kriegsspiel.slnx` зелёный после merge T-61 — компилируемая форма сохранена до переделки DI в T-62.
- Post-merge (worktree `/tmp/opencode/ks-verifier-T-61-r1`, ветка `wave/7-v04-integration-console-persistence`, merge `c641cef`): `dotnet build` → Build succeeded, 0 Warning/0 Error; `dotnet test Kriegsspiel.slnx` → **202/202 passed**.

## Верификация (verifier)
- **Вердикт: verified.**
- §2 порядок шагов: тест `AdvanceTo_TickOrder_DeliveryBeforeUnderstandingBeforeMovement` (delivered < accepted < moved), `AdvanceTo_RejectsOrdersOutsideCommandPhase_AndAcceptsOnBoundary` (%30==0), `AdvanceTo_RestRestoresFiveReadiness_ForIdleUnits_OnThirtyMinuteBoundary` (+5 readiness).
- In-transit/граница `target`: `AdvanceTo_InTransitReport_NotDeliveredBeforeArrival_AndTurnResultOnlyDelivered` — `TurnResult.NewReports` только доставленное, отчёт не теряется.
- OrderLost/QuerySilence: `AdvanceTo_OrderLost_IsLogged_AndNeverDelivered`, `AdvanceTo_QuerySilence_IsEvent_NotADelivery` — не доставка.
- Бой/recon: `AdvanceTo_ResolvesCombatInEveryContestedZone_AtThirtyMinuteBoundary` (каждая спорная зона, `t%30==0`), `AdvanceTo_InvokesReconResolver_AndDeliversReconReport` (confidence 3, `ReportedOwnStrength==null`).
- Детерминизм: `AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState` — одинаковый seed+вход → одинаковые события/состояние.
- Ownership: diff `4fa13a5...f5ba1de` — ровно 3 ownership-файла + handoff; регрессий нет (full 202/202).
- Атрибуция: коммит task-ветки — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-61-arbiter-tick-order` → `wave/7-v04-integration-console-persistence` `--no-ff` (merge `c641cef`).
- **Post-merge в контексте волны:** build / full suite → PASS.

## Процесс (трение)
- Пункт карточки «победа в `EndMinute` — `ObjectiveEvaluator`» при `Arbiter` без `Scenario`: разрешено опциональным 9-м ctor-параметром `Scenario?` + полем `TurnResult.Evaluation`; включает `T-62` (передать `Scenario`). Стоимость: низко.
- Старый `ArbiterIntegrationTests` стартовал с 375 (не CommandPhase) — переписан на старт 360 (`%30==0`). Стоимость: низко.
- `ReconResolver` не входил в зависимости `Arbiter`; создан внутри от `_reports`+`_rng`, чтобы не ломать ctor (compile seam). Стоимость: низко.

## Заметки / tech-debt
- **Расхождение карточка ↔ контракты (не блок, на разрешение `architect`):** «Что сделать» п.2 требует «единый `DeterministicRandomSource`», но контракты резолверов принимают `System.Random` (а `DeterministicRandomSource` реализует `IRandomSource`, не `Random`), и карточка запрещает менять чужие файлы/создавать новые типы. `rules.md §1 п.6` требует «единый детерминированный PRNG, инициализируемый seed» — реализовано единым `new Random(seed)`, детерминизм подтверждён тестом. Зафиксировано в handoff как TD (RNG-контракт, владелец `T-62`/`T-65`).
- **TD (Report-детерминизм):** `Report.Id` по умолчанию `Guid.NewGuid()` → сырой `EventLog` не побайтно воспроизводим; ассерты проецируют события без report-id. Владелец — `T-50`/`T-66`.
- **TD (combat-scheduling):** `ExecutionResolver.ScheduleCombat` дедуплицирует `CombatTick` по минуте, а не по зоне; `T-61` компенсирует sweep-ом `ResolveContestedCombats`. Владелец — `T-57`.
- **TD (courier step-order):** `CourierPool.UpdateTo` выполняет шаг 5 раньше шага 1 и пишет `QuerySilence`/`ReportLost` напрямую; строгий порядок §2 (1 до 5) приблизителен. Владелец — `T-55`.
