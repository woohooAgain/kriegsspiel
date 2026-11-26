# Отчёт задачи T-56 — интерпретация приказа, неоднозначность и forbidden-конфликт

- **T-56:** `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver` под `rules.md` §3 (pendingOrder), §5 (A/P, Шаги 1–2, deadline) и §6 (Request/Status через `CreateWithHonesty`); трасса D/K.
- **Волна / ветка волны:** Wave 6, `wave/6-v04-core-mechanics@04ae55b`; worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`.
- **Ветка задачи / MR:** `task/T-56-ambiguity-understanding@3d83021` (code `1bf22c0`, handoff `3d83021`); worktree implementer `/tmp/opencode/ks-implementer-T-56-r1`; MR не создавался (передача по refs ветки).
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-56-r1.md` (`3d83021`).
- **Финализировал отчёт (verifier, после проверок):** этот commit в `wave/6-v04-core-mechanics`; **вердикт r1 — changes requested, merge не выполнялся**.

## Выполнено (по пунктам «Что сделать», r1)
1. `AmbiguityScorer`: `A=0`, `+0.70` при `TargetZoneId==null && Intent != Hold`, `+0.15` при `Deadline==null && Intent==Move`, `P=clamp(0.03+A*(1+0.15*Pedantry-0.10*Init),0.03,0.90)` (P — `UnderstandingResolver.Probability`); legacy `FrictionTable`/`OrderScoringContext` больше не влияют на A (перегрузки сохранены для compile seam).
2. `ConflictResolver`: Шаг 1 forbidden через `PathPlanner.TryPlan` с фильтрацией; `Pedantry>=Init → Impossible`, иначе `DropForbidden`; `CurrentZone` учитывает ребро (`EdgeToZoneId`).
3. `UnderstandingResolver`: Шаг 2 — один `rng.NextDouble()`; `Pedantry>=2 → clarification`, иначе `target==null → смежный (recon — через ребро от смежного)`, `target!=null → swap move/hold`; deadline-исход; pendingOrder на ребре; `Outcome`/`Misinterpretation`/`OrderMisinterpreted`.
4. Донесения (Impossible/Request/Status) — через `_reports.CreateWithHonesty` (`honesty=unit.Traits.ReportHonesty`, `observedZoneId`, enemies зоны) → §6 own/enemy strength.
5. `AmbiguityScorerTests`/`UnderstandingResolverTests` переписаны под v0.4.

## Изменённые/созданные файлы (ownership)
- `Kriegsspiel.Core/Orders/AmbiguityScorer.cs`
- `Kriegsspiel.Core/Orders/ConflictResolver.cs`
- `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs`
- `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs`
- `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-56-r1.md` (process-артефакт)
- `Misinterpretation.cs`/`IUnderstandingResolver.cs` — в ownership, не менялись (compile seam).

Diff `04ae55b..3d83021` (`--name-status`) = ровно 6 файлов выше; правок канона/`AGENTS.md`/`opencode.json`/`todo.md`/чужих ownership нет.

## Проверки (evidence, повторено verifier в `/tmp/opencode/ks-implementer-T-56-r1`)
- `dotnet build Kriegsspiel.slnx` → Build succeeded, **0 Warning(s), 0 Error(s)**.
- `dotnet test ... --filter "FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests"` → **20/20 passed**.
- `dotnet test Kriegsspiel.slnx --no-build` → **179/179 passed** (база `04ae55b` — 182/182; дельта −3 объяснена: в `UnderstandingResolverTests` было 15 `[Fact]`, стало 12; `AmbiguityScorerTests` 8→8; удалены 3 проверки extended-механик, как требует карточка п.7).
- Constraint (PI-025/027): `git diff --name-only 04ae55b..3d83021 -- '*.slnx' '*.csproj'` → пусто; пути `*/Mvp/*` отсутствуют; в добавленных строках `*.cs` нет объявлений `class|record|struct|interface|enum` (только изменения существующих типов).
- Integration seam (PI-023): `_reports.CreateWithHonesty(...)` (`UnderstandingResolver.cs:209`); `Report.Create`/`new Report(`/`_reports.Create(`/`_factory.Create(` в production-файлах T-56 → пусто (grep).
- Compile seam (PI-023): `IUnderstandingResolver` без изменений; `new UnderstandingResolver()` сохранён + добавлен `UnderstandingResolver(IReportFactory)`; full build включает `EnemyDoctrine`/`Arbiter`/тесты — компилируются.
- Атрибуция: task-коммиты `implementer <implementer@kriegsspiel.local>` (+trailer); коммитов в чужие ветки/`master` нет.

