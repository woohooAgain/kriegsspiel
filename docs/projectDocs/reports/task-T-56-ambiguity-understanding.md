# Отчёт задачи T-56 — интерпретация приказа, неоднозначность и forbidden-конфликт

- **T-56:** `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver` под `rules.md` §3 (pendingOrder), §5 (A/P, Шаги 1–2, deadline) и §6 (Request/Status через `CreateWithHonesty`); трасса D/K.
- **Волна / ветка волны:** Wave 6, `wave/6-v04-core-mechanics` (r1-проверка на `04ae55b`, r2-проверка и merge на базе `7e0b051`); worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`.
- **Ветка задачи / MR:** `task/T-56-ambiguity-understanding@c8d4e70` (code `c8d4e70`, sync-merge `6096509` = wave@7e0b051→task); worktree implementer `/tmp/opencode/ks-implementer-T-56-r1`; MR не создавался (передача по refs ветки).
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-56-r1.md` (`3d83021`, changes requested); r2 — `docs/projectDocs/reports/handoffs/implementer-T-56-r2.md` (`c8d4e70`, verified + merged).
- **Решения:** A1 — `docs/projectDocs/reports/handoffs/architect-T-56-a1-resolution-r1.md`; A2/B2 — `docs/projectDocs/reports/handoffs/rules-auditor-A2-status-string-r1.md`; `ExecutionResolver`-токен вынесен в отдельную `T-56a` (вне diff T-56).
- **Финализировал отчёт (verifier, после проверок):** этот commit в `wave/6-v04-core-mechanics`; **вердикт r2 — verified, per-task merge выполнен (`--no-ff`)**.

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

Diff `04ae55b..3d83021` (r1) = ровно 6 файлов выше; правок канона/`AGENTS.md`/`opencode.json`/`todo.md`/чужих ownership нет.

Diff r2 `7e0b051..c8d4e70` (`--name-status`) = 5 owned-файлов кода/тестов (`AmbiguityScorer.cs`, `ConflictResolver.cs`, `UnderstandingResolver.cs`, `AmbiguityScorerTests.cs`, `UnderstandingResolverTests.cs`) + 2 handoff-артефакта (`implementer-T-56-r1.md`, `implementer-T-56-r2.md`). Sync-merge `6096509` внёс только доки волны (plan r7 + A1/A2). `ExecutionResolver.cs`/`ExecutionResolverTests.cs` **не изменены** (T-56a), канон/`AGENTS.md`/`opencode.json`/`todo.md`/чужие ownership не тронуты.

## Проверки (evidence, повторено verifier в `/tmp/opencode/ks-implementer-T-56-r1`)
- `dotnet build Kriegsspiel.slnx` → Build succeeded, **0 Warning(s), 0 Error(s)**.
- `dotnet test ... --filter "FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests"` → **20/20 passed**.
- `dotnet test Kriegsspiel.slnx --no-build` → **179/179 passed** (база `04ae55b` — 182/182; дельта −3 объяснена: в `UnderstandingResolverTests` было 15 `[Fact]`, стало 12; `AmbiguityScorerTests` 8→8; удалены 3 проверки extended-механик, как требует карточка п.7).
- Constraint (PI-025/027): `git diff --name-only 04ae55b..3d83021 -- '*.slnx' '*.csproj'` → пусто; пути `*/Mvp/*` отсутствуют; в добавленных строках `*.cs` нет объявлений `class|record|struct|interface|enum` (только изменения существующих типов).
- Integration seam (PI-023): `_reports.CreateWithHonesty(...)` (`UnderstandingResolver.cs:209`); `Report.Create`/`new Report(`/`_reports.Create(`/`_factory.Create(` в production-файлах T-56 → пусто (grep).
- Compile seam (PI-023): `IUnderstandingResolver` без изменений; `new UnderstandingResolver()` сохранён + добавлен `UnderstandingResolver(IReportFactory)`; full build включает `EnemyDoctrine`/`Arbiter`/тесты — компилируются.
- Атрибуция: task-коммиты `implementer <implementer@kriegsspiel.local>` (+trailer); коммитов в чужие ветки/`master` нет.

## Верификация (verifier)

### r1 — changes requested (merge не выполнялся)
- **Подтверждено:** A/P §5, один roll, искажение `target==null`→смежный / `target!=null`→swap, педантрия→clarification, `Pedantry>=Init`→Impossible, `DropForbidden` при `Init>Pedantry`, deadline-исход, pendingOrder (перезапись + применение через `ExecutionResolver.OnMove` по `s.EffectiveOrders[pending.Id]`), §6-strength Request/Impossible/Status, отсутствие legacy `Report.Create`/новых типов.
- **B1 (blocking):** `ConflictResolver.Resolve` трактовал `plan.IsEmpty` после `TryPlan` как «путь не существует» — при `start==target` (юнит уже в цели) `TryPlan` даёт `true` + пустой план → ложный конфликт/Impossible.
- **B2 (blocking):** `FailedOutcome = "Failed/Rejected"` расходился с планом/T-50/T-55/T-59 (`FailedRejected`).
- **A1 (эскалация architect):** «A в `Order`» невыполнимо (`Order.AmbiguityScore` `init`-only, `Order.cs` вне ownership).
- **A2 (эскалация architect/rules-auditor):** несогласованность строки статуса между каноном, планом и `ExecutionResolver`.

