# Implementer handoff — T-61 (round 1)

- **Target:** `T-61` — Арбитр и порядок тика
- **Wave:** Wave 7 (G1)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-61-r1`
- **Branch:** `task/T-61-arbiter-tick-order` (от `wave/7-v04-integration-console-persistence@4fa13a5aab17a2695c4b2431df277a241825b3a0`)
- **Base / sync:** `4fa13a5` (= `wave/7-v04-integration-console-persistence`; Wave 6 влита, gate-фиксы Wave 7).
- **MR target:** `wave/7-v04-integration-console-persistence` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` (Wave 7, `T-61`, `:557-585`); launch plan `:821-832`; сценарий волны `:147-163` (compile seam `:150`); канон `rules.md §1 п.6, §2` (`:6-30`), интеграция §3–§7.

## Дельта (round 1, первичная реализация)

Переписан `Arbiter` на v0.4-цикл §2 с пошаговым 1-минутным продвижением; `TurnResult` получил опциональное поле `Evaluation`; `ArbiterIntegrationTests` переписаны под v0.4-таймлайн.

## Что сделано (по пунктам «Что сделать»)

1. **Единая точка цикла §2.** `AdvanceTo(minute, state, newOrders)` принимает `Order` на CommandPhase (`Now % 30 == 0 && Now < EndMinute`, иначе `InvalidOperationException`), затем идёт по минутам. Порядок шагов внутри тика: (1) отправка/возврат курьеров через `ITransmissionResolver.UpdateTo`; (2) доставка (`OrderDelivered`/`OrderLost`) и интерпретация (`OrderAccepted`/`OrderMisinterpreted`) — фазы Clock `Delivery`→`Understanding`; (3) движение/обнаружение/deadline (`UnitMoved`/`UnitArrived`, `Movement`); (4) при `t % 30 == 0` — бой (`CombatTick`) и отдых; (5) доставка донесений (`ReportDelivered`), `QuerySilence`/`OrderLost` как события. Порядок фаз `Clock` (Dispatch<Delivery<Understanding<Movement<Combat<ReportCreate<ReportDeliver<Scheduled) совпадает с §2.
2. **Лексикографический порядок и детерминизм.** `newOrders` сортируются по `Id` (`StringComparer.Ordinal`); `RunRecon`/`ApplyRest` перебирают юнитов, `ResolveContestedCombats`/`HasBothSides` — зоны по `Id`; единый экземпляр `Random` на арбитр. Одинаковый seed+вход → одинаковая последовательность событий/состояние (тест `AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState`).
3. **In-transit на границе `target`.** `DeliverOrTrackReport` доставляет отчёт только при `ArrivesAt <= Clock.Now`, иначе кладёт в `InTransitReports` и планирует `ReportDelivered` на `ArrivesAt`; `TurnResult.NewReports` содержит только доставленное к `Now` (`FinalizeBoundaryDeliveries` — safety-net). Тест `AdvanceTo_InTransitReport_...`.
4. **Интеграция существующих резолверов без новых типов/событий.** `ITransmissionResolver`/`IUnderstandingResolver`/`IExecutionResolver`/`ICombatResolver` вызываются по фазам; LLM не задействован; новых `GameEvent` не добавлено (используется существующий `CombatTick`).
5. **Recon/Combat/Victory.** `ReconResolver` создаётся внутри от `_reports`+`_rng` и вызывается после движения/прибытия в каждый 1-мин тик (Blue-юниты с recon-приказом). Бой — `CombatResolver` для каждой спорной зоны на `t % 30 == 0` (`ResolveContestedCombats` + guard `ResolvedCombat`, устраняющий двойное разрешение). Победа в `EndMinute` — `ObjectiveEvaluator`, если в ctor передан `Scenario` (опциональный 9-й параметр); иначе `Evaluation == null` (см. «Процесс (трение)»).
6. **`ArbiterIntegrationTests` переписаны под v0.4.** Порядок шагов, CommandPhase, in-transit/`TurnResult`, `OrderLost`≠доставка, `QuerySilence`≠доставка, отдых +5, бой в каждой спорной зоне на границе 30, recon-донесение, seed-детерминизм.
7. **Compile seam `Arbiter` → `ServiceRegistration` (T-62).** Сохранены 6-арг и 8-арг конструкторы и сигнатура `AdvanceTo(int, GameState, IReadOnlyList<Order>)`; 9-й параметр (`Scenario?`) опциональный. `dotnet build Kriegsspiel.slnx` зелёный до переделки DI; `new Arbiter(...)` в `ServiceRegistration.cs` соответствует сигнатуре.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/Arbiter.cs`
- `Kriegsspiel.Core/Arbitration/TurnResult.cs`
- `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-61-r1.md` (process-артефакт)

Вне ownership не менялись: `rules.md`, `AGENTS.md`, `todo.md`, остальные резолверы/домен/console, `ServiceRegistration`/`GameLoop`. Новых типов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests"` → **9/9 passed**.
- `dotnet test Kriegsspiel.slnx` → **202/202 passed** (без регрессий, включая `EnemyDoctrineTests` 7/7 — `Arbiter` остаётся совместим с драйвером T-60).
- Wave 7 filter (`ArbiterIntegrationTests|PersistenceTests`) → **13/13 passed**.
- Seam constraint: сигнатура `Arbiter` ctor/`AdvanceTo` не сломана (build Console/Core/Tests зелёный после правок); `TurnResult` расширен опциональным полем (обратная совместимость по позиционным аргументам).

