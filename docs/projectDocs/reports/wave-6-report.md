# Отчёт волны Wave 6 — механики ядра `rules.md` v0.4 (`T-55`–`T-60`, `T-56a`)

- **Дата:** 2026-11-26
- **Ветка волны / target:** `wave/6-v04-core-mechanics` @ `e01e415c23fb20618fd60cf6caaf1b789cc20806` (база `master` @ `3651fa4`; merge-base = `3651fa4`) → `master`.
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r7 — «Wave 6 — сценарий проверок волны» (`:132-146`); карточки `T-55`–`T-60`, `T-56a` (`:353-545`); launch plan `:800-806` (G1=`T-55`,`T-56`,`T-57`,`T-58`; G1b=`T-56a`; G2=`T-59`; G3=`T-60`).
- **Канон:** `docs/gameDocs/rules.md` v0.4 (§1–§7); `FS-*: N/A`.
- **Runtime evidence (r1):** ветка `scenario/wave6-r1` @ `481f841` (создана от `e01e415`; меняет только handoff/evidence); handoff `docs/projectDocs/reports/handoffs/scenario-tester-wave6-r1.md`; каталог `docs/projectDocs/reports/handoffs/wave6-r1-evidence/`. Вердикт scenario-tester: `passed`.
- **Worktree/ветки verifier (process-contract §5.1):** `/tmp/opencode/ks-verifier-wave6-r1` — `verifier/wave6-r1` (от `e01e415`, отчёт); `/tmp/opencode/ks-verifier-wave6-merge-r1` — `verifier/wave6-mainline-merge-r1` (от `master@3651fa4`, штатный merge волны). Коммиты только в эти ветки; в `master` — только merge волны.
- **Итог:** **`wave_passed`** — build/test/сценарий зелёные, integration/compile seam (PI-023) подтверждены, единый статус-токен `"FailedRejected"` (PI-024), constraint-проверки (PI-025) и LSP-профиль (PI-027) соблюдены. Волна влита в `master` (ref merge-коммита — в Status Envelope).

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-55` | verified, merged | `task/T-55-couriers-query-silence` @ `2cee9f2`; merge `d92ff5e` | verified | `docs/projectDocs/reports/task-T-55-couriers-query-silence.md` | Курьеры/запросы/тишина §4; `TransmissionResolverTests`; `QueryReply` unit-aware. |
| `T-56` | verified, merged (r2) | `task/T-56-ambiguity-understanding` @ `c8d4e70`; merge `bd025e5`; r1 `3d83021` (changes requested, не мержился) | verified | `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md` | B1 (`start==target`), B2 (`FailedRejected`), A1-снимок `EffectiveOrder.AmbiguityScore`; `AmbiguityScorerTests`+`UnderstandingResolverTests`. |
| `T-56a` | verified, merged | `task/T-56a-execution-status-token` @ `f5c1601`; merge `af78a0a` | verified | `docs/projectDocs/reports/task-T-56a-execution-status-token.md` | 1-строчный токен `ExecutionResolver.FailOrder`: `"Failed/Rejected"`→`"FailedRejected"`; выполнен до `T-59`. |
| `T-57` | verified, merged | `task/T-57-combat-retreat` @ `19a3a79`; merge `dbaed8f` | verified | `docs/projectDocs/reports/task-T-57-combat-retreat.md` | Бой/отход §7; `CombatResolverTests`; Contact unit-aware §6-strength. |
| `T-58` | verified, merged | `task/T-58-recon-contact` @ `72e3fb7`; merge `53ddee2` | verified | `docs/projectDocs/reports/task-T-58-recon-contact.md` | Разведка/контакт §6; recon-часть `FogOfWarTests`; unit-aware `CreateWithHonesty`. |
| `T-59` | verified, merged | `task/T-59-victory-aar-metrics` @ `54a2c4a`; merge `1ecf3a8` | verified | `docs/projectDocs/reports/task-T-59-victory-aar-metrics.md` | Победа/AAR/3 метрики §7; A через `AmbiguityScorer.Score`; единый токен. |
| `T-60` | verified, merged | `task/T-60-scripted-enemy` @ `faa759d`; merge `f345f43` | verified | `docs/projectDocs/reports/task-T-60-scripted-enemy.md` | Детерминированный скриптовый противник; `EnemyDoctrineTests`; полный прогон `test_01` детерминирован. |

План-правки `architect` в ветке волны: r6 (A1) `72c021c`, r7 (A2, `T-56a`) `a65ced5`; аудит `rules-auditor` A2 — merge `7e0b051`.

## Параллелизм и ownership

- Launch-план r7 соблюдён: G1=`T-55`,`T-56`,`T-57`,`T-58`; G1b=`T-56a` (после G1, до `T-59`); G2=`T-59`; G3=`T-60`. Per-task merge (`--no-ff`), batch не применялся; `T-56` r1 → r2 без merge r1.
- Пересечений ownership в параллельной группе G1 нет: `CourierPool`/`TransmissionResolver` (`T-55`), `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver` (`T-56`), `CombatResolver` (`T-57`), `ReconResolver` (`T-58`).
- Diff волны (`3651fa4..e01e415`, 38 путей) соответствует ownership: production/тесты `Kriegsspiel.Core`/`Kriegsspiel.Core.Tests` по задачам; `T-56a` меняет только `ExecutionResolver.cs` (1 строка токена); `todo.md` — коммиты `architect`; task-handoff/отчёты. Новых файлов вне ownership нет.
- Ветки задач влиты per-task и являются предками `e01e415`. Коммитов в `master`/чужие ветки за время волны не обнаружено (`master` до merge оставался `3651fa4`); scenario evidence — в собственной ветке `scenario/wave6-r1`.
- **Атрибуция (PI-004, process-contract §8):** `git log 3651fa4..e01e415` — авторы `implementer`/`verifier`/`architect`/`rules-auditor` с email роли; merge/report-коммиты `verifier` несут trailer `Made-by-Agent: verifier`; кросс-веточных коммитов нет.

## Post-merge проверки по задачам (в контексте ветки волны @ `e01e415`)

Повторено verifier независимо от scenario-tester в `/tmp/opencode/ks-verifier-wave6-r1` (`dotnet 10.0.404`, ubuntu 22.04, linux-x64):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded**, `0 Warning(s)`, `0 Error(s)`.
- `dotnet test Kriegsspiel.slnx` → **Failed: 0, Passed: 196, Skipped: 0, Total: 196**.
- Общий Wave 6 filter (по плану, включая `ExecutionResolverTests`) → **Failed: 0, Passed: 99, Skipped: 0, Total: 99**.
- Runtime-evidence r1 (совпадает): filtered без `ExecutionResolverTests` → 79/79; integration seam → 6/6; compile seam (`EnemyDoctrineTests|ArbiterIntegrationTests`) → 10/10; seed `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated` → 1/1.
- Per-task (повторено verifier): `EnemyDoctrineTests|ArbiterIntegrationTests` → 10/10; все task-отчёты `T-55`–`T-60`, `T-56a` — вердикт `verified`, merge в ветку волны выполнен.

## Wave-проверка (по сценарию architect, на `e01e415`)

### Общие проверки
- **Сборка/автотесты:** ok / ok (196/196; Wave 6 filter 99/99) — воспроизведено verifier.
- **Проверки переделанных механик (`T-55`–`T-60`, `T-56a`):** покрыты фильтрами/именами тестов; формулы §4–§7 сверены со сценарием и кодом:
  - §7 `CombatResolver`: `LossCoefficient=0.25`, `ReadinessCostPerCombat=10`, `RetreatStrengthRatio=0.30` (совпадают).
  - §6 `ReconResolver`: `DetectionBase=0.25`, `DetectionObservabilityWeight=0.15`, `EdgePenalty=0.15`, clamp `[0.10,0.95]` (совпадают).
  - §4 `CourierPool`: `returnAt=t+2*T_leg`, lost query `+2*T_leg+30`, replacement `+2*T_leg+60`, `expectedReplyAt=deliverAt+L_leg_back+15`, `T_leg>=5` (`PathPlanner.MinCourierLegMinutes`) (совпадают).
- **Воспроизводимость:** тесты детерминированы (фиксированные сценарии/seed); `test_01` полный прогон — два запуска с одинаковым seed равны по `Summary`/`Score`/`IsVictory` (ref `wave6-r1-evidence/seed-test01-determinism.log`). TTY-шаги в сценарий Wave 6 не входят (TTY — Wave 7).
- **Окружение (PI-027):** `dotnet 10.0.404`; `opencode.json` `"lsp": true` (LSP-профиль зафиксирован; навигация — помощь, не evidence); `gh`/CI отсутствуют — ограничение, не выдаётся за успех.

### Integration seam (PI-023, cross-ownership)
- Production-путь резолверов Wave 6 → `IReportFactory.CreateWithHonesty` подтверждён воспроизводимыми assertions через реальную `ReportFactory` (реальный `FrictionTable`) — **6/6**:
  `T-55 QueryReply_IsFormedAtDeliverAt_WithSection6Strength` (own=60, enemy=40); `T-56 Reports_CarryUnitAwareStrengthFields`; `T-57 Resolve_EmitsContactThroughUnitAwareFactory_WithSectionSixStrength`, `Resolve_Contact_HonestyDistortsReportedStrength`; `T-58 Contact_ProducesConfidenceTwoWithSectionSixStrength`, `Contact_HonestyDistortsReportedStrength` (ref `wave6-r1-evidence/integration-seam.log`).
- Вызовы unit-aware фабрики в production-резолверах: `CourierPool:398`, `UnderstandingResolver:209`, `CombatResolver:193`, `ReconResolver:108,139`, `ExecutionResolver:398`; legacy `Report.Create`/`new Report`/`_factory.Create`/`_reports.Create(` в ownership-файлах Wave 6 отсутствуют (grep пуст, ref `constraints-legacy-report.log`).

### Compile seam (cross-task ownership)
- `dotnet build` + `EnemyDoctrineTests` (`T-60`) и `ArbiterIntegrationTests` (`T-61`) компилируются и проходят без правок вне ownership — **10/10** (ref `compile-seam.log`).
- В diff волны `Arbiter.cs`, `ServiceRegistration.cs` и интерфейсы `ITransmissionResolver`/`IUnderstandingResolver`/`ICombatResolver` **не изменены** — форма совместима; конструкторы сохранены через перегрузки/опциональные параметры.

### Ограничения волны (diff `3651fa4..e01e415`, pathspec PI-025)
- Новых проектов/`*.csproj`/`*.slnx`: нет (`git diff --name-only ... -- '*.slnx' '*.csproj'` пуст).
- Новых объявлений `class|record|struct|interface|enum` в `*.cs`: нет (`git diff ... -- '*.cs'` с фильтром — пусто).
- Путей `*/Mvp/*`: нет.
- `AGENTS.md`/`docs/gameDocs/rules.md`: не изменены.
- **Единый статус-токен (PI-024):** литерал `"Failed/Rejected"` в `Kriegsspiel.Core`/`Kriegsspiel.Console` отсутствует; `"FailedRejected"` — `CourierPool:309`, `ExecutionResolver:304`, `UnderstandingResolver:19`, `MetricCalculator:122` (без alias/enum). `T-56a` меняет ровно 1 строку `ExecutionResolver.FailOrder`.
- Refs: `wave6-r1-evidence/constraints-*.log`; воспроизведено verifier.

### Критерий вердикта (PI-024)
- Общие команды успешны; проверки `T-55`–`T-60`, `T-56a` и integration/compile seam подтверждены; новых проектов/типов нет (pathspec `-- '*.cs'`); единый токен `"FailedRejected"` на production-пути, литерала `"Failed/Rejected"` нет. **Известного неразрешённого нарушения `rules.md` на production-пути резолверов Wave 6 нет** → основание для `wave_passed`. «Закрытие» не шире фактического покрытия: `NarrationFallback`/`AiPipelines` (`Report.Create`) относятся к AI-scaffolding вне production-путей резолверов Wave 6 (удаление — `T-64`/`T-65`), не нарушение критерия волны.

## Merge ветки волны в основную

- **Статус: выполнен.** `wave/6-v04-core-mechanics` @ `e01e415` (вместе с настоящим wave-отчётом в `verifier/wave6-r1`) → `master` штатным merge (`--no-ff`), без конфликтов. Ref merge-коммита и финальный `master@commit` — в Status Envelope (чтобы не вписывать хеш коммита в собственное содержимое отчёта).
- Merge выполнен в изолированном worktree `/tmp/opencode/ks-verifier-wave6-merge-r1` (ветка `verifier/wave6-mainline-merge-r1` от `master@3651fa4`); атрибуция `verifier <verifier@kriegsspiel.local>` + trailer `Made-by-Agent: verifier`. `master` переведён fast-forward на merge-коммит; в `master` — только штатный merge, прямых коммитов нет.
- **Post-merge:** выполняется на merge-коммите (build/test), результат — в Status Envelope.

## Ретро процесса (вклад process-master)

- Ретро Wave 6 выполняется `process-master` **после** настоящего `wave_passed` (NEXT в Status Envelope). На момент финализации отчёта канонического вклада `process-master` по Wave 6 нет; раздел дополняется при ретро без переписывания фактов верификации.
- **Факты для ретро (verifier):**
  - **Сработало:** file-first handoff + refs, per-task verify/merge без batch; независимое повторение build/test verifier (196/196; 99/99); integration seam PI-023 дал воспроизводимые assertions через реальную фабрику; PI-025 pathspec удержал проверки «нет новых типов» без ложных срабатываний; PI-024 единый критерий — оба `T-56`/`T-56a` сведены к одному токену до `T-59`.
  - **Замечено (низкое):** сценарий волны `todo.md:120-132` в переданном ref указывает на общие правила, тогда как актуальный блок «Wave 6 — сценарий проверок волны» — `:132-146` (ref-дрейф номеров строк, наблюдение для PI-019); сценарий-фильтр scenario-tester r1 не включал `ExecutionResolverTests` из плана, но full suite (196) покрывал его; verifier повторно прогнал фильтр по плану (99/99) — расхождения по существу нет.
  - **Циклы/регрессии:** не выявлено; `T-56` r1 (`changes_requested`) — штатный review-loop, не регрессия.
- **Ссылки на `PI-*`:** `docs/projectDocs/process-improvement-log.md` — `PI-019` (ref-дрейф), `PI-023` (integration seam), `PI-024` (критерий вердикта/эскалация), `PI-025` (pathspec), `PI-027` (LSP-профиль); `PI-004`/`PI-005` — атрибуция/worktree (verified для Wave 6).

## Итоги

- **Закрыто задач: 7/7** (`T-55`, `T-56` r2, `T-56a`, `T-57`, `T-58`, `T-59`, `T-60`) — verified, per-task merged в ветку волны; post-merge проверки зелёные.
- **Build:** 0 errors / 0 warnings; **full suite:** 196/196; **Wave 6 filter:** 99/99; integration seam 6/6; compile seam 10/10; seed детерминизм 1/1 (2 прогона).
- **Ограничения волны:** нет новых проектов/типов/`Mvp`; канон (`AGENTS.md`, `rules.md`) не изменён; единый статус-токен `"FailedRejected"` на production-пути.
- **Вердикт:** `wave_passed`; волна влита в `master` штатным merge.
- **Блокеры:** нет. **Новые `T-*`/`TD-*`:** нет. Продуктовый код/тесты verifier не правил; `todo.md` verifier не изменял.
- **Маршрут:** далее — ретро Wave 6 (`process-master`); затем `architect`/`orchestrator` — планирование Wave 7.
