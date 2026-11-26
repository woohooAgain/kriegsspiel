# Отчёт задачи T-60 — скриптовый противник

- **T-60:** `rules.md §1, §2` (внешний контроллер enemy), §7 (победа) — детерминированный скриптовый контроллер enemy на CommandPhase, возвращающий enemy-приказы в том же `Order`-формате (Move/Hold/Recon, targetZone, deadline, forbiddenZone); без LLM; детерминизм по seed/минуте; только знание/топология, без скрытой истины.
- **Волна / ветка волны:** Wave 6 (G2), `wave/6-v04-core-mechanics` (база до merge `eb8e201` = tip после T-59; план r7).
- **Ветка задачи / MR:** `task/T-60-scripted-enemy` @ `faa759d` (code `8d7ffbe`, handoff `faa759d`); worktree implementer `/tmp/opencode/ks-implementer-T-60-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-60-r1.md` (`faa759d`).
- **Решения:** A1 `architect-T-56-a1-resolution-r1.md` (A через `AmbiguityScorer.Score(Order)`, не мутировать `Order` — `EnemyDoctrine` `AmbiguityScore` не проставляет); A2 `rules-auditor-A2-status-string-r1.md` + `T-56a` (единый токен `FailedRejected` — `EnemyDoctrine` статусы не пишет); T-56a `CreateWithHonesty` — `EnemyDoctrine` донесений не создаёт, только `Order`.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в ветке запуска `verifier/T-60-r1` (worktree `/tmp/opencode/ks-verifier-T-60-r1`), fast-forward в `wave/6-v04-core-mechanics`.

## Выполнено (по пунктам «Что сделать»)
1. **`EnemyDoctrine` → детерминированный скриптовый контроллер.** `Author(EnemyDoctrineInput)` на CommandPhase возвращает enemy-приказы в `Order`-формате: только `Move`/`Hold`/`Recon`, `TargetZoneId`, `Deadline` (= `minute + 2*TurnMinutes` с клампом к `EndMinute`), `ForbiddenZoneId`, детерминированный `Id = "enemy:<minute>:<unitId>"`, `CreatedMinute`/`IssuedAt` = минута фазы. `Minute % TurnMinutes != 0` → `ArgumentException` (только CommandPhase).
2. **Детерминизм.** Тай-брейк равновесных целей через `IRandomSource.NextInt`; сортировка юнитов по `Id` (`StringComparer.Ordinal`); нет зависимости от `System.Random`/времени. Одинаковый seed+input → одинаковые приказы; в сквозном прогоне одинаковый seed → одинаковый summary.
3. **Только знание/топология.** `EnemyDoctrineInput` принимает собственные `EnemyUnitView` (фильтр по `Faction`), `EnemyZoneView` (топология), `EnemyObservation` (из `Report`: `ObservedZoneId`, `ReportedEnemyStrength`, `Confidence`) и `EnemyObjectiveView`; нет свойств `GameState`/`Unit`/`Zone`. `EnemyObservation.FromReport` не читает extended `Facts`.
4. **Удалён LLM/extended-view scaffolding (без новых типов).** Удалены `IEnemyOrderCompiler`, `EnemyZoneObjectView`, `Resolve`/`UsesDoctrine`/`Fallback`, `FrictionTable`-вход, extended-поля (`MovementMode`/`Constraints`/`Branches`/`AmbiguityScore`/`Concealed`/`Objects`) и private `WeightedZone`/`TargetChoice`. Существующие view-типы переделаны/упрощены; новых типов/проектов нет.
5. **`EnemyDoctrineTests` переписаны под v0.4 (7 тестов).** Валидные Move/Hold/Recon; детерминизм; независимость от скрытой истины; запрет не-CommandPhase; `EnemyObservation.FromReport`; типовая защита входа; сквозной прогон `test_01` до `endMinute` через `Arbiter` и реальные резолверы; два прогона с одинаковым seed совпадают.
6. **Детерминированный `Order` без мутаций контракта.** `Order.Id` задаётся явно (устраняет `Guid`-недетерминизм в EventLog для enemy-приказов); `AmbiguityScore` не пишется (A1).

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
- `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-60-r1.md` (process-артефакт)
- Вне ownership не менялись (`git diff --name-status eb8e201...faa759d` = ровно эти 3 пути): `rules.md`, `AGENTS.md`, `todo.md`, `opencode.json`, `Arbiter.cs`, резолверы T-55/T-56/T-56a/T-57/T-58/T-59, `Order.cs`/`EffectiveOrder.cs`, `ServiceRegistration`. Ни `.slnx`/`.csproj`, ни `*/Mvp/*`.

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-verifier-T-60-r1`, ветка `verifier/T-60-r1` = `wave@eb8e201` + merge `task/T-60` @ `f345f43`):
  - `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
  - `dotnet test ... --filter "FullyQualifiedName~EnemyDoctrineTests"` → **7/7 passed** (валидные приказы, детерминизм, скрытая истина, non-CommandPhase, `FromReport`, типы входа, сквозной прогон/victory).
  - `dotnet test Kriegsspiel.slnx` → **196/196 passed**, 0 failed, 0 skipped.
  - Wave 6 scenario filter (`Transmission|AmbiguityScorer|Understanding|Combat|FogOfWar|ObjectiveEvaluator|EnemyDoctrine`, todo.md:122) → **79/79 passed**.
  - Constraint (PI-025): `git diff --name-only eb8e201 HEAD -- '*.slnx' '*.csproj'` пусто; `*/Mvp/*` пусто; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (**NO_NEW_TYPES**).
  - LLM/legacy: `grep -niE 'llm|compiler|Resolve\(|Fallback|UsesDoctrine'` по `EnemyDoctrine.cs` → **NO_LLM_REFERENCES**; `grep -E 'CreateWithHonesty|\.Create\(|new Report|Report\.Create|MovementMode|OrderConstraint|OrderBranch|FrictionTable|AmbiguityScore'` → **NO_LEGACY_EXTENDED_REFERENCES**.
  - Seam (PI-023): `EnemyDoctrine`/view-типы не имеют production-references вне собственного файла (`grep` по `*.cs` без тестов) — удаление `IEnemyOrderCompiler`/`EnemyZoneObjectView` не ломает compile seam; `Arbiter`/`ServiceRegistration` не импортируют doctrine (интеграция — `T-61`, Wave 7). Full suite и `EnemyDoctrineTests` компилируются.
  - База до задачи: `wave@eb8e201` full suite = **197/197** (только изменённый тест-файл `EnemyDoctrineTests.cs`, см. объяснение ниже).