## Покрытие утверждений карточки (тесты)

- `AdvanceTo_TickOrder_DeliveryBeforeUnderstandingBeforeMovement` — порядок §2 (delivery→understanding→movement), CommandPhase на 360.
- `AdvanceTo_RejectsOrdersOutsideCommandPhase_AndAcceptsOnBoundary` — CommandPhase `%30==0`.
- `AdvanceTo_InTransitReport_NotDeliveredBeforeArrival_AndTurnResultOnlyDelivered` — in-transit/граница `target`, `TurnResult` = доставленное.
- `AdvanceTo_OrderLost_IsLogged_AndNeverDelivered` — `OrderLost` — не доставка.
- `AdvanceTo_QuerySilence_IsEvent_NotADelivery` — `SilenceDetected` как событие, не `Report`.
- `AdvanceTo_RestRestoresFiveReadiness_ForIdleUnits_OnThirtyMinuteBoundary` — отдых +5 только не двигавшимся/не воевавшим.
- `AdvanceTo_ResolvesCombatInEveryContestedZone_AtThirtyMinuteBoundary` — бой в каждой спорной зоне на `t%30==0`.
- `AdvanceTo_InvokesReconResolver_AndDeliversReconReport` — recon через `ReconResolver`, confidence 3.
- `AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState` — seed-детерминизм.

## Замечания / ограничения (не блок)

- `T-62` (DI) должен передать `Scenario` 9-м аргументом `Arbiter`, чтобы включить оценку победы в `EndMinute`; до этого `TurnResult.Evaluation == null` (победа по-прежнему считается внешним `ObjectiveEvaluator` в `EnemyDoctrineTests`).
- Recon ограничен `Faction.Blue` (донесения идут в штаб player); enemy-recon не генерирует player-донесений — осознанная интерпретация §4/§6.

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/7-v04-integration-console-persistence`.

## TD-* предложения

- **TD (Report-детерминизм):** `Report.Id` по умолчанию `Guid.NewGuid()`, поэтому сырой `EventLog`/`DeliveredReports` не побайтно воспроизводим; детерминизм-ассерты вынуждены проецировать события без report-id. Владелец — `T-50`/`T-66` (домен `Report`).
- **TD (combat-scheduling):** `ExecutionResolver.ScheduleCombat` дедуплицирует `CombatTick` по минуте, а не по зоне, поэтому при автономном (без `Arbiter`) использовании резолвера несколько зон в одну границу недопланируются; `T-61` компенсирует sweep-ом. Владелец — `T-57`.
- **TD (courier step-order):** `CourierPool.UpdateTo` выполняет шаг 5 (возврат/тишина) раньше шага 1 (отправка) в одном вызове и пишет `QuerySilence`/`ReportLost` напрямую в `EventLog`; строгий порядок §2 (1 до 5) приблизителен. Владелец — `T-55`.
- **TD (RNG-контракт):** `Arbiter` использует `System.Random`, а не единый `DeterministicRandomSource`/`IRandomSource` (`rules §1 п.6`), т.к. контракты резолверов принимают `Random`; DI регистрирует оба. Владелец — `T-62`/`T-65`.

## Процесс (трение)

- Пункт карточки «победа в EndMinute — ObjectiveEvaluator» при `Arbiter` без `Scenario`: разрешено опциональным 9-м ctor-параметром `Scenario?` + полем `TurnResult.Evaluation`; требует, чтобы `T-62` передал `Scenario`. Стоимость: низко.
- Старый `ArbiterIntegrationTests` стартовал с 375 (не CommandPhase) — переписан на старт 360, чтобы удовлетворять гейту `%30==0`. Стоимость: низко.
- `ReconResolver` не входил в зависимости `Arbiter`; создан внутри от `_reports`+`_rng`, чтобы не ломать ctor (compile seam). Стоимость: низко.
- Мультизонный бой: дедуп `CombatTick` в `ExecutionResolver` по минуте потребовал sweep-а `ResolveContestedCombats` + guard `ResolvedCombat` в `Arbiter`; без этого вторая зона на границе не разрешалась бы. Стоимость: средне.
- «Единый `DeterministicRandomSource`» vs контракты резолверов на `Random`: сохранён единый экземпляр `Random`; расхождение вынесено в `TD` (RNG-контракт). Стоимость: низко.