## Верификация (verifier)
- **Вердикт r1: changes requested** (merge не выполнялся).
- **Подтверждено:** A/P §5, один roll, искажение `target==null`→смежный / `target!=null`→swap, педантрия→clarification, `Pedantry>=Init`→Impossible, `DropForbidden` при `Init>Pedantry`, deadline-исход, pendingOrder (перезапись + применение через `ExecutionResolver.OnMove` по `s.EffectiveOrders[pending.Id]`), §6-strength Request/Impossible/Status, отсутствие legacy `Report.Create`/новых типов.
- **Замечание B1 (blocking, `ConflictResolver.cs`):** Шаг 1 ложный конфликт, когда юнит уже в `targetZone`. В `Resolve` условие `blocked = (target==forbidden) || !TryPlan(...) || plan.IsEmpty`; `PathPlanner.TryPlan` при `start==target` возвращает `true` с пустым планом, поэтому `plan.IsEmpty` трактует «уже в цели» как «путь не существует». Сценарий: юнит в узле `B`, приказ `hold targetZone=B`, `forbiddenZone=C` (≠B), `Pedantry>=Init` → ошибочно `Impossible`/`Failed` вместо «путь существует, Шаг 2». По §5 пустой путь существует → конфликта нет. Дельта: убрать `|| plan.IsEmpty` (достаточно `!TryPlan(...)`, т.к. `TryPlan` возвращает `false` при недостижимости) и добавить регресс-тест `start==target != forbidden → нет конфликта`.
- **Замечание B2 (blocking, согласованность `Outcome`):** `UnderstandingResolver` использует `FailedOutcome = "Failed/Rejected"`, тогда как карточка T-56 п.5, T-50 (`DomainInvariantsTests`), T-55 (`CourierPool`) и T-59-карточка используют `FailedRejected`. Это сломает метрику T-59 «доля Distorted или FailedRejected». Дельта: привести к `FailedRejected` (обновить константу и 3 теста), если architect не постановит иное (см. эскалацию A2).
- **Эскалация A1 (architect, не блок r1-кода):** карточка п.5 «A сохранять в `Order`» невыполнима в ownership T-56: `Order.AmbiguityScore` — `init`-only, `Order.cs` не входит в ownership. `A` сохранён только в `EffectiveOrder.AmbiguityScore`; `MetricCalculator.Ambiguity` (T-59) читает `Order.AmbiguityScore` → метрика будет 0. Нужно решение architect: передать `Order`/поле в ownership (`T-56`/`T-59`) или считать A по `EffectiveOrders` в T-59.
- **Эскалация A2 (architect):** противоречие источников по строке статуса — `rules.md §7` пишет `Failed/Rejected`, `todo.md` (T-50/T-55/T-56/T-59) — `FailedRejected`; `ExecutionResolver` (T-53) использует `Failed/Rejected`, `CourierPool` (T-55) — `FailedRejected`. Нужна унификация строки статуса на уровне плана (влияет на T-59).

## Процесс (трение)
- Неоднозначность карточки: «A сохранять в Order» vs `Order.AmbiguityScore` `init`-only и ownership — разрыв плана/ownership (эскалация A1); стоимость: средне.
- Неоднозначность «ровно один roll» vs «случайный смежный узел»: реализовано детерминированно из единственного `roll` (индекс `(int)(roll*count)`); приемлемо, стоимость: низко.

## Заметки / tech-debt
- TD (improvement, вне ownership T-56): `Order.AmbiguityScore` сделать `set` или переносить A в `Order` при декомпозиции Wave 8 (`T-65`), чтобы AAR/метрики T-59 работали.
- r1 merge не выполнялся; после устранения B1/B2 (раунд 2) — повторная проверка и per-task merge.