### r2 — verified, merge выполнен
- **B1 — закрыто:** из `blocked` убрано `|| plan.IsEmpty`; конфликт = `target==forbidden` ИЛИ `!TryPlan(...)`. При `start==target` и `forbidden≠target` путь существует (пустой) → конфликта нет, Шаг 2. Регресс-тест `ForbiddenConflict_StartEqualsTarget_IsNotConflict` (юнит в `B`, `hold targetZone=B`, `forbidden=C`, `Pedantry>=Init` → нет Impossible, `EffectiveOrder` создан, `Outcome=="Executed"`).
- **A1 — закрыто по решению architect:** `ambiguity = AmbiguityScorer.Score(order)`; `effective.AmbiguityScore = ambiguity` (снимок в `EffectiveOrder`); исходный `Order.AmbiguityScore` не мутируется; структурные поля (intent/target/deadline/forbidden) не меняются, меняется только `Order.Outcome`. `AmbiguityScorer.Score(Order)` публичен. Покрыто тестами `Ambiguity_IsRecordedOnEffectiveOrder`, `Ambiguity_IsSnapshotOnEffectiveOrder_SourceOrderNotMutated`, `Resolve_LeavesSourceOrderStructureIntact_OnlyOutcomeChanges`, `Score_IsPublicContract_MatchingBreakdownTotal`.
- **B2/A2 — закрыто:** `UnderstandingResolver.FailedOutcome == "FailedRejected"`; 3 ожидания тестов обновлены; токен `"Failed/Rejected"` в ownership T-56 не осталось. `ExecutionResolver.cs` не тронут (T-56a).
- **Проверки (повторено verifier, worktree `/tmp/opencode/ks-implementer-T-56-r1`):**
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, **0 Warning(s), 0 Error(s)**.
  - `--filter AmbiguityScorerTests|UnderstandingResolverTests` → **24/24 passed**.
  - `dotnet test Kriegsspiel.slnx --no-build` → **183/183 passed**.
  - Wave 6 scenario filter (Transmission/Ambiguity/Understanding/Execution/Combat/FogOfWar/ObjectiveEvaluator/EnemyDoctrine) → **86/86 passed**.
  - Constraint (PI-025/027): `*.slnx`/`*.csproj` без изменений; новых `class|record|struct|interface|enum` нет.
  - Seam (PI-023): production-файлы T-56 используют `_reports.CreateWithHonesty` (`UnderstandingResolver.cs:209`); `Report.Create`/`new Report(`/`_reports.Create(`/`_factory.Create(` → `NONE`. `IUnderstandingResolver` не менялся; `new UnderstandingResolver()` сохранён; T-55 (CourierPool) не сломана (full 183/183).
  - Атрибуция task-ветки: все коммиты `implementer <implementer@kriegsspiel.local>` + trailer `Made-by-Agent: implementer`; коммитов в чужие ветки нет.
- **Post-merge (wave worktree):** build **0/0**; full **183/183**.
- **Merge:** `--no-ff` `task/T-56-ambiguity-understanding@c8d4e70` → `wave/6-v04-core-mechanics`; merge-commit `bd025e5` (author/committer `verifier <verifier@kriegsspiel.local>`, trailer `Made-by-Agent: verifier`).

## Процесс (трение)
- Неоднозначность карточки: «A сохранять в Order» vs `Order.AmbiguityScore` `init`-only и ownership — разрыв плана/ownership (эскалация A1); стоимость: средне.
- Неоднозначность «ровно один roll» vs «случайный смежный узел»: реализовано детерминированно из единственного `roll` (индекс `(int)(roll*count)`); приемлемо, стоимость: низко.

## Заметки / tech-debt
- TD (improvement, вне ownership T-56): `Order.AmbiguityScore` сделать `set` или переносить A в `Order` при декомпозиции Wave 8 (`T-65`), чтобы AAR/метрики T-59 работали.
- r1 merge не выполнялся; r2 устранены B1/B2, реализовано решение A1, per-task merge `bd025e5` в `wave/6-v04-core-mechanics` выполнен.
- `ExecutionResolver.cs:304` (`"Failed/Rejected"`) — отдельная `T-56a` (решение A2); до её закрытия T-59 трактует `"FailedRejected"`/`"Failed/Rejected"` как единый failure-бакет.