## Верификация (verifier)
- **Вердикт: verified.**
- Детерминизм: `Order.Id="enemy:<minute>:<unitId>"` задан явно; сортировка юнитов по `Id` (`Ordinal`); тай-брейк целей через `IRandomSource.NextInt`; `Minute % TurnMinutes != 0` → отказ; seed-воспроизводимость подтверждена `Author_SameSeed_IsDeterministic` и `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated` (сравнение summary/Score/IsVictory двух прогонов). Нет LLM/сетевых зависимостей; вход — только знание/топология (`Author_DoesNotDependOnHiddenTruth`, `Input_DoesNotExposeHiddenTruthTypes`).
- A1: `AmbiguityScore` не проставляется (не мутирует `Order`; A через `AmbiguityScorer.Score(Order)`). A2: `EnemyDoctrine` статусы `"FailedRejected"`/alias не пишет. Удалённые типы не ломают compile seam/DI (production-references отсутствуют; сборка/тесты зелёные).
- Constraint (PI-025/027) и seam (PI-023/024): новых типов/проектов/`Mvp/*` нет; pathspec `*.cs`/`*.slnx`/`*.csproj` чист; cross-ownership не затронут.
- Ownership/T-55/T-56/T-56a/T-57/T-58/T-59: diff относительно `eb8e201` — ровно 2 ownership-файла + handoff; регрессий нет (full 196/196, wave-фильтр 79/79).
- **Расхождение 197→196 объяснено:** единственный затронутый тест-файл `EnemyDoctrineTests.cs` переписан с 8 `[Fact]` на 7. Удалены 5 устаревших legacy-тестов (`Resolve_LlmDisabled_*`, `Resolve_CompilerThrows_*`, `Resolve_InvalidCompiledOrder_*`, `Resolve_ValidCompiledOrder_*`, `Orders_PassThroughPipelineContractsWithoutEnemyExceptions`), добавлены 4 новых v0.4-теста (`Author_OnCommandPhase_*`, `Author_RejectsNonCommandPhase`, `EnemyObservation_FromReport_*`, `FullRun_Test01_*`); итог `8→7`, `197 − 1 = 196` сходится. Остальные тест-классы не менялись.
- Атрибуция: коммиты task-ветки — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-60-scripted-enemy` → `verifier/T-60-r1` `--no-ff` (merge `f345f43`), fast-forward `wave/6-v04-core-mechanics` на tip отчёта (см. Status Envelope).
- **Post-merge в контексте волны:** build / `EnemyDoctrineTests` / wave-фильтр / full suite → PASS.

## Процесс (трение)
- «Полный прогон до endMinute» при ownership только `EnemyDoctrine.cs`/`EnemyDoctrineTests.cs`: использован существующий публичный `Arbiter.AdvanceTo` как драйвер (без правок), резолверы — зависимости. Стоимость: низко.
- Детерминизм EventLog: `Order.Id` задан явно у enemy-приказов; `Report.Id` (Guid внутри `ReportFactory`) в summary не сравнивается. Стоимость: низко.
- Запрет новых типов в тестах: вместо нового record использован `ValueTuple`; private `OrderShape`/`RulesStub` сохранены (правки, не добавления). Стоимость: низко.

## Заметки / tech-debt
- Новых `TD-*` нет.
- **Остаточное наблюдение (не блок):** сквозной тест `T-60` использует `Arbiter.AdvanceTo` как драйвер (ownership `T-61`, Wave 7); `EnemyDoctrine` от `Arbiter` не зависит — если `T-61` изменит форму `Arbiter`, тестовый драйвер может потребовать адаптации в рамках `T-61` (compile seam, PI-023).
