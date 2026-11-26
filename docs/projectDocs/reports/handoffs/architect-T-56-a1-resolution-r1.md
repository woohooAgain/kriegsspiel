# Handoff/decision: A1 — хранение неоднозначности A (T-56) и метрика T-59

## Refs
- **Ревью:** `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md` (A1), ветка волны `wave/6-v04-core-mechanics` @ `a07552b`.
- **Карточки:** `docs/projectDocs/todo.md` r6 (`T-56`, `T-59`); сценарий Wave 6 — `todo.md:120-132`.
- **Ownership/compile seam:** `todo.md:124`; `T-56` ownership — `todo.md:373-381`.
- **Правка плана:** ветка `arch/a1-t56-t59-todo-r1` от `wave/6-v04-core-mechanics` @ `a07552b`; worktree `/tmp/opencode/ks-arch-a1-t56-t59-r1`.
- **Факты кода (чтение, без изменений):**
  - `Kriegsspiel.Core/Domain/Order.cs:91` — `AmbiguityScore { get; init; }`; `Order.cs` не входит в ownership `T-56`.
  - `Kriegsspiel.Core/Domain/EffectiveOrder.cs:32` — `AmbiguityScore { get; set; }`; `EffectiveOrder.From` копирует A из `Order`.
  - `Kriegsspiel.Core/Assessment/MetricCalculator.cs:151-156` — текущая `Ambiguity` читает кэш `Order.AmbiguityScore`.

## Решение по A1
Требование «A сохранять в `Order`» из карточки `T-56` невыполнимо без изменения `Order.cs` (`init`-only) и нарушения ownership. Принято **минимальное решение без расширения ownership**:

1. **`T-56`:** `A` вычислять `AmbiguityScorer.Score(order)` (§5) и хранить снимок в `EffectiveOrder.AmbiguityScore`. `Order.AmbiguityScore` и структурные поля исходного `Order` не мутировать; у `Order` допустимо менять только `Outcome` (свойство уже `set`). `Order.cs` не трогать.
2. **`T-59`:** метрику «доля приказов с `A>0`» считать из исходных `Order` через публичный `AmbiguityScorer.Score(Order)`, а не из кэша `Order.AmbiguityScore` и не только по `EffectiveOrders`. A определяется полями заказа детерминированно, поэтому пересчёт точен и покрывает недоставленные/отклонённые приказы (у них может не быть `EffectiveOrder`).
3. **Зависимость/порядок:** `T-59` теперь зависит от `T-56` (A/`AmbiguityScorer.Score`). Launch-план Wave 6: G1=`T-55`,`T-56`,`T-57`,`T-58`; G2=`T-59`; G3=`T-60`; merge `T-59` после `T-56`.

Почему не расширять ownership на `Order.cs`: это доменный класс `T-50`, `AmbiguityScore` — производное значение, а не поле исходного приказа; `init`→`set` создаёт второй источник истины и лишнюю кросс-волновую связку. Пересчёт через единственный `AmbiguityScorer` сохраняет канон §5.

## Предписание implementer — T-56, раунд 2 (только A1-часть)
**Ownership не меняется:** `Kriegsspiel.Core/Orders/AmbiguityScorer.cs`, `Kriegsspiel.Core/Orders/ConflictResolver.cs`, `Kriegsspiel.Core/Orders/Misinterpretation.cs`, `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs`, `Kriegsspiel.Core/Arbitration/IUnderstandingResolver.cs`, `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs`, `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs`. `Order.cs`/`EffectiveOrder.cs` не трогать.

1. Оставить/подтвердить `var ambiguity = AmbiguityScorer.Score(order); effective.AmbiguityScore = ambiguity;`. Не присваивать `order.AmbiguityScore` и не менять intent/target/deadline/forbidden исходного `Order`; допустимо только `order.Outcome`.
2. Сохранить публичный `AmbiguityScorer.Score(Order)` как каноническую точку A (контракт для `T-59`); формула — строго §5.
3. В `UnderstandingResolverTests` добавить/подтвердить проверки:
   - для искажённого приказа `EffectiveOrder.AmbiguityScore == AmbiguityScorer.Score(order)` (например, target==null & Move → `0.70`);
   - `order.AmbiguityScore` остаётся значением, заданным при создании (не перезаписывается интерпретатором);
   - структурные поля исходного `Order` после `Resolve` не изменились; изменился только `Outcome`.
4. `AmbiguityScorerTests` — подтвердить формулу §5 и публичность `Score(Order)`.
5. **B1** (ConflictResolver `start==target`/`plan.IsEmpty`) и **B2** (строка `FailedRejected`) — закрывать по своим замечаниям ревью; B2 зависит от решения A2 (`rules-auditor`), A1 его не предрешает.

## Что передать в T-59
- Зависимость от `T-56`; `AmbiguityScorer` — вне ownership `T-59`, только вызов публичного `Score(Order)`.
- `MetricCalculator.Ambiguity`: `state.Orders.Count(o => AmbiguityScorer.Score(o) > 0) / state.Orders.Count`; не читать `Order.AmbiguityScore`; не требовать наличия `EffectiveOrder`.
- `ObjectiveEvaluatorTests`: покрыть приказ без `EffectiveOrder` (недоставленный/отклонённый) с A>0; проверить, что кэш `Order.AmbiguityScore` не влияет на метрику.
- AAR: при выводе A использовать `AmbiguityScorer.Score(order)`; `Order` не мутировать.

## Проверки правки плана
- Diff только `docs/projectDocs/todo.md` + этот handoff; `AGENTS.md`, `docs/gameDocs/rules.md`, код, `opencode.json`, чужие карточки не тронуты.
- `T-56`/`T-59` согласованы с Wave 6 сценарием (`todo.md:120-132`), картой волн и launch-YAML (`plan_revision: r6`).

## Процесс (трение)
- Неоднозначность плана `T-56`/`T-59` (A storage vs `init`-only/ownership) — разрешена без изменения доменного класса и без нового типа; стоимость: средне.
