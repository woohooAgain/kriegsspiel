# TODO: переход на канон `rules.md` v0.5 (in-place, без сохранения совместимости) — план r15 (A1: хранение A в T-56/T-59; A2: `ExecutionResolver` статус-токен через T-56a; r8: Wave 8 gate fix B1–B5; r9: Wave 8 W8-1 corrective `T-72`; r10: TD-001 zone-only `T-73`; r11: `T-72` ownership delta по review; r12: sync r10 `T-73` после merge `T-72`; r13: FS-027 plan-fix r2, B1–B5; r14: FS-028/FS-029 декомпозиция; r15: plan-fix v0.5 — per-side штаб/пул, strict-схема, миграция контента `T-87`)

Источник требований: `docs/gameDocs/rules.md` (редакция «Ядро движка v0.5», N-10; упрощённый MVP-scope). Waves 5–12 реализованы под v0.4 — исторический факт (обратной силы нет). `docs/gameDocs/rules_extended.md` — только архив/справка, **не** целевые требования.

> **r13 (FS-027):** добавлена декомпозиция `FS-027` (BL-1, штабная карта) — Wave 10–12, `T-74`–`T-78`; план v0.4 (Wave 5–8) не меняется. Правка r2 закрывает gate r1 B1–B5 (`docs/projectDocs/reports/handoffs/verifier-gate-fs027-r1.md` @ `verifier/fs027-gate-r1@dd6a3dd`).

> **r14 (FS-028/FS-029):** добавлена декомпозиция `FS-028` (BL-2, продвинутый ИИ-соперник) — Wave 13–14, `T-79`–`T-83`, и `FS-029` (BL-3, читаемость штабной карты) — Wave 15–16, `T-84`–`T-86`. План r13/Wave 5–12 не меняется; `FS-027` остаётся в силе. FS-028 — модельный/интеграционный scope (знание стороны, доктрина, C1–C6); FS-029 — только слой представления (TTY M1–M9). Оба плана используют базу `master@e223621`; ветки волн не создаются до `gate_passed`.

> **r15 (plan-fix v0.5, FS-028/FS-029):** канон обновлён до `rules.md` v0.5 (N-10: у каждой стороны собственный `hqZone_s` и пул `K_s`; strict-схема сценария без legacy-дефолта и alias `hqZone`; Red-логистика и Red-донесения скрыты от player). План r14 актуализирован по impact-list `docs/projectDocs/reports/handoffs/rules-auditor-enemy-hq-r1.md` §6–§7 (P-1…P-18, M1–M8). Добавлена foundation-задача `T-87` (strict-схема/loader, per-side `GameState`/`Courier`/`CourierPool`, persistence-схема v3, миграция всех 5 сценариев и тестов) в Wave 13; `T-79`–`T-83` перенесены в Wave 14 (знание/доктрина/интеграция/приёмка); Wave 15/16 FS-029 сохраняет состав `T-84`–`T-86`. База плана — `master@6e9de5d` (merge v0.5), ветка `arch/fs028-029-v05-fix-r1`; `rules.md`/`AGENTS.md`/код/спеки этим планом не меняются. Решение по старым сейвам v0.4: явный отказ с сообщением + bump `PersistenceSchema.CurrentVersion` (2→3), без миграции (M8; продуктовый импорт старых сейвов — отдельный запрос).

## База плана и границы

- **База плана r13 (FS-027):** `master@c8f1b9e` (Wave 8 merged; `git rev-parse c8f1b9e` = `c8f1b9e`); ветка плана `arch/fs027-decomp-r1`, worktree `/tmp/opencode/ks-arch-fs027-decomp-r1`; правка — только `docs/projectDocs/todo.md`. Волны FS-027: 10–12; задачи `T-74`–`T-78`.
- **База плана r14 (FS-028/FS-029):** `master@e223621` (`git rev-parse e223621` = `e223621`; BL-3/FS-029 уже в `master`); ветка плана `arch/fs028-029-decomp-r1`, worktree `/tmp/opencode/ks-arch-fs028-029-decomp-r1`; правка — только `docs/projectDocs/todo.md`. Волны FS-028: 13–14 (`T-79`–`T-83`); FS-029: 15–16 (`T-84`–`T-86`). `Content/scenarios/fs027_staff_map_10x10.json` фактически tracked в `e0b1baf`/`master@e223621` (не untracked); не коммитится/не удаляется и не входит в ownership задач — используется read-only как приёмочный контент FS-029.
- **База плана r15 (plan-fix v0.5):** `master@6e9de5d` (`git rev-parse 6e9de5d` = `6e9de5d`; merge канона v0.5, `rules.md` + handoff `rules-auditor-enemy-hq-r1.md`); ветка плана `arch/fs028-029-v05-fix-r1`, worktree `/tmp/opencode/ks-arch-fs028-029-v05-fix-r1`; правка — `docs/projectDocs/todo.md` + handoff `docs/projectDocs/reports/handoffs/architect-fs028-029-v05-fix-r1.md`. Wave 13 — `T-87` (v0.5 foundation); Wave 14 — `T-79`–`T-83` (FS-028); Wave 15 — `T-84`; Wave 16 — `T-85`/`T-86` (FS-029). Все 5 сценариев `Content/scenarios/*.json` мигрируются `T-87` до старта Wave 14; новые FS-028-сценарии создаются сразу в v0.5.
- **Историческая база плана (Wave 6, r5):** `master` @ `9d01004` — содержит влитую Wave 5 (`T-50`–`T-54a`, включая unit-aware `IReportFactory.CreateWithHonesty`), PI-023/024/025/027 и обновлённые скиллы. Историческая база r4 (`wave/5-v04-foundation` @ `85573dc`) — предок `master`; канон-предок: `docs/rules-simplified-mvp` @ `adb8ba4`.
- **Ветка плана r5 (актуализация Wave 6):** `docs/arch-wave6-plan` от `master` @ `9d01004`. Работа — в отдельном linked worktree `/tmp/opencode/ks-arch-wave6-plan`; коммиты только в эту ветку. Правка r5 синхронизирует базу Wave 6 и вносит PI-023/024/025/027 в сценарий/constraint-проверки и seam-ограничения карточек `T-55`–`T-60`.
- **Правка плана r6 (A1, только `T-56`/`T-59`):** `arch/a1-t56-t59-todo-r1` от `wave/6-v04-core-mechanics` @ `a07552b`; устраняет невыполнимое «A сохранять в `Order`»: `Order.AmbiguityScore` — `init`-only и `Order.cs` вне ownership `T-56`; `A` хранится снимком в `EffectiveOrder.AmbiguityScore`, а `T-59` считает метрику `A>0` через публичный `AmbiguityScorer.Score(Order)` (включая недоставленные/отклонённые приказы) и поэтому зависит от `T-56`.
- **Правка плана r7 (A2, добавляет `T-56a`):** продолжение ветки `arch/a1-t56-t59-todo-r1` (новый коммит поверх r6) от `wave/6-v04-core-mechanics`; по авторитетному заключению rules-auditor (`docs/projectDocs/reports/handoffs/rules-auditor-A2-status-string-r1.md §5`) канонический код-токен статуса — `"FailedRejected"` (единый бакет `Failed/Rejected` §7), `rules.md` не меняется. Residue `ExecutionResolver.FailOrder` (`"Failed/Rejected"`) приводится отдельной малой задачей `T-56a` (ownership вне `T-56`) до `T-59`, чтобы метрика §7 не зависела от двух написаний.
- **Правка плана r8 (Wave 8 gate fix, B1–B5):** ветка `arch/wave8-gatefix-r1` от `master` @ `c613f50` (worktree `/tmp/opencode/ks-arch-wave8-gatefix-r1`); закрывает gate-блокеры `docs/projectDocs/reports/handoffs/verifier-gate-wave8-r1.md` B1–B5: явная база волны 8 `master@c613f50`, пункт PI-024 в критерии волны, pathspec-проверка и ownership `Content/friction.json`/`Content/reports.json` в `T-65`, явная база диффа в `T-66`. `rules.md`/`AGENTS.md` не меняются.
- **Правка плана r9 (Wave 8, блокер W8-1 после `wave_failed`):** ветка `arch/wave8-triage-r1` от `wave/8-cleanup-docs` @ `d1d50a6` (worktree `/tmp/opencode/ks-arch-wave8-triage-r1`); по `docs/projectDocs/reports/wave-8-report.md` @ `verifier/wave8-mainline-merge-r1@cceddfb` подтверждён и уточнён residual excluded-механик, получивший owning `T-72`: `fact key`/противоречия, residual `ReportKind`/`GameEvent`, extended/мёртвые ключи `Content/friction.json`/`Content/reports.json`; добавлены machine-checkable negative-list проверки и точный v0.4-набор ключей/значений enum, чтобы критерий волны не зависел от «Заметок». Дополнительно в `T-72` включён `VictoryThreshold` (`TD-003`); non-zone `PreserveStrength` (`TD-001`) оставлен отдельной эскалацией `rules-auditor`. `rules.md`/`AGENTS.md` не меняются.
- **Правка плана r10 (Wave 8, `TD-001` по заключению rules-auditor):** ветка `arch/wave8-td001-r1` от `wave/8-cleanup-docs` @ `8a8818b` (worktree `/tmp/opencode/ks-arch-wave8-td001-r1`); по handoff `docs/projectDocs/reports/handoffs/rules-auditor-TD-001-r1.md` @ `rules-auditor/TD-001-r1@67c51a5` (`needs_change`: v0.4 zone-only, non-zone `PreserveStrength` в `crossing_01` — нарушение канона) добавлена корректирующая `T-73` «TD-001: zone-only цели v0.4 (`crossing_01` + `ObjectiveType`/`ObjectiveEvaluator`)» **после merge `T-72`**; сценарий/критерий волны 8 дополнены machine-checkable zone-only проверками. `rules.md`/`AGENTS.md` не меняются.
- **Правка плана r11 (`T-72` ownership delta по review r1):** ветка `arch/wave8-t72-ownership-r1` от `wave/8-cleanup-docs` @ `8a8818b` (worktree `/tmp/opencode/ks-arch-wave8-t72-own-r1`); по `docs/projectDocs/reports/handoffs/verifier-T-72-r1-review.md` @ `verifier/T-72-r1@e6fe322` (`changes_requested`, только ownership) в карточку `T-72` точечно добавлены 3 вынужденных compile/negative-list файла с явными разрешёнными участками и устранено противоречие «прочие тестовые классы vs compile-fixup»: `Contracts/IGameRules.cs` (default-members `CourierReplacementMinutes`/`QuerySilenceMinutes`), `Persistence/GameStateMapper.cs` (перенос `Knowledge.Facts`), `Core.Tests/ObjectiveEvaluatorTests.cs` (`Knowledge.Facts`/`VictoryThreshold` fixups). `rules.md`/`AGENTS.md` не меняются; код не меняется.
- **Правка плана r12 (sync r10 `T-73` после merge `T-72`):** ветка волны `wave/8-cleanup-docs` @ `92c695f` + merge `arch/wave8-td001-r1@4166302` (`--no-ff`); конфликт `docs/projectDocs/todo.md` разрешён вручную: сохранены r11 ownership delta `T-72` (3 файла с разрешёнными участками) и r10-содержимое `T-73` (карточка, сценарий/критерий, launch), `plan_revision` поднят до `r12`. Код/`rules.md`/`AGENTS.md` не менялись; merge-wave-диф — только `todo.md` + process-handoff `architect-TD001-T73-r1.md`.
- **Предыдущий план r2** (`docs/arch-mvp-refactor-plan-r2` @ `13f197a`) **заменён полностью**: он сохранял совместимость, legacy-fallback и выносил удаление extended-кода за пределы плана. Эти требования отменены. Исторические отчёты не переписываются; `T-30`–`T-47` из r2 не выполняются.
- **FS-*:** `N/A` — это миграция действующего канона `rules.md` на упрощённый MVP, а не новая фича/механика. Трассировка — напрямую к `rules.md §1–§7`.
- **Техдолг:** не планируется; записи по переходу не создаются, задачи плана на них не ссылаются. §6-разрыв на resolver-пути закрывается задачами `T-54a`/`T-56`/`T-57`/`T-58`, а не `TD-*`.
- **Окружение:** `dotnet 10.0.404`; `script` (util-linux) для TTY-прогонов Spectre; CI/gh-пайплайна нет. **LSP (PI-027):** `opencode.json` — `"lsp": true` (встроенный `csharp` LSP); доступность — информация профиля, не блокер gate; fallback `grep`/`glob`/`read` обязателен; LSP — навигация, не evidence. Отсутствие среды фиксировать доказательствами, не выдавать за успех.

## Приоритетные требования перехода

1. **Совместимость не сохраняется.** Разрешено ломать существующие API/поведение/тесты, если это требуется для v0.4 (Waves 5–12) или v0.5 (Waves 13+). Никаких legacy-fallback, dual-engine, `Engine=Legacy|Mvp`, «старых методов ради AI/тестов» и временных обходов в итоговом состоянии.
2. **Тесты не являются контрактом.** Устаревшие тесты и сценарии переписываются или удаляются; добавляются проверки под действующий канон (v0.4 для Waves 5–12; v0.5 для Waves 13+). Новые тестовые классы не создаются — проверки добавляются в существующие тестовые классы (иначе — эскалация).
3. **Только необходимые изменения.** Планируется ровно то, что нужно для перехода на v0.4; расширенные механики не добавляются и не «доделываются».
4. **`docs/projectDocs/todo.md` очищен и содержит только этот план.** Старый план r2/r1 в нём не сохраняется.
5. **Без техдолга.** Переходные задачи закрываются в рамках плана; переходные записи не создаются.

## Triage Wave 5 (r1, `wave_failed`)

- **Причина:** legacy `ExecutionResolver.StatusReport` вызывает `IReportFactory.Create`, который не заполняет `ReportedOwnStrength`/`ReportedEnemyStrength`; у Arrival/Impossible/Status/Contact поля остаются `null`, что нарушает `rules.md §6`. Это не входило в ownership `T-53`/`T-54` и не было явно покрыто `T-55`/`T-58`; `T-65` содержал только общий cleanup.
- **Затронутые корни:** `ExecutionResolver` (legacy `Create`); `UnderstandingResolver` (прямой `Report.Create`); `ReconResolver`/`CombatResolver` (legacy `Create`/`new Report`).
- **Маппинг «причина/затронутые T-* → корректирующая T-*»:**
  - `T-53`+`T-54` (ExecutionResolver ↔ unit-aware ReportFactory) → `T-54a` (новый контрактный член `CreateWithHonesty`, перевод `StatusReport`, §6-тесты на resolver-пути).
  - `T-56` (UnderstandingResolver) → явное требование и проверки §6-strength в самой карточке `T-56` (ownership не меняется).
  - `T-57`/`T-58` (Combat/Recon) → явные требования unit-aware `CreateWithHonesty` и §6-проверки в карточках `T-57`/`T-58`.
  - `T-65` — финальный backstop (legacy `Create`/прямой `Report.Create` вне `ReportFactory`), не единственное покрытие.
- **TD:** не создаётся; переходных `TD-*` нет.
- **Refs:** `docs/projectDocs/reports/wave-5-report.md`; `docs/projectDocs/reports/handoffs/scenario-tester-wave5-r1.md`; `docs/projectDocs/reports/handoffs/wave5-r1-evidence/t54-legacy-path-probe.log`; `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs:364-381`; `Kriegsspiel.Core/Reporting/IReportNarrator.cs:82-124`; `Kriegsspiel.Core/Domain/Report.cs:78-80`.

## Triage Wave 6 (r7, A2 из ревью T-56)

- **Причина:** `ExecutionResolver.FailOrder` (residue Wave 5) выставляет `Order.Outcome = "Failed/Rejected"`, тогда как план (`T-50`/`T-55`/`T-56`/`T-59`) и уже влитые `CourierPool`/`DomainInvariantsTests` используют канонический токен `"FailedRejected"`. При двух написаниях метрика §7 (`T-59`) занижает долю сбоев.
- **Авторитет канона:** rules-auditor (A2, `docs/projectDocs/reports/handoffs/rules-auditor-A2-status-string-r1.md §5`) — ровно 3 статуса; `Failed/Rejected` в §7 — один бакет; канонический сериализованный код-токен — `"FailedRejected"` (без слэша); `rules.md` не меняется.
- **Маппинг «причина/затронутые T-* → корректирующая T-*»:**
  - `ExecutionResolver` (Wave 5 residue, вне ownership `T-56`) → `T-56a` (замена 1 строки токена + тест-assert `Outcome=="FailedRejected"`; выполнить до `T-59`).
  - `UnderstandingResolver` (`"Failed/Rejected"`, B2) → закрывается внутри `T-56` round 2; ownership `T-56` не меняется.
- **TD:** не создаётся; alias `"Failed/Rejected"` в `T-59` не вводится — `T-56a` устраняет раздвоение до `T-59`.
- **Refs:** handoff rules-auditor A2; `ExecutionResolver.cs:304`@`wave/6-v04-core-mechanics@a07552b`; ревью `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md`.

## Triage Wave 8 (gate r1, B1–B5)

- **Причина:** `gate_failed` на плане `master@c613f50`; ветка волны не создавалась. Артефакт: `docs/projectDocs/reports/handoffs/verifier-gate-wave8-r1.md` @ `verifier/wave8-gate-r1@b67044d`.
- **Маппинг «блокер → правка плана»:**
  - B1 (база волны) → launch-план r8: `base: master@c613f50` на верхнем уровне и в записи волны 8 (`branch_pattern: wave/8-cleanup-docs`).
  - B2 (PI-024 в критерии) → критерий Wave 8 дополнен пунктом PI-024 (известное нарушение `rules.md` на production-пути = `failed`/`blocked` + эскалация `architect`); `rules.md` не меняется.
  - B3 (pathspec в `T-65`) → в `T-65` добавлены `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` и `... -- '*.cs'` с ожидаемым результатом.
  - B4 (ownership конфигурации) → `Content/friction.json`/`Content/reports.json` включены в ownership `T-65`; добавлены шаг очистки extended-ключей и grep-проверка `*.json`.
  - B5 (база diff `T-66`) → проверка `T-66` заменена на `git diff wave/8-cleanup-docs...HEAD --name-only` (точка ветвления после merge `T-65`), плюс проверка неизменности `AGENTS.md`/`rules.md`.
- **TD:** не создаётся; исправления в рамках плана волны 8.
- **Refs:** gate-артефакт (выше); сценарий волны 8; карточки `T-65`/`T-66`; launch-план r8.

## Triage Wave 8 (wave-верификация r1, блокер W8-1)

- **Причина:** `wave_failed` по `docs/projectDocs/reports/wave-8-report.md` @ `verifier/wave8-mainline-merge-r1@cceddfb` §«Блокер W8-1»: на production-пути осталась исключённая из v0.4 механика `fact key`/противоречий, residual `ReportKind`/`GameEvent` и extended/мёртвые ключи конфигурации. `T-65` закрыл остаток разделами «Заметки/tech-debt» без owning `T-*`; по PI-024 заметка не является закрытием (волна `wave_failed`, `master` не продвинут).
- **Подтверждение residual (проверено architect на `wave/8-cleanup-docs@d1d50a6`):**
  - `fact key`/противоречия: `Domain/PlayerKnowledge.cs` (`KnowledgeClaim.FactKey:14`, `ZoneKnowledge.Versions:43`, `Conflicting:47`, `PlayerKnowledge.Facts:78`, группировка `:99-141`, fallback `FactKey` `:181`); `Domain/Report.cs:101,124,143`; `Contracts/IReportFactory.cs:14`; `Reporting/IReportNarrator.cs:39,50,92,107`; `Arbitration/{ExecutionResolver:388,404; UnderstandingResolver:206,216; ReconResolver:115,146}`; `Content/ReportTemplates.cs:44`; `Content/FrictionTable.cs:87`; `Content/ContentLoader.cs:476`; `Persistence/{KnowledgeDtos:7,16,26,44,55,68-69,79,85-88,96-97; ReportDto:18,35,53}`; `Console/Commands/{SituationCommand:16,19,38-41,64-97,118; ReportRenderer:51-83,155; MapRenderer:11,27,183,271-273,400,423,436-449; MapCommand:157,166}`.
  - residual `ReportKind`: `Domain/Report.cs:10,16-19` (`CombatResult`, `CivilianRumor`, `Interrogation`, `Loss`, `Contradiction`); ссылки — `ReportRenderer.cs:91-100,146`, `SituationCommand.cs:86`, `Content/reports.json:12,26`, `Tests/Fixtures/TestContent.cs:67`.
  - residual `GameEvent`: `Domain/GameEvent.cs:19-21,23,27`; `Persistence/GameEventDto.cs:22-24,26,30`; `Console/Commands/JournalRenderer.cs:71,339-342`; `Tests/PersistenceTests.cs:635`.
  - конфигурация: `Content/friction.json:12-51`; `Content/FrictionTable.cs:34-99`; `Content/ContentLoader.cs:446-484`. Production читает только `hq.{couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,courierLossBase,reportLossBase}`, `combat.position.{march,attack,defense}`, `combat.terrainDefenseFactor`; `orders.*`, `recon.*`, `combat.lethality*`, `combat.ammoConsumptionPerTick`, `reports.{baseDelayMinutes,jitterMinutes,strengthNoise,honestyDistortionPerLevel,observerError,querySilenceMinutes,impossibleReactionPenaltyMinutes}` не влияют на поведение (формулы `rules.md §5–§7` захардкожены) либо противоречат канону.
  - уточнение по доставке: `ExecutionResolver.StatusReport` (`:390-391`) считает `deliveryMinute` из `reports.baseDelayMinutes/jitterMinutes`, тогда как `rules.md:82` требует `eventMinute + T_leg_back`; поэтому удаление этих ключей включает приведение `StatusReport` к `ReportDeliveryResolver.ResolveLegBackMinutes` (без сохранения legacy-поведения).
  - уточнение из `tech-debt.md`: `TD-003` (`Scenario.VictoryThreshold`, `Objective.VictoryThreshold`) — extended-поле, явно адресованное `T-65`; включается в `T-72`.
- **Маппинг «причина/затронутые T-* → корректирующая T-*»:**
  - `T-65` «Что сделать» п.1 (слияние `fact key`/противоречия) + п.2 (extended-поля/event-типы) + п.6 (конфигурация) → `T-72` (один ownership: механика `fact key` сквозная по Domain/Content/Console/Persistence/Tests; дробление даст пересекающийся ownership).
  - `T-65` «Заметки» (residual event-типы/`ReportKind`/`perBranch`) → `T-72`; отдельные заметки не закрывают owning-задачу (PI-024).
  - `TD-003` (`VictoryThreshold`) → `T-72`.
  - `TD-001` (non-zone `PreserveStrength` в `crossing_01`; `ObjectiveType.PreserveStrength/DelayEnemy/DisableEnemyStrength/NoEnemyCombatEffectiveInZone`, `Objective.{Unit,TargetFaction,UntilMinute,MinPercent,Minutes,ControlMinutes,ControlStateWeights}`) → **не входит в `T-72`** (чтобы не пересекаться ownership); закрывается отдельной `T-73` **после merge `T-72`**. Основание — заключение `rules-auditor` (`needs_change`): v0.4 строго zone-only (`rules.md §1 п.5/§7`), non-zone цель в `crossing_01` — нарушение канона; `rules.md` не меняется. До merge `T-73` волна не может быть `wave_passed`.
  - `T-66` (docs) не затрагивается: `T-72`/`T-73` не удаляют файлы и не меняют структуру каталогов.
- **TD (учёт `tech-debt.md`):** включается `TD-003` (часть про `VictoryThreshold`) в `T-72` и `TD-001` в `T-73`. Не включаются как вне W8-1 (другие причины/решения): `TD-002`, `TD-004`, `TD-005`, `TD-007`, `TD-010`; `TD-006`/`TD-008`/`TD-009` фактически устранены `T-64`/`T-65` (статусы в `tech-debt.md` не обновлялись — вне ownership `T-72`/`T-73`). Переходных `TD-*` не создаётся.
- **Refs:** wave-8-report §W8-1; `docs/projectDocs/reports/handoffs/rules-auditor-TD-001-r1.md`; `docs/projectDocs/reports/task-T-65-extended-scaffolding-removal.md` §«Заметки / tech-debt»; сценарий/критерий волны 8 (ниже); карточки `T-72`/`T-73`; launch-план r10; `docs/projectDocs/tech-debt.md` TD-001/TD-003; `rules.md:3-4,13,82,94,96-103`.

## Сохраняющиеся жёсткие ограничения

1. **Не добавлять новые проекты в решение.** `Kriegsspiel.slnx` не получает новых проектов. Удаление LLM-проекта `Kriegsspiel.AI` (v0.4 исключает LLM) допустимо и планируется в `T-64`.
2. **Не создавать новые классы/типы** (`class`, `record`, `struct`, `interface`, `enum`, включая nested/private/тестовые). Разрешено переделывать/удалять существующие типы, менять поля/свойства/методы/конструкторы, добавлять/удалять члены существующих enum. Если без нового типа объективно невозможно — эскалация `orchestrator` с альтернативой, без молчаливого расширения scope.
3. **In-place рефакторинг.** Никаких `Kriegsspiel.Core/Mvp/*`, `Kriegsspiel.Console/Mvp/*`, второго движка или дублирования типов.
4. **Никаких новых механик сверх `rules.md`.** Extended-механики (morale/fatigue/contact geometry/ветви/ограничения/режимы движения/пленные/граждане/груз/отложенные потери/слияние `fact key`/расширенные метрики) не входят в v0.4 и в MVP-путь не попадают.
5. `AGENTS.md` и `docs/gameDocs/rules.md` не меняются. `docs/projectDocs/todo.md` правит только `architect`.
6. Код без комментариев, если явно не просили.

## Промежуточная сборка (не совместимость)

Чтобы каждая task-ветка и волна собирались до финального удаления extended-кода, в Wave 5–7 допускается **временное** сохранение старых членов/типов, которые ещё не используются v0.4-путём. Это **не** контракт совместимости и **не** dual-path:

- новый код не вызывает старые методы и не читает extended-поля;
- legacy `IReportFactory.Create` остаётся только для промежуточной сборки; после `T-54a` (`ExecutionResolver`) и `T-56`/`T-57`/`T-58` (`UnderstandingResolver`/`CombatResolver`/`ReconResolver`) production-резолверы создают донесения через unit-aware `CreateWithHonesty`, а legacy-член удаляется в `T-65`;
- старые тесты, проверяющие удалённые механики, удаляются/переписываются в той задаче, которая меняет поведение;
- весь временный scaffolding удаляется в `T-65` до приёмки волны 8; после `T-65` в коде не остаётся extended-полей/типов, не входящих в v0.4.

## Формат и правила работы

- **Карточка:** `ID`, `Волна`, `Покрывает`, `Владеет файлами`, `Зависимости`, `Что сделать`, `Как проверить`, `Готово, если`.
- **File ownership:** исполнитель меняет только файлы из `Владеет файлами` (включая `(новый)`). Внутри волны ownership не пересекается; параллельные `implementer` — только по launch-плану. `Не трогать другие файлы` обязательно.
- **Типы:** в каждом PR проверять, что в diff нет новых объявлений `class|record|struct|interface|enum`; допускаются только изменения/удаление существующих. Добавление члена существующего типа допустимо и должно быть перечислено в задаче.
- **Волны:** следующая волна — после merge предыдущей и wave-gate. Валидация/merge — строго по одной `T-XX`; `implementer` не мержит; `verifier` мержит после `verified`; batch запрещён.
- **Gate:** у каждой задачи есть воспроизводимые `Как проверить` и `Готово, если`; у волны — сценарий проверок. При недостаточности ветка волны не создаётся.
- **Канонические команды:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; точечно — `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~<TestClass>"`.
- **Трассировка:** `Покрывает` ссылается на `docs/gameDocs/rules.md §1–§7`; трассы K/B/D — где применимо. Не придумывать несуществующие ID.

## Карта «понятие v0.4 → существующий тип»

| Понятие `rules.md` | Существующий тип/файл, который переделывается |
|---|---|
| Сторона player/enemy | `Faction` (`Domain/Unit.cs`): Blue=player, Red=enemy; `Neutral` не используется v0.4 |
| Поза march/attack/defense | `Posture` (`Domain/Unit.cs`): `March`, `Attack`, `Defend` (defense) |
| Локация node/edge | поля `Unit` (`IsOnEdge`, `EdgeFromZoneId`, `EdgeToZoneId`, `RemainingMinutes`, `EntryEdgeType`) |
| Приказ/эффективный приказ/статус | `Order`, `EffectiveOrder` (`Domain/Order.cs`, `Domain/EffectiveOrder.cs`); статус — строковый `Outcome` |
| Донесение, confidence, лог | `Report`, `GameEvent`, `GameState.DeliveredReports/InTransitReports`, `PlayerKnowledge` |
| Курьеры/ETA | `Courier`, `CourierPool`, `TransmissionResolver` |
| Граф/путь/плечо курьера | `Zone` (`TravelMinutes`, `EdgeTypes`, `Observability`, `DefenseBonus`), `PathPlanner` |
| Часы/фазы | `Clock`, `EventPhase` |
| PRNG | `IRandomSource`, `DeterministicRandomSource` |
| Контракты подсистем | существующие `ITransmissionResolver`, `IUnderstandingResolver`, `IExecutionResolver`, `ICombatResolver`, `IReportFactory`, `IGameRules`, `IKnowledgeUpdater` |
| Фабрика/доставка донесений | `ReportFactory`, `ReportDeliveryResolver` (`Reporting/IReportNarrator.cs`) |
| Интерпретация A/P | `AmbiguityScorer`, `ConflictResolver`, `UnderstandingResolver` |
| Движение/исполнение | `ExecutionResolver` |
| Бой | `CombatResolver` |
| Разведка/контакт | `ReconResolver` |
| Победа/AAR/метрики | `ObjectiveEvaluator`, `AfterActionReport`, `MetricCalculator` |
| Контент/сценарий | `ContentLoader`, `Scenario`, `ScenarioBundle`, `Objective` |
| Арбитр/тик | `Arbiter`, `TurnResult` |
| Противник | `EnemyDoctrine` (детерминированный скриптовый контроллер) |
| Консоль | существующие `OrderBuilder`, `OrderCommand`, `QueryCommand`, `MapCommand`, `MapRenderer`, `JournalCommand`, `JournalRenderer`, `ReportRenderer`, `SituationCommand`, `SaveCommand`, `LoadCommand`, `GameLoop`, `ServiceRegistration`, `Program` |
| Persistence | существующие `Persistence/*` DTO/mapper и `Console/Persistence/JsonSaveStore` |
| Тесты | существующие тестовые классы `Kriegsspiel.Core.Tests/*` |

## Карта волн

| Волна | Задачи | Зависимости | Launch-план (группы) | Сценарий проверок волны |
|---|---|---|---|---|
| Wave 5 — фундамент v0.4 | `T-50`–`T-54`, `T-54a` | нет; `T-51`–`T-53` после `T-50`; `T-54` после `T-53`; `T-54a` после `T-53`/`T-54` | G1=`T-50`; G2=`T-51`,`T-52`,`T-53`; G3=`T-54`; G4=`T-54a` | См. «Wave 5 — сценарий». Build + полный test + фильтры домена/часов/PRNG/контента/движения/донесений; unit-aware §6-strength на resolver-пути; нет новых проектов/типов. |
| Wave 6 — механики ядра | `T-55`–`T-60`, `T-56a` | Wave 5 (включая `T-54a`); `T-55`–`T-58` после `T-54a`; `T-56a` после `T-55`/`T-56`, до `T-59`; `T-59` после `T-56` (A/`AmbiguityScorer.Score`) и `T-56a` (единый токен `FailedRejected`); `T-60` после `T-56`/`T-59` | G1=`T-55`,`T-56`,`T-57`,`T-58`; G1b=`T-56a`; G2=`T-59`; G3=`T-60` | См. «Wave 6 — сценарий». Build + полный test + фильтры transmission/understanding/execution/combat/recon/objective/doctrine; проверки формул §4–§7, unit-aware §6-strength и единого статус-токена `FailedRejected`. |
| Wave 7 — интеграция, консоль, persistence, удаление LLM | `T-61`–`T-64`, `T-67` | Wave 6; `T-63` после `T-61`; `T-62` после `T-61`/`T-63`; `T-64` после `T-62`; `T-67` после `T-64`/`T-63`/`T-62` | G1=`T-61`; G2=`T-63`; G3=`T-62`; G4=`T-64`; G5=`T-67` | См. «Wave 7 — сценарий». Build + полный test + TTY `test_01`/`crossing_01` из keystroke-fixture + console save/load + отсутствие LLM (`appsettings.json`/repo-wide) и новых типов + PI-024-критерий + детерминизм `Report.Id`/`EffectiveOrder.Id`/id курьера/saved JSON (`T-67`). |
| Wave 8 — удаление scaffolding и документация | `T-65`, `T-66`, `T-72`, `T-73` | Wave 7; `T-66` после `T-65`; `T-72` — корректирующая после `wave_failed` W8-1, база `wave/8-cleanup-docs@d1d50a6`; `T-73` — TD-001 zone-only после merge `T-72` | G1=`T-65`; G2=`T-66` (роль `docs-maintainer`); G3=`T-72` (корректирующая W8-1); G4=`T-73` (TD-001 zone-only, последовательно после `T-72`) | См. «Wave 8 — сценарий». Build/test зелёные; negative-list W8-1 пуст (`fact key`/противоречия, residual `ReportKind`/`GameEvent`/конфигурация); zone-only цели (`ObjectiveType`/`crossing_01`) и enum/config key-set точные; docs соответствуют v0.4; `AGENTS.md`/`rules.md` не изменены. |

## Сценарии проверок волн (для verifier)

Общие правила:
- Выполнять **на ветке волны** после merge всех задач волны, до merge в `main`.
- `dotnet build Kriegsspiel.slnx` — успех, 0 ошибок; `dotnet test Kriegsspiel.slnx` — все тесты зелёные. В окружении без `dotnet` — ограничение с доказательствами, не успех.
- «Дублировать `Как проверить` `T-XX`» = выполнить команды/шаги задачи и подтвердить её утверждения на состоянии ветки волны.
- **Проверка ограничений (pathspec, PI-025):** `git diff --name-only <base>..<wave-branch> -- '*.slnx' '*.csproj'` не содержит новых проектов/`*.csproj`; `git diff <base>..<wave-branch> -- '*.cs'` не содержит новых объявлений `class|record|struct|interface|enum` (допустимы только изменения/удаление существующих); нет путей `*/Mvp/*`. Несфильтрованный diff для утверждений «нет новых типов» не использовать; LSP не заменяет pathspec-проверку (PI-027).
- Старые тесты не сохраняются «пакетом»: каждый затронутый тестовый класс переписан на v0.4-инвариант или удалён вместе с проверяемой extended-механикой.
- **Сборка на швах ownership:** изменение публичных конструкторов/интерфейсов резолверов не должно ломать компиляцию тестовых файлов чужого ownership (сохранять перегрузки/опциональные параметры; см. Wave 6 compile seam).

### Wave 5 — сценарий проверок волны

- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests|FullyQualifiedName~ClockTests|FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~ExecutionResolverTests|FullyQualifiedName~ReportTests"`.
- **Проверки переделанных механик (дублировать из задач):**
  - `T-50` (домен/состояние/донесения): `DomainInvariantsTests`, knowledge-часть `FogOfWarTests`. Утверждения: `IsCombatEffective` = только `Strength >= 0.30 * InitialStrengthSnapshot`; edge-локация и один `PendingOrder`; `Order`/`EffectiveOrder` поддерживают move/hold/recon, target, deadline, forbidden, `Outcome`; `Report` — обязательные поля и confidence 1..3; knowledge append-only без слияния; `GameState` — append-only лог; новых типов событий/классов нет.
  - `T-51` (часы/PRNG): `ClockTests`. Утверждения: порядок `(minute, phase, sequence)`; фазы §2; запрет планирования в прошлое; `PendingCount`; одинаковый seed/state → одинаковая последовательность; `Restore`/`Reset` восстанавливают состояние.
  - `T-52` (контент): `ContentLoaderTests`. Утверждения: `test_01`/`crossing_01` загружаются в v0.4-схеме; негативные кейсы (defenseBonus вне 0..2, observability вне 1..3, travelTime/courierTime <= 0, K<1, вероятности вне [0,1], дубли id, несимметричное ребро, endMinute не кратен 30, seed отсутствует, initialStrength<=0, readiness вне 0..100, ammo<0, traits вне 0..3) дают контролируемую ошибку; legacy-fallback отсутствует.
  - `T-53` (движение): `ExecutionResolverTests`. Утверждения: вес ребра и фактическое время по §5; forbidden start запрещает возврат; `T_leg`/`T_leg_back` min 5; `RemainingMinutes` уменьшается по 1/мин; немедленный переход на следующее ребро без уменьшения нового в этом тике; offroad −5 readiness; posture; move→hold; pendingOrder; нет телепорта; hold/recon не двигаются.
  - `T-54` (донесения): `ReportTests`. Утверждения: confidence по §6; `ReportedOwnStrength = null` для ReconResult; honesty 0.12; потеря `rand() < p_report_loss`; `deliveryMinute = eventMinute + T_leg_back` (min 5); версии не сливаются; T_leg_back фиксируется на событие.
  - `T-54a` (unit-aware §6 на resolver-пути): `ExecutionResolverTests`, `ReportTests`. Утверждения: `ExecutionResolver.StatusReport` формирует Arrival/Impossible/Status/Contact через `IReportFactory.CreateWithHonesty`; у не-Recon донесений `ReportedOwnStrength` не `null` и искажён по honesty; `ReportedEnemyStrength == 0` без обнаруженного противника и равен сумме strength enemy в наблюдаемом узле для Contact; confidence/`deliveryMinute` не изменились; в `ExecutionResolver.cs` нет производственного вызова legacy `_reports.Create`.
- **Критерий:** общие команды успешны, проверки `T-50`–`T-54` и `T-54a` подтверждены, новых проектов/типов нет.

### Wave 6 — сценарий проверок волны

- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~TransmissionResolverTests|FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests|FullyQualifiedName~ExecutionResolverTests|FullyQualifiedName~CombatResolverTests|FullyQualifiedName~FogOfWarTests|FullyQualifiedName~ObjectiveEvaluatorTests|FullyQualifiedName~EnemyDoctrineTests"`.
- **Integration seam (PI-023, cross-ownership):** production-путь резолверов Wave 6 → `IReportFactory.CreateWithHonesty` (контракт влит в `T-54a`, вне ownership Wave 6) подтверждается ≥1 воспроизводимой assertion через реальную фабрику: минимум один прогон, где донесение `T-55`/`T-56`/`T-57`/`T-58` создаётся unit-aware фабрикой с §6-полями; агрегированный `grep` по ownership-файлам (вместе с pathspec-проверкой `git diff -- '*.cs'`) подтверждает отсутствие `Report.Create`/legacy `_factory.Create`/`new Report` в production-путях. LSP find-references — помощь, не evidence.
- **Compile seam (cross-task ownership):** `T-55`/`T-56`/`T-57` меняют конструкторы/интерфейсы резолверов и обязаны сохранять публичную совместимость, чтобы тестовые файлы чужого ownership (`EnemyDoctrineTests`@`T-60`, `ArbiterIntegrationTests`@`T-61`) компилировались без правок вне ownership: перегрузки/опциональные параметры по умолчанию; не менять форму `ITransmissionResolver`/`IUnderstandingResolver`/`ICombatResolver` так, чтобы требовались правки `ServiceRegistration`/`Arbiter` (Wave 7).
- **Проверки переделанных механик (дублировать из задач):**
  - `T-55` (курьеры/запросы/тишина): `TransmissionResolverTests`. Утверждения: приоритет Query>Order, далее FIFO; ETA от фактической отправки; `T_leg` min 5, `deliverAt=t+T_leg`, `returnAt=t+2*T_leg`; потеря на `sentMinute`; возврат `sentMinute+2*T_leg+60`; `QueryReply` в `deliverAt`; `deliveryMinute=deliverAt+T_leg_back`, `expectedReplyAt=deliverAt+T_leg_back+15`; `SilenceDetected`; потерянный курьер — `sentMinute+2*T_leg+30`; `QueryReply` формируется через unit-aware `IReportFactory.CreateWithHonesty` с §6-полями (`ReportedOwnStrength` не `null`, `ReportedEnemyStrength` 0/сумма), прямого `Report.Create` в `TransmissionResolver`/`CourierPool` нет.
  - `T-56` (понимание приказа): `AmbiguityScorerTests`, `UnderstandingResolverTests`. Утверждения: A=0; +0.70 при target==null и intent!=hold; +0.15 при deadline==null и intent==move; P по §5; A сохраняется снимком в `EffectiveOrder.AmbiguityScore`, `Order.AmbiguityScore`/структурные поля `Order` не мутируются; forbidden-конфликт по pedantry/init; искажение при A>0 и pedantry<2 (target null → случайный смежный; recon — узел через ребро от смежного; target != null → swap move/hold); pedantry>=2 → ClarificationRequest; deadline expiry; pendingOrder перезаписывается и применяется на завершении ребра; Request/Status донесения формируются через unit-aware `IReportFactory.CreateWithHonesty` с `ReportedOwnStrength` по §6 и `ReportedEnemyStrength` 0/сумма, прямого `Report.Create` в `UnderstandingResolver` нет; `FailedOutcome == "FailedRejected"` (B2).
  - `T-56a` (статус-токен `ExecutionResolver`): `ExecutionResolverTests`. Утверждения: Impossible/deadline → `Order.Outcome == "FailedRejected"`; литерал `"Failed/Rejected"` в production-коде `Kriegsspiel.Core`/`Kriegsspiel.Console` отсутствует; `CourierPool`/`T-50` токен не менялся; `T-59` читает только `"FailedRejected"` (без alias).
  - `T-57` (бой/отход): `CombatResolverTests`. Утверждения: бой на `t%30==0`; Power по §7 (posture march/attack/defense, terrain только defense, ammo 0→0.5); одновременные потери `0.25*Power_enemy/(sum)*strength`; ammo−1, readiness−10; strength 0 → удаление; отход при strength<0.30*initial в смежный узел без противника с min travelTime; иначе уничтожение; contact geometry/morale/capture не участвуют; Contact при начале боя — через unit-aware `IReportFactory.CreateWithHonesty` с §6-strength, прямого `new Report`/legacy `Report.Create` в `CombatResolver` нет.
  - `T-58` (разведка/контакт): recon-часть `FogOfWarTests`. Утверждения: `p_detect=clamp(0.25+0.15*observability-edgePenalty,0.10,0.95)`; edgePenalty 0.15 при входе/offroad recon, 0 при периодической проверке в узле; каденция каждый 1-мин тик с deliverAt; успех → один ReconResult confidence 3 и остановка; 30-мин окно → один ReconResult confidence 1; смена приказа сбрасывает окно; Contact confidence 2; recon из соседнего узла не участвует в бою; Contact — `ReportedOwnStrength` по §6 и `ReportedEnemyStrength` = сумма enemy в узле; ReconResult — `ReportedOwnStrength == null`, `ReportedEnemyStrength` 0/сумма; используется unit-aware `CreateWithHonesty`, legacy `_factory.Create` отсутствует.
  - `T-59` (победа/разбор): `ObjectiveEvaluatorTests`. Утверждения: Score=Σ W_v*StateScore; Achieved/Contested/Failed по §7; победа при Score>=WinThreshold; для приказа фиксируются createdMinute/sentMinute/deliverAt/original/effective/status; доля `A>0` считается по `AmbiguityScorer.Score(Order)` (включая недоставленные/отклонённые приказы), не по кэшу `Order.AmbiguityScore`; доля Distorted или FailedRejected считается по единому токену `"FailedRejected"` (после `T-56a`, без alias `"Failed/Rejected"`); ровно 3 метрики §7; расширенных метрик нет.
  - `T-60` (противник): `EnemyDoctrineTests`. Утверждения: скриптовый контроллер подаёт enemy-приказы в том же `Order`-формате на CommandPhase; полный прогон до endMinute детерминирован; победа/поражение считается; нет скрытой истины в MVP-событиях.
- **Критерий (PI-024):** общие команды успешны, проверки `T-55`–`T-60`, `T-56a` и integration/compile seam подтверждены, новых проектов/типов нет (pathspec `-- '*.cs'`); единый статус-токен `"FailedRejected"` на production-пути, литерала `"Failed/Rejected"` нет. Известное неразрешённое нарушение `rules.md` на production-пути — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`; «закрытие» не шире фактического покрытия.

### Wave 7 — сценарий проверок волны

- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~PersistenceTests"`.
- **Compile/integration seam (cross-task ownership):** `T-61` меняет публичный конструктор `Arbiter` (владелец `Kriegsspiel.Core/Arbitration/Arbiter.cs`), а его потребитель — `ServiceRegistration.cs` (`T-62`). При merge-порядке `T-61`→`T-63`→`T-62` `T-61` обязан сохранить компилируемую форму конструктора (перегрузка/опциональные параметры), чтобы решение собиралось после merge `T-61` до переделки DI; `T-62` приводит `ServiceRegistration` к актуальному ctor. Проверка: `dotnet build` зелёный после merge `T-61` и после `T-62`; `new Arbiter(...)` в `ServiceRegistration.cs` соответствует сигнатуре. Дополняет общий compile seam «Сборка на швах ownership» (там покрыты только тестовые файлы) на production-путь Producer(`T-61`)→Consumer(`T-62`).
- **Проверки переделанных/интегрированных механик (дублировать из задач):**
  - `T-61` (арбитр/тик): `ArbiterIntegrationTests`. Утверждения: порядок шагов §2 (отправка → доставка/интерпретация → движение/обнаружение/deadline → бой+отдых каждые 30 → доставка донесений/возврат курьеров/SilenceDetected); лексикографический порядок id; CommandPhase каждые 30; in-transit донесение не теряется на границе; `TurnResult` содержит только доставленное к target; одинаковый seed → одинаковый EventLog; отдых +5 readiness тем, кто не двигался и не воевал 30 минут.
  - `T-62` (UI/DI): build + TTY-сценарий из закоммиченного keystroke-fixture (см. «TTY/детерминизм»). Утверждения: меню ОБСТАНОВКА/КАРТА/ПРИКАЗ/ЗАПРОС/ЖУРНАЛ/ВРЕМЯ/СОХРАНИТЬ/ЗАГРУЗИТЬ/ВЫЙТИ; доступны только move/hold/recon, targetZone, deadline, forbiddenZone; предпросмотр A/P; карта/журнал/обстановка используют только доставленные донесения/лог и топологию; различают `QuerySilence`/`ReportLost`; LLM не вызывается; `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` пуст (LLM-ключи удалены в `T-62`).
  - `T-63` (persistence): `PersistenceTests`. Утверждения: round-trip сохраняет минуту/очередь часов, RNG state/seed, зоны/рёбра/edge-локации, приказы/effective/pending/outcome, курьеров/ETA, in-transit/delivered отчёты, knowledge/report log, EventLog; после load продолжение детерминировано.
  - `T-64` (удаление LLM): build/test. Утверждения: `Kriegsspiel.AI` удалён из решения и ссылок Console; LLM-классы/промпты/тесты удалены; `grep -R "Kriegsspiel.AI\|UseLlm\|Llm" -n --include='*.cs' --include='*.csproj' --include='*.slnx' --include='*.json' .` не находит живых ссылок (кроме истории git и docs); `DeterministicRandomSource` остаётся; `appsettings.json` проверяется read-only (удаление ключей — ownership `T-62`).
  - `T-67` (детерминизм `Report.Id`/`EffectiveOrder.Id`/id курьера/saved JSON): `ReportTests` + `PersistenceTests` + TTY `test_01` ×2. Утверждения: при одинаковом seed/порядке создания донесений `Report.Id` совпадает (детерминированный run-scoped уникальный id, без случайного `Guid`); `Report.Id` уникален в пределах прогона; производный `FactKey` детерминирован; `EffectiveOrder.Id` (из `order.Id` + `OrderVersion`) и id курьера (замена потерянного/`EnsureCouriers`) детерминированы; два TTY-прогона `test_01` с одинаковым seed дают идентичные `saves/*.json` после нормализации имени файла (включая `effectiveOrders[].value.id` и `couriers[].id`; см. «TTY/детерминизм»).
- **TTY/детерминизм (scripted input):** интерактивный `SelectionPrompt` (`Kriegsspiel.Console/Startup/GameLoop.cs`) требует TTY, поэтому вход подаётся из закоммиченных keystroke-fixture через псевдотерминал `script` (redirect в stdin самого `script`, не в дочерний `dotnet run`).
  - Fixtures (владелец `T-62`): `Kriegsspiel.Console/Fixtures/test_01.stdin`, `Kriegsspiel.Console/Fixtures/crossing_01.stdin` — байтовые последовательности (стрелка вниз `\x1b[B`, Enter `\r`). `test_01` покрывает `ОБСТАНОВКА` → `КАРТА` → `ПРИКАЗ` (значения по умолчанию) → `ВРЕМЯ` ×2 → `СОХРАНИТЬ` → `ЗАГРУЗИТЬ` → `ВЫЙТИ`; `crossing_01` — `ОБСТАНОВКА` → `ЖУРНАЛ` → `ВЫЙТИ`. Fixture перегенерируется `T-62` после переделки `GameLoop`/`OrderBuilder`; точная последовательность и способ получения фиксируются в handoff.
- **Smoke-команды (псевдотерминал + fixture в stdin `script`):**
  - `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/mvp-smoke-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin`
  - `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/mvp-smoke-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin`
  - Утверждения: оба прогона доходят до `Сценарий завершён.` и завершаются кодом 0 (без зависания на `SelectionPrompt`); лог содержит все пункты меню и вывод выбранных действий; `СОХРАНИТЬ`→`ЗАГРУЗИТЬ` проходит TTY-путь `SaveCommand`/`LoadCommand` (сообщение `Сохранение загружено.`).
  - Детерминизм: два прогона `test_01` с одинаковым seed; сравнить содержимое сохранённых `saves/*.json` (нормализовать имя файла) — совпадение; детерминизм `Report.Id`/`FactKey` и равенство saved JSON обеспечивает `T-67`.
- **Критерий (PI-024):** общие команды, `T-61`–`T-64`, `T-67`, TTY-прогоны из keystroke-fixture, console save/load подтверждены; детерминизм `Report.Id`/`FactKey`, `EffectiveOrder.Id` и id курьера (замена потерянного/`EnsureCouriers`), а также saved-JSON (два `test_01` прогона с одинаковым seed → идентичные `saves/*.json` после нормализации имени, включая `effectiveOrders[].value.id` и `couriers[].id`) подтверждён (`T-67`); LLM/dual-engine отсутствуют (`appsettings.json` без `UseLlm`/`Llm`; repo-wide grep включая `*.json`); compile seam `Arbiter`(`T-61`)↔`ServiceRegistration`(`T-62`) подтверждён; новых проектов/типов нет (pathspec). Известное неразрешённое нарушение `rules.md` на production-пути — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`; «закрытие» не шире фактического покрытия.

### Wave 8 — сценарий проверок волны (cleanup/docs)

- **База волны:** `master@c613f50`; `wave/8-cleanup-docs` создана от неё; волновой дифф — `git diff c613f50..wave/8-cleanup-docs`. **База корректирующей `T-72`:** `wave/8-cleanup-docs@d1d50a6` (после merge `T-65`/`T-66`); **база `T-73`:** ветка волны после merge `T-72`. Повторная волновая проверка — на ветке волны после merge `T-72` и `T-73` (строго в этом порядке).
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
- **Проверки ограничений (pathspec, PI-025, база `c613f50`):**
  - `git diff --name-only c613f50..wave/8-cleanup-docs -- '*.slnx' '*.csproj'` — пусто (новых/изменённых проектов нет; `Kriegsspiel.AI` удалён в `T-64`).
  - `git diff c613f50..wave/8-cleanup-docs -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; допустимы только удаления/изменения существующих.
  - `git diff --name-only c613f50..wave/8-cleanup-docs -- AGENTS.md docs/gameDocs/rules.md` — пусто.
- **Проверки `T-65` (исторические; недостаточны для broad-критерия — см. W8-1):** удалены `Cargo`, `CivilianGroup`, `ContactGeometry`, `PendingCasualty`, `OrderBranch`, `MovementMode`, `OrderConstraint`, ветви/режимы движения/груз/граждане/отложенные потери; legacy `IReportFactory.Create`/прямой `Report.Create` вне `ReportFactory` отсутствует; старые тесты удалённых механик удалены; сборка/тесты зелёные.
- **W8-1 corrective (авторитетные проверки `T-72`, дублировать из карточки):**
  - negative-list `fact key`/противоречия: `git grep -nE 'FactKey|factKey|Conflicting|OnlyConflicting|KnowledgeClaim|\.Versions\b|Contradiction' -- '*.cs' '*.json'` — пусто (допустимы только внутренние ключи `Report.Facts` `zoneId`/`value`/`tLegBack` без `FactKey`-группировки).
  - negative-list residual `ReportKind`: `git grep -nE 'ReportKind\.(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)|"(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)"' -- '*.cs' '*.json'` — пусто; `DomainInvariantsTests` утверждает точный набор `Enum.GetNames<ReportKind>()` = `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon`.
  - negative-list residual `GameEvent`: `git grep -nE 'EdgeDestroyed|CamouflageRevealed|GuardRelieved|OrderSuperseded|ZoneControlChanged' -- '*.cs' '*.json'` — пусто.
  - negative-list конфигурации: `git grep -nE '"(courierReplacementMinutes|courierLossPerKm|courierLossHostileBonus|p0|pMin|pMax|pMinModifierType|ambiguity|traits|missingTarget|vagueFormulation|missingDeadline|missingReportTime|perBranch|literalism|caution|initiative|lethalitySelf|lethalityEnemy|ammoConsumptionPerTick|detectionBase|detectionObservabilityWeight|opDetectionBonus|camouflageStealthBonus|detectionMin|detectionMax|successBase|unconsciousFailBase|unconsciousFailCap|factKeyWindowMinutes|baseDelayMinutes|jitterMinutes|strengthNoise|honestyDistortionPerLevel|observerError|querySilenceMinutes|impossibleReactionPenaltyMinutes|factKey)"' -- Content/friction.json Content/reports.json` — пусто; `ContentLoaderTests` утверждает точный key-set `Content/friction.json` (`hq.{couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,courierLossBase,reportLossBase}`, `combat.position.{march,attack,defense}`, `combat.terrainDefenseFactor`) и отсутствие `factKey`/residual kinds в `Content/reports.json`.
  - модель/loader не содержат удалённых конфиг-типов: `git grep -nE 'OrderParameters|ReconParameters|ReportParameters|AmbiguityWeights|TraitCoefficients|PMinModifierType|LethalitySelf|LethalityEnemy|AmmoConsumptionPerTick|FactKeyWindowMinutes|CamouflageStealthBonus|ObserverError|ImpossibleReactionPenalty|ReportBaseDelayMinutes|ReportJitterMinutes|QuerySilenceMinutes|PerBranch|MissingReportTime' -- '*.cs'` — пусто.
  - `T-72` (=уточнение `TD-003`): `git grep -n 'VictoryThreshold' -- '*.cs' '*.json'` — пусто.
  - доставка по канону: `ExecutionResolverTests` утверждает `DeliveryMinute == EventMinute + T_leg_back` (min 5) для Arrival/Status/Contact; `git grep -nE 'BaseDelayMinutes|JitterMinutes' -- '*.cs'` — пусто.
  - knowledge без слияния/приоритизации: `DomainInvariantsTests`/`FogOfWarTests` утверждают, что все доставленные `Report` остаются в `DeliveredReports`/EventLog, `ZoneKnowledge` обновляется последним донесением без `Versions`/`Conflicting`/приоритизации (`rules.md:94`).
  - smoke консоли (изменены `SituationCommand`/`MapCommand`/`MapRenderer`/`QueryCommand`): `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/w8-t72-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` — код 0, лог содержит `Сценарий завершён.`; два прогона с одинаковым seed дают идентичные `saves/*.json` после нормализации имени файла (регрессия `T-67`).
- **TD-001 zone-only (авторитетные проверки `T-73`, после merge `T-72`):**
  - контент zone-only: `git grep -nE '"type"[[:space:]]*:[[:space:]]*"(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone|EvacuateCivilians|BlockEvacuation)"' -- 'Content/scenarios/*.json'` — пусто; `crossing_01` содержит только `HoldZone` с существующей `zone`, сумма `weight` = 1.0, `WinThreshold` 0.7 достижим zone-only.
  - модель/loader без non-zone целей: `git grep -nE 'ObjectiveType\.(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone)' -- '*.cs'` — пусто; `git grep -n 'StrengthState' -- '*.cs'` — пусто; в `Content/Objective.cs` нет non-zone полей (`Unit|TargetFaction|UntilMinute|MinPercent|Minutes|ControlMinutes|ControlStateWeights`).
  - evaluator zone-only (тест): `ObjectiveEvaluatorTests` утверждает `Score = Σ W_v · StateScore(v)` только по `Zone` (Achieved 1.0 / Contested 0.5 / Failed 0.0 по `isCombatEffective`); цель без `Zone` даёт 0 либо отклоняется загрузчиком; non-zone ветки нет.
  - loader (тест): `ContentLoaderTests` — цели `test_01`/`crossing_01` только `HoldZone` c существующей зоной, weight sum 1; non-zone поля/типы не десериализуются/отклоняются.
  - smoke: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/w8-t73-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` — код 0, `Сценарий завершён.`
  - pathspec/`AGENTS.md`/`rules.md` — как в общем критерии (пусто/не изменены), новых типов/проектов нет.
- **Проверки `T-66`:** `structure.md` отражает фактические Core/Console/Test-файлы v0.4, `test_01`/`crossing_01`, отсутствие `Kriegsspiel.AI`; `readme.md` описывает запуск/проверки v0.4; `instructions.md` актуален; дифф `T-66` относительно точки ветвления (`git diff wave/8-cleanup-docs...task/T-66-* --name-only`, либо соответствующий merge-коммит) содержит только `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md`.
- **Критерий (PI-024):** build/test зелёные; negative-list W8-1 (выше) пуст; точные enum/config key-set подтверждены тестами; docs консистентны; новых проектов/типов нет (pathspec); `AGENTS.md`/`rules.md` не изменены; `TD-003` (`VictoryThreshold`) закрыт в `T-72`; `TD-001` (non-zone цели) закрыт в `T-73` (zone-only `ObjectiveType`/`crossing_01`). Порядок: `T-72` → `T-73` → повторная wave-проверка → per-wave merge; batch запрещён. Известное неразрешённое нарушение `rules.md` на production-пути — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`; «закрытие» не шире фактического покрытия, «Заметки» per-task не заменяют owning `T-*`.

## Карточки задач

### T-50 — Домен v0.4: Unit/Order/Report/GameState/Knowledge
- **ID:** `T-50`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §1, §3, §4, §6, §7` (доменные поля, локация/поза, структура донесений, `isCombatEffective`, append-only лог); трассы K/B/D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Domain/Unit.cs`
  - `Kriegsspiel.Core/Domain/Order.cs`
  - `Kriegsspiel.Core/Domain/EffectiveOrder.cs`
  - `Kriegsspiel.Core/Domain/Report.cs`
  - `Kriegsspiel.Core/Domain/GameEvent.cs`
  - `Kriegsspiel.Core/Domain/GameState.cs`
  - `Kriegsspiel.Core/Domain/Zone.cs`
  - `Kriegsspiel.Core/Domain/CommanderTraits.cs`
  - `Kriegsspiel.Core/Domain/Courier.cs`
  - `Kriegsspiel.Core/Domain/PlayerKnowledge.cs`
  - `Kriegsspiel.Core/Contracts/IGameRules.cs`
  - `Kriegsspiel.Core/Contracts/IKnowledgeUpdater.cs`
  - `Kriegsspiel.Core/Arbitration/KnowledgeUpdater.cs`
  - `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
  - `Kriegsspiel.Core.Tests/FogOfWarTests.cs` (только knowledge-часть; recon-часть — `T-58`)
  - `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** нет.
- **Что сделать:**
  1. Переделать `Unit`: edge-локация (`IsOnEdge`, `EdgeFromZoneId`, `EdgeToZoneId`, `RemainingMinutes`, `EntryEdgeType`), единичный `PendingOrder`, `LastMovedMinute`, `LastFoughtMinute`; `IsCombatEffective` = только `Strength >= 0.30 * (InitialStrengthSnapshot > 0 ? InitialStrengthSnapshot : Strength)`. `Posture.Defend` используется как defense. Extended-члены пока оставить только для промежуточной сборки, v0.4-путём не читать.
  2. Переделать `Order`/`EffectiveOrder`: move/hold/recon, targetZone, deadline, forbiddenZone, `Outcome` (Executed/Distorted/FailedRejected), CreatedMinute/SentMinute/DeliverAt, связь с `EffectiveOrder`; `PendingOrder` перезаписывается. Extended-поля (ветви/ограничения/режимы) не использовать.
  3. Переделать `Report`: `ObservedZoneId`, `ReportedOwnStrength` (`int?`), `ReportedEnemyStrength`, confidence 1..3; MVP-лог не сливает версии и не приоритизирует.
  4. Переделать `PlayerKnowledge`/`KnowledgeUpdater`: append-only все доставленные версии; не повышать/не понижать confidence, не сливать `fact key`; no-data/empty/occupied по факту донесения; скрытую истину не хранить.
  5. Переделать `GameState`: использовать существующие списки как append-only лог; добавить `HqZoneId`, `EndMinute`, `Seed`, `RngState`; новые типы/коллекции-классы не вводить.
  6. Переделать `GameEvent` без новых record-типов: зафиксировать MVP-семантику существующих событий; события отдыха/победы выражать существующими событиями/`TurnResult`/AAR, не добавляя типы.
  7. Переделать `Zone`/`CommanderTraits`/`IGameRules`: observability 1..3, defenseBonus 0..2, travel/courier times, edge type; traits Init/Pedantry/Honesty через существующие `Initiative`/`Literalism`/`ReportHonesty`; порог 0.30 и MVP-константы в `IGameRules`.
  8. Переписать `DomainInvariantsTests`, knowledge-часть `FogOfWarTests` и `TestContent` под v0.4; удалить проверки extended-инвариантов.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests"`
  - Утверждения: `IsCombatEffective` false при `strength < 0.30*initial`, true при равенстве; edge-локация хранит `RemainingMinutes`; один `PendingOrder`; `Order`/`EffectiveOrder` поддерживают move/hold/recon + target/deadline/forbidden/outcome; `Report` confidence 1..3, own strength null для recon; knowledge хранит все версии без слияния; новых типов в diff нет.
- **Готово, если:**
  - [ ] Все перечисленные существующие типы переделаны; новых типов/проектов нет.
  - [ ] Домен содержит v0.4-поля/состояния; extended-поля не читаются MVP-путём.
  - [ ] `PlayerKnowledge`/`GameState` реализуют append-only лог без слияния версий.
  - [ ] `GameEvent` не расширен новыми record-типами.
  - [ ] `DomainInvariantsTests`/knowledge-часть `FogOfWarTests` зелёные; сборка зелёная.

### T-51 — Часы, фазы и детерминированный PRNG
- **ID:** `T-51`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §1 п.6, §2` (детерминизм, 1-минутный тик, порядок событий); трасса D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Domain/Clock.cs`
  - `Kriegsspiel.Core/Contracts/IRandomSource.cs`
  - `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs`
  - `Kriegsspiel.Core.Tests/ClockTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`.
- **Что сделать:**
  1. Переделать `Clock`/`EventPhase`: ключ `(minute, phase, sequence)`; фазы §2 (Dispatch → Delivery → Understanding → Movement → Combat → ReportCreate → ReportDeliver); `PhaseFor`/`PhaseForName`; запрет планирования в прошлое; `AdvanceTo` не теряет события; `PendingCount`/`PendingKeys`.
  2. Переделать `DeterministicRandomSource` в единый PRNG: `Seed`, `State`, `NextDouble`, `NextInt`, `Chance`, `Restore`, `Reset`; детерминизм при одинаковом seed/state. Если для компиляции нужен `Random`-совместимый вид — переделать существующий класс/адаптер, не создавая новый тип.
  3. Переписать `ClockTests` под v0.4-порядок, запрет прошлого, restore/reset и повторяемость seed; удалить проверки extended-порядка.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ClockTests"`
  - Утверждения: события с одинаковой минутой идут по фазам §2; sequence сохраняет порядок; `Schedule` в прошлое бросает исключение; `AdvanceTo` не теряет события; одинаковый seed/state → одинаковая последовательность; `Restore` продолжает ту же последовательность.
- **Готово, если:**
  - [ ] `Clock`/`EventPhase` переделаны без нового enum-типа; порядок фаз соответствует §2.
  - [ ] `DeterministicRandomSource` — единый воспроизводимый PRNG.
  - [ ] `ClockTests` покрывают порядок/прошлое/restore/seed.
  - [ ] Новых типов/проектов нет; сборка зелёная.

### T-52 — Контент и сценарии v0.4
- **ID:** `T-52`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §1, §2` (ScenarioConfig, граф, курьеры, юниты, цели, seed); трасса D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Content/ContentLoader.cs`
  - `Kriegsspiel.Core/Content/Scenario.cs`
  - `Kriegsspiel.Core/Content/ScenarioBundle.cs`
  - `Kriegsspiel.Core/Content/Objective.cs`
  - `Content/scenarios/test_01.json`
  - `Content/scenarios/crossing_01.json`
  - `Content/scenarios/fs005_scale_demo.json` (удалить)
  - `Content/scenarios/river_line_10x10.json` (удалить)
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - `Kriegsspiel.Core.Tests/Fs005ScaleContentTests.cs` (удалить)
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`.
- **Что сделать:**
  1. Переделать `Scenario`: `HqZoneId`, `CourierCount`, `CourierLossProbability`, `ReportLossProbability`, `WinThreshold`, `Seed`, `StartMinute`, `EndMinute` (кратен 30), цели с весами через существующий `Objective`; стартовая posture defense; `initialStrength`; новых типов-контейнеров нет.
  2. Переделать `ContentLoader`: v0.4-поля `hqZone`, `courierPool`, `targetZones`/objectives, `courierTimes`; маппинг `faction` Blue→player, Red→enemy; `type=HQ` задаёт `HqZoneId`, не создаёт боевой unit; `posture` → defense/march; traits Init/Pedantry/Honesty.
  3. Валидация §1–§2: связный граф, hq/targets существуют, endMinute кратен 30, K>=1, вероятности [0,1], defenseBonus 0..2, observability 1..3, travelTime/courierTime>0, симметричные рёбра, уникальные id, seed обязателен, readiness 0..100, ammo>=0, traits 0..3, initialStrength>0. Legacy-fallback отсутствует.
  4. Переделать `GameStateFactory` (существующий статический класс в `ScenarioBundle.cs`): строить `GameState` с node-локациями, defense, зонами/рёбрами/юнитами/целями/`EndMinute`/`HqZoneId`/`Seed`; новых типов нет.
  5. Мигрировать `test_01.json`/`crossing_01.json` на v0.4; удалить `fs005_scale_demo.json`, `river_line_10x10.json` и `Fs005ScaleContentTests` как устаревшие.
  6. Переписать `ContentLoaderTests` под v0.4-схему и негативные кейсы. Если для промежуточной сборки нужна перегрузка загрузчика — удалить её в `T-65`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`
  - Утверждения: `test_01`/`crossing_01` загружаются v0.4-загрузчиком; hq/targets/курьеры/рёбра корректны; негативные кейсы бросают `ContentValidationException`; legacy-сценариев и fallback нет.
- **Готово, если:**
  - [ ] v0.4-схема §1–§2 покрыта существующими типами и валидируется.
  - [ ] `test_01`/`crossing_01` мигрированы; legacy-сценарии удалены.
  - [ ] `GameStateFactory` создаёт валидное начальное состояние без новых типов.
  - [ ] Позитивные/негативные тесты зелёные.
  - [ ] Новых типов/проектов нет.

### T-53 — Путь и движение: рефакторинг `PathPlanner`/`ExecutionResolver`
- **ID:** `T-53`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §2 шаг 3, §3, §4 (T_leg/T_leg_back), §5` (Дейкстра, forbidden, вес ребра, фактическое время, pendingOrder); трассы D/B.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/PathPlanner.cs`
  - `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs`
  - `Kriegsspiel.Core/Arbitration/IExecutionResolver.cs`
  - `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`.
- **Что сделать:**
  1. Переделать `PathPlanner`: вес `travelTime` при `Deadline != null`, `travelTime*(EdgeType==Offroad?0.8:1.0)` при `Deadline == null`; фактическое время всегда `travelTime`; forbidden-правила (`forbiddenZone != start` исключается; `forbiddenZone == start` разрешает выход, запрещает возврат); `T_leg`/`T_leg_back` по `courierTime` с минимумом 5.
  2. Переделать `ExecutionResolver`: из узла в ребро (`RemainingMinutes=travelTime`), уменьшение по 1/мин; завершение ребра, offroad −5 readiness, прибытие; немедленный переход на следующее ребро в тот же тик без уменьшения нового; позы march/attack/defense; move в свободный target → defense + `EffectiveOrder.Intent=Hold`; hold/recon не двигаются; pendingOrder применяется на завершении ребра; deadline expiry; нет телепорта/fatigue/режимов движения/ветвей.
  3. Не создавать новый контракт обнаружения: после движения/прибытия вызывается существующий `ReconResolver` (переделывается в `T-58`, интегрируется в `T-61`).
  4. Переписать `ExecutionResolverTests` под v0.4: multi-hop, немедленный переход, no-decrement, offroad, posture, deadline, pendingOrder, no teleport, hold/recon stationary.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ExecutionResolverTests"`
  - Утверждения: remainingMinutes/переходы по §2; no-decrement; offroad −5; posture; move→hold; no teleport; hold/recon stationary; `T_leg`/`T_leg_back` min 5.
- **Готово, если:**
  - [ ] `PathPlanner`/`ExecutionResolver` переделаны без новых типов.
  - [ ] Движение/переходы/позы/pendingOrder соответствуют §2–§5.
  - [ ] Нет fatigue/movement modes/teleport в MVP-пути.
  - [ ] Тесты зелёные; новых типов/проектов нет.

### T-54 — Донесения: рефакторинг `ReportFactory`/`ReportDeliveryResolver`
- **ID:** `T-54`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §4` (обратное плечо), `§6` (структура/confidence/потеря/доставка); трассы K/D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
  - `Kriegsspiel.Core/Contracts/IReportFactory.cs`
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-51`, `T-53`.
- **Что сделать:**
  1. Переделать `ReportFactory`: confidence по §6 (3 для Arrival/Impossible/Clarification; 2 для Contact/QueryReply по текущему узлу; 1 для Recon fail/QueryReply о соседнем); `ReportedOwnStrength = null` для ReconResult; для остальных — strength с honesty-искажением `1+(3-honesty)*0.12` при honesty<3; `ReportedEnemyStrength` = 0/сумма с обратным искажением.
  2. Переделать `ReportDeliveryResolver`: потеря `rand() < p_report_loss` → ReportLost; иначе `deliveryMinute = eventMinute + T_leg_back` (min 5; на ребре — от `ToZoneId`), значение фиксируется на событие; детерминированный PRNG.
  3. Не использовать пул курьеров штаба для Report; не сливать версии/fact key; шаблонный текст может остаться, но не влияет на семантику.
  4. Переписать `ReportTests` под §6: confidence/поля, honesty, recon own strength null, отсутствие слияния версий, потеря/доставка, T_leg_back min 5.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ReportTests"`
  - Утверждения: обязательные поля/границы confidence; `ReconResult.ReportedOwnStrength == null`; honesty<3 искажает strength; лог не сливает версии; ReportLost при срабатывании; deliveryMinute = eventMinute + T_leg_back (min 5).
- **Готово, если:**
  - [ ] `ReportFactory`/`ReportDeliveryResolver` переделаны под §6 без новых типов.
  - [ ] Пул курьеров не используется для Report.
  - [ ] `ReportTests` зелёные.
  - [ ] Новых типов/проектов нет.

### T-54a — Unit-aware §6-strength на resolver-пути донесений
- **ID:** `T-54a`
- **Волна:** Wave 5
- **Покрывает:** `rules.md §6` (`ReportedOwnStrength`/`ReportedEnemyStrength` для Arrival/Impossible/Status/Contact), `§2 шаг 3` (Contact при контакте), `§4` (доставка); трассы K/N-01/N-04.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs`
  - `Kriegsspiel.Core/Contracts/IReportFactory.cs`
  - `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
  - `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs`
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-53`, `T-54` (обе уже `verified`/merged; правки в их коммиты не вносить — ownership перечисленных файлов последовательно переходит к `T-54a`, параллельного выполнения с `T-53`/`T-54` нет).
- **Что сделать:**
  1. Добавить в `IReportFactory` unit-aware член `CreateWithHonesty(...)` (сигнатура как у `ReportFactory.CreateWithHonesty`), не создавая новых типов; `ReportFactory` реализует его; legacy `Create` оставить только как временный scaffolding для сборки, production-пути его не вызывают.
  2. Перевести `ExecutionResolver.StatusReport` (Arrival/Impossible/Status/Contact) на `_reports.CreateWithHonesty(...)` с `unit`, `honesty = unit.Traits.ReportHonesty`; для Contact передавать enemy-юнитов наблюдаемого узла, для остальных — пустой набор; confidence/`deliveryMinute`/`T_leg_back` сохранить по §4/§6.
  3. Заменить/удалить nested `DefaultReportFactory` в `ExecutionResolver` так, чтобы default-конструктор использовал unit-aware фабрику (существующий `ReportFactory`); не оставлять в `ExecutionResolver` вызовов `_reports.Create`/прямого `Report.Create` для production-донесений.
  4. Дополнить `ExecutionResolverTests` проверками §6 на resolver-пути: Arrival/Impossible/Status — `ReportedOwnStrength != null` с honesty-искажением и `ReportedEnemyStrength == 0`; Contact при enemy в узле — own strength по §6 и enemy strength = сумма strength противника; `ReportedOwnStrength` не `null` у всех не-Recon донесений.
  5. Дополнить `ReportTests` проверкой, что `IReportFactory.CreateWithHonesty` доступен через контракт и возвращает §6-поля; не менять поведение confidence/delivery.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ExecutionResolverTests|FullyQualifiedName~ReportTests"`
  - `grep -n "_reports.Create(\|Report.Create(" Kriegsspiel.Core/Arbitration/ExecutionResolver.cs` — совпадений в production-пути нет.
  - Утверждения: Arrival/Impossible/Status/Contact имеют `ReportedOwnStrength != null` (honesty 0..3), `ReportedEnemyStrength == 0` без enemy и сумма strength enemy для Contact; confidence/доставка соответствуют §6.
- **Готово, если:**
  - [ ] `ExecutionResolver` создаёт все production-донесения через unit-aware `IReportFactory.CreateWithHonesty`.
  - [ ] `ReportedOwnStrength`/`ReportedEnemyStrength` заполнены по §6 для Arrival/Impossible/Status/Contact.
  - [ ] Legacy `_reports.Create`/прямой `Report.Create` не используются production-путём `ExecutionResolver`.
  - [ ] `ExecutionResolverTests`/`ReportTests` зелёные; новых типов/проектов нет.

### T-55 — Курьеры, отправка, запросы и тишина
- **ID:** `T-55`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §2 шаг 1, §4, §6` (QueryReply/strength); трасса D/K.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/CourierPool.cs`
  - `Kriegsspiel.Core/Arbitration/TransmissionResolver.cs`
  - `Kriegsspiel.Core/Arbitration/ITransmissionResolver.cs`
  - `Kriegsspiel.Core.Tests/TransmissionResolverTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-51`, `T-53`, `T-54`, `T-54a`.
- **Что сделать:**
  1. Переделать пул штаба: K курьеров; состояния free/outbound/return/lost через существующий `CourierState`; очередь Order/Query; приоритет Query выше Order, далее FIFO по `createdMinute`; отправка при свободном курьере в тик `t`, `sentMinute=t`.
  2. `T_leg`/`T_leg_back` — существующий `PathPlanner` по `courierTime` от hqZone до узла юнита (на ребре — до `ToZoneId`), минимум 5; `deliverAt=t+T_leg`, `returnAt=t+2*T_leg`; ETA от фактической отправки.
  3. Потеря курьера: в `sentMinute` `rand()<p_courier_loss` → `CourierLost`, `deliverAt=null`, возврат `sentMinute+2*T_leg+60`; приказ/запрос не доставляется; AAR: `SentMinute=t`, `DeliverAt=null`, `Outcome=FailedRejected`; неотправленный до `EndMinute` — `SentMinute=null`, `DeliverAt=null`.
  4. Query: в `deliverAt` живой юнит формирует `QueryReply`; `deliveryMinute=deliverAt+T_leg_back` (если не потеряно); `expectedReplyAt=deliverAt+T_leg_back+15`; иначе `SilenceDetected` (существующий `QuerySilence`); при потере курьера — `sentMinute+2*T_leg+30`. `QueryReply` формировать через unit-aware `IReportFactory.CreateWithHonesty` с §6-полями (`ReportedOwnStrength` не `null`, `ReportedEnemyStrength` 0/сумма); прямой `Report.Create` не использовать.
  5. Переписать `TransmissionResolverTests` под §4: FIFO/приоритет, занятые курьеры, ETA, потеря/возврат, query reply/silence, min 5; §6-strength у `QueryReply`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~TransmissionResolverTests"`
  - Утверждения: Query уходит раньше Order при равном времени; FIFO; `deliverAt`/`returnAt` по §4; потеря курьера не создаёт доставку; `SilenceDetected` в ожидаемом окне; T_leg >= 5; `QueryReply` имеет `ReportedOwnStrength != null` и `ReportedEnemyStrength` по §6.
- **Готово, если:**
  - [ ] Пул и резолвер переделаны под §4 без новых типов.
  - [ ] Query/Reply/Silence и потеря курьера покрыты тестами.
  - [ ] ETA от фактической отправки; Report-доставка не занимает пул штаба.
  - [ ] `QueryReply` создаётся через unit-aware фабрику с §6-strength; прямого `Report.Create` нет.
  - [ ] Публичная форма `ITransmissionResolver` и `new TransmissionResolver()` (перегрузки/опциональные параметры) сохранены — тестовые файлы чужого ownership (`EnemyDoctrineTests`@`T-60`, `ArbiterIntegrationTests`@`T-61`) компилируются без правок вне ownership (compile seam, PI-023).
  - [ ] Тесты зелёные; новых типов/проектов нет.

### T-56 — Интерпретация приказа: `AmbiguityScorer`/`ConflictResolver`/`UnderstandingResolver`
- **ID:** `T-56`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §3` (pendingOrder), `§5`, `§6` (Request/Status strength); трасса D/K.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Orders/AmbiguityScorer.cs`
  - `Kriegsspiel.Core/Orders/ConflictResolver.cs`
  - `Kriegsspiel.Core/Orders/Misinterpretation.cs`
  - `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs`
  - `Kriegsspiel.Core/Arbitration/IUnderstandingResolver.cs`
  - `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs`
  - `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-51`, `T-54`, `T-54a`.
- **Что сделать:**
  1. Переделать `AmbiguityScorer`: A=0; `+0.70` при target==null и intent!=hold; `+0.15` при deadline==null и intent==move; `P=clamp(0.03+A*(1+0.15*pedantry-0.10*init),0.03,0.90)`. Публичный `Score(Order)` сохранить как каноническую точку вычисления A для `T-59`.
  2. Переделать `ConflictResolver`/`UnderstandingResolver`: Шаг 1 forbidden (target==forbidden или путь с фильтрацией не существует): `Pedantry>=Init` → `EffectiveOrder=null`, defense, ImpossibleOrder; иначе forbidden=null и Шаг 2. Шаг 2: один бросок `rand()<P`; `Pedantry>=2` → `EffectiveOrder=null`, defense, ClarificationRequest; иначе target==null → случайный смежный (recon — узел через ребро от смежного), target!=null → swap move/hold.
  3. Просрочка deadline: `t > Deadline` и цель не достигнута; `Pedantry>=2 && Init<=1` → `EffectiveOrder=null`, defense, ImpossibleOrder; иначе продолжать.
  4. `PendingOrder`: приказ на ребре не исполняется сразу, новый перезаписывает; применяется по завершении ребра; смена приказа сбрасывает recon-окно.
  5. Обновлять `Order.Outcome`: Distorted при искажении, FailedRejected при Impossible/Clarification/deadline. Строковую константу `FailedOutcome` в `UnderstandingResolver` привести к каноническому `"FailedRejected"` (не `"Failed/Rejected"`) и обновить ожидания `UnderstandingResolverTests` (B2). `A` вычислять `AmbiguityScorer.Score(order)` (§5) и сохранять снимок в `EffectiveOrder.AmbiguityScore`; `Order.AmbiguityScore` не мутировать (`init`-only, `Order.cs` вне ownership `T-56`), структурные поля исходного `Order` (intent/target/deadline/forbidden) не менять; допустимо менять только `Order.Outcome`. Использовать существующие `Misinterpretation`/`OrderMisinterpreted`, не добавлять новые event/record-типы; ветви/ограничения/режимы не использовать.
  6. Все донесения, которые формирует `UnderstandingResolver` (ClarificationRequest/Request, Status), создавать через unit-aware `IReportFactory.CreateWithHonesty` с `honesty = unit.Traits.ReportHonesty`; `ReportedOwnStrength` — strength юнита с искажением, `ReportedEnemyStrength` — 0/сумма в наблюдаемом узле; не использовать `Report.Create` напрямую.
  7. Переписать `AmbiguityScorerTests`/`UnderstandingResolverTests` под v0.4; удалить проверки extended-ветвей/ограничений/режимов; добавить §6-проверки для Request/Status.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~AmbiguityScorerTests|FullyQualifiedName~UnderstandingResolverTests"`
  - Утверждения: A/P совпадают с §5; `EffectiveOrder.AmbiguityScore` равен `AmbiguityScorer.Score(order)`, а `Order.AmbiguityScore` и структурные поля `Order` не мутируются; forbidden start; pedantry>=init; pedantry>=2 → Clarification; target null → смежный; target != null → swap; deadline-исход; pendingOrder применяется на ребре; ровно один roll; `FailedOutcome == "FailedRejected"`; Request/Status имеют `ReportedOwnStrength != null` и `ReportedEnemyStrength` по §6; прямого `Report.Create` нет.
- **Готово, если:**
  - [ ] A/P и Шаги 1–2 соответствуют §5; ровно один roll.
  - [ ] `EffectiveOrder` формируется/искажается отдельно от исходного `Order`; `Outcome` обновляется; `FailedOutcome == "FailedRejected"` (не `"Failed/Rejected"`).
  - [ ] `A` сохранён в `EffectiveOrder.AmbiguityScore`; `Order.AmbiguityScore` и структурные поля `Order` не мутируются; `AmbiguityScorer.Score(Order)` публичен (контракт для `T-59`).
  - [ ] pendingOrder и deadline обработаны; recon-окно сбрасывается.
  - [ ] Request/Status донесения используют unit-aware фабрику и §6-strength; прямого `Report.Create` нет.
  - [ ] Нет новых типов событий/приказов; extended-поля не используются MVP-путём.
  - [ ] Публичная форма `IUnderstandingResolver` и `new UnderstandingResolver()` (перегрузки/опциональные параметры) сохранены — тестовые файлы чужого ownership (`EnemyDoctrineTests`@`T-60`, `ArbiterIntegrationTests`@`T-61`) компилируются без правок вне ownership (compile seam, PI-023).
  - [ ] Тесты зелёные.

### T-56a — Приведение статус-токена `ExecutionResolver` к каноническому `"FailedRejected"`
- **ID:** `T-56a`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §7` (три статуса; `Failed/Rejected` — единый бакет; канонический код-токен `"FailedRejected"`); ревью T-56 A2; handoff `rules-auditor-A2-status-string-r1.md §5–6.2`.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs`
  - `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-53`, `T-54a` (файл/тест уже влиты в Wave 6). Sequencing — после G1 (`T-55`/`T-56`), до `T-59`; ownership не пересекается с `T-56` (`UnderstandingResolver`), но merge — до `T-59`, чтобы метрика читала единый токен.
- **Что сделать:**
  1. В `ExecutionResolver.FailOrder` заменить `order.Outcome = "Failed/Rejected"` на `order.Outcome = "FailedRejected"` (канонический единый токен, без слэша). Логику `FailOrder` (сброс маршрута/effective/pending/posture/StatusReport) не менять.
  2. Дополнить `ExecutionResolverTests` проверкой, что failure-исход (Impossible/deadline) выставляет `Order.Outcome == "FailedRejected"` и что `"Failed/Rejected"` не встречается. Не ломать существующие §6-strength/движение проверки; новых типов не добавлять.
  3. Убедиться, что в production-путях (`Kriegsspiel.Core/**`, `Kriegsspiel.Console/**`) не осталось литерала `"Failed/Rejected"`; токены `CourierPool`/`T-50` (`"FailedRejected"`) не менять.
  4. Согласовать с `T-59`: после этой задачи единственный failure-токен — `"FailedRejected"`; `T-59` не вводит alias `"Failed/Rejected"`/новый enum — просто сравнивает `Outcome` строкой.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ExecutionResolverTests"`
  - `grep -R "\"Failed/Rejected\"" Kriegsspiel.Core Kriegsspiel.Console` — совпадений нет (grep — навигация/помощь, evidence — тесты).
  - Утверждения: Impossible/deadline → `Outcome == "FailedRejected"`; `CourierPool`/T-50 токен не менялся; в production-коде нет `"Failed/Rejected"`; §6-поля донесений (T-54a) не регрессировали.
- **Готово, если:**
  - [ ] `ExecutionResolver.FailOrder` выставляет `Outcome="FailedRejected"`; литерала `"Failed/Rejected"` в production-коде нет.
  - [ ] `ExecutionResolverTests` содержит assert `Outcome=="FailedRejected"` для failure-исхода (и не ожидает `"Failed/Rejected"`).
  - [ ] Единый токен подтверждён в Core/Console; `T-59` может читать только `"FailedRejected"` без alias/enum.
  - [ ] Публичная форма `IExecutionResolver`/`new ExecutionResolver()` и §6-поля донесений не изменились (нет регрессий `T-53`/`T-54a`).
  - [ ] Тесты зелёные; новых типов/проектов нет.

### T-57 — Бой и отступление
- **ID:** `T-57`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §2 шаг 4, §6, §7` (бой/потери/отход, Contact-strength); трасса B/K.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/CombatResolver.cs`
  - `Kriegsspiel.Core/Arbitration/ICombatResolver.cs`
  - `Kriegsspiel.Core.Tests/CombatResolverTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-51`, `T-54`, `T-54a`.
- **Что сделать:**
  1. Бой только на `t%30==0`, в каждом узле с юнитами обеих сторон `Strength>0`; recon из соседнего узла не участвует; юниты на рёбрах не участвуют.
  2. `Power = Strength * Readiness/100 * PostureMult * TerrainMult * AmmoMult`; Posture March 0.5/Attack 1.0/Defense 1.3; Terrain `1+0.1*DefenseBonus` только при Defense; Ammo 1.0 при >0, 0.5 при 0.
  3. Если `PowerPlayer+PowerEnemy>0`: одновременные потери для каждого юнита `0.25 * PowerEnemy/(sum) * Strength`; `Ammo=max(0,Ammo-1)`, `Readiness=max(0,Readiness-10)`; `Strength==0` → удалить; обновлять `LastFoughtMinute`.
  4. Отступление: выживший с `Strength < 0.30*InitialStrength` → смежный узел без противника с минимальным `travelTime`, `EffectiveOrder=null`; если свободных нет — уничтожить; удалить из `Zone.PresentUnitIds`/`GameState.Units`.
  5. Contact при начале боя (confidence 2) — через unit-aware `IReportFactory.CreateWithHonesty` с `ReportedOwnStrength` по §6 и `ReportedEnemyStrength` = сумма enemy в узле; не использовать прямой `new Report`/legacy `Report.Create`; не использовать contact geometry/morale/pending casualties/capture.
  6. Переписать `CombatResolverTests` под v0.4; удалить проверки extended-механик; добавить §6-strength для Contact.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~CombatResolverTests"`
  - Утверждения: Power/потери по §7; terrain только defense; ammo 0→0.5; strength 0 удалён; отход/уничтожение; recon вне боя; Contact имеет `ReportedOwnStrength != null` и enemy strength по §6; прямого `new Report`/legacy `Report.Create` нет.
- **Готово, если:**
  - [ ] Бой реализован без morale/contact geometry/pending casualties/capture.
  - [ ] Потери/ammo/readiness/удаление по §7.
  - [ ] Отступление/уничтожение по §7.
  - [ ] Contact идёт через unit-aware фабрику с §6-strength; новых типов нет.
  - [ ] `CombatResolver` остаётся DI-совместимым с текущим `ServiceRegistration` (Wave 7, вне ownership), а форма `ICombatResolver` — совместимой со stub-резолверами в `ArbiterIntegrationTests`@`T-61`; правки вне ownership не требуются (compile seam, PI-023).
  - [ ] Тесты зелёные.

### T-58 — Разведка и контакт
- **ID:** `T-58`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §2 шаг 3, §6` (p_detect, каденция, confidence, Contact); трасса K.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/ReconResolver.cs`
  - `Kriegsspiel.Core.Tests/FogOfWarTests.cs` (recon-часть; knowledge-часть уже переделана в `T-50`)
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-54`, `T-54a`.
- **Что сделать:**
  1. `p_detect = clamp(0.25 + 0.15*Observability - edgePenalty, 0.10, 0.95)`; edgePenalty 0.15 при входе наблюдателя в v или recon через offroad; 0 при периодической проверке в узле.
  2. Recon-каденция: если `EffectiveOrder.Intent==Recon`, проверять каждый 1-мин тик с `DeliverAt`, пока юнит стоит в узле, из которого `TargetZone` достижим по одному ребру; в наблюдаемый узел не входит; `TargetZone==null` → проверок нет до смены приказа.
  3. Первый успех → один `ReconResult` confidence 3 и остановка; иначе по истечении 30-мин окна от `DeliverAt` → один `ReconResult` confidence 1; смена приказа/pendingOrder сбрасывает окно.
  4. Contact: при входе/прибытии в узел с enemy и при начале боя — Contact confidence 2; recon из соседнего узла в бою не участвует; Contact — `ReportedOwnStrength` по §6 и `ReportedEnemyStrength` = сумма enemy в узле.
  5. Использовать unit-aware `IReportFactory.CreateWithHonesty`/`ReportDeliveryResolver`; ReconResult — `ReportedOwnStrength == null`, `ReportedEnemyStrength` 0/сумма; не использовать legacy `_factory.Create`/прямой `Report.Create`; не сливать донесения; новых типов нет.
  6. Переписать recon-часть `FogOfWarTests` под §6; knowledge-часть не откатывать; добавить проверки strength-полей Contact/ReconResult.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~FogOfWarTests"`
  - Утверждения: p_detect по формуле; edgePenalty; успех→conf 3/стоп; провал→conf 1 через 30 мин; смена приказа сбрасывает; Contact conf 2 и §6-strength; ReconResult own strength null/enemy 0/сумма; recon не в бою; legacy `_factory.Create` нет.
- **Готово, если:**
  - [ ] p_detect/каденция/окно соответствуют §6.
  - [ ] Confidence и Contact/ReconResult strength корректны по §6.
  - [ ] Смена приказа сбрасывает наблюдение.
  - [ ] Нет fact-key слияния/скрытой истины; новых типов нет.
  - [ ] Тесты зелёные.

### T-59 — Победа, AAR и метрики
- **ID:** `T-59`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §7` (Score/StateScore/победа, разбор и 3 метрики); трассы B/D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`
  - `Kriegsspiel.Core/Assessment/AfterActionReport.cs`
  - `Kriegsspiel.Core/Assessment/MetricCalculator.cs`
  - `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-50`, `T-51`, `T-52`, `T-56` (A/`AmbiguityScorer.Score`; `T-56` мержится до `T-59`), `T-56a` (единый токен `"FailedRejected"`; мержится до `T-59`).
- **Что сделать:**
  1. Переделать `ObjectiveEvaluator`: в `EndMinute` `Score=Σ W_v*StateScore(v)`; Achieved=1.0, если в v есть player-юниты с `IsCombatEffective==true` и нет enemy-боеспособных; Contested=0.5, если боеспособные есть у обеих; Failed=0.0, если player-боеспособных нет; победа при `Score>=WinThreshold`.
  2. Переделать `AfterActionReport`: для каждого приказа — CreatedMinute, SentMinute (null, если не отправлен до EndMinute), DeliverAt (null, если потерян/не отправлен), исходный Order, EffectiveOrder, Outcome (Executed/Distorted/FailedRejected). Если A выводится в разборе — вычислять `AmbiguityScorer.Score(order)` (не мутировать `Order`).
  3. Переделать `MetricCalculator`: ровно 3 метрики §7 — avg(deliverAt - createdMinute) по доставленным; доля приказов с `A>0`; доля Distorted или FailedRejected. Долю `A>0` считать из исходных `Order`: `state.Orders.Count(o => AmbiguityScorer.Score(o) > 0) / state.Orders.Count` (A по §5 из полей `Order`, включая недоставленные/отклонённые; не читать кэш `Order.AmbiguityScore` и не требовать наличия `EffectiveOrder`). Долю Distorted или FailedRejected считать по единому токену `Outcome == "FailedRejected"` (`T-56a` уже привёл `ExecutionResolver`; alias `"Failed/Rejected"` и новые enum не вводить). `AmbiguityScorer` вне ownership — только вызывать публичный `Score(Order)`. Расширенные метрики не использовать; лишние record-типы удаляются в `T-65`.
  4. Переписать `ObjectiveEvaluatorTests` под v0.4-состояния/Score/порог/null-поля/3 метрики.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ObjectiveEvaluatorTests"`
  - Утверждения: Achieved/Contested/Failed по §7; Score/порог; null-поля для потерянных/неотправленных; доля `A>0` совпадает с `AmbiguityScorer.Score(Order)` и включает приказы без `EffectiveOrder` (недоставленные/отклонённые), а не читает кэш `Order.AmbiguityScore`; доля сбоев считает `Outcome=="FailedRejected"` (без alias `"Failed/Rejected"`); ровно 3 метрики; расширенных метрик нет.
- **Готово, если:**
  - [ ] Score/StateScore/победа по §7.
  - [ ] AAR-поля приказа фиксируются.
  - [ ] Ровно 3 метрики §7 в MVP-пути.
  - [ ] Доля Distorted/FailedRejected считается по единому токену `Outcome=="FailedRejected"` (alias `"Failed/Rejected"`/новый enum не вводятся).
  - [ ] Доля `A>0` вычисляется из исходного `Order` через `AmbiguityScorer.Score` и не зависит от `EffectiveOrders`/кэша `Order.AmbiguityScore`.
  - [ ] Нет новых типов; extended-метрики не используются.
  - [ ] Тесты зелёные.

### T-60 — Скриптовый противник
- **ID:** `T-60`
- **Волна:** Wave 6
- **Покрывает:** `rules.md §1, §2` (внешний контроллер enemy), §7 (победа); трассы D/B.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
  - `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-52`, `T-56`, `T-59`.
- **Что сделать:**
  1. Переделать `EnemyDoctrine` в детерминированный скриптовый контроллер enemy: на CommandPhase возвращает enemy-приказы в том же `Order`-формате (Move/Hold/Recon, targetZone, deadline, forbiddenZone); без LLM; детерминирован по seed/минуте; использует только знание/топологию, не скрытую истину.
  2. Удалить/упростить в существующем файле LLM-компилятор и extended-view-поля, не нужные v0.4; не создавать новые типы.
  3. Переписать `EnemyDoctrineTests` под v0.4-контроллер: валидные приказы, детерминизм, полный прогон на `test_01` воспроизводим, нет скрытой истины.
  4. Enemy подчиняется тем же резолверам; новых механик/типов нет.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests"`
  - Утверждения: `test_01` загружается; enemy-приказы валидны; полный прогон детерминирован; победа/поражение считается.
- **Готово, если:**
  - [ ] `EnemyDoctrine` детерминирован и использует тот же `Order`.
  - [ ] Сквозной тест воспроизводим при одинаковом seed.
  - [ ] Новых механик/типов/проектов нет.
  - [ ] Тесты зелёные.

### T-61 — Арбитр и порядок тика
- **ID:** `T-61`
- **Волна:** Wave 7
- **Покрывает:** `rules.md §1 п.6, §2` (игровой цикл, порядок шагов, детерминизм), интеграция §3–§7; трассы D/B/K.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/Arbiter.cs`
  - `Kriegsspiel.Core/Arbitration/TurnResult.cs`
  - `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-55`–`T-60` (все механики Wave 6).
- **Что сделать:**
  1. Единая точка: принять Order/Query на CommandPhase (каждые 30 мин, `minute%30==0 && minute<EndMinute`), затем `advanceTime(30)`; внутри 1-мин тика порядок: 1) отправка депеш; 2) доставка/интерпретация; 3) движение/обнаружение/deadline; 4) при `t%30==0` бой + отдых (+5 readiness тем, кто не двигался/не воевал 30 мин); 5) доставка донесений/возврат курьеров/SilenceDetected.
  2. Лексикографический порядок `id` для юнитов и депеш; единый `DeterministicRandomSource`; одинаковый seed+вход → одинаковый EventLog/TurnResult.
  3. In-transit отчёты не теряются на границе `target`; `TurnResult` содержит только доставленное к `target`.
  4. Интегрировать существующие резолверы через контракты; не менять LLM (проект удаляется в `T-64`); не добавлять новых event-типов (использовать существующие `GameEvent`).
  5. Вызывать `ReconResolver` после движения/прибытия; бой — `CombatResolver`; победа в `EndMinute` — `ObjectiveEvaluator`.
  6. Переписать `ArbiterIntegrationTests` под v0.4-таймлайн, in-transit, Contact/CombatTick, Silence, OrderLost не как доставка, одинаковый seed → одинаковый лог.
  7. Сохранить компилируемую форму публичного конструктора `Arbiter` (перегрузка/опциональные параметры), чтобы `ServiceRegistration.cs` (`T-62`) собирался до своей переделки; `T-62` приводит DI к актуальному ctor (compile seam).
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests"`
  - Утверждения: порядок шагов §2; CommandPhase; in-transit; TurnResult; OrderLost; детерминизм; отдых +5.
- **Готово, если:**
  - [ ] Арбитр реализует цикл §2 и порядок шагов без новых типов.
  - [ ] Лексикографический порядок и seed-детерминизм подтверждены.
  - [ ] In-transit/граница target корректны.
  - [ ] OrderLost/Silence семантически корректны.
  - [ ] Сборка зелёная после merge `T-61` (совместимый ctor `Arbiter` для `ServiceRegistration` до `T-62`).
  - [ ] Тесты зелёные.

### T-62 — Консоль, DI и игровой цикл
- **ID:** `T-62`
- **Волна:** Wave 7
- **Покрывает:** `rules.md §2` (цикл/CommandPhase), §4 (Query), §5 (move/hold/recon), §6 (карта/журнал/обстановка); трассы D/K.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Program.cs`
  - `Kriegsspiel.Console/appsettings.json`
  - `Kriegsspiel.Console/Startup/ServiceRegistration.cs`
  - `Kriegsspiel.Console/Startup/GameLoop.cs`
  - `Kriegsspiel.Console/Commands/ICommand.cs`
  - `Kriegsspiel.Console/Commands/OrderBuilder.cs`
  - `Kriegsspiel.Console/Commands/OrderCommand.cs`
  - `Kriegsspiel.Console/Commands/QueryCommand.cs`
  - `Kriegsspiel.Console/Commands/MapCommand.cs`
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Commands/JournalCommand.cs`
  - `Kriegsspiel.Console/Commands/JournalRenderer.cs`
  - `Kriegsspiel.Console/Commands/ReportRenderer.cs`
  - `Kriegsspiel.Console/Commands/SituationCommand.cs`
  - `Kriegsspiel.Console/Commands/SaveCommand.cs`
  - `Kriegsspiel.Console/Commands/LoadCommand.cs`
  - `Kriegsspiel.Console/Fixtures/test_01.stdin` (новый)
  - `Kriegsspiel.Console/Fixtures/crossing_01.stdin` (новый)
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-61`, `T-63` (save/load-сценарий).
- **Что сделать:**
  1. Переделать `ServiceRegistration`: DI только на существующие v0.4-типы (`ContentLoader`, `ScenarioBundle`, `Arbiter`, `DeterministicRandomSource` как `IRandomSource`, `TransmissionResolver`/`CourierPool`, `UnderstandingResolver`, `ExecutionResolver`, `CombatResolver`, `ReconResolver`, `ReportFactory`, `KnowledgeUpdater`, `ObjectiveEvaluator`, `EnemyDoctrine`, команды/renderers/save-load). Не регистрировать LLM/AI-пайплайны; удалить `using Kriegsspiel.AI` и LLM-ключи из `appsettings.json`.
  2. Переделать `GameLoop`: меню ОБСТАНОВКА/КАРТА/ПРИКАЗ/ЗАПРОС/ЖУРНАЛ/ВРЕМЯ/СОХРАНИТЬ/ЗАГРУЗИТЬ/ВЫЙТИ; CommandPhase каждые 30; `ВРЕМЯ` вызывает `AdvanceTo(now+30)`; вывод доставленных донесений; enemy-приказы через `EnemyDoctrine`; никакого dual-engine/`Engine`-флага.
  3. Переделать `OrderBuilder`/`OrderCommand`: только Move/Hold/Recon, targetZone, deadline, forbiddenZone; предпросмотр A/P; без ветвей/ограничений/режимов движения/7 слотов; не раскрывать скрытую истину.
  4. Переделать `QueryCommand`: запросы §4, приоритет/ETA/тишина через `T-55`.
  5. Переделать renderers/commands: карта/журнал/обстановка/донесения только по доставленным донесениям/логу и топологии; различать `QuerySilence`/`ReportLost`/`ReportDelivered`; все версии без слияния; confidence/времена; не читать скрытую истину enemy.
  6. `Program.cs` — только сборка DI и запуск существующего `GameLoop`; новых классов нет.
  7. Добавить закоммиченные keystroke-fixtures `Kriegsspiel.Console/Fixtures/test_01.stdin`/`crossing_01.stdin` для воспроизводимого TTY-прогона (см. сценарий волны); после переделки `GameLoop`/`OrderBuilder` перегенерировать последовательность и зафиксировать её в handoff. Fixtures — текстовые файлы, новых типов/проектов не добавляют.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.slnx`
  - `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/mvp-smoke-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin`
  - `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/mvp-smoke-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin`
  - `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` — пустой вывод (код 1), LLM-ключей нет.
  - Утверждения: меню 9 действий; оба прогона доходят до `Сценарий завершён.` с кодом 0 (два fixture вместе покрывают `ОБСТАНОВКА`/`КАРТА`/`ПРИКАЗ`/`ВРЕМЯ`/`СОХРАНИТЬ`/`ЗАГРУЗИТЬ`/`ЖУРНАЛ`); приказ/время/карта/журнал/обстановка работают; LLM/dual-engine отсутствуют; `appsettings.json` без `UseLlm`/`Llm`.
- **Готово, если:**
  - [ ] DI поднимает v0.4-стек на существующих типах без LLM.
  - [ ] `GameLoop` реализует меню/CommandPhase/время/enemy-приказы.
  - [ ] UI показывает только v0.4-поля и доставленные донесения.
  - [ ] TTY-прогоны `test_01`/`crossing_01` из закоммиченных keystroke-fixtures успешны (код 0, `Сценарий завершён.`), включая `СОХРАНИТЬ`/`ЗАГРУЗИТЬ`.
  - [ ] `appsettings.json` не содержит `UseLlm`/`Llm` (`grep` пуст).
  - [ ] Новых типов/проектов/`Engine`-ветки нет; `ServiceRegistration` использует актуальный ctor `Arbiter` (seam `T-61`→`T-62`).

### T-63 — Persistence v0.4
- **ID:** `T-63`
- **Волна:** Wave 7
- **Покрывает:** `rules.md §1 п.6, §2` (детерминизм/воспроизводимость), сохранение состояния v0.4; трасса D.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Persistence/ClockDto.cs`
  - `Kriegsspiel.Core/Persistence/CourierDtos.cs`
  - `Kriegsspiel.Core/Persistence/GameEventDto.cs`
  - `Kriegsspiel.Core/Persistence/GameStateDto.cs`
  - `Kriegsspiel.Core/Persistence/GameStateMapper.cs`
  - `Kriegsspiel.Core/Persistence/GameStatePersistence.cs`
  - `Kriegsspiel.Core/Persistence/KnowledgeDtos.cs`
  - `Kriegsspiel.Core/Persistence/OrderDtos.cs`
  - `Kriegsspiel.Core/Persistence/PersistenceJson.cs`
  - `Kriegsspiel.Core/Persistence/PersistenceSchema.cs`
  - `Kriegsspiel.Core/Persistence/ReportDto.cs`
  - `Kriegsspiel.Core/Persistence/UnitDtos.cs`
  - `Kriegsspiel.Core/Persistence/ZoneDtos.cs`
  - `Kriegsspiel.Console/Persistence/JsonSaveStore.cs`
  - `Kriegsspiel.Core.Tests/PersistenceTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-61`, `T-50`, `T-55`.
- **Что сделать:**
  1. Переделать существующие DTO: Now/очередь `Clock`, seed/RNG state, zones/edges/courierTime, edge-локации юнитов (`IsOnEdge`, from/to/remaining/entry type), orders/effective/pending/outcome, couriers/ETA, in-transit/delivered reports, knowledge/report log, EventLog, `EndMinute`/`HqZoneId`.
  2. Переделать `GameStateMapper`/`GameStatePersistence`: маппинг домен ↔ DTO; не сериализовать живой `GameState` напрямую; схема/версия; без новых классов.
  3. Переделать `JsonSaveStore`: save/load в `saves/` (gitignored), стабильные JSON options; без новых классов.
  4. Переписать `PersistenceTests` под v0.4 round-trip: состояние после load эквивалентно; продолжение с тем же seed детерминировано.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~PersistenceTests"`
  - Утверждения: round-trip сохраняет минуту/очередь/RNG/edge-локации/приказы/курьеров/отчёты/лог/EventLog; продолжение детерминировано.
- **Готово, если:**
  - [ ] Существующие DTO покрывают ключевое v0.4-состояние.
  - [ ] Round-trip проходит; save/load не ломает детерминизм.
  - [ ] Новых DTO-типов/классов/проектов нет.
  - [ ] Тесты зелёные.

### T-64 — Удаление LLM/AI-проекта
- **ID:** `T-64`
- **Волна:** Wave 7
- **Покрывает:** `rules.md` (v0.4 исключает LLM; внешний контроллер enemy — `T-60`); ограничение «не добавлять новые проекты».
- **Владеет файлами:**
  - `Kriegsspiel.slnx`
  - `Kriegsspiel.Console/Kriegsspiel.Console.csproj`
  - `Kriegsspiel.AI/Kriegsspiel.AI.csproj` (удалить)
  - `Kriegsspiel.AI/LlmAmbiguityInterpreter.cs` (удалить)
  - `Kriegsspiel.AI/LlmOrderCompiler.cs` (удалить)
  - `Kriegsspiel.AI/LlmReportNarrator.cs` (удалить)
  - `Kriegsspiel.AI/StateQueryTools.cs` (удалить)
  - `Kriegsspiel.AI/Prompts/` (удалить)
  - `Kriegsspiel.Core/Ai/AiPipelines.cs` (удалить)
  - `Kriegsspiel.Core/Ai/AiPromptBuilder.cs` (удалить)
  - `Kriegsspiel.Core/Ai/AiReplayLog.cs` (удалить)
  - `Kriegsspiel.Core/Ai/AiSchemas.cs` (удалить)
  - `Kriegsspiel.Core/Ai/AiStableId.cs` (удалить)
  - `Kriegsspiel.Core/Ai/AiWorldView.cs` (удалить)
  - `Kriegsspiel.Core/Ai/DoctrineOrderFallback.cs` (удалить)
  - `Kriegsspiel.Core/Ai/ILLmClient.cs` (удалить)
  - `Kriegsspiel.Core/Ai/NarrationFallback.cs` (удалить)
  - `Kriegsspiel.Core.Tests/AIAdapterTests.cs` (удалить)
  - Не трогать `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` (владелец `T-51`); не создавать новые проекты/типы.
- **Зависимости:** `T-62` (Console больше не использует AI).
- **Что сделать:**
  1. Удалить проект `Kriegsspiel.AI` из `Kriegsspiel.slnx` и ссылку на него из `Kriegsspiel.Console.csproj`.
  2. Удалить LLM-адаптеры, промпты/схемы, AI-пайплайны и `AIAdapterTests`; `DeterministicRandomSource` оставить.
  3. Убедиться, что в решении нет LLM/`UseLlm`/AI-регистраций; v0.4 работает без LLM.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.slnx`
  - `grep -R "Kriegsspiel.AI\|UseLlm\|Llm" -n --include='*.cs' --include='*.csproj' --include='*.slnx' --include='*.json' .` не находит живых ссылок (кроме истории git и docs); `Kriegsspiel.Console/appsettings.json` проверяется здесь read-only, удаление LLM-ключей — ownership `T-62`.
  - Утверждения: проект удалён; Console собирается без AI; тесты зелёные; `appsettings.json` без `UseLlm`/`Llm`.
- **Готово, если:**
  - [ ] `Kriegsspiel.AI` удалён из решения и ссылок.
  - [ ] LLM-классы/промпты/тесты удалены; `DeterministicRandomSource` сохранён.
  - [ ] `appsettings.json` без `UseLlm`/`Llm` (repo-wide grep включая `*.json`).
  - [ ] Сборка/тесты зелёные.
  - [ ] Новых проектов/типов не добавлено.

### T-67 — Детерминированный Report.Id / saved JSON
- **ID:** `T-67`
- **Волна:** Wave 7
- **Покрывает:** `rules.md §2` (детерминизм/воспроизводимость тика); требование «одинаковый seed/порядок → одинаковое состояние», включая сохраняемый JSON; устранение недетерминизма `Report.Id`, `EffectiveOrder.Id` и id курьеров (замена потерянного/`EnsureCouriers`) на production-пути (случайный `Guid`).
- **Владеет файлами:**
  - `Kriegsspiel.Core/Domain/Report.cs`
  - `Kriegsspiel.Core/Domain/EffectiveOrder.cs`
  - `Kriegsspiel.Core/Arbitration/CourierPool.cs`
  - `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - `Kriegsspiel.Core.Tests/PersistenceTests.cs`
  - Не трогать `Kriegsspiel.Core/Domain/PlayerKnowledge.cs`, `Kriegsspiel.Core/Persistence/ReportDto.cs`, TTY fixtures, `docs/gameDocs/rules.md`, `AGENTS.md`, `todo.md`; не создавать новые проекты/типы.
- **Зависимости:** `T-64`, `T-63`, `T-62` (после удаления AI-scaffolding; не параллелить с ними).
- **Что сделать:**
  1. Убрать случайную генерацию `Guid` из production-создания `Report`; назначать детерминированный run-scoped уникальный `Id` в точке фабрики/создания (одинаковый seed/порядок → одинаковый `Id`).
  2. Обеспечить детерминированность производного `FactKey` (следует из детерминированного `Id`); сохранить уникальность `Id` в пределах прогона.
  3. Назначать детерминированный `EffectiveOrder.Id` в `EffectiveOrder.From` (из `order.Id` + `OrderVersion`, стабилен при пересоздании) вместо случайного `Guid`.
  4. Назначать детерминированный id курьера в `CourierPool.CreateIdleCourier`: переиспользовать слот потерянного курьера, а для `EnsureCouriers` — `C{i+1:00}`; убрать `Guid.NewGuid` на путях сохраняемых id.
  5. Убедиться, что saved JSON (`saves/*.json`) при двух прогонах `test_01` с одинаковым seed идентичен после нормализации имени файла (см. `todo.md:162`).
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.slnx`
  - `ReportTests`: одинаковый seed/порядок → одинаковый `Report.Id`; `Id` уникален в пределах прогона; `FactKey` детерминирован.
  - `ReportTests`/`PersistenceTests`: одинаковый seed/порядок → одинаковый `EffectiveOrder.Id` (стабилен при пересоздании из `order.Id` + `OrderVersion`) и детерминированный id курьера (включая замену потерянного и `EnsureCouriers`).
  - `PersistenceTests`/сценарий волны: два TTY-прогона `test_01` с одинаковым seed → сохранённые `saves/*.json` идентичны после нормализации имени файла (`todo.md:162`), включая `effectiveOrders[].value.id` и `couriers[].id`.
  - `PersistenceTests`: сохранение/загрузка сохраняет детерминированные id (`EffectiveOrder.Id`, курьер) без регенерации; повторный прогон с тем же seed даёт те же id (регрессия).
  - `git diff -- '*.cs'` не содержит новых объявлений типов (`class|record|struct|interface|enum`), новых проектов/`*.csproj` нет (pathspec, PI-025).
- **Готово, если:**
  - [ ] В production-создании `Report` нет случайного `Guid`; `Id` детерминирован (seed/порядок → тот же `Id`).
  - [ ] `Report.Id` уникален в пределах прогона; `EffectiveOrder.Id` и id курьера (замена потерянного/`EnsureCouriers`) детерминированы и стабильны при сохранении/загрузке.
  - [ ] Два `test_01` прогона с одинаковым seed дают идентичные `saves/*.json` (после нормализации имени, включая `effectiveOrders[].value.id` и `couriers[].id`).
  - [ ] Сборка/тесты зелёные.
  - [ ] Новых проектов/типов не добавлено (pathspec `-- '*.cs'`).
- **Правка r9:** пункт про детерминизм `FactKey` снят — `T-72` удаляет `Report.FactKey` как excluded-механику (`rules.md:94`); остальные пункты (`Report.Id`, `EffectiveOrder.Id`, id курьера, saved JSON) в силе; `T-67` merged, историю не переписываем.

### T-65 — Удаление временного extended-scaffolding
- **ID:** `T-65`
- **Волна:** Wave 8
- **Покрывает:** требование «без сохранения совместимости»; финальное приведение кода к `rules.md §1–§7`.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Domain/**`
  - `Kriegsspiel.Core/Orders/**`
  - `Kriegsspiel.Core/Arbitration/**`
  - `Kriegsspiel.Core/Assessment/**`
  - `Kriegsspiel.Core/Content/**`
  - `Kriegsspiel.Core/Contracts/**`
  - `Kriegsspiel.Core/Reporting/**`
  - `Kriegsspiel.Core/Persistence/**`
  - `Kriegsspiel.Console/Commands/**`
  - `Kriegsspiel.Console/Startup/**`
  - `Kriegsspiel.Console/Persistence/**`
  - `Kriegsspiel.Core.Tests/**`
  - `Content/scenarios/**`
  - `Content/friction.json`
  - `Content/reports.json`
  - Не трогать `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md` и прочие docs; не создавать новые типы/проекты.
- **Зависимости:** `T-64` (AI удалён) и все задачи Wave 5–7.
- **Что сделать:**
  1. Удалить временные extended-члены/типы/enum-значения, не входящие в v0.4: `Cargo`, `CivilianGroup`, `ContactGeometry`, `PendingCasualty`, `OrderBranch`, `MovementMode`, `OrderConstraint`, ветви/ограничения/режимы движения, груз/гражданские/отложенные потери/слияние `fact key`/расширенные метрики.
  2. Упростить `Unit`/`Order`/`EffectiveOrder`/`Report`/`GameState`/`Zone`/`CommanderTraits` до v0.4-полей; удалить неиспользуемые extended-поля и event-типы; обновить оставшиеся ссылки.
  3. Удалить `ContactGeometryResolver` и другие extended-only файлы; обновить DI/резолверы/рендеры.
  4. Удалить устаревшие тесты удалённых механик; оставить только v0.4-проверки в существующих тестовых классах.
  5. Проверить, что в коде не осталось dual-path/legacy-fallback/`Engine`-ветки; все production-пути создания `Report` (`ExecutionResolver`, `UnderstandingResolver`, `ReconResolver`, `CombatResolver`, `CourierPool`/`TransmissionResolver`) используют unit-aware `IReportFactory.CreateWithHonesty`; legacy `IReportFactory.Create`/прямой `Report.Create` вне `ReportFactory` удалить; `DeterministicRandomSource` остаётся.
  6. Привести `Content/friction.json` и `Content/reports.json` в соответствие с переписанными `FrictionTable`/`ReportTemplates`: удалить extended-ключи (`movement.march|stealth|contactReady` с `timeMultiplier`/`detectability`/`fatigueDelta`, `combat.poorControl`, `combat.capture*`/`combat.morale*`/extended-пороги `combatEffective`, `supply`, `capture`, `civilians`, `llm`, `difficultyProfiles`, placeholders `morale`/`fatigue`). JSON обязан десериализоваться в v0.4-модель; `UnmappedMemberHandling.Skip` не должен скрывать остаточные extended-ключи.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.slnx`
  - `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто (новых/изменённых проектов нет; `Kriegsspiel.AI` уже удалён в `T-64`).
  - `git diff wave/8-cleanup-docs...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; допустимы только удаления/изменения существующих (pathspec, PI-025).
  - `grep -R "ContactGeometry\|OrderBranch\|MovementMode\|OrderConstraint\|PendingCasualt\|Cargo\|CivilianGroup\|Morale\|Fatigue\|PoorControl\|Captured" -n --include='*.cs' Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.Core.Tests` не находит живых ссылок.
  - `grep -R "Report.Create(\|_reports.Create(\|_factory.Create(" -n --include='*.cs' Kriegsspiel.Core/Arbitration` не находит вызовов (production-резолверы используют `CreateWithHonesty`).
  - `grep -nE '"timeMultiplier"|"detectability"|"fatigueDelta"|"poorControl"|"moraleLossPerTenPercentStrength"|"flankMoralePenalty"|"rearMoralePenalty"|"captureBaseChance"|"captureEncircledBonus"|"captureInitiativePenalty"|"entrenchmentRatePerStep"|"entrenchmentCap"|"supply"|"capture"|"civilians"|"llm"|"difficultyProfiles"|"morale"|"fatigue"' Content/friction.json Content/reports.json` — пусто.
  - Утверждения: extended-поля/типы удалены; extended-ключи в `Content/friction.json`/`Content/reports.json` отсутствуют; legacy-создание `Report` вне `ReportFactory` отсутствует; сборка/тесты зелёные; новых типов/проектов нет (pathspec).
- **Готово, если:**
  - [ ] В коде не осталось extended-механик вне v0.4.
  - [ ] Устаревшие тесты/сценарии удалены; v0.4-проверки зелёные.
  - [ ] Нет dual-path/legacy-fallback/`Engine`-ветки.
  - [ ] Production-резолверы используют только unit-aware `CreateWithHonesty`; legacy `IReportFactory.Create`/прямой `Report.Create` не осталось.
  - [ ] Extended-ключи в `Content/friction.json`/`Content/reports.json` удалены; JSON десериализуется в v0.4-модель (`ContentLoaderTests` зелёные).
  - [ ] Новых типов/проектов нет (pathspec `-- '*.cs' '*.slnx' '*.csproj'`, база `wave/8-cleanup-docs`).
- **Волновая проверка (r9, PI-024):** per-task `verified` не покрыл residual W8-1 (`fact key`/противоречия, residual `ReportKind`/`GameEvent`, extended/dead config); остаток закрывает owning `T-72` (сценарий/критерий волны 8). Раздел «Заметки» этой карточки не является закрытием остатка.

### T-66 — Документация и структура v0.4
- **ID:** `T-66`
- **Волна:** Wave 8
- **Покрывает:** `AGENTS.md` (актуализация `structure.md`/доков), `docs/projectDocs/instructions.md` (конвенции запуска); механик не добавляет.
- **Владеет файлами:**
  - `docs/projectDocs/structure.md`
  - `readme.md`
  - `docs/projectDocs/instructions.md`
  - Не трогать другие файлы.
- **Зависимости:** `T-65`.
- **Роль:** `docs-maintainer` (не `implementer`).
- **Что сделать:**
  1. Обновить `structure.md`: отразить v0.4 Core/Console/Test-файлы, `test_01`/`crossing_01`, отсутствие `Kriegsspiel.AI`, отсутствие extended-механик; не выдумывать структуру.
  2. Обновить `readme.md`: запуск `--Scenario test_01`/`crossing_01`, команды проверки, ограничения v0.4; без LLM/dual-engine.
  3. Обновить `instructions.md`: конвенции существующих типов, тестовые фильтры, запрет новых типов/проектов; не менять `AGENTS.md`/`rules.md`.
  4. Проверить, что docs не расходятся с фактической структурой.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx` (без изменений)
  - `grep -n "test_01\|crossing_01" docs/projectDocs/structure.md readme.md docs/projectDocs/instructions.md` — оба сценария упомянуты.
  - `grep -n "Kriegsspiel.AI" docs/projectDocs/structure.md readme.md docs/projectDocs/instructions.md` — только в контексте «отсутствует/удалён», без описания живого проекта.
  - `git diff wave/8-cleanup-docs...HEAD --name-only` — только `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md` (база — точка ветвления task-ветки в `wave/8-cleanup-docs`, а не волновой дифф `c613f50`).
  - `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` — пусто (не изменены).
- **Готово, если:**
  - [ ] `structure.md` отражает фактические v0.4-файлы и сценарии.
  - [ ] `readme.md` описывает запуск/проверки/ограничения v0.4.
  - [ ] `instructions.md` актуален.
  - [ ] Дифф `T-66` относительно `wave/8-cleanup-docs` содержит только `structure.md`/`readme.md`/`instructions.md`.
  - [ ] `AGENTS.md`/`rules.md` не изменены; код не менялся.

### T-72 — Закрытие W8-1: residual `fact key`/противоречий, extended `ReportKind`/`GameEvent`/конфигурации
- **ID:** `T-72`
- **Волна:** Wave 8 (корректирующая после `wave_failed`, блокер W8-1)
- **Покрывает:** `rules.md §6` (`:82` `deliveryMinute = eventMinute + T_leg_back`; `:94` `fact key`/слияние версий/«отчёт о потерях» исключены), `rules.md §1 п.3` (`p_courier_loss`/`p_report_loss`), `rules.md §7` (`PostureMult`/`TerrainMult`); карточку `T-65` «Что сделать» п.1, п.2, п.6; `docs/projectDocs/reports/wave-8-report.md` §W8-1; PI-024; `TD-003` (`VictoryThreshold`).
- **Владеет файлами:**
  - `Kriegsspiel.Core/Domain/PlayerKnowledge.cs`
  - `Kriegsspiel.Core/Domain/Report.cs`
  - `Kriegsspiel.Core/Domain/GameEvent.cs`
  - `Kriegsspiel.Core/Content/FrictionTable.cs`
  - `Kriegsspiel.Core/Content/ContentLoader.cs`
  - `Kriegsspiel.Core/Content/ReportTemplates.cs`
  - `Kriegsspiel.Core/Content/Scenario.cs`
  - `Kriegsspiel.Core/Content/Objective.cs`
  - `Kriegsspiel.Core/Contracts/IReportFactory.cs`
  - `Kriegsspiel.Core/Contracts/IGameRules.cs` — **только** default-members `CourierReplacementMinutes`, `QuerySilenceMinutes` (удаление; см. r11 basis)
  - `Kriegsspiel.Core/Orders/AmbiguityScorer.cs`
  - `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
  - `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs`
  - `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs`
  - `Kriegsspiel.Core/Arbitration/ReconResolver.cs`
  - `Kriegsspiel.Core/Arbitration/CombatResolver.cs`
  - `Kriegsspiel.Core/Arbitration/CourierPool.cs`
  - `Kriegsspiel.Core/Persistence/GameStateMapper.cs` — **только** блок переноса `target.Knowledge.Facts` (`Clear()` + цикл; base `:144-146`) и связанные compile-fixup; остальное не трогать
  - `Kriegsspiel.Core/Persistence/KnowledgeDtos.cs`
  - `Kriegsspiel.Core/Persistence/ReportDto.cs`
  - `Kriegsspiel.Core/Persistence/GameEventDto.cs`
  - `Kriegsspiel.Console/Commands/SituationCommand.cs`
  - `Kriegsspiel.Console/Commands/ReportRenderer.cs`
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Commands/MapCommand.cs`
  - `Kriegsspiel.Console/Commands/JournalRenderer.cs`
  - `Kriegsspiel.Console/Commands/QueryCommand.cs`
  - `Kriegsspiel.Core.Tests/AmbiguityScorerTests.cs`
  - `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
  - `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
  - `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs`
  - `Kriegsspiel.Core.Tests/FogOfWarTests.cs`
  - `Kriegsspiel.Core.Tests/PersistenceTests.cs`
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs` — **только** compile-fixups: `Knowledge.Facts["route"]`, `Knowledge.Facts.Count` (→ `Zones.Count`), удаление `VictoryThreshold = 0.99` (base `:175,203,222,269`); прочие assertions не менять
  - `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`
  - `Content/friction.json`
  - `Content/reports.json`
  - Не трогать `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, прочие docs и `tech-debt.md`; `Content/scenarios/**`; `Kriegsspiel.Console/Startup/**`, `appsettings.json`, `Kriegsspiel.Console/Fixtures/*.stdin`; остальные тестовые классы, не перечисленные выше (кроме разрешённых compile-fixups в `ObjectiveEvaluatorTests.cs`). Не создавать новые типы/проекты (удаление существующих допустимо).
- **Зависимости:** `T-65` (merged в `wave/8-cleanup-docs`); `T-66` — нет code-зависимости. База task-ветки — `wave/8-cleanup-docs@d1d50a6`. С `T-73` (TD-001) не параллелить: `Objective.cs`/`ContentLoader.cs`/`TestContent.cs` общие; `T-73` — строго после merge `T-72`.
- **Основание расширения ownership (r11):** `docs/projectDocs/reports/handoffs/verifier-T-72-r1-review.md` @ `verifier/T-72-r1@e6fe322` — `changes_requested` только по ownership; 3 файла добавлены как вынужденные (compile/negative-list) с разрешёнными участками: `IGameRules.cs` (2 default-member), `GameStateMapper.cs` (перенос `Knowledge.Facts`), `ObjectiveEvaluatorTests.cs` (compile-fixups). Выход за указанные участки запрещён.
- **Что сделать:**
  1. **Удалить механику `fact key`/противоречий.** `Report`: убрать `FactKey` и параметр `factKey` из `Create` (внутренний `Facts`-bag оставить только для `zoneId`/`value`/`tLegBack`). `IReportFactory.CreateWithHonesty`: убрать `factKey`, обновить производственные call-sites (`ExecutionResolver`, `UnderstandingResolver`, `ReconResolver`, `CombatResolver`, `CourierPool`) и удалить литералы `contact:`/`recon:`/`impossible:`/`clarify:`/`distorted:`/`status:`-ключей. Внутреннюю константу `LegBackFactKey` переименовать в `LegBackKey` (ключ `Facts` для фиксации `T_leg_back`, не механика `fact key`). `PlayerKnowledge`: удалить `KnowledgeClaim`, `PlayerKnowledge.Facts`, `ZoneKnowledge.Versions`, `ZoneKnowledge.Conflicting`; применять донесение к `ZoneKnowledge` напрямую (зона — `ObservedZoneId`/`Facts["zoneId"]`; значение — `Facts["value"]`/`Text`), без слияния версий и приоритизации (`rules.md:94`).
  2. **Убрать UI-поверхности противоречий.** `SituationCommand` (`RenderContradictions`, счётчик `Contradiction`, колонка «Версии»); `ReportRenderer` (`RenderClaims`, `IsConflicting`, `ClaimValueCell`, `factKey` в `BodyCell`); `MapRenderer`/`MapCommand` (`OnlyConflicting`/«Только противоречия», колонка/`Versions`, `VersionSummary`, стат «противоречия»); сохранить доставленные донесения и сигналы Impossible/QueryAnswer/Silence.
  3. **Сузить `ReportKind` до v0.4.** Оставить только `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon`; удалить `CombatResult`, `CivilianRumor`, `Interrogation`, `Loss`, `Contradiction`; обновить `ReportRenderer`, `SituationCommand`, `Content/reports.json`, тест-фикстуры. `CombatResult` не эмитится (Contact при начале боя) и в `rules.md §6` не входит.
  4. **Удалить residual `GameEvent`-типы:** `EdgeDestroyed`, `CamouflageRevealed`, `GuardRelieved`, `OrderSuperseded`, `ZoneControlChanged` — из `GameEvent`, `GameEventDto` (маппинг), `JournalRenderer`, тестов.
  5. **Привести конфигурацию к production-чтению и канону.** `FrictionTable` оставить только `Hq.{couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,courierLossBase,reportLossBase}` и `Combat.{position.{march,attack,defense},terrainDefenseFactor}`; удалить `OrderParameters`/`AmbiguityWeights`/`TraitCoefficients`, `ReconParameters`, `ReportParameters`, `Lethality*`, `AmmoConsumptionPerTick`, мёртвые computed-свойства. `ContentLoader`: удалить валидацию/`PMinModifierTypes` удалённых полей; `Content/friction.json`: оставить только точный key-set. `AmbiguityScorer`: удалить перегрузки `Score/Breakdown` с `FrictionTable` (legacy-параметры не влияют на A) и тест `LegacyScoringParameters_DoNotChangeV04Score`. `ExecutionResolver.StatusReport`: считать `deliveryMinute` через `ReportDeliveryResolver.ResolveLegBackMinutes` (`rules.md:82`), удалить `reports.baseDelayMinutes/jitterMinutes` и ставшие неиспользуемыми параметры/поля. `QueryCommand`: убрать `reports.querySilenceMinutes` из UI-подсказки (не выдавать non-canonical окно), семантику тишины `QuerySilence` сохранить; DI-сигнатуру (`FrictionTable` в ctor) не менять, чтобы не трогать `Console/Startup/ServiceRegistration.cs` вне ownership.
  6. **Закрыть `TD-003` (`VictoryThreshold`).** Удалить `Scenario.VictoryThreshold`, `Objective.VictoryThreshold`, присваивание `ContentLoader.cs:184`, инициализацию в `TestContent`; источник истины — `Scenario.WinThreshold`.
  7. **Переписать затронутые тесты на v0.4-инвариант:** knowledge без `Versions`/`Conflicting` (все донесения остаются в `DeliveredReports`/EventLog); enum exact-set; exact config key-set; доставка `eventMinute + T_leg_back`; round-trip persistence без `FactKey`/`Versions`/residual event-типов. «Заметки» не используются как закрытие остатка (PI-024).
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `git grep -nE 'FactKey|factKey|Conflicting|OnlyConflicting|KnowledgeClaim|\.Versions\b|Contradiction' -- '*.cs' '*.json'` — пусто (внутренние ключи `Report.Facts` допустимы: `zoneId`/`value`/`tLegBack`).
  - `git grep -nE 'ReportKind\.(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)|"(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)"' -- '*.cs' '*.json'` — пусто; тест `ReportKind`-набора зелёный.
  - `git grep -nE 'EdgeDestroyed|CamouflageRevealed|GuardRelieved|OrderSuperseded|ZoneControlChanged' -- '*.cs' '*.json'` — пусто.
  - `git grep -nE '"(courierReplacementMinutes|courierLossPerKm|courierLossHostileBonus|p0|pMin|pMax|pMinModifierType|ambiguity|traits|missingTarget|vagueFormulation|missingDeadline|missingReportTime|perBranch|literalism|caution|initiative|lethalitySelf|lethalityEnemy|ammoConsumptionPerTick|detectionBase|detectionObservabilityWeight|opDetectionBonus|camouflageStealthBonus|detectionMin|detectionMax|successBase|unconsciousFailBase|unconsciousFailCap|factKeyWindowMinutes|baseDelayMinutes|jitterMinutes|strengthNoise|honestyDistortionPerLevel|observerError|querySilenceMinutes|impossibleReactionPenaltyMinutes|factKey)"' -- Content/friction.json Content/reports.json` — пусто; `ContentLoaderTests` exact key-set зелёные.
  - `git grep -nE 'OrderParameters|ReconParameters|ReportParameters|AmbiguityWeights|TraitCoefficients|PMinModifierType|LethalitySelf|LethalityEnemy|AmmoConsumptionPerTick|FactKeyWindowMinutes|CamouflageStealthBonus|ObserverError|ImpossibleReactionPenalty|ReportBaseDelayMinutes|ReportJitterMinutes|QuerySilenceMinutes|PerBranch|MissingReportTime|VictoryThreshold' -- '*.cs' '*.json'` — пусто.
  - `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто; `git diff wave/8-cleanup-docs...HEAD -- '*.cs'` не содержит новых `class|record|struct|interface|enum`; `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` — пусто.
  - Smoke: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/w8-t68-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` — код 0, `Сценарий завершён.`; два прогона с одинаковым seed — идентичные `saves/*.json` (после нормализации имени; регрессия `T-67`).
- **Готово, если:**
  - [ ] `fact key`/противоречия отсутствуют на production-пути и в тестах; knowledge обновляется без версий/слияния/приоритизации.
  - [ ] `ReportKind` — ровно v0.4-набор; `Content/reports.json` без residual kinds и `factKey`.
  - [ ] Residual `GameEvent`-типы удалены из домена, persistence, рендера и тестов.
  - [ ] `Content/friction.json` и `FrictionTable`/`ContentLoader` содержат только production-читаемые v0.4-ключи; удалённые ключи нигде не упоминаются.
  - [ ] `ExecutionResolver` доставляет донесения по `eventMinute + T_leg_back`; `reports.baseDelayMinutes/jitterMinutes` отсутствуют.
  - [ ] `VictoryThreshold` отсутствует (TD-003 закрыт).
  - [ ] Build/test зелёные; TTY `test_01` проходит; два прогона дают идентичные save-файлы.
  - [ ] Новых типов/проектов нет (pathspec); `AGENTS.md`/`rules.md` не изменены.

### T-73 — TD-001: zone-only цели v0.4 (`crossing_01` + `ObjectiveType`/`ObjectiveEvaluator`)
- **ID:** `T-73`
- **Волна:** Wave 8 (корректирующая TD-001 после `T-72`)
- **Покрывает:** `rules.md §1 п.5` (`:13` — победа только по целевым узлам \(V_{\text{target}}\)/весам/`WinThreshold`), `rules.md §7` (`:96-103` — `Score = Σ W_v · StateScore(v)` только по `V_target`), `rules.md :3-4` (самодостаточность/закрытый список); `TD-001`; handoff `docs/projectDocs/reports/handoffs/rules-auditor-TD-001-r1.md` §4, §5, §7 (`needs_change`: v0.4 zone-only, non-zone `PreserveStrength` в `crossing_01` — нарушение канона); PI-024.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Content/Objective.cs`
  - `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`
  - `Kriegsspiel.Core/Content/ContentLoader.cs`
  - `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`
  - `Content/scenarios/crossing_01.json`
  - Не трогать `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, прочие docs/`tech-debt.md`; `Content/scenarios/test_01.json` и другие сценарии; `Kriegsspiel.Core/Content/Scenario.cs` (`VictoryThreshold` уже удалён в `T-72` — не откатывать); `Kriegsspiel.Console/**`; прочие тестовые классы. Не создавать новые типы/проекты (удаление/сужение существующих enum/полей допустимо).
- **Зависимости:** **строго после merge `T-72`** в `wave/8-cleanup-docs` (общие файлы `Objective.cs`/`ContentLoader.cs`/`TestContent.cs`; `T-72` удаляет `Objective.VictoryThreshold`). База task-ветки — ветка волны после `T-72` (не `d1d50a6`/`8a8818b`). Не параллелить с `T-72`.
- **Что сделать:**
  1. **Контент `crossing_01` — zone-only.** Заменить `objectives` на `{ "type": "HoldZone", "zone": "B3", "weight": 1.0 }`; удалить non-zone поля `unit`/`minPercent`; сумма весов = 1.0, `WinThreshold` 0.7 достижим zone-only (архитектурное решение: единственная цель — удержание моста B3; балансовая альтернатива `B3 0.6 + B4 0.4` не выбирается как минимальная).
  2. **Сузить `ObjectiveType` до v0.4.** Оставить только `HoldZone`; удалить `PreserveStrength`, `DelayEnemy`, `DisableEnemyStrength`, `NoEnemyCombatEffectiveInZone`.
  3. **Удалить non-zone поля `Objective`.** `Unit`, `TargetFaction`, `UntilMinute`, `MinPercent`, `Minutes`, `ControlMinutes`, `ControlStateWeights`; оставить `Type`, `Zone`, `Weight` (и `VictoryThreshold` не возвращать — удалён в `T-72`).
  4. **`ObjectiveEvaluator` — только zone-контроль.** `StateScore` считает `ZoneControl(objective.Zone)`; удалить `StrengthState` и ветку `PreserveStrength`; цель без `Zone` → `Failed`/0 (и/или отклоняется загрузчиком); `Achieved 1.0 / Contested 0.5 / Failed 0.0` по `isCombatEffective` (`rules.md §7`).
  5. **`ContentLoader` — zone-only валидация.** `ValidateObjectiveTargets` требует существующую `Zone` для `HoldZone`; удалить non-zone case/`RequireUnitRef`/проверки `ControlMinutes`/`TargetFaction`/`ControlStateWeights` и ставшие неиспользуемыми наборы/хелперы; сумма весов = 1.
  6. **Тесты.** `ObjectiveEvaluatorTests`: точный набор `Enum.GetNames<ObjectiveType>()` = `HoldZone`; zone-only `Score`; цель без `Zone` → 0; non-zone ветки нет. `ContentLoaderTests`: сценарии `test_01`/`crossing_01` — только `HoldZone` с существующей зоной, weight sum 1; `HoldZone` без зоны — контролируемая ошибка. `TestContent` — objective без non-zone полей.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `git grep -nE '"type"[[:space:]]*:[[:space:]]*"(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone|EvacuateCivilians|BlockEvacuation)"' -- 'Content/scenarios/*.json'` — пусто.
  - `git grep -nE 'ObjectiveType\.(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone)' -- '*.cs'` — пусто; `git grep -n 'StrengthState' -- '*.cs'` — пусто.
  - `git grep -nE 'public .* (Unit|TargetFaction|UntilMinute|MinPercent|Minutes|ControlMinutes|ControlStateWeights) \{' -- Kriegsspiel.Core/Content/Objective.cs` — пусто.
  - `ObjectiveEvaluatorTests`/`ContentLoaderTests`: точный enum/зонный `Score`/weight sum/zone-ref assertions зелёные; `crossing_01` objectives — только `HoldZone` с `zone`.
  - Smoke: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/w8-t73-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` — код 0, `Сценарий завершён.`
  - `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто; `git diff wave/8-cleanup-docs...HEAD -- '*.cs'` не содержит новых `class|record|struct|interface|enum`; `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` — пусто.
- **Готово, если:**
  - [ ] `crossing_01` не содержит non-zone целей; все objectives — `HoldZone` с существующей зоной, weight sum 1, `WinThreshold` достижим.
  - [ ] `ObjectiveType` = ровно `{HoldZone}`; non-zone поля `Objective` удалены.
  - [ ] `ObjectiveEvaluator` считает только zone-контроль; `StrengthState`/non-zone ветки нет.
  - [ ] `ContentLoader` отклоняет objective без зоны; non-zone типы/поля не десериализуются.
  - [ ] Тесты `ObjectiveEvaluatorTests`/`ContentLoaderTests`/`TestContent` обновлены под zone-only; build/test зелёные.
  - [ ] TTY `crossing_01` проходит; новых типов/проектов нет; `AGENTS.md`/`rules.md` не изменены.

## Launch-план (машиночитаемая часть для orchestrator)

```yaml
base: master@c613f50
plan_revision: r12
plan_branch: docs/arch-wave6-plan
plan_worktree: /tmp/opencode/ks-arch-wave6-plan
plan_fix_branch: arch/a1-t56-t59-todo-r1
plan_fix_r6_scope: "r6: A1 only (T-56 A storage; T-59 A metric/dependency/order)"
plan_fix_r7_scope: "r7: A2 only — add T-56a (ExecutionResolver Outcome 'Failed/Rejected' -> 'FailedRejected'); merge after G1 (T-55/T-56) and before T-59"
plan_fix_r8_branch: arch/wave8-gatefix-r1
plan_fix_r8_worktree: /tmp/opencode/ks-arch-wave8-gatefix-r1
plan_fix_r8_scope: "r8: Wave 8 gate fix B1-B5 — wave base master@c613f50; PI-024 criterion; T-65 pathspec + Content/friction.json/reports.json ownership; T-66 diff base wave/8-cleanup-docs"
plan_fix_r9_branch: arch/wave8-triage-r1
plan_fix_r9_worktree: /tmp/opencode/ks-arch-wave8-triage-r1
plan_fix_r9_base: wave/8-cleanup-docs@d1d50a6
plan_fix_r9_scope: "r9: Wave 8 W8-1 corrective — add T-72 (fact key/contradictions, residual ReportKind/GameEvent, exact v0.4 config key-set, deliveryMinute = eventMinute + T_leg_back, TD-003 VictoryThreshold); machine-checkable negative lists; TD-001 non-zone objectives escalated to rules-auditor"
plan_fix_r10_branch: arch/wave8-td001-r1
plan_fix_r10_worktree: /tmp/opencode/ks-arch-wave8-td001-r1
plan_fix_r10_base: wave/8-cleanup-docs@8a8818b
plan_fix_r10_scope: "r10: TD-001 — add T-73 (zone-only ObjectiveType/ObjectiveEvaluator/ContentLoader + crossing_01 objectives) strictly after T-72; machine-checkable zone-only greps/evaluator assertions; rules-auditor verdict needs_change adopted; rules.md unchanged"
plan_fix_r11_branch: arch/wave8-t72-ownership-r1
plan_fix_r11_worktree: /tmp/opencode/ks-arch-wave8-t72-own-r1
plan_fix_r11_base: wave/8-cleanup-docs@8a8818b
plan_fix_r11_scope: "r11: T-72 ownership delta per verifier review @verifier/T-72-r1@e6fe322 — add IGameRules.cs (CourierReplacementMinutes/QuerySilenceMinutes), GameStateMapper.cs (Knowledge.Facts transfer), ObjectiveEvaluatorTests.cs (Knowledge.Facts/VictoryThreshold compile-fixups) with explicit allowed regions; no code changes"
plan_fix_r12_branch: wave/8-cleanup-docs
plan_fix_r12_worktree: /tmp/opencode/ks-arch-wave8-r9-sync
plan_fix_r12_base: wave/8-cleanup-docs@92c695f
plan_fix_r12_scope: "r12: sync r10 T-73 plan into wave after T-72 merge — merge --no-ff arch/wave8-td001-r1@4166302 into 92c695f; resolve todo.md conflict keeping r11 T-72 ownership + r10 T-73 card/scenario/launch; no code changes"
wave_branch_pattern: "wave/<N>-<slug>"
task_branch_pattern: "task/T-XX-<kebab-slug>"
merge_policy: per-task-after-verified (no batch)
constraints:
  new_projects: forbidden
  new_types: forbidden
  new_mvp_namespaces: forbidden
  dual_engine: forbidden
  legacy_fallback: forbidden
  tech_debt: none
waves:
  - id: 5
    slug: v04-foundation
    groups:
      - [T-50]
      - [T-51, T-52, T-53]
      - [T-54]
      - [T-54a]
    merge: "T-50 first; then T-51/T-52/T-53 in any order; T-54 after T-53; T-54a after T-53/T-54 (unit-aware §6 integration; no parallel with T-53/T-54)"
    gate_ref: "docs/projectDocs/todo.md#wave-5--сценарий-проверок-волны"
  - id: 6
    slug: v04-core-mechanics
    depends: [5]
    base: master@9d01004
    groups:
      - [T-55, T-56, T-57, T-58]
      - [T-56a]
      - [T-59]
      - [T-60]
    merge: "G1 (T-55/T-56/T-57/T-58) any order after all verified (including T-54a); then T-56a (unify Outcome token 'FailedRejected', after T-55/T-56 merged) before T-59; T-59 after T-56 merged (A/AmbiguityScorer.Score) and T-56a merged (single failure token); T-60 after T-56/T-59; no new types; preserve cross-task public ctor/interface compat (compile seam)"
    seam_ref: "PI-023 resolver -> IReportFactory.CreateWithHonesty cross-ownership assertion; PI-025 pathspec '*.cs'; compile seam T-55/T-56/T-57 vs EnemyDoctrineTests@T-60/ArbiterIntegrationTests@T-61"
    branch_pattern: "wave/6-v04-core-mechanics"
    gate_ref: "docs/projectDocs/todo.md#wave-6--сценарий-проверок-волны"
  - id: 7
    slug: v04-integration-console-persistence
    depends: [6]
    base: master@0244e49
    groups:
      - [T-61]
      - [T-63]
      - [T-62]
      - [T-64]
      - [T-67]
    merge: "T-61 first; then T-63; then T-62; T-64 after T-62; T-67 after T-64 (Report.Id determinism checked via saved-JSON equality)"
    seam_ref: "compile seam T-61 Arbiter ctor -> T-62 ServiceRegistration (T-61 preserves compatible ctor until T-62 updates DI); T-62 owns appsettings.json LLM-key removal verified by grep; TTY scripted-input fixtures owned by T-62; T-67 determinizes Report.Id/FactKey, EffectiveOrder.Id and courier id (lost-slot reuse/EnsureCouriers), verified via identical saved JSON (incl. effectiveOrders[].value.id and couriers[].id) across two same-seed test_01 runs"
    gate_ref: "docs/projectDocs/todo.md#wave-7--сценарий-проверок-волны"
  - id: 8
    slug: cleanup-docs
    depends: [7]
    base: master@c613f50
    corrective_base: wave/8-cleanup-docs@d1d50a6
    groups:
      - [T-65]
      - [T-66]
      - [T-72]
      - [T-73]
    merge: "T-65 first; T-66 after T-65; T-72 corrective after wave_failed W8-1, from wave/8-cleanup-docs@d1d50a6; T-73 TD-001 zone-only strictly after T-72 merge (shared Objective.cs/ContentLoader.cs/TestContent.cs), verified per-task, then re-run wave-8 checks (W8-1 negative lists + TD-001 zone-only greps/evaluator/config key-set/TTY smoke) and per-wave merge; no batch"
    owner: "T-66=docs-maintainer"
    branch_pattern: "wave/8-cleanup-docs"
    seam_ref: "T-65 constraint checks use wave/8-cleanup-docs...HEAD (pathspec '*.cs'/'*.slnx'/'*.csproj'); T-66 docs-only diff uses wave/8-cleanup-docs...HEAD (branch point after T-65 merge), not the wave diff from c613f50; T-72 owns Wave-8 W8-1 residual end-to-end (Domain/Content/Console/Persistence/Tests/Content JSON); T-73 owns TD-001 zone-only (Content/Objective.cs, ObjectiveEvaluator, ContentLoader objective validation, crossing_01, Objective/ContentLoader tests) strictly after T-72"
    gate_ref: "docs/projectDocs/todo.md#wave-8--сценарий-проверок-волны-cleanupdocs"
```

## Принятые трактовки, риски и эскалации

- **Совместимость не сохраняется:** старые API/тесты/поведение могут ломаться. Промежуточное сохранение extended-членов нужно только для зелёной сборки до `T-65`; после `T-65` в коде не остаётся v0.4-несовместимого scaffolding.
- **Ограничение «без новых типов» vs канон:** все понятия v0.4 выражаются существующими типами (см. карту). Для новых полей/статусов добавляются члены существующих классов, а не новые типы. Если для механики объективно нужен новый тип — эскалация, не молчаливое расширение scope.
- **События:** новые record-типы `GameEvent` не добавляются. Для событий, которых нет в существующем наборе (`UnitDestroyed`, `UnitRetreated`, `RestApplied`, `VictoryEvaluated`, `UnitEnteredEdge`), MVP использует существующие события/`Report`/`TurnResult`/AAR и фиксирует семантику в `T-50`/`T-61`. Если `verifier`/`implementer` считает, что без нового события канон §2/§7 невыразим — эскалация `orchestrator` → `rules-auditor`/`analyst`, без молчаливого добавления типа.
- **Enum-члены:** новые enum-типы не создаются. Допустимо добавлять/удалять/переупорядочивать значения существующих enum (например, фазы `Clock`); переименование/добавление членов — только если нужно для компиляции/канона. Если без нового значения нельзя выразить канон — эскалация.
- **Статус-токен `Outcome` (A2):** `rules.md §7` задаёт ровно 3 статуса; `Failed/Rejected` — единый бакет невыполнения/отклонения, канонический сериализованный код-токен — `"FailedRejected"` (без слэша). `ExecutionResolver` приводится к нему в `T-56a`, `UnderstandingResolver` — в `T-56` round 2; `T-59` читает только `"FailedRejected"` (без alias/нового enum). `rules.md` не меняется (заключение rules-auditor A2).
- **AI/LLM:** v0.4 исключает LLM; `Kriegsspiel.AI` удаляется из решения (`T-64`), `EnemyDoctrine` остаётся детерминированным скриптовым контроллером (`T-60`).
- **Legacy-сценарии:** целевыми остаются `test_01`/`crossing_01`; `fs005_scale_demo.json`/`river_line_10x10.json` удаляются как устаревшие (`T-52`), fallback отсутствует.
- **Тесты:** новые тестовые классы не создаются; существующие переписываются/удаляются. Если для проверки механики объективно нужен новый тестовый класс — эскалация (BLOCKERS) с альтернативой «расширить существующий класс», а не молчаливое добавление.
- **Блокеры канона:** не выявлены; аудит r7 `passed` (A2 закрыт заключением rules-auditor, `rules.md` не меняется). При обнаружении реальной неоднозначности — эскалация `orchestrator` → `rules-auditor`/`analyst`, без расширения механик.
- **Wave 8 / W8-1 (PI-024):** residual excluded-механик не закрывается per-task «Заметками»/`TD-*`; owning-задача W8-1 — `T-72`. Пока negative-list W8-1 не пуст, wave-вердикт — `wave_failed`, merge в `master` не выполняется. **`TD-001` (non-zone цели против zone-only `rules.md §7`):** заключение `rules-auditor` — `needs_change`, v0.4 строго zone-only; остаток закрывает `T-73` **после merge `T-72`** (zone-only `ObjectiveType`/`ObjectiveEvaluator`/`ContentLoader` + `crossing_01`). До merge `T-73` и повторной wave-проверки `wave_passed` невозможен; `rules.md` не меняется.

---

# FS-027 — Штабная карта: сеточное представление карты (BL-1) — декомпозиция r2

- **Статус:** decomposition r2 (plan-fix gate r1 B1–B5; ветка волны не создана).
- **Спека:** `docs/gameDocs/featureSpecs/FS-027-staff-map-console.md` @ `master@c8f1b9e` — `ready_for_decomposition`, «Открытые вопросы: Нет».
- **Источник:** `docs/gameDocs/featureBacklog.md` `# BL-1 #` — `in_spec (FS-027)`.
- **Gate r1:** `docs/projectDocs/reports/handoffs/verifier-gate-fs027-r1.md` @ `verifier/fs027-gate-r1@dd6a3dd` — `gate_failed`; правка r2 закрывает B1–B5 (см. «Plan-fix r2»).
- **Связи/исключения:** `FS-005` — полный табличный вид/fallback, не переписывается; `FS-010` (`blocked`, `FrictionTable`) не затрагивается; `FS-012`–`FS-026` — незамерженные docs-ветки, их ID не занимаются (`T-68`–`T-71` остаются за Wave 9/FS-012).
- **Канон:** `docs/gameDocs/rules.md` v0.4 §1 (детерминизм), §2 (произвольный граф `Zone`/`Edge`), §5 (приказы адресуются зонам), §6 (знание из донесений; `confidence`; версии не сливаются). UI — слой представления; `rules.md`/`AGENTS.md` не меняются.
- **База плана:** `master@c8f1b9e` (Wave 8 merged: `T-65`, `T-66`, `T-72`, `T-73`). `git rev-parse c8f1b9e` = `c8f1b9e`.
- **Ветка плана:** `arch/fs027-decomp-r1`; worktree `/tmp/opencode/ks-arch-fs027-decomp-r1`; правка — только `docs/projectDocs/todo.md`.
- **ID-резервирование (PI-040):** `T-67` занят другими ветками; `T-68`–`T-71` — Wave 9 (`FS-012`, не влита); `T-72`/`T-73` влиты в Wave 8. Для `FS-027` резервируются `T-74`–`T-78`; в путях/командах используются только `fs027-*`/`fs027_*` (без draft-ID чужих волн). Wave 9 занята `FS-012`; `FS-027` — Wave 10–12.
- **Ограничения FS-027:** новые проекты и новые типы (`class|record|struct|interface|enum`, включая nested/private/тестовые) не создаются. Presentation-слой реализуется членами существующих типов (`Scenario`, `ScenarioBundle`, `ContentLoader`, `MapRenderer`/`MapLabels`, `MapCommand`, `GameLoop`, `JournalRenderer`), как требует раздел «Сохраняющиеся жёсткие ограничения». Если implementer объективно не может без нового типа — эскалация `orchestrator` с альтернативой, без молчаливого расширения. Новые `.stdin`-fixtures и `Content/scenarios/fs027_staff_map_30.json`/`fs027_staff_map_partial.json` — данные/контент, не типы.
- **TD cross-check (PI-039):** см. «FS-027 — TD cross-check (PI-039)» ниже (таблица TD-001…TD-010, включая TD-006/008/009). Блокирующего открытого `TD-*` на production-пути `FS-027` нет.
- **Wave 10 sync (gate r2, non-blocking):** TTY-последовательности `T-75`/`T-77` завершаются `ВЫЙТИ` (главное меню) после `ВЫХОД` из `MapCommand` — иначе нет `exit 0`/`Сценарий завершён.`; контент `T-74` (`fs027_staff_map_30`/`fs027_staff_map_partial`) включает обязательные `courierPool` (`count`/`courierLossProbability`/`reportLossProbability`), `winThreshold`, `startMinute` по валидатору `ContentLoader`; устаревшие статусы `tech-debt.md` — вне scope (наблюдение).
- **Pre-gate self-check (PI-036):** заполнен и отмечен в разделе «FS-027 — Pre-gate self-check (PI-036)» ниже.

## FS-027 — Plan-fix r2 (gate r1 B1–B5)

- **B1 (TD cross-check):** таблица `TD-*` дополнена `TD-006`; `TD-001`/`TD-003`/`TD-006`/`TD-008`/`TD-009` приведены к фактическому состоянию базы `c8f1b9e` (закрыты `T-72`/`T-73`/`T-64`/`T-65`; статусы `tech-debt.md` устарели — наблюдение, не переписываются). Self-check PI-039 переформулирован по факту.
- **B2 (hidden-truth detail B4):** TTY-фикстура `fs027_map_grid.stdin` открывает detail **B4** (и B3); Wave 10/T-75 явно утверждают `нет данных`/`.` и отсутствие `3-й батальон противника`/силы/факта `занято` в детали B4.
- **B3 (partial layout / «Не размещено»):** добавлен сценарий `Content/scenarios/fs027_staff_map_partial.json` (часть зон без раскладки) и TTY-фикстура `fs027_unplaced.stdin`; Wave 10/T-75/T-74 проверяют `Не размещено на карте`, наличие всех `zoneId` (включая неразмещённый) и exit 0.
- **B4 (формальное):** заголовок/`plan_revision` подняты до `r13`/`fs027-r2`; в «База плана» добавлена r13-строка `master@c8f1b9e`; self-check PI-036 отмечен как выполненный.
- **B5 (`zoneId` vs координата):** ввод координат **отсутствует**; выбор клетки — по `zoneId`/названию (существующий ручной ввод `MapCommand`), `B3`/`B4`/`Z30` — `zoneId`, не координаты. `TryResolveCoordinate`/координатный ввод из плана удалены; сценарии/фикстуры это не подразумевают.

## Формат и правила работы (FS-027)

- Карточка: `ID`, `Волна`, `Покрывает`, `Владеет файлами`, `Зависимости`, `Что сделать`, `Как проверить`, `Готово, если`.
- File ownership: исполнитель меняет только файлы из `Владеет файлами`; чужие файлы — зависимость/следующая задача. Внутри волны ownership не пересекается; параллельные `implementer` — только по launch-плану.
- Валидация/merge — строго по одной `T-XX`; `implementer` не мержит; `verifier` мержит после `verified`; batch запрещён. Ветки: `task/T-XX-<kebab-slug>` от ветки волны, `wave/<N>-<slug>` создаёт `architect` после `gate_passed`.
- Проверки: `dotnet build Kriegsspiel.slnx`, `dotnet test Kriegsspiel.slnx`; TTY — `script` + закоммиченный keystroke-fixture (см. `scenario-evidence`). `AGENTS.md`/`rules.md`/`tech-debt.md` не меняются.
- `FS-005` не переписывается: существующие `MapCommand`/`MapRenderer` (обзор/фильтры/поиск/страницы/сводка подразделений) остаются полным видом и fallback; `FS-027` добавляет сеточный слой и композицию штабного экрана.

## Карта волн (FS-027)

| Волна | Задачи | Зависимости | Параллельные группы (launch-план) | Сценарий проверок волны (gate) | Заметки |
|---|---|---|---|---|---|
| Wave 10 — FS-027: сеточная карта (foundation) | `T-74`, `T-75` | `T-74` — нет; `T-75` — после `T-74` | G1=`T-74`; G2=`T-75` | Build/test; `ContentLoaderTests`; TTY `crossing_01` (grid+legend+cell detail B3/B4+hidden-truth), TTY `fs027_staff_map_partial` (`Не размещено`+unplaced `zoneId`+exit 0); constraint-pathspec; PI-024 | База `master@c8f1b9e`; ветка `wave/10-fs027-map-foundation`; ввод координат отсутствует (B5). |
| Wave 11 — FS-027: штабной экран (staff screen) | `T-76`, `T-77` | Wave 10 (обе); `T-76`/`T-77` без пересечения ownership | G1=`T-76`,`T-77` | Build/test; TTY `test_01` (fallback+panel+redraw), `crossing_01` (grid panel), `fs027_staff_map_30` (viewport/narrow, zoneId `Z30`); constraint-pathspec; PI-024 | База — ветка Wave 10 после merge; ветка `wave/11-fs027-staff-screen`; ввод — `zoneId`/название. |
| Wave 12 — FS-027: документация (docs) | `T-78` | Wave 11 | G1=`T-78` | Build/test без изменений; docs-only diff; `structure.md`/`readme.md` отражают новые сценарий/fixtures; `AGENTS.md`/`rules.md` не изменены | Роль `docs-maintainer`; ветка `wave/12-fs027-docs`. |

## Сценарии проверок волн (FS-027, для verifier)

Общие правила:
- Проверки — на ветке волны после merge всех задач волны, до merge в `main`; для per-task — в task-ветке до merge.
- `dotnet build Kriegsspiel.slnx` — 0 ошибок; `dotnet test Kriegsspiel.slnx` — все тесты зелёные. Нет `dotnet` — ограничение с доказательствами, не успех.
- «Дублировать `Как проверить` `T-XX`» = выполнить команды/шаги задачи на состоянии ветки и подтвердить утверждения.
- **PI-024:** известное неразрешённое нарушение `rules.md` на production-пути (включая показ скрытой истины о противнике на карте) — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`. «Заметки» task-отчёта не закрывают acceptance-остаток (PI-037).
- **Pathspec (PI-025):** для «нет новых типов/проектов» использовать `git diff <base>...<head> -- '*.cs'`/`'*.slnx'`/`'*.csproj'`, не несфильтрованный diff; LSP не заменяет pathspec (PI-027).
- **Ограничения:** `FS-027` не меняет `Content/friction.json`, `Content/reports.json`, `Content/scenarios/test_01.json`, `Kriegsspiel.Core/Persistence/**`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`.

**Контрольные negative-list (PI-037; выполнять с `<base>` = база соответствующей волны):**
- `git diff --unified=0 <base>...<head> -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` — пусто (новых объявлений типов нет).
- `git diff --name-only <base>...<head> -- '*.slnx' '*.csproj'` — пусто (новых/изменённых проектов нет).
- `git diff --diff-filter=A --name-only <base>...<head> -- 'Kriegsspiel.Core.Tests/*.cs'` — пусто (новых тестовых классов нет; layout-тесты — в существующем `ContentLoaderTests`).
- `git diff --name-only <base>...<head> -- Content/friction.json Content/reports.json Content/scenarios/test_01.json Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` — пусто.
- `git diff --name-only <base>...<head> -- 'Kriegsspiel.Core/Domain/**'` — пусто (существующие доменные enum/типы не меняются; новых значений enum нет).
- `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` — пусто (раскладка не читается движком/приказами/доменом).
- `git diff --name-only <base>...<head> -- 'Kriegsspiel.Core/Persistence/*' 'Kriegsspiel.Console/Persistence/*'` — пусто (persistence не меняется).

### Wave 10 — FS-027: сеточная карта (foundation)

- **База волны:** `master@c8f1b9e`; ветка `wave/10-fs027-map-foundation`; волновой дифф — `git diff master@c8f1b9e..wave/10-fs027-map-foundation`.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`.
- **Проверки `T-74` (layout contract/content):**
  - `ContentLoaderTests` утверждает: `crossing_01` — `StaffMapLayout.Count == 3`, координаты `B2`/`B3`/`B4` соответствуют JSON, `ScenarioBundle.Warnings` пуст; `test_01` — `StaffMapLayout == null`, warnings пуст; `fs027_staff_map_30` — `Zones.Count >= 30`, `StaffMapLayout.Count == Zones.Count`, строки/столбцы в границах, warnings пуст; `fs027_staff_map_partial` — `Zones.Count == 4`, `StaffMapLayout.Count == 3`, `P4` отсутствует в раскладке (unplaced), warnings пуст.
  - `ContentLoaderTests` утверждает: дубликат координаты, зона вне сценария, `row/column` вне объявленной сетки и невалидный `staffMap` дают warning и fallback (layout null/частичный), **не** `ContentValidationException`; зоны без координат не теряются (unplaced-набор/список «Не размещено»).
  - `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` — пусто (движок/приказы/домен раскладку не читают).
  - `git diff master@c8f1b9e...HEAD -- '*.cs'` — нет добавленных объявлений `class|record|struct|interface|enum`; `git diff master@c8f1b9e...HEAD --name-only -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json` — пусто.
- **Проверки `T-75` (grid/legend/cell detail, no coordinate input):**
  - TTY `crossing_01`: `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-wave10-crossing_01.log < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` — код 0, лог содержит `Сценарий завершён.`; fixture открывает detail **B3**, затем **B4** (оба — `zoneId`; координатный ввод отсутствует).
  - TTY `fs027_staff_map_partial`: `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial" /tmp/opencode/fs027-wave10-partial.log < Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` — код 0; лог содержит `Не размещено на карте`, `P4`, `P1`/`P2`/`P3`, detail `P4`; exit 0.
  - Лог `crossing_01` содержит `ШТАБНАЯ КАРТА`, координатную разметку (`01`, `A │`, `B │`), `B2`/`B3`/`B4`, `ЛЕГЕНДА`, расшифровки `.. Поле`, `♣♣ Лес`, `== Мост/переправа`, `[I] Пехота`, `? Занято`, `! Устаревшее`, `. Нет данных`.
  - Деталь `B3` содержит `Мост у Мельницы`, `Местность:`, `Оборона/наблюдение:` или `Оборона:`+`наблюдение:`, `Соседи:`, `Свои:`, `Знание:`; возврат к карте без падения.
  - **Hidden truth (detail B4):** в зоне `B4` есть enemy-юнит в состоянии симуляции, но без донесения в начале партии; detail B4 содержит `нет донесений`/`нет данных` и **не** содержит `3-й батальон противника`/`сила`/`занято` как факт; grid B4 — `.`/`нет данных`.
  - **B5:** ввод координат отсутствует; выбор клетки — по `zoneId`/названию; `B3`/`B4` — `zoneId`, а не координаты (`B3` как координата `B`+`3` не используется). `TryResolveCoordinate` в плане нет.
  - Два прогона с одинаковым seed дают идентичные строки панели карты/легенды после нормализации имени лога: `git diff --no-index -- <log1> <log2>` пуст по строкам панели (или `diff` пуст).
  - `git diff master@c8f1b9e...HEAD -- '*.cs'` — нет новых типов; `MapCommand` action arrays (`OverviewActions`/`DetailActions`) не изменены (FS-005 поведение сохранено); `Kriegsspiel.Console/Commands/OrderBuilder.cs` не изменён.
- **Integration seam (PI-023):** `T-74` (layout из `ContentLoader`/`Scenario`, включая partial) → `T-75` (`MapRenderer` grid/detail/unplaced) — production-путь подтверждён TTY `crossing_01` (B3/B4 detail) и `fs027_staff_map_partial` (`Не размещено`/P4), а не только unit-тестом.
- **Критерий:** общие команды успешны; проверки `T-74`/`T-75` подтверждены; новых типов/проектов/конфиг-ключей нет; `AGENTS.md`/`rules.md` не изменены; PI-024 соблюдён; ввод координат отсутствует (B5).

### Wave 11 — FS-027: штабной экран (staff screen)

- **База волны:** ветка Wave 10 после merge (`wave/10-fs027-map-foundation` @ post-merge); ветка `wave/11-fs027-staff-screen`; волновой дифф — от базы Wave 11.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
- **Проверки `T-76` (staff panel/compact journal/redraw):**
  - TTY `test_01` (без layout): `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/fs027-wave11-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` — код 0, `Сценарий завершён.`; лог содержит `ШТАБНАЯ КАРТА` (fallback-уведомление «раскладка не задана»), компактный журнал (`ЖУРНАЛ`/последние депеши) и неизменные пункты меню `ОБСТАНОВКА`/`КАРТА`/`ПРИКАЗ`/`ЗАПРОС`/`ЖУРНАЛ`/`ВРЕМЯ`/`СОХРАНИТЬ`/`ЗАГРУЗИТЬ`/`ВЫЙТИ`; после двух `ВРЕМЯ` панель перерисована (не менее трёх вхождений с разным временем), после `СОХРАНИТЬ`/`ЗАГРУЗИТЬ` — панель снова, `Сохранение загружено.` присутствует.
  - TTY `crossing_01` (layout): `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t76-crossing.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` — панель `ШТАБНАЯ КАРТА` с сеткой/легендой отображается перед меню; код 0, скрытая истина не выводится.
  - `test_01.stdin`/`crossing_01.stdin` не изменены и проходят (menu order/choices не сломаны); панель не читает скрытую истину (в `test_01`/`crossing_01` enemy без донесения отображается как `нет данных`).
  - `git diff <wave-10-base>...HEAD -- '*.cs'` — нет новых типов; `MapRenderer`/`MapCommand` не изменены в `T-76` (только `GameLoop`/`JournalRenderer`); `OrderBuilder.cs` не изменён.
- **Проверки `T-77` (fallback/compact/scale):**
  - TTY scale: `timeout 120 script -qec "stty cols 200 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-wave11-scale.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` — код 0; лог содержит `Зон: 30`, `Сектор`, строки `A`…`L`, пагинацию секторов; ни одна зона не исчезает (для всех 30 `zoneId` есть вхождение в сетке/секторах/списке неразмещённых/fallback); detail открывается по `zoneId` `Z30` (клетка `K10`), ввод координат отсутствует.
  - TTY narrow: `timeout 120 script -qec "stty cols 60 rows 24; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-wave11-scale-narrow.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` — код 0; компактный режим/fallback, без исключения; полный вид `КАРТА` достижим.
  - Без layout (`test_01`) сетка не падает: fallback на `FS-005`/список; `crossing_01` сетка 3 зон читаема; `fs027_staff_map_partial` — `Не размещено`/P4 (регрессия B3).
  - `git diff <wave-10-base>...HEAD -- '*.cs'` — нет новых типов; `Content/scenarios/test_01.json` не изменён; `OverviewActions`/`DetailActions` порядок не изменён (FS-005 fallback).
- **Integration seam (PI-023):** `T-75` (`MapRenderer.RenderStaffMap`) → `T-76` (`GameLoop`) — production-путь подтверждён TTY `crossing_01`: панель карты печатается перед меню, использует загруженную раскладку; `T-75` grid → `T-77` viewport/compact — TTY scale/узкий терминал.
- **Критерий:** общие команды успешны; проверки `T-76`/`T-77` подтверждены; TTY `test_01`/`crossing_01` совместимы; новых типов/проектов/конфиг-ключей нет; `AGENTS.md`/`rules.md` не изменены; PI-024 соблюдён.

### Wave 12 — FS-027: документация (docs)

- **База волны:** ветка Wave 11 после merge; ветка `wave/12-fs027-docs`.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx` (без изменений).
- **Проверки `T-78`:** `structure.md` содержит `fs027_staff_map_30`, `fs027_staff_map_partial`, `fs027_map_grid.stdin`, `fs027_unplaced.stdin`, `fs027_scale_narrow.stdin` и описание `MapRenderer` staff-map; `readme.md` содержит запуск `--Scenario fs027_staff_map_30`/`fs027_staff_map_partial` и TTY-прогоны; `git diff wave/12-fs027-docs...HEAD --name-only` — только `docs/projectDocs/structure.md`/`readme.md` (и, при необходимости, `docs/projectDocs/instructions.md`); `git diff ... -- AGENTS.md docs/gameDocs/rules.md` — пусто; код не менялся.
- **Критерий:** docs соответствуют фактическим файлам/командам; code/tests/`rules.md`/`AGENTS.md` не изменены; PI-024 соблюдён.

## Карточки задач (FS-027)

### T-74 — Presentation-layout contract, validation и контент раскладки
- **ID:** `T-74`
- **Волна:** Wave 10
- **Покрывает:** `FS-027` §2 (сетка/координатная раскладка), §4 (fallback/валидация), §5 (масштаб ≥30), §2 «раскладка — presentation-метаданные»; `rules.md §2` (граф — источник истины), `§6` (карта — представление знания); PI-038/PI-039.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Content/Scenario.cs`
  - `Kriegsspiel.Core/Content/ScenarioBundle.cs`
  - `Kriegsspiel.Core/Content/ContentLoader.cs`
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - `Content/scenarios/crossing_01.json`
  - `Content/scenarios/fs027_staff_map_30.json` (новый)
  - `Content/scenarios/fs027_staff_map_partial.json` (новый)
  - Не трогать `Content/scenarios/test_01.json`, `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Console/**`, `Kriegsspiel.Core/Persistence/**`, `Kriegsspiel.Core/Arbitration/**`, `Kriegsspiel.Core/Orders/**`, `Kriegsspiel.Core/Domain/**`, другие тестовые классы, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** нет (Wave 10 G1).
- **Что сделать:**
  1. Зафиксировать формат `scenario.extensions.staffMap` (строки — буквы, столбцы — числа): `{ "rows": <int?>, "columns": <int?>, "zones": { "<zoneId>": { "row": "A", "column": 1 } } }`. `rows`/`columns` опциональны и выводятся из максимальных координат; `row` — одна латинская буква `A`–`Z` (регистр не важен), `column` — целое ≥ 1. Внутреннее представление — 0-based `(Row, Column)` в существующем типе `Scenario` (без нового типа).
  2. Добавить в `Scenario` члены `StaffMapLayout` (`IReadOnlyDictionary<string,(int Row,int Column)>?`), `StaffMapRows`, `StaffMapColumns` (runtime-only, `[JsonIgnore]`); в `ScenarioBundle` — `List<string> Warnings`. Не создавать новые типы.
  3. В `ContentLoader` после `ValidateScenario` разобрать `extensions.staffMap`: неизвестная зона, невалидная запись, координата вне объявленных `rows`/`columns`, дубликат координаты → warning в `ScenarioBundle.Warnings` и fallback (зона(ы) считаются неразмещёнными; валидные записи сохраняются); отсутствие `staffMap` — штатный fallback без warning и без исключения. Ошибка раскладки не должна бросать `ContentValidationException`.
  4. Добавить раскладку в `crossing_01.json`: `B2 → (A,1)`, `B3 → (B,1)`, `B4 → (B,2)`; `test_01.json` не трогать (он остаётся сценарием без раскладки для fallback).
  5. Создать `Content/scenarios/fs027_staff_map_30.json`: ≥30 зон (30), сетка 12×12 (`A`–`L`, `01`–`12`), связный симметричный граф (змейка/путь с корректными `travelMinutes`/`courierTimes`/`edgeTypes`), `hqZone`, `courierPool` (`count`/`courierLossProbability`/`reportLossProbability`), `winThreshold`, `startMinute`, Blue/Red unit, zone-only objective, seed, `endMinute` кратен 30; все 30 зон размещены, ≥1 зона вне первого видового окна (строка > `I`), включая `zoneId` `Z30` в клетке `K10` (для TTY-проверки `T-77`; координатный ввод отсутствует).
  6. Создать `Content/scenarios/fs027_staff_map_partial.json` (partial layout, B3): 4 зоны `P1`–`P4`, связный симметричный граф; раскладка только `P1 → (A,1)`, `P2 → (A,2)`, `P3 → (B,1)`; `P4` **без координаты** (unplaced); обязательные `hqZone`/`courierPool`/`winThreshold`/`startMinute`/units/zone-only objective/seed/`endMinute` по валидатору. `ContentLoaderTests` утверждает `StaffMapLayout.Count == 3`, `Zones.Count == 4`, `P4` отсутствует в раскладке, warnings пуст.
  7. Дополнить `ContentLoaderTests` (существующий класс, без новых тестовых классов): позитив для `crossing_01`/`fs027_staff_map_30`/`fs027_staff_map_partial`, отсутствие раскладки у `test_01`, негативные кейсы дубликата/неизвестной зоны/выхода за сетку/невалидного `staffMap`, проверка «layout не меняет игровые данные» (counts/edges/units/objectives), unplaced-набор.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`
  - `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` — пусто.
  - `git diff master@c8f1b9e...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`.
  - `git diff master@c8f1b9e...HEAD --name-only -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json` — пусто.
  - Утверждения: `crossing_01` — 3 размещённые зоны; `test_01` — `StaffMapLayout == null`; scale demo — 30 зон/30 координат; partial — 4 зоны/3 координаты, `P4` unplaced; warnings пуст; дубликат/неизвестная зона/выход за сетку/невалидный `staffMap` дают warning+fallback без исключения; зоны без координат не удаляются.
- **Готово, если:**
  - [ ] Формат `extensions.staffMap` и правила валидации зафиксированы в коде/тестах.
  - [ ] `Scenario`/`ScenarioBundle` получили члены без новых типов; `ContentLoader` не бросает исключение на ошибку раскладки.
  - [ ] `crossing_01` имеет раскладку; `test_01` — без раскладки (fallback); partial — часть зон без координат.
  - [ ] `fs027_staff_map_30` загружается: ≥30 зон, все размещены, граф валиден; `fs027_staff_map_partial` — 4 зоны, `P4` unplaced.
  - [ ] `ContentLoaderTests` покрывают позитив/негатив/partial-unplaced/layout-не-влияет-на-данные.
  - [ ] Новых типов/проектов/конфиг-ключей нет; `rules.md`/`AGENTS.md`/`test_01.json` не изменены.
  - [ ] Build/test зелёные.

### T-75 — Сеточный рендер, легенда и деталь клетки в `MapRenderer`/`MapCommand`
- **ID:** `T-75`
- **Волна:** Wave 10
- **Покрывает:** `FS-027` §2 (ячейки/координаты/легенда), §3 (осмотр клетки/соседи/возврат), §1 (полный вид достижим), §4 (не терять зоны), §6; `rules.md §6` (только знание), `§5` (приказы по `zoneId`); PI-038.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Commands/MapCommand.cs`
  - `Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` (новый)
  - `Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` (новый)
  - Не трогать `Kriegsspiel.Console/Startup/**`, `Kriegsspiel.Console/Commands/JournalRenderer.cs`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `Kriegsspiel.Console/Commands/SituationCommand.cs`, `Kriegsspiel.Console/ServiceRegistration`/`Program.cs`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** `T-74` (layout API/контент, включая partial), Wave 10 G2; не параллелить с `T-74`.
- **Что сделать:**
  1. Добавить в `MapRenderer` конструктор с опциональным `ScenarioBundle?` (DI передаёт `ScenarioBundle`; сохранить возможность `new MapRenderer()`), чтобы рендер читал только `Scenario.StaffMapLayout`/размеры. Существующие методы/сигнатуры `Render`/`RenderOverview`/`RenderDetail`/`RenderUnitSummary`/`BuildPage`/`BuildDetail`/`BuildUnitSummary` сохранить.
  2. Добавить методы сеточной панели (без новых типов): `RenderStaffMap(GameState)`, `BuildGridMap(GameState)`, `BuildLegend()`, `BuildUnplacedZones(GameState)`, `RenderCellDetail(GameState,string zoneId)`; `RenderStaffMap` печатает заголовок `ШТАБНАЯ КАРТА: <scenario> (ХОД <turn> | HH:MM)`, сетку, легенду, список `Не размещено на карте` (все зоны без координат).
  3. Определить точные глифы/семантику: местность `..` Open, `♣♣` Forest, `⌂⌂` Village, `~~` River, `==` Bridge/crossing; свои подразделения `[I]`/`[A]`/`[R]`/`[*]`; знание о противнике `?` (занято по донесению), `!` (устарело, `state.Clock.Now - DeliveryMinute > 30`), `.` (нет данных), пусто (пусто). В ячейке — `zoneId`, глиф местности, маркер своих, маркер знания. Легенда — символ + текст для каждого глифа; смысл не только цветом.
  4. Семантика знания: противник — **только** `state.Knowledge` (`Presence`/`ReportedFaction`/`ReportedOwner`/`Confidence`/`EventMinute`/`DeliveryMinute`); скрытая истина (`state.Units` Red, strength) не читается и не выводится. «Нет данных» ≠ «пусто»; занято — по донесению, с кем/уверенностью/временем.
  5. `MapCommand`: при наличии раскладки `RenderOverview` печатает сеточную панель + `Не размещено на карте` над существующей таблицей `FS-005` (таблица/фильтры/поиск/страницы/сводка подразделений сохраняются); `SelectZone`/ручной ввод принимает **только** `zoneId`/название (координатный ввод отсутствует, B5); `RenderDetail` печатает деталь клетки (местность, оборона/наблюдение, объекты, соседи тип/время, свои, знание) плюс существующую деталь; массивы `OverviewActions`/`DetailActions` и их порядок не менять.
  6. Создать `fs027_map_grid.stdin` для TTY-прогона `crossing_01`: `КАРТА` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `B3` → `К ОБЗОРУ` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `B4` → `К ОБЗОРУ` → `ВЫХОД` → `ВЫЙТИ` (главное меню); `B3`/`B4` — `zoneId`, не координаты.
  7. Создать `fs027_unplaced.stdin` для TTY-прогона `fs027_staff_map_partial`: `КАРТА` (grid + `Не размещено на карте` с `P4`) → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `P4` → `К ОБЗОРУ` → `ВЫХОД` → `ВЫЙТИ` (главное меню); зафиксировать последовательности в handoff.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx` (регрессия).
  - TTY `crossing_01`: `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t75-crossing.log < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin` — код 0, `Сценарий завершён.`; fixture открывает detail **B3**, затем **B4** и завершается `ВЫЙТИ`.
  - TTY `fs027_staff_map_partial`: `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial" /tmp/opencode/fs027-t75-partial.log < Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin` — код 0, `Сценарий завершён.`; лог содержит `Не размещено на карте`, `P4`, `P1`/`P2`/`P3`, detail `P4`, `ВЫЙТИ`.
  - Лог `crossing_01`: `ШТАБНАЯ КАРТА`, `01`, `A │`, `B │`, `B2`/`B3`/`B4`, `ЛЕГЕНДА`, `.. Поле`, `♣♣ Лес`, `== Мост/переправа`, `[I] Пехота`, `? Занято`, `! Устаревшее`, `. Нет данных`; деталь `B3` содержит `Мост у Мельницы`, `Соседи:`, `Свои:`, `Знание:`.
  - **Hidden truth (detail B4):** `B4` (enemy без донесения) detail содержит `нет донесений`/`нет данных`, не `3-й батальон противника`/`сила`/факт `занято`; grid `B4` — `.`/`нет данных`.
  - **B5:** ввод координат отсутствует; `B3`/`B4`/`P4` разрешаются как `zoneId`; координата `B`+`3`/`B`+`4` не используется.
  - `git diff master@c8f1b9e...HEAD -- '*.cs'` — нет новых типов; `OrderBuilder.cs` не изменён; `Content/scenarios/test_01.json` не изменён.
  - Повторный TTY-прогон с тем же seed: строки панели/легенды идентичны (`git diff --no-index` по нормализованным логам пуст).
- **Готово, если:**
  - [ ] Сеточная панель с координатами, `zoneId`, глифами и легендой рендерится из `Scenario.StaffMapLayout`.
  - [ ] В ячейке/детали отображаются только существующие данные; скрытая истина о противнике (в т.ч. detail B4) не выводится.
  - [ ] `нет данных`/`пусто`/`занято`, уверенность и устаревание (`>30` мин) различимы; легенда расшифровывает все глифы.
  - [ ] Осмотр клетки по `zoneId`/названию работает (ввод координат отсутствует); возврат к карте без потери контекста.
  - [ ] `Не размещено на карте` содержит все зоны без координат (`P4` в partial) и не теряет зоны.
  - [ ] `FS-005` обзор/фильтры/поиск/страницы/сводка сохранены; action arrays не изменены.
  - [ ] TTY `crossing_01`/`fs027_staff_map_partial` проходят; новых типов/проектов нет; build/test зелёные.
  - [ ] `fs027_map_grid.stdin`/`fs027_unplaced.stdin` закоммичены; handoff фиксирует последовательности.

### T-76 — Штабная панель, компактный журнал и перерисовка
- **ID:** `T-76`
- **Волна:** Wave 11
- **Покрывает:** `FS-027` §1 (постоянная карта, действия под картой, компактный журнал, перерисовка), §2 (легенда видна), §3 (возврат контекста), §4 (fallback); `rules.md §6` (журнал/знание); PI-023.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Startup/GameLoop.cs`
  - `Kriegsspiel.Console/Commands/JournalRenderer.cs`
  - Не трогать `Kriegsspiel.Console/Commands/MapRenderer.cs`, `Kriegsspiel.Console/Commands/MapCommand.cs`, `Kriegsspiel.Console/Startup/ServiceRegistration.cs`, `Kriegsspiel.Console/Program.cs`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `Kriegsspiel.Console/Persistence/**`, `Kriegsspiel.Console/Fixtures/**`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** Wave 10 (`T-74`, `T-75`); Wave 11 G1; параллельно с `T-77` (нет пересечения ownership).
- **Что сделать:**
  1. В `GameLoop` перед каждым `SelectionPrompt` печатать панель `MapRenderer.RenderStaffMap(_state)` и компактный журнал `JournalRenderer.RenderCompact(_state, 5)` (последние 5 записей донесений/приказов из существующих `JournalEntry`); меню `ОБСТАНОВКА`/`КАРТА`/`ПРИКАЗ`/`ЗАПРОС`/`ЖУРНАЛ`/`ВРЕМЯ`/`СОХРАНИТЬ`/`ЗАГРУЗИТЬ`/`ВЫЙТИ` и его порядок не менять.
  2. Панель перерисовывается при входе в штабной экран, после каждого `ВРЕМЯ` (цикл), после `ЗАГРУЗИТЬ` (повторный цикл); рендер детерминирован (без случайности/времени, кроме `Clock.Now`).
  3. В начале `Run` вывести `ScenarioBundle.Warnings` (если есть) как предупреждения загрузки контента; при отсутствии раскладки панель печатает `Раскладка не задана — доступен топологический вид (КАРТА)` и не падает; при наличии — сетку/легенду/неразмещённые зоны.
  4. `JournalRenderer.RenderCompact` переиспользует существующие `BuildEntries`/сортировку; не вводит новую семантику отчётов, не показывает скрытую истину, не меняет `Render` (полный журнал).
  5. Под панелью остаются доступные действия (меню), полный вид `FS-005` достижим пунктом `КАРТА`; добавить в панель подсказку `Полный вид: КАРТА` (не меняя пункты меню).
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - TTY `test_01` (fallback): `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/fs027-t76-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` — код 0, `Сценарий завершён.`; лог содержит `ШТАБНАЯ КАРТА`, `Раскладка не задана`, компактный журнал, все 9 пунктов меню; после двух `ВРЕМЯ` — повторная панель с обновлённым временем; после `СОХРАНИТЬ`/`ЗАГРУЗИТЬ` — панель снова, `Сохранение загружено.`; `test_01.stdin` не изменён.
  - TTY `crossing_01` (layout): `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t76-crossing.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` — панель с сеткой/легендой перед меню; код 0; `crossing_01.stdin` не изменён.
  - В логе панели нет имени/силы enemy без донесения; `B4` — `нет данных`.
  - `git diff <wave-10-base>...HEAD -- '*.cs'` — нет новых типов; `MapRenderer.cs`/`MapCommand.cs` в этом diff не изменены; `OrderBuilder.cs` не изменён.
- **Готово, если:**
  - [ ] Панель карты и компактный журнал видны перед меню на каждом цикле штаба.
  - [ ] Панель обновляется после `ВРЕМЯ` и после `ЗАГРУЗИТЬ`; рендер детерминирован.
  - [ ] Fallback без раскладки работает без исключения; предупреждения загрузки выводятся.
  - [ ] Меню/порядок 9 действий не изменены; `test_01.stdin`/`crossing_01.stdin` проходят.
  - [ ] Скрытая истина о противнике не выводится; `FS-005` полный вид доступен.
  - [ ] Новых типов/проектов нет; build/test зелёные.

### T-77 — Fallback, компактный режим и масштабирование (сектора/видовое окно)
- **ID:** `T-77`
- **Волна:** Wave 11
- **Покрывает:** `FS-027` §4 (fallback/узкий терминал), §5 (масштаб ≥30, секторы/видовое окно, ни одна зона не исчезает), §1 (полный вид), §2 (легенда/читаемость); `rules.md §2` (граф), `§6` (знание); PI-025/PI-038.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Commands/MapCommand.cs`
  - `Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` (новый)
  - Не трогать `Kriegsspiel.Console/Startup/**`, `Kriegsspiel.Console/Commands/JournalRenderer.cs`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `Kriegsspiel.Console/ServiceRegistration`/`Program.cs`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** Wave 10 (`T-75` grid API, `T-74` scale demo); Wave 11 G1; параллельно с `T-76` (нет пересечения ownership).
- **Что сделать:**
  1. Видовое окно сетки: максимум 9 строк × 12 столбцов; если раскладка больше — показывать `Сектор <r>/<c>` и окно, а существующие `ДАЛЬШЕ`/`НАЗАД ПО СТРАНИЦАМ` в `MapCommand` использовать для перехода по секторам (для сценариев без раскладки — прежняя постраничность зон). Ни одна зона не теряется: зоны вне окна доступны в следующих секторах, зоны без координат — в `Не размещено на карте`.
  2. Компактный режим: при `AnsiConsole.Profile.Width < 100` или `Height < 30` панель `RenderStaffMap` печатает компактную строку/топологическую подсказку и `Не размещено` без широкой сетки; при отсутствии раскладки сохраняется текст `Раскладка не задана`; полный `КАРТА` (`FS-005` таблица/фильтры/страницы) остаётся рабочим; отсутствие места не приводит к исключению.
  3. `MapCommand` при раскладке печатает сетку над таблицей; таблица/фильтры/поиск/сводка подразделений и `OverviewActions`/`DetailActions` не меняются; выбор клетки — по `zoneId`/названию (ввод координат отсутствует, B5).
  4. Создать `fs027_scale_narrow.stdin` для TTY `fs027_staff_map_30`: `КАРТА` → `ДАЛЬШЕ` (сектор 2, строки `J`–`L`) → `ДЕТАЛЬ ЗОНЫ`/ручной `Z30` (zoneId в клетке `K10`) → `ВЫХОД` → `ВЫЙТИ` (главное меню); зафиксировать последовательность в handoff.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - Wide TTY: `timeout 120 script -qec "stty cols 200 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-t77-scale.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` — код 0, `Сценарий завершён.`; `Зон: 30`; `Сектор`; строки `A`…`L`; после `ДАЛЬШЕ` — строки `J`–`L`/сектор 2; detail `Z30`; `ВЫЙТИ`; все 30 `zoneId` встречаются в сетке/секторах/`Не размещено` (сумма 30).
  - Narrow TTY: `timeout 120 script -qec "stty cols 60 rows 24; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs027-t77-scale-narrow.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin` — код 0, `Сценарий завершён.`; компактный режим/fallback; без исключения; `КАРТА` доступна; `ВЫЙТИ`.
  - `test_01` (без layout) TTY — fallback без падения; `crossing_01` — сетка 3 зон; `fs027_staff_map_partial` — `Не размещено`/P4 (B3).
  - `git diff <wave-10-base>...HEAD -- '*.cs'` — нет новых типов; `Content/scenarios/test_01.json` не изменён; action arrays не изменены.
- **Готово, если:**
  - [ ] Сетка поддерживает видовое окно/секторы для ≥30 зон; ни одна зона не исчезает (секторы + `Не размещено`).
  - [ ] На узком/маленьком терминале — компактный режим/fallback без исключения; полный вид работает.
  - [ ] `FS-005` таблица/фильтры/поиск/страницы/сводка и порядок действий сохранены.
  - [ ] TTY scale (wide/narrow) проходит; detail по `zoneId` `Z30`; `fs027_scale_narrow.stdin` закоммичен.
  - [ ] Новых типов/проектов нет; `test_01.json`/`OrderBuilder.cs` не изменены; build/test зелёные.

### T-78 — Документация FS-027 (structure/readme)
- **ID:** `T-78`
- **Волна:** Wave 12
- **Покрывает:** `AGENTS.md` (актуализация `structure.md`), `docs/projectDocs/instructions.md` (конвенции запуска), `FS-027` §1/§5 (команды запуска/масштаб); PI-038.
- **Владеет файлами:**
  - `docs/projectDocs/structure.md`
  - `readme.md`
  - `docs/projectDocs/instructions.md` (только если требуется обновить команды/фильтры; иначе не менять)
  - Не трогать код/тесты/`Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `docs/projectDocs/tech-debt.md`; не создавать типы/проекты.
- **Зависимости:** Wave 11 (все задачи FS-027); Wave 12 G1.
- **Роль:** `docs-maintainer` (не `implementer`).
- **Что сделать:**
  1. Обновить `structure.md`: отразить `Content/scenarios/fs027_staff_map_30.json`, `Content/scenarios/fs027_staff_map_partial.json`, `Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin`, `fs027_unplaced.stdin`, `fs027_scale_narrow.stdin`, ответственность `MapRenderer`/`MapCommand`/`GameLoop`/`JournalRenderer` (штабная карта, fallback, `Не размещено`); не выдумывать структуру.
  2. Обновить `readme.md`: запуск `--Scenario fs027_staff_map_30`/`fs027_staff_map_partial`, TTY-прогоны через `script` + fixtures, краткое описание панели карты/легенды/fallback/unplaced; без изменения смысла v0.4.
  3. При необходимости обновить `instructions.md` (команды проверок/фильтры); не менять `AGENTS.md`/`rules.md`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx` (без изменений).
  - `grep -n "fs027_staff_map_30\|fs027_staff_map_partial\|fs027_map_grid.stdin\|fs027_unplaced.stdin\|fs027_scale_narrow.stdin\|ШТАБНАЯ КАРТА" docs/projectDocs/structure.md readme.md` — новые артефакты упомянуты.
  - `git diff wave/12-fs027-docs...HEAD --name-only` — только docs-файлы (`structure.md`, `readme.md`, при необходимости `instructions.md`).
  - `git diff wave/12-fs027-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` — пусто.
- **Готово, если:**
  - [ ] `structure.md` отражает новые сценарии/fixtures и рендер-ответственность.
  - [ ] `readme.md` содержит запуск/проверки `fs027_staff_map_30`/`fs027_staff_map_partial` и TTY fixtures.
  - [ ] Docs не расходятся с фактическими файлами/командами.
  - [ ] Дифф содержит только перечисленные docs-файлы; код/тесты не менялись.
  - [ ] `AGENTS.md`/`rules.md` не изменены.

## FS-027 — TD cross-check (PI-039)

Проверено по `docs/projectDocs/tech-debt.md` @ `master@c8f1b9e` (TD-001…TD-010) и фактическому дереву базы (`git grep`/`git ls-tree`). Статусы `tech-debt.md` не переписываются (вне ownership плана); ниже зафиксировано фактическое состояние. Блокирующего открытого `TD-*` на production-пути `FS-027` нет.

| TD | Фактическое состояние на `c8f1b9e` | Влияние на FS-027 | Решение / owning |
|---|---|---|---|
| `TD-001` (non-zone `PreserveStrength`) | Закрыт `T-73` (Wave 8): non-zone целей/`PreserveStrength` в production-контенте нет; `tech-debt.md` всё ещё `open` — наблюдение | Нет: карта не читает цели/`ObjectiveEvaluator` | Вне scope FS-027; обновление статуса — отдельная docs/tech-debt операция, не блокер gate. |
| `TD-002` (`MetricCalculator.Failures` semantics) | `open`; метрики/AAR не в UI-пути карты | Нет | Вне scope FS-027; owning `T-*` не требуется. |
| `TD-003` (extended scaffolding/`VictoryThreshold`) | Закрыт `T-72` (Wave 8): `VictoryThreshold` в `*.cs`/`*.json` отсутствует; `tech-debt.md` всё ещё `open` — наблюдение | Нет | Вне scope FS-027. |
| `TD-004` (`Order.AmbiguityScore` `init`-only) | `open`; приказы не меняются (`OrderBuilder` вне ownership) | Нет: `T-75`/`T-76` не читают `Order.AmbiguityScore` | Вне scope FS-027. |
| `TD-005` (`ReconResolver` Contact dedup) | `open`; карта только отображает уже доставленное знание | Нет | Вне scope FS-027; отдельный integration TD. |
| `TD-006` (AI-scaffolding `NarrationFallback`/`AiPipelines`, legacy `Report.Create`) | **Фактически устранён `T-64`/`T-65`**: `Kriegsspiel.Core/Ai/` содержит только `DeterministicRandomSource.cs`; `NarrationFallback`/`AiPipelines`/LLM-ссылок нет; `tech-debt.md` всё ещё `open` — наблюдение | Нет | Вне scope FS-027; отдельная docs/tech-debt операция, не блокер gate. |
| `TD-007` (случайные `Guid`-defaults) | `open`; production-пути сохраняемого состояния переопределяют id, но новые `new`-пути могут внести недетерминизм | Косвенно: рендер должен быть детерминирован | Вне scope; constraint FS-027: layout/rendering не вводят новых случайных id, сортировка по `zoneId`/координатам; TTY-детерминизм проверяется. |
| `TD-008` (мёртвый `Llm`-scaffolding) | **Фактически устранён `T-64`/`T-65`**: `LlmParameters`/LLM-кода в базе нет (`git grep -i 'llm\|openai\|anthropic'` — пусто); `tech-debt.md` всё ещё `open` — наблюдение | Нет | Вне scope FS-027; отдельная docs/tech-debt операция, не блокер gate. |
| `TD-009` (extended DTO `pendingCasualties`/`pendingEvents`) | **Фактически устранён `T-64`/`T-65`**: полей в базе нет (`git grep` — пусто); `tech-debt.md` всё ещё `open` — наблюдение | Нет: persistence не меняется | Вне scope FS-027; `Kriegsspiel.Core/Persistence/**` не в ownership FS-027. |
| `TD-010` (RNG-контракт) | `open`; карта не использует PRNG | Нет | Вне scope FS-027; FS-027 не добавляет RNG-путей. |

**Итог PI-039:** таблица полна (TD-001…TD-010); `TD-001`/`TD-003` закрыты `T-72`/`T-73`, `TD-006`/`TD-008`/`TD-009` фактически устранены `T-64`/`T-65` на базе (статусы `tech-debt.md` устарели — наблюдение). Открытые `TD-002`/`TD-004`/`TD-005`/`TD-007`/`TD-010` — вне production-пути UI-карты, с причиной; блокирующего residual нет. Переписывание чужих `TD-*` — вне scope плана (только фиксация факта).

## Launch-план FS-027 (машиночитаемая часть для orchestrator)

```yaml
base: master@c8f1b9e
plan_revision: fs027-r2
plan_branch: arch/fs027-decomp-r1
plan_worktree: /tmp/opencode/ks-arch-fs027-decomp-r1
plan_fix_r2_scope: "gate r1 B1-B5: TD cross-check full (TD-006/008/009 actual); hidden-truth detail B4; partial-layout scenario + unplaced list; plan r13/self-check marked; zoneId-only input (no coordinate input)"
wave_branch_pattern: "wave/<N>-<slug>"
task_branch_pattern: "task/T-XX-<kebab-slug>"
merge_policy: per-task-after-verified (no batch)
id_reservations:
  occupied:
    "T-67": "other branches"
    "T-68..T-71": "Wave 9 (FS-012), unmarged"
    "T-72,T-73": "Wave 8 merged"
  reserved_for_fs027: [T-74, T-75, T-76, T-77, T-78]
constraints:
  new_projects: forbidden
  new_types: forbidden
  new_mvp_namespaces: forbidden
  dual_engine: forbidden
  legacy_fallback: forbidden
  tech_debt: none
  rules_md: unchanged
  agents_md: unchanged
  content_friction_reports: unchanged
  content_test_01: unchanged
  order_builder: unchanged
waves:
  - id: 10
    slug: fs027-map-foundation
    base: master@c8f1b9e
    branch_pattern: "wave/10-fs027-map-foundation"
    groups:
      - [T-74]
      - [T-75]
    merge: "T-74 first (layout contract/content/ContentLoaderTests incl. partial); T-75 after T-74 merge (grid/legend/cell detail B3/B4/unplaced; zoneId-only input); no parallel with T-74; per-task verify then merge"
    seam_ref: "T-74 Scenario.StaffMapLayout/ScenarioBundle.Warnings -> T-75 MapRenderer grid/detail/unplaced; production assertions: TTY crossing_01 detail B3/B4 hidden-truth and TTY fs027_staff_map_partial 'Не размещено'/P4 (PI-023)"
    gate_ref: "docs/projectDocs/todo.md#wave-10--fs027-сеточная-карта-foundation"
  - id: 11
    slug: fs027-staff-screen
    depends: [10]
    base: wave/10-fs027-map-foundation
    branch_pattern: "wave/11-fs027-staff-screen"
    groups:
      - [T-76, T-77]
    merge: "T-76 (GameLoop/JournalRenderer staff panel/compact journal) and T-77 (MapRenderer/MapCommand viewport/compact) in parallel (no ownership overlap), both after Wave 10; per-task verify then merge"
    seam_ref: "T-75 MapRenderer.RenderStaffMap -> T-76 GameLoop production assertion (TTY panel before menu); T-77 viewport/compact consumes T-75 grid; PI-023"
    gate_ref: "docs/projectDocs/todo.md#wave-11--fs027-штабной-экран-staff-screen"
  - id: 12
    slug: fs027-docs
    depends: [11]
    base: wave/11-fs027-staff-screen
    branch_pattern: "wave/12-fs027-docs"
    groups:
      - [T-78]
    merge: "T-78 docs-maintainer after Wave 11; docs-only diff; no code changes"
    gate_ref: "docs/projectDocs/todo.md#wave-12--fs027-документация-docs"
```

## FS-027 — Pre-gate self-check (PI-036)

`architect` заполнил до передачи на gate; `verifier` проверяет наличие/полноту. **Результат r2:** self-check выполнен (B1–B5 закрыты в плане; код/ветка волны не запускались).

- [x] **База:** Wave 10 `base: master@c8f1b9e`; `git rev-parse c8f1b9e` = `c8f1b9e`. База Wave 11/12 — соответствующие ветки после merge; task-ветки — от ветки волны. В «База плана» добавлена r13-строка `master@c8f1b9e`; историческая база Wave 6 r5 помечена как историческая.
- [x] **Критерий вердикта (PI-024):** в сценариях Wave 10–12 есть пункт «известное нарушение `rules.md` на production-пути (включая скрытую истину на карте) — `failed`/`blocked` + эскалация/owning `T-*`, не `passed`». Detail B4 (hidden truth) — отдельная machine-checkable проверка.
- [x] **Pathspec (PI-025):** для «нет новых типов/проектов» указаны `git diff master@c8f1b9e...HEAD -- '*.cs'`, `-- '*.slnx' '*.csproj'` (Wave 10) и `git diff <wave-base>...HEAD -- '*.cs'` (Wave 11/12) с ожидаемым результатом; несфильтрованный diff не используется.
- [x] **Diff-base:** у docs-only `T-78` — `wave/12-fs027-docs...HEAD`; у `T-74` — `master@c8f1b9e...HEAD`; у `T-75` — `master@c8f1b9e...HEAD` (Wave 10); у `T-76`/`T-77` — `wave/10-fs027-map-foundation...HEAD` (точка ветвления Wave 11), а не весь волновой diff.
- [x] **Ownership:** каждый пункт «Что сделать» и каждый negative-list токен отображён в `Владеет файлами` либо в явной зависимости: layout/partial → `T-74` (`Scenario`/`ScenarioBundle`/`ContentLoader`/content/tests); grid/legend/detail B3/B4/unplaced → `T-75` (`MapRenderer`/`MapCommand`/fixtures); panel/journal → `T-76` (`GameLoop`/`JournalRenderer`); viewport/compact → `T-77` (`MapRenderer`/`MapCommand`/fixture); docs → `T-78` (`structure.md`/`readme.md`). Транзитивные call-sites: `MapRenderer` ctor/`MapCommand`/`GameLoop` потребители перечислены; `OrderBuilder`/persistence/engine явно «не трогать».
- [x] **Критерий покрытия (PI-037):** broad-строки «карта показывает только знание», «ни одна зона не теряется», «нет новых типов/проектов», «fallback на узком терминале» разложены в negative-list/grep/TTY-assertions/exact-set (layout key-set, glyph/legend set, 30-zone count, partial-unplaced, hidden-truth detail B4) либо в allowed-residual с owner; «Заметки» не закрывают остаток.
- [x] **TD (PI-039):** таблица `FS-027 — TD cross-check` выше полна (TD-001…TD-010, включая `TD-006`); `TD-001`/`TD-003` закрыты `T-72`/`T-73`, `TD-006`/`TD-008`/`TD-009` фактически устранены `T-64`/`T-65` на базе; открытые `TD-*` — вне production-пути UI-карты с причиной; блокирующего residual нет; канон-неоднозначностей нет (спека `ready_for_decomposition`, открытых вопросов нет).
- [x] **ID (PI-040):** `T-74`–`T-78` = max(mainline ∪ open plan-refs `T-67`,`T-68`–`T-71`) + 1; резервирование записано; в путях/командах нет draft-ID чужих волн (`T-68`/`T-69`/`T-70`/`T-71`), используются `fs027-*`/`fs027_*`.

## FS-027 — принятые трактовки и риски

- **Сетка — presentation-метаданные:** `extensions.staffMap` не читается движком/pathfinding/валидацией игровых данных; `Scenario.StaffMapLayout` — только для UI. Это соответствует `rules.md` (граф — источник истины) и `FS-027` §2.
- **Только знание:** карта/деталь для противника используют `PlayerKnowledge` (последняя доставленная запись, `confidence`, `EventMinute`/`DeliveryMinute`); скрытая истина (`Unit.Faction==Red`, strength) не выводится. Нарушение — `failed` по PI-024/§6.
- **Нет новых типов:** presentation-слой реализуется методами существующих типов; если implementer упрётся в объективную невозможность — эскалация `orchestrator`, а не новый тип. Это сохраняет ограничение раздела «Сохраняющиеся жёсткие ограничения».
- **Fallback:** сценарий без раскладки (`test_01`), частичная раскладка (`fs027_staff_map_partial`, `P4` unplaced) и узкий терминал используют `FS-005`/список `Не размещено на карте`; ошибки раскладки — warning в `ScenarioBundle.Warnings`, не падение. Все `zoneId` присутствуют в сетке/секторах/списке неразмещённых (B3).
- **Ввод клетки:** координатный ввод отсутствует (B5); выбор — по `zoneId`/названию (`B3`/`B4`/`Z30` — `zoneId`); приказы по-прежнему адресуются `zoneId` (`rules.md §5`).
- **Масштаб:** `fs027_staff_map_30` — 30 зон, 12×12, видовое окно 9×12; секторы + список неразмещённых гарантируют, что ни одна зона не исчезает.
- **Детерминизм:** рендер не использует случайность/`Guid`; порядок — `zoneId`/координаты; два прогона с одинаковым seed дают одинаковые строки панели (TTY-проверка).
- **Тесты:** новые тестовые классы не создаются; layout-тесты — в существующем `ContentLoaderTests`; UI-проверки — TTY fixtures (Console не подключён к `Kriegsspiel.Core.Tests`); `test_01.stdin`/`crossing_01.stdin` не меняются.
- **`FS-005`:** не переписывается; таблица/фильтры/поиск/страницы/сводка остаются полным видом и fallback; `FS-027` — следующий инкремент представления.

---

# FS-028 — Продвинутый ИИ-соперник (BL-2) — декомпозиция r2 (plan-fix v0.5, r15)

- **Статус:** decomposition r2 (plan-fix v0.5; готово к повторному gate; ветка волны не создана).
- **Спека:** `docs/gameDocs/featureSpecs/FS-028-advanced-ai-opponent.md` актуализируется `analyst` параллельно под v0.5. **Источник истины для этого plan-fix** — impact-list `docs/projectDocs/reports/handoffs/rules-auditor-enemy-hq-r1.md` §6–§7 (M1–M8, I-1…I-14, P-1…P-18). До повторного gate спека должна быть `ready_for_decomposition` и соответствовать v0.5; при расхождении — эскалация `analyst`, не домысливание.
- **Источник:** `docs/gameDocs/featureBacklog.md` `## BL-2 — продвинутый соперник` (BL-2 → FS-028).
- **База:** `master@6e9de5d` (merge v0.5; `git rev-parse 6e9de5d` = `6e9de5d`). Волны 13–14; ветки волн создаются только после `gate_passed`.
- **Канон:** `docs/gameDocs/rules.md` v0.5 (N-10): `§1 п.1/п.3` (`hqZoneBlue`/`hqZoneRed`, `courierPool.blue/red`), `§1 п.6` (детерминизм), `§2` (P-01; порядок штабов `player` → `enemy`), `§4` (пулы/плечи/видимость логистики), `§5` (принадлежность приказа стороне), `§6` (донесения в штаб своей стороны; изоляция знания и видимости), `§7` (не меняется). Волны реализуют v0.5; `rules.md`/`AGENTS.md` волнами не меняются.
- **Границы:** strict-схема сценария, per-side `hqZone_s`/пулы/сторона курьера/`T_leg`/доставка, миграция 5 существующих сценариев (`T-87`); модель знания/доктрины, изоляция знания и скрытие Red-логистики; persistence-схема расширяется (v3). Без новых типов/проектов, новых `intent`, новых механик, LLM/сети; legacy-alias `hqZone` и legacy-дефолт не поддерживаются.
- **ID-резервирование (PI-040):** `T-79`–`T-83` (AI/integration) + `T-87` (v0.5 foundation/migration); `T-67` — другие ветки, `T-68`–`T-71` (Wave 9/FS-012, не влита) не занимаются, `T-72`–`T-86` заняты/зарезервированы. `T-87` — следующий свободный после `T-86`; `T-88+` не резервируются. В путях/командах — только `fs028-*`/`fs028_*`, без draft-ID чужих волн.
- **TD cross-check (PI-039):** см. «FS-028 — TD cross-check (PI-039)» ниже. Блокирующего открытого `TD-*` на production-пути FS-028 нет; TD-кандидат из FS-028 закрывается owning `T-87`/`T-80`/`T-81`/`T-82`/`T-83`; миграция схемы/контента — `T-87`.

## Формат и правила работы (FS-028)

- Карточка: `ID`, `Волна`, `Покрывает`, `Владеет файлами`, `Зависимости`, `Что сделать`, `Как проверить`, `Готово, если`.
- File ownership: исполнитель меняет только файлы из `Владеет файлами`; внутри волны ownership не пересекается; параллельные `implementer` — только по launch-плану.
- Валидация/merge — строго по одной `T-XX`; `implementer` не мержит; `verifier` мержит после `verified`; batch запрещён. Ветки: `task/T-XX-<kebab-slug>` от ветки волны, `wave/<N>-<slug>` создаёт `architect` после `gate_passed`.
- Проверки: `dotnet build Kriegsspiel.slnx`, `dotnet test Kriegsspiel.slnx`; TTY — `script` + закоммиченный `.stdin`-fixture (PI-042). `AGENTS.md`/`rules.md`/`tech-debt.md` не меняются (волны реализуют v0.5).
- Новые типы (`class|record|struct|interface|enum`, включая nested/private/тестовые) и проекты не создаются; расширение существующих типов членами допустимо. Сторона пула/курьера — существующий `Faction` (`Blue`/`Red`), не новый enum. Если реализация объективно требует нового типа — эскалация `orchestrator`, не молчаливое расширение.
- `PlayerKnowledge` не переиспользуется/не перезаписывается для enemy; вражеское знание выводится из общего журнала `DeliveredReports` фильтром `SourceFaction`/`FromUnitId` на каждом CommandPhase. Пулы, `T_leg`/`T_leg_back` и доставка — по стороне; игроку не показываются Red-донесения и Red-логистика (курьеры/`CourierLost`/ETA/счётчики), журнал симуляции хранит обе стороны.

## Карта волн (FS-028)

| Волна | Задачи | Зависимости | Параллельные группы (launch-план) | Сценарий проверок волны (gate) | Заметки |
|---|---|---|---|---|---|
| Wave 13 — FS-028: v0.5 foundation (strict-схема, per-side HQ/пул, миграция контента) | `T-87` | нет | G1=`T-87` | Build/test; `ContentLoaderTests` (5 сценариев, M1/M4 strict-негативы); `DomainInvariantsTests`/`PersistenceTests` (M2/M3/M8 per-side); TTY 5 сценариев (baseline после миграции); pathspec; PI-024 | База `master@6e9de5d`; ветка `wave/13-fs028-v05-foundation`; схема/состояние/пулы/persistence/контент/тесты; без AI-доктрины. |
| Wave 14 — FS-028: знание, доктрина, интеграция и приёмка | `T-79`, `T-80`, `T-81`, `T-82`, `T-83` | Wave 13; `T-81` после `T-79`/`T-80`; `T-82` после `T-80`/`T-81`; `T-83` после `T-81`/`T-82` | G1=`T-79`,`T-80`; G2=`T-81`; G3=`T-82`; G4=`T-83` | Build/test; `EnemyDoctrineTests` C3/детерминизм; `ArbiterIntegrationTests`/`DomainInvariantsTests`/`FogOfWarTests` C1/C2/C5; TTY `fs028_ai_doctrine` ×2; C4/C6; отсутствие Red-донесений/логистики в экранах игрока; save/load (M8); pathspec; PI-024 | База — ветка Wave 13 после merge; ветка `wave/14-fs028-ai-integration-acceptance`; приёмка C1–C6 + M1–M8. |

## Сценарии проверок волн (FS-028, для verifier)

Общие правила:
- Проверки — на ветке волны после merge всех задач волны, до merge в `main`; per-task — в task-ветке до merge.
- `dotnet build Kriegsspiel.slnx` — 0 ошибок; `dotnet test Kriegsspiel.slnx` — все тесты зелёные. Нет `dotnet` — ограничение с доказательствами, не успех.
- «Дублировать `Как проверить` `T-XX`» = выполнить команды/шаги задачи и подтвердить утверждения.
- **PI-024:** известное неразрешённое нарушение `rules.md` на production-пути (включая показ enemy-донесений/скрытой истины игроку) — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`; «Заметки» task-отчёта не закрывают acceptance-остаток (PI-037).
- **Pathspec (PI-025):** для «нет новых типов/проектов» — `git diff <base>...<head> -- '*.cs'`/`'*.slnx'`/`'*.csproj'`, не несфильтрованный diff; LSP не заменяет pathspec (PI-027).
- **Ограничения:** FS-028 меняет `Content/scenarios/*.json` (только поля штабов/пулов; `T-87`) и `Kriegsspiel.Core/Persistence/**` (per-side схема v3; `T-87`/`T-83`); `Content/friction.json`, `Content/reports.json`, `AGENTS.md`, `docs/gameDocs/rules.md` не меняются. Единый `hqZone`/`courierPool{count,p_*}` (v0.4) и alias `hqZone` в контенте отсутствуют.

**Контрольные negative-list (PI-037; `<base>` — база соответствующей волны):**
- `git diff --unified=0 <base>...<head> -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` — пусто (новых объявлений типов нет; сторона — существующий `Faction`).
- `git diff --name-only <base>...<head> -- '*.slnx' '*.csproj'` — пусто (новых/изменённых проектов нет).
- `git diff --name-only <base>...<head> -- Content/friction.json Content/reports.json AGENTS.md docs/gameDocs/rules.md` — пусто.
- `git grep -n '"hqZone"' -- Content/scenarios` — пусто (alias v0.4 не принимается; M1/M4).
- `git grep -l '"hqZoneRed"' -- Content/scenarios/*.json` — все 5 сценариев содержат `hqZoneRed`; `git grep -L '"hqZoneRed"' -- Content/scenarios/*.json` — пусто.
- `git grep -l '"courierPool"' -- Content/scenarios/*.json` — все 5 содержат `courierPool.blue`/`courierPool.red`; `git grep -l '"blue"' -- Content/scenarios/*.json`/`"red"` — все 5.
- `git grep -n 'Faction Faction\|Faction Side' -- Kriegsspiel.Core/Domain/Courier.cs` — непусто (M3: у курьера есть сторона; основная проверка — тест).
- `git grep -nE 'GameState|Unit|Zone' -- Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs | grep -E 'EnemyDoctrineInput|public .*GameState|public .*Unit |public .*Zone '` — не расширяет вход скрытой истиной (основная проверка — `Input_DoesNotExposeHiddenTruthTypes`).
- `git grep -n 'CurrentVersion = 3' -- Kriegsspiel.Core/Persistence/PersistenceSchema.cs` — непусто (M8: схема v3; v2-сейвы отклоняются).

### Wave 13 — FS-028: v0.5 foundation (strict-схема, per-side HQ/пул, миграция контента)

- **База волны:** `master@6e9de5d`; ветка `wave/13-fs028-v05-foundation`; волновой дифф — `git diff master@6e9de5d..wave/13-fs028-v05-foundation`.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~PersistenceTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~TransmissionResolverTests|FullyQualifiedName~UnderstandingResolverTests|FullyQualifiedName~ReportTests|FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~EnemyDoctrineTests"`.
- **Проверки `T-87` (M1–M4, M7, M8; strict-схема + миграция):**
  - `ContentLoaderTests` утверждает (M1): все 5 сценариев (`crossing_01`, `test_01`, `fs027_staff_map_10x10`, `_30`, `_partial`) загружаются; у каждого непустые `HqZoneBlueId`/`HqZoneRedId` и оба пула (`K_blue`/`K_red`, вероятности в `[0,1]`).
  - M4 (strict-негативы, мутаторы JSON на каждом из 5 сценариев): удаление `hqZoneRed` ⇒ `ContentValidationException` с упоминанием `hqZoneRed`; удаление `courierPool.red` ⇒ ошибка с упоминанием Red-пула; замена `hqZoneBlue` на legacy `hqZone` ⇒ ошибка (alias не принят); `hqZoneRed` вне `V` ⇒ ошибка; `K_s < 1`, вероятность вне `[0,1]`, отсутствие `courierPool.blue`/`blue.*`/`red.*` ⇒ ошибка. `ApplyScenarioDefaults` (подстановка HQ из юнита `Type=HQ`) отсутствует: `hqZoneBlue` задаётся явно.
  - M2/M3 (`DomainInvariantsTests`/`TransmissionResolverTests`): `state.Couriers.Count(c => c.Faction == side) == K_s`; `Courier` имеет `Faction` (существующий enum); `TLeg`/`DeliverAt` для юнита стороны `s` — от `ownHQ(s)`, `TLegBack` донесения — до `ownHQ(s)` (min 5); при `N > K_s` депеш одной стороны — Query > Order, затем FIFO; отправка Red-приказа не меняет `sentMinute`/свободных Blue-курьеров и наоборот.
  - M8 (`PersistenceTests`): round-trip сохраняет `HqZoneBlueId`/`HqZoneRedId`, размеры/вероятности пулов сторон, `Courier.Faction`; `PersistenceSchema.CurrentVersion == 3`; сейв v0.4-схемы (`SchemaVersion == 2`) отклоняется с сообщением, называющим версию (без миграции).
  - **Миграция контента:** `git diff master@6e9de5d...HEAD -- Content/scenarios/crossing_01.json Content/scenarios/test_01.json Content/scenarios/fs027_staff_map_10x10.json Content/scenarios/fs027_staff_map_30.json Content/scenarios/fs027_staff_map_partial.json` — изменения только в полях `hqZone*`/`courierPool.*`; состав `units`/`objectives`/`zones`/`edges` и механика сценария не меняются; `extensions.staffMap` не трогается (`_10x10`/`_30`/`_partial`).
  - M7: два прогона каждого сценария с одинаковым seed детерминированы; порядок обработки штабов фиксирован `player` → `enemy` (Blue=0, Red=1), не зависит от порядка словарей.
  - TTY: существующие 5 `.stdin` (`crossing_01`, `test_01`, `fs027_map_grid`, `fs027_scale_narrow`, `fs027_unplaced`) по-прежнему проходят; изменения вывода (счётчики/логистика) зафиксированы в task-отчёте как новый baseline; `.stdin` не меняются.
  - `git diff master@6e9de5d...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; `git diff master@6e9de5d...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто.
- **Integration seam (PI-023):** `T-87` закрепляет шов `Scenario`→`GameStateFactory`→`CourierPool`/`Courier`/`Persistence` за одной задачей (без межзадачного seam); production-путь подтверждён `DomainInvariantsTests` (per-side пул/плечи) и TTY 5 сценариев.
- **Критерий:** общие команды успешны; M1–M4/M7/M8 подтверждены; 5 сценариев мигрированы (только поля штабов/пулов); `rules.md` v0.5 реализован; новых типов/проектов/конфиг-ключей (кроме per-side полей схемы) нет; `AGENTS.md`/`rules.md` не изменены; PI-024/PI-037/PI-042 соблюдены.

### Wave 14 — FS-028: знание, доктрина, интеграция и приёмка

- **База волны:** ветка Wave 13 после merge; ветка `wave/14-fs028-ai-integration-acceptance`; волновой дифф — от базы Wave 14.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests|FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests|FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~ReportTests|FullyQualifiedName~PersistenceTests"`.
- **Проверки `T-79` (C3/модель):**
  - `EnemyDoctrineTests` утверждает: `EnemyDoctrineInput` не содержит `GameState`/`Unit`/`Zone` (расширенный `Input_DoesNotExposeHiddenTruthTypes`); `Author` не меняет приказы при изменении скрытых Blue-позиций/strength без новых Red-донесений; доставка Red-наблюдения меняет набор `Order` (позитивный тест); зона без данных даёт `recon`, а не слепой `move`; на сценарии с двумя целями распределение не «все в одну точку» (≥2 target-зоны либо резерв/hold); эквивалентный действующий приказ не дублируется; failed/просроченный приказ переотправляется; два прогона одинакового seed дают идентичный набор приказов.
  - `git diff <wave-13-base>...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; `git diff <wave-13-base>...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто.
- **Проверки `T-80` (C1/C2/C5; канал/изоляция):**
  - `ArbiterIntegrationTests` утверждает: у `Courier` есть `Faction`, пул/курьеры обслуживают только свою сторону; `TLeg == max(5, PathPlanner.CourierLegMinutes(state, ownHQ(side), Z))` для Red и Blue-приказов (M2); при `N > K_s` одной стороны — Query > Order, затем FIFO по `createdMinute`; Red-приказ не меняет Blue-очередь/курьеров (M3).
  - `FogOfWarTests`/`DomainInvariantsTests` утверждают: доставка Red-донесения добавляет его в `DeliveredReports`, но `state.Knowledge` до/после идентично; доставка Blue-донесения по-прежнему обновляет `state.Knowledge`; Red-донесение сохраняет `SourceFaction == Red` и корректный `DeliveryMinute = EventMinute + TLegBack(→ hqZoneRed)` (M5).
  - `ArbiterIntegrationTests` утверждает: `RunRecon` обрабатывает Red recon-юнита и создаёт Red-донесение (SourceFaction Red), не пополняя `state.Knowledge`; `ResolveContact` не меняется (TD-005 вне production-пути).
- **Проверки `T-81` (production wiring/сценарий):**
  - TTY `fs028_ai_doctrine`: `timeout 120 script -qec "stty cols 140 rows 45; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" /tmp/opencode/fs028-t81.log < Kriegsspiel.Console/Fixtures/fs028_ai.stdin` — код 0, `Сценарий завершён.`; меню/панель/журнал открываются; два прогона дают идентичные строки после нормализации; сценарий задаёт `hqZoneBlue`+`hqZoneRed`+`courierPool.blue`+`courierPool.red` (strict v0.5).
  - `ContentLoaderTests` утверждает: `fs028_ai_doctrine` загружается, objectives только `HoldZone`, сумма весов 1.0, `Warnings` пуст, юниты Blue/Red, `EndMinute` кратен 30; негативные strict-тесты остаются в `T-87`.
  - `git diff <wave-13-base>...HEAD --name-only -- Content/scenarios/test_01.json Content/scenarios/crossing_01.json AGENTS.md docs/gameDocs/rules.md` — пусто (5 сценариев уже мигрированы в Wave 13); `GameLoop.AuthorEnemyOrders` заполняет `Observations` только Red-донесениями (проверка тестом/логом; `EnemyDoctrineInput` без `GameState`/`Unit`/`Zone`); `GameLoop` печатает игроку только Blue-донесения.
- **Проверки `T-82` (C5/C6 UI/логистика):**
  - TTY `fs028_ai_doctrine` с `fs028_ai.stdin`: `ОБСТАНОВКА`/`ЖУРНАЛ`/`КАРТА` не содержат текста/имён Red-донесений (`2-й батальон противника`, `разъезд противника`) и не считают их в сигналах; `ОБСТАНОВКА` показывает только `state.Knowledge`; `ЖУРНАЛ` не содержит report-derived записей Red (`ReportDelivered`/`QueryAnswered`/`ReportDue`/`ReportLost`/ETA/in-transit) и не считает их в счётчиках; Red-логистика (`CourierLost`/возврат/ETA/счётчики пула Red) скрыта, Blue-логистика видна.
  - Сторона order/courier-события определяется по `Order.ToUnitId`→`Unit.Faction`/`Courier.Faction` из `state`; если событие не позволяет определить сторону — эскалация `architect`, не «показывать как есть».
  - `git diff <t82-base>...HEAD -- '*.cs'` — нет новых типов; `GameLoop.cs`/`MapRenderer.cs`/`OrderBuilder.cs` не изменены в диффе `T-82` (дифф — от task-базы после merge `T-81`, а не от базы Wave 14).
- **Проверки `T-83` (C4/C6/acceptance, M8):**
  - `ReportTests` утверждает: для Red и Blue `Report.ArrivesAt == EventMinute + T_leg_back(→ ownHQ(side))` (min 5); `ReportLost` по `p_report_loss_s` стороны; Red-донесение доставляется с `SourceFaction == Red`; Red-донесение не сливается с Blue/не меняет confidence.
  - `PersistenceTests` утверждает: save/load сохраняет `DeliveredReports` обеих сторон, Red-донесения в общем журнале, но не добавляет enemy-знание в `state.Knowledge`; round-trip сохраняет `HqZoneBlueId`/`HqZoneRedId`, пулы сторон, `Courier.Faction`; продолжение после load даёт идентичные решения; сейв v0.4 (`SchemaVersion == 2`) отклоняется с сообщением.
  - TTY `fs028_acceptance.stdin`: `fs028_ai_doctrine` → `ОБСТАНОВКА` → `ЖУРНАЛ` → `КАРТА` → `ВРЕМЯ` ×2 → `СОХРАНИТЬ` → `ЗАГРУЗИТЬ` → `ВЫЙТИ`; код 0; два прогона с одинаковым seed дают идентичные `saves/*.json` после нормализации имени; экраны игрока не содержат Red-донесений/Red-логистики.
- **Integration seam (PI-023):** `T-87`→`T-79`/`T-80` (per-side состояние/пул → доктрина/изоляция), `T-79`→`T-81` (модель получает `Observations` из `DeliveredReports`), `T-80`→`T-81`/`T-82` (изоляция знания/логистики→UI), `T-81`→`T-82` (сценарий/fixture), `T-82`→`T-83` (TTY-приёмка) — каждый шов подтверждён TTY/тестом, а не только unit-тестом.
- **Критерий:** общие команды успешны; C1–C6 подтверждены; TTY ×2 детерминированы; M1–M8 подтверждены; новых типов/проектов/конфиг-ключей нет; `AGENTS.md`/`rules.md` не изменены; PI-024/PI-037/PI-042/PI-043 соблюдены.

## Карточки задач (FS-028)

### T-87 — v0.5 foundation: strict-схема сценария, per-side штаб/пул, persistence v3 и миграция контента
- **ID:** `T-87`
- **Волна:** Wave 13
- **Покрывает:** `rules.md` v0.5 `§1 п.1`/`п.3`/`п.6`, `§2` (P-01), `§4`, `§6`; impact-list §6 M1–M4/M7/M8, §7.3; FS-028 C1/C2 (модель per-side), C6 (детерминизм); FS-029 (мигрированный контент).
- **Владеет файлами:**
  - `Kriegsspiel.Core/Content/Scenario.cs`
  - `Kriegsspiel.Core/Content/ContentLoader.cs`
  - `Kriegsspiel.Core/Content/ScenarioBundle.cs`
  - `Kriegsspiel.Core/Domain/GameState.cs`
  - `Kriegsspiel.Core/Domain/Courier.cs`
  - `Kriegsspiel.Core/Arbitration/CourierPool.cs`
  - `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
  - `Kriegsspiel.Core/Persistence/GameStateDto.cs`
  - `Kriegsspiel.Core/Persistence/GameStateMapper.cs`
  - `Kriegsspiel.Core/Persistence/CourierDtos.cs`
  - `Kriegsspiel.Core/Persistence/PersistenceSchema.cs`
  - `Content/scenarios/crossing_01.json`
  - `Content/scenarios/test_01.json`
  - `Content/scenarios/fs027_staff_map_10x10.json`
  - `Content/scenarios/fs027_staff_map_30.json`
  - `Content/scenarios/fs027_staff_map_partial.json`
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - `Kriegsspiel.Core.Tests/PersistenceTests.cs`
  - `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
  - `Kriegsspiel.Core.Tests/TransmissionResolverTests.cs`
  - `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs`
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
  - `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
  - `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`
  - В перечисленных тестах — **только** механические v0.5-fixups (`HqZoneId`→`HqZoneBlueId`/`HqZoneRedId`, пулы/`Courier.Faction`, компиляция); семантические проверки AI/UI — в Wave 14 (`T-79`/`T-80`/`T-83`).
  - Не трогать `Kriegsspiel.Console/**`, `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Core/Arbitration/{Arbiter,EnemyDoctrine,ExecutionResolver,CombatResolver,ReconResolver,UnderstandingResolver}.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** нет (Wave 13 G1; до `T-79`–`T-83`).
- **Что сделать:**
  1. `Scenario`: заменить единый `HqZoneId` на `HqZoneBlueId`/`HqZoneRedId`; заменить единые `CourierCount`/`CourierLossProbability`/`ReportLossProbability` на per-side поля (Blue/Red) без нового типа; убрать legacy alias `hqZone`; отсутствие полей должно быть отличимо от `0` (nullable/присутствие в JSON).
  2. `ContentLoader`: нормализовать `hqZoneBlue`/`hqZoneRed` и `courierPool.blue/red.{count,courierLossProbability,reportLossProbability}`; удалить alias-нормализацию `courierPool.*`→root и `ApplyScenarioDefaults` (подстановка HQ из юнита `Type=HQ`); strict-валидация присутствия/диапазонов/принадлежности `V` с ошибкой, называющей поле (`hqZoneRed`, `courierPool.red`, ...). `hqZone` (v0.4) — ошибка, не дефолт.
  3. `GameState`/`ScenarioBundle`: два узла штабов + per-side конфигурация пулов (counts/probabilities) без новых типов; `GameStateFactory` создаёт `K_blue`/`K_red` курьеров с `Courier.Faction` (`Blue`/`Red`), не использует единый `HqZoneId`.
  4. `Courier`/`CourierPool`: `Faction` на курьере (существующий enum); очередь/активные/возврат/потери — по стороне; `T_leg`/`T_leg_back` от `ownHQ(side)`; вероятности потерь — per-side из `courierPool.<side>` (friction-дефолт — только если у `GameState` нет сценарной конфигурации, напр. unit-тесты); Query > Order и FIFO — внутри пула стороны; межсторонней конкуренции нет; порядок обработки `player` → `enemy` (Blue=0, Red=1). `IReportNarrator.ReportDeliveryResolver.ResolveLegBackMinutes` — до `ownHQ(side)` по `unit.Faction`.
  5. `Persistence`: DTO/mapper — `HqZoneBlueId`/`HqZoneRedId`, per-side pool config, `Courier.Faction`; `PersistenceSchema.CurrentVersion = 3`; загрузка v2-сейва отклоняется `NotSupportedException` с версией (без миграции/дефолта).
  6. Миграция 5 сценариев: добавить `hqZoneBlue` (прежний `hqZone`), `hqZoneRed`, `courierPool.blue` (прежние значения) и `courierPool.red`; значения `hqZoneRed`: `crossing_01`=`B4`, `test_01`=`OBJ` (единственный красный узел — цель, альтернативы нет), `fs027_staff_map_10x10`=`E09`, `fs027_staff_map_30`=`Z30`, `fs027_staff_map_partial`=`P4` (красный стартовый узел; при наличии выбора — нецелевой, tie-break `zoneId`; финальное значение и обоснование — в task-отчёте). Red-пул: `count`/`p_*` = значения Blue, если отчёт не обоснует иное. `units`/`objectives`/`zones`/`extensions.staffMap` не менять.
  7. `TestContent`/тесты: привести конструкторы `Scenario`/`GameState` к v0.5; добавить в `ContentLoaderTests` M1/M4 (все 5 сценариев + strict-негативы), в `DomainInvariantsTests`/`TransmissionResolverTests` M2/M3 (per-side `K_s`, `TLeg`/`TLegBack` от своего HQ, нет межсторонней конкуренции), в `PersistenceTests` M8 (round-trip per-side, v3, отказ v2); проверить неизменность состава `units`/`objectives`/`zones` каждого сценария относительно `master@6e9de5d`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~PersistenceTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~TransmissionResolverTests"`
  - `git grep -n '"hqZone"' -- Content/scenarios` — пусто; `git grep -L '"hqZoneRed"' -- Content/scenarios/*.json` — пусто; `git grep -L '"courierPool"' -- Content/scenarios/*.json` — пусто.
  - TTY: 5 существующих `.stdin` (`crossing_01`, `test_01`, `fs027_map_grid`, `fs027_scale_narrow`, `fs027_unplaced`) — код 0, `Сценарий завершён.`; изменения baseline зафиксированы в task-отчёте.
  - Утверждения: strict-негативы M4 дают `ContentValidationException` с именем поля; `state.Couriers` per side `K_s`; `TLeg`/`TLegBack` от `ownHQ(side)`; Red-приказ не влияет на Blue-пул; round-trip per-side; v2-сейв отклонён.
  - `git diff master@6e9de5d...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; `git diff master@6e9de5d...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто.
- **Готово, если:**
  - [ ] Все 5 сценариев загружаются; `hqZoneBlue`/`hqZoneRed` и оба пула обязательны; alias `hqZone` и legacy-дефолт отклоняются.
  - [ ] `GameState`/`Courier`/`CourierPool` — per-side; `T_leg`/`T_leg_back` от `ownHQ(side)`; межсторонней конкуренции нет; порядок `player`→`enemy`.
  - [ ] Persistence v3: round-trip per-side; старые v2-сейвы отклоняются с сообщением; схема расширена.
  - [ ] 5 сценариев мигрированы (только поля штабов/пулов; `units`/`objectives`/`zones`/`staffMap` без изменений); значения `hqZoneRed` обоснованы в отчёте.
  - [ ] M1–M4/M7/M8 покрыты существующими тест-классами; новых типов/проектов нет; build/test/TTY зелёные.
  - [ ] `AGENTS.md`/`rules.md`/`friction.json`/`reports.json` не изменены; PI-024/PI-037/PI-042 соблюдены.

### T-79 — Модель знания и детерминированная доктрина соперника
- **ID:** `T-79`
- **Волна:** Wave 14
- **Покрывает:** `FS-028` §1–§4, §6, C3/C6; `rules.md` v0.5 `§1 п.6, §2, §4, §5, §7`; BL-2; TD-007/TD-010 (ограничения, без изменения контракта).
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
  - `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** Wave 13 (`T-87`); Wave 14 G1 (параллельно с `T-80`, ownership не пересекается).
- **Что сделать:**
  1. Расширить существующие `EnemyObservation`/`EnemyUnitView` членами для собственного знания и текущего приказа: `SourceFaction`, `ReportKind`, `Age` (вычисляемая), `CurrentIntent`/`CurrentTargetZoneId`/`CurrentDeadline`/`CurrentOutcome`; сохранить `EnemyObservation.FromReport` и `EnemyUnitView.From(Unit, IGameRules)`; без новых типов.
  2. В `EnemyDoctrine.Author` строить картину только по `Observations` (валидировать `SourceFaction == input.Faction`): для каждой зоны — «известно/пусто/нет данных», уверенность, давность; статическая карта/цели — как сейчас; скрытую истину не читать.
  3. Заменить выбор одной primary-цели на детерминированную оценку распределения: для целевых зон `Σ W_v · ожидаемое_состояние` с учётом своих боеспособных юнитов и наблюдённого противника; резерв не бросать в неизвестную зону; для неизвестной/угрожаемой соседней зоны выбирать `recon`; tie-break — `(weight desc, zoneId, unitId)` без `System.Random`.
  4. Генерировать `Order` только при содержательном изменении плана: эквивалентный действующий приказ (intent+target+deadline/forbidden) не дублировать; при failed/просроченном/потерянном (по доступному знанию) — переотправлять; при дефиците курьеров **своего** пула (межсторонней конкуренции нет, `rules.md §4`) не отправлять косметические перестроения; порядок обхода — `unitId`, id — `enemy:<minute>:<unitId>` (TD-007).
  5. Генерировать только `move`/`hold`/`recon`; `targetZone` — существующий узел; `forbiddenZone` — сильнейшая наблюдённая угроза (не target/start); `deadline = min(minute + 2×TurnMinutes, EndMinute)`; `IsValidOrder` сохранить.
  6. Переписать/дополнить `EnemyDoctrineTests` (существующий класс): hidden-truth инвариант, позитивное Red-наблюдение, no-data→recon, распределение ≥2 target-зон/резерв, no-duplicate, reissue после failure, детерминизм, C3; сохранить `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests"`
  - `git diff <wave-13-base>...HEAD -- '*.cs'` — нет новых объявлений `class|record|struct|interface|enum`; `git diff <wave-13-base>...HEAD --name-only -- '*.slnx' '*.csproj'` — пусто.
  - Утверждения: изменение скрытых Blue-позиций без Red-донесений не меняет `Order`; Red-наблюдение меняет план; unknown→recon; нет дублей; failed→reissue; два одинаковых seed → идентичные приказы; id `enemy:<minute>:<unitId>`; дефицит **своего** пула не блокируется Blue-очередью.
- **Готово, если:**
  - [ ] `EnemyDoctrineInput` не содержит `GameState`/`Unit`/`Zone`; знание строится только по `Observations` своей стороны.
  - [ ] Модель различает «известно/пусто/нет данных», использует `confidence`/давность и `recon` при неопределённости.
  - [ ] Распределение юнитов не «все в одну точку»; резерв/переброска детерминированы.
  - [ ] Эквивалентные приказы не дублируются; failed/просроченные переотправляются.
  - [ ] Детерминизм и id `enemy:<minute>:<unitId>` подтверждены тестами.
  - [ ] Новых типов/проектов нет; `EnemyDoctrineTests` зелёные.

### T-80 — Изоляция знания по сторонам и донесения enemy
- **ID:** `T-80`
- **Волна:** Wave 14
- **Покрывает:** `FS-028` §1 (изоляция), C1/C2/C5 (модель), канал Red-донесений; `rules.md` v0.5 `§2, §4, §6, §7`; impact-list M2/M3/M5; TD-кандидат FS-028.
- **Владеет файлами:**
  - `Kriegsspiel.Core/Arbitration/Arbiter.cs`
  - `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
  - `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
  - `Kriegsspiel.Core.Tests/FogOfWarTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-87`; Wave 14 G1 (параллельно с `T-79`, ownership не пересекается).
- **Что сделать:**
  1. В `Arbiter.DeliverReport` всегда добавлять донесение в `state.DeliveredReports`/журнал (канон «штаб сохраняет все Report»), но `_knowledge.Apply(state.Knowledge, report)` вызывать только для `report.SourceFaction == Faction.Blue`; Red-донесение не меняет `PlayerKnowledge` и не считается знанием игрока.
  2. В `Arbiter.RunRecon` обрабатывать всех юнитов с `Strength > 0` (Blue и Red) в лексикографическом порядке `unit.Id`; Red recon создаёт донесение через существующий `ReconResolver` с `SourceFaction == Red` и `ArrivesAt` до `hqZoneRed` (механизм плеча — `T-87`); Blue-поведение не меняется.
  3. Не менять `ReconResolver.ResolveContact` (TD-005: не на production-пути; вне scope с причиной).
  4. Добавить в существующие тестовые классы: `ArbiterIntegrationTests` — C1/C2/M2/M3 (`hqZoneBlue`/`hqZoneRed` обязательны; `Courier.Faction`; `Couriers.Count(c => c.Faction == side) == K_s`; `TLeg`/`DeliverAt` enemy-приказа от `hqZoneRed`, Blue — от `hqZoneBlue`; Query>Order/FIFO внутри стороны; Red-приказ не меняет Blue-пул); `FogOfWarTests`/`DomainInvariantsTests` — Red-донесение в `DeliveredReports`, но `state.Knowledge` идентично; Blue-донесение по-прежнему обновляет знание; Red recon создаёт Red-донесение.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests"`
  - `git grep -n '"hqZone"' -- Content/scenarios` — пусто; `git grep -n 'Faction Faction\|Faction Side' -- Kriegsspiel.Core/Domain/Courier.cs` — непусто.
  - Утверждения: Red-донесение доставлено с `SourceFaction == Red` и не меняет `state.Knowledge`; Blue-донесение меняет; `RunRecon` создаёт Red-донесение; `TLeg` Red-приказа от `hqZoneRed`, не от Blue; пул/курьеры per-side; межсторонней конкуренции нет.
- **Готово, если:**
  - [ ] Red-донесения остаются в общем журнале, но не пополняют `state.Knowledge`.
  - [ ] Blue-знание и существующие экраны не регрессируют.
  - [ ] Red recon генерирует донесения через штатный пайплайн и доставляет в `hqZoneRed`.
  - [ ] C1/C2/M2/M3 проверки (per-side пул/сторона курьера/TLeg/FIFO) добавлены в существующие классы.
  - [ ] `ResolveContact`/TD-005 не расширены; новых типов/проектов нет; build/test зелёные.

### T-81 — Production-wiring доктрины, приёмочный сценарий и TTY-fixture
- **ID:** `T-81`
- **Волна:** Wave 14
- **Покрывает:** `FS-028` §1–§3 (production), C3/C6, «Сценарии использования» 1–5; `rules.md` v0.5 `§1 п.1/п.6, §2, §4, §6`; impact-list M1/M2/M5/M7; PI-023/PI-042/PI-043.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Startup/GameLoop.cs`
  - `Content/scenarios/fs028_ai_doctrine.json` (новый)
  - `Kriegsspiel.Console/Fixtures/fs028_ai.stdin` (новый)
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-79`, `T-80`, `T-87`; Wave 14 G2.
- **Что сделать:**
  1. В `GameLoop.AuthorEnemyOrders` заполнить `Observations` из `_state.DeliveredReports.Where(r => r.SourceFaction == Faction.Red)` через `EnemyObservation.FromReport`; заполнить текущие приказы Red-юнитов из `_state.EffectiveOrders`/`_state.Orders` (только own state); `Units`/`Zones`/`Objectives` — как сейчас; без `GameState`/`Unit`/`Zone` в `EnemyDoctrineInput`; порядок — `unitId`.
  2. В `GameLoop.Advance` печатать игроку только `result.NewReports.Where(r => r.SourceFaction == Faction.Blue)`; Red-донесения остаются в состоянии/журнале для модели, но не показываются как донесения игрока (C5).
  3. Создать `Content/scenarios/fs028_ai_doctrine.json` в strict-схеме v0.5: 6–8 зон, связный симметричный граф, обязательные `hqZoneBlue`/`hqZoneRed` (разные узлы; синие/красные штабы логистически правдоподобны), `courierPool.blue`/`courierPool.red` (`count`/`courierLossProbability`/`reportLossProbability`), 2 `HoldZone`-цели (веса в сумме 1.0), Blue пехота/разведка/артиллерия, Red пехота/разведка, `seed`, `startMinute`, `endMinute` кратен 30; сценарий должен допускать видимое перераспределение/резерв и `recon` при неопределённости; без новых механик/полей и без `type=HQ` юнитов.
  4. Создать `fs028_ai.stdin`: `ОБСТАНОВКА` → `КАРТА` → `ЖУРНАЛ` → `ВРЕМЯ` ×2 → `ВЫЙТИ`; зафиксировать точную последовательность в handoff.
  5. Дополнить `ContentLoaderTests` (существующий класс): сценарий загружается, `Objectives` только `HoldZone`, вес 1.0, `Warnings` пуст, Blue/Red юниты, `EndMinute % 30 == 0`.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`
  - TTY: `timeout 120 script -qec "stty cols 140 rows 45; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" /tmp/opencode/fs028-t81.log < Kriegsspiel.Console/Fixtures/fs028_ai.stdin` — код 0, `Сценарий завершён.`; два прогона — идентичные строки после нормализации.
  - `git diff <wave-13-base>...HEAD --name-only -- Content/scenarios/test_01.json Content/scenarios/crossing_01.json AGENTS.md docs/gameDocs/rules.md` — пусто (5 сценариев мигрированы в Wave 13, `T-81` их не меняет).
  - `git grep -n '"hqZone"' -- Content/scenarios/fs028_ai_doctrine.json` — пусто; `git grep -n '"hqZoneRed"\|"courierPool"' -- Content/scenarios/fs028_ai_doctrine.json` — непусто.
- **Готово, если:**
  - [ ] `GameLoop` передаёт Red-наблюдения и own-приказы в доктрину; скрытая истина во вход не попадает.
  - [ ] Игроку печатаются только Blue-донесения; Red остаются в общем журнале; Red-логистика не печатается.
  - [ ] Приёмочный сценарий валиден в strict v0.5 (`hqZoneBlue`/`hqZoneRed`/оба пула) и покрыт `ContentLoaderTests`.
  - [ ] `fs028_ai.stdin` закоммичен; TTY ×2 детерминирован; код 0.
  - [ ] `test_01`/`crossing_01` не изменены этим task-ом (мигрированы в `T-87`); новых типов/проектов нет; build/test зелёные.

### T-82 — Фильтрация enemy-донесений в экранах игрока
- **ID:** `T-82`
- **Волна:** Wave 14
- **Покрывает:** `FS-028` C5/C6 (UI/логистика), §1 (изоляция знания/видимости), PI-024; `rules.md` v0.5 `§2, §4, §6`; impact-list M6.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Commands/ReportRenderer.cs`
  - `Kriegsspiel.Console/Commands/JournalRenderer.cs`
  - `Kriegsspiel.Console/Commands/SituationCommand.cs`
  - Не трогать `GameLoop.cs`, `MapRenderer.cs`, `MapCommand.cs`, `OrderBuilder.cs`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`; не создавать новые типы/проекты.
- **Зависимости:** `T-80` (изоляция знания), `T-81` (сценарий/fixture); Wave 14 G3.
- **Что сделать:**
  1. `ReportRenderer.Render` отображать только `state.DeliveredReports.Where(r => r.SourceFaction == Faction.Blue)`; перегрузка `RenderReports` не печатает Red-текст/факты/ID, если ей передан нефильтрованный набор (фильтр на входе или в вызове).
  2. `JournalRenderer` исключать report-derived записи Red: `ReportDelivered`/`QueryAnswered`/`ReportDue`/`ReportLost`/`InTransitReports` ETA и связанные с ними тексты; не печатать Red-донесения и не учитывать их в счётчиках. Order/courier события фильтровать по стороне: Red-логистика (`OrderIssued`/`OrderDelivered`/`OrderLost`/`CourierLost`/`CourierReturned`/ETA/счётчики пула Red) игроку не показывается; Blue-логистика остаётся. Сторона события определяется по `Order.ToUnitId`→`Unit.Faction`/`Courier.Faction` из `state`; если определить нельзя — эскалация `architect`, не показывать «как есть».
  3. `SituationCommand.RenderSignals` считать `Impossible`/`QueryAnswer`/`Silence` только по Blue-донесениям; `RenderKnowledge` продолжает читать `state.Knowledge` (уже отфильтровано `T-80`); счётчики курьеров/логистики — только Blue-пул.
  4. Проверить, что `MapRenderer` не печатает текст Red-донесений/Red-логистику и не читает `state.DeliveredReports`; изменений в нём не требуется; при обнаружении утечки — эскалация `architect`, не правка чужого файла.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - TTY `fs028_ai_doctrine` с `fs028_ai.stdin`: лог `ОБСТАНОВКА`/`ЖУРНАЛ`/`КАРТА` не содержит `2-й батальон противника`, `разъезд противника`, Red-текстов/ID донесений, Red-`CourierLost`/ETA/событий пула Red; Blue-логистика видна; `ОБСТАНОВКА` показывает только знание игрока; счётчики сигналов/курьеров не включают Red.
  - `git diff <t82-base>...HEAD -- '*.cs'` — нет новых типов; `GameLoop.cs`/`MapRenderer.cs`/`OrderBuilder.cs` не изменены в диффе `T-82`.
- **Готово, если:**
  - [ ] `ОБСТАНОВКА`/`ЖУРНАЛ`/`КАРТА` не содержат текста/имён/ID Red-донесений и Red-логистики.
  - [ ] Сигналы/счётчики учитывают только Blue-донесения/Blue-пул.
  - [ ] `state.Knowledge` остаётся единственным источником карты/обстановки.
  - [ ] `GameLoop`/`MapRenderer`/`OrderBuilder` не менялись; новых типов/проектов нет; build/test зелёные.

### T-83 — Приёмка C4/C6, сохраняемость и TTY-детерминизм
- **ID:** `T-83`
- **Волна:** Wave 14
- **Покрывает:** `FS-028` C4/C6, §6, «Сценарии использования» 5; `rules.md` v0.5 `§1 п.1/п.6, §4, §6`; impact-list M5/M7/M8; PI-042/PI-043/PI-044.
- **Владеет файлами:**
  - `Kriegsspiel.Core.Tests/ReportTests.cs`
  - `Kriegsspiel.Core.Tests/PersistenceTests.cs`
  - `Kriegsspiel.Core/Persistence/**` (только при выявленном несоответствии M8; ожидается без изменений после `T-87`)
  - `Kriegsspiel.Console/Fixtures/fs028_acceptance.stdin` (новый)
  - Не трогать другие файлы; не создавать новые типы/проекты.
- **Зависимости:** `T-81`, `T-82`; Wave 14 G4.
- **Что сделать:**
  1. Дополнить `ReportTests` (существующий класс): для Red и Blue `ArrivesAt == EventMinute + T_leg_back(→ ownHQ(side))` (min 5); Red-донесение сохраняет `SourceFaction == Red` и доставляется в `hqZoneRed`; `p_report_loss_s` — по `courierPool.blue/red` стороны; Red-донесение не сливается с Blue/не меняет confidence.
  2. Дополнить `PersistenceTests` (существующий класс): round-trip сохраняет Red-донесения в `DeliveredReports` и не добавляет enemy-знание в `state.Knowledge`; сохраняет `HqZoneBlueId`/`HqZoneRedId`, per-side pool config и `Courier.Faction`; продолжение после load даёт идентичные решения; сейв v0.4 (`SchemaVersion == 2`) отклоняется с сообщением, называющим версию (без миграции).
  3. Создать `fs028_acceptance.stdin`: `fs028_ai_doctrine` → `ОБСТАНОВКА` → `ЖУРНАЛ` → `КАРТА` → `ВРЕМЯ` ×2 → `СОХРАНИТЬ` → `ЗАГРУЗИТЬ` → `ВЫЙТИ`; зафиксировать последовательность в handoff.
  4. TTY ×2 с одинаковым seed: нормализованные логи идентичны; `saves/*.json` идентичны после нормализации имени; экраны игрока не содержат Red-донесений/Red-логистики.
  5. Проверить `git merge-base --is-ancestor` для task-report (PI-043) и пересборку merge при сдвиге `master` (PI-044) — отразить в handoff/отчёте, не менять код.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ReportTests|FullyQualifiedName~PersistenceTests"`
  - TTY ×2: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" /tmp/opencode/fs028-accept-1.log < Kriegsspiel.Console/Fixtures/fs028_acceptance.stdin` (и `/tmp/opencode/fs028-accept-2.log`); код 0; `git diff --no-index` по нормализованным логам/сейвам пуст; Red-текст/логистика отсутствуют.
  - `git diff master@6e9de5d...HEAD --name-only -- AGENTS.md docs/gameDocs/rules.md Content/friction.json Content/reports.json` — пусто.
- **Готово, если:**
  - [ ] C4-формула доставки подтверждена для обеих сторон; Red-донесение имеет `SourceFaction == Red` и доставляется в `hqZoneRed`.
  - [ ] M8: round-trip per-side (два HQ, пулы, сторона курьера); v2-сейв отклоняется; схема v3.
  - [ ] Save/load не добавляет enemy-знание в `state.Knowledge`; продолжение детерминировано.
  - [ ] TTY ×2 детерминирован; `fs028_acceptance.stdin` закоммичен; экраны игрока без Red-донесений/логистики.
  - [ ] Новых типов/проектов нет; build/test зелёные.

## FS-028 — TD cross-check (PI-039)

Проверено по `docs/projectDocs/tech-debt.md` @ `master@6e9de5d` (TD-001…TD-010) и фактическому дереву (v0.5). Статусы `tech-debt.md` не переписываются (вне ownership плана); блокирующего открытого `TD-*` на production-пути FS-028 нет.

| TD | Фактическое состояние на `6e9de5d` | Влияние на FS-028 | Решение / owning |
|---|---|---|---|
| `TD-001` (non-zone `PreserveStrength`) | Закрыт `T-73` (Wave 8); `tech-debt.md` всё ещё `open` — наблюдение | Нет: FS-028 читает `Objective` только как цель `HoldZone`/`Zone` | Вне scope; отдельная docs-синхронизация, не блокер. |
| `TD-002` (`MetricCalculator.Failures` semantics) | `open`; FS-028 не меняет `MetricCalculator`/AAR | Нет | Вне scope. |
| `TD-003` (extended scaffolding/`VictoryThreshold`) | Закрыт `T-72` (Wave 8); `tech-debt.md` всё ещё `open` — наблюдение | Нет | Вне scope. |
| `TD-004` (`Order.AmbiguityScore` `init`-only) | `open`; FS-028 не мутирует `Order.AmbiguityScore` | Нет | Вне scope; AI использует только intent/target/deadline/outcome. |
| `TD-005` (`ReconResolver.ResolveContact` dedup) | `open`; `ResolveContact` не вызывается production-путём (`Arbiter.RunRecon` использует `ResolveRecon`) | Нет; FS-028 не добавляет Contact-путь | Вне scope с причиной; `ResolveContact` не менять (`T-80`). |
| `TD-006` (AI-scaffolding/legacy `Report.Create`) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет: FS-028 не использует LLM/legacy AI | Вне scope; не тянуть legacy. |
| `TD-007` (случайные `Guid`-defaults) | `open`; production-пути переопределяют id | Да, ограничение: id enemy-приказов `enemy:<minute>:<unitId>` сохраняются | `T-79`/`T-81` проверяют детерминизм id; сам TD не закрывается (вне scope). |
| `TD-008` (мёртвый `Llm`-scaffolding) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет | Вне scope. |
| `TD-009` (extended DTO) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет: persistence расширяется **не** extended-полями, а per-side HQ/пулами по M8 (схема v3) | `T-87` (схема/round-trip), `T-83` (приёмка M8); `TD-009` не переоткрывается. |
| `TD-010` (RNG-контракт `System.Random` vs seed-PRNG) | `open`; FS-028 опирается на существующий единый seed/`DeterministicRandomSource` | Да, риск: новый AI-путь не должен потреблять RNG иначе | `T-79` не использует RNG для порядка/плана (детерминированный tie-break); `T-81`/`T-83` проверяют детерминизм; TD-010 не расширяется. |
| **TD-кандидат FS-028** (общий `DeliveredReports`/`PlayerKnowledge`/логистика без фильтра стороны; `Arbiter.cs:346-356`, `GameLoop.cs:143-144`, `SituationCommand`/`JournalRenderer`/`ReportRenderer`) | **Не TD-*; закрывается в этой декомпозиции** | Да, production-путь | `T-87` (per-side состояние/пул/схема), `T-80` (модель/канал), `T-81` (GameLoop), `T-82` (экраны/логистика), `T-83` (C5/M8 TTY). Отдельный `TD-*` не создаётся; при неполном закрытии — эскалация `architect` и `TD-*` по `tech-debt-intake`. |
| **Миграция v0.4→v0.5** (5 сценариев, сейвы v2) | Не TD-*; следствие strict-схемы (решение (b)) | Да, build/test падают без миграции | `T-87` (контент/схема/persistence v3); старые сейвы отклоняются с сообщением. |

**Итог PI-039:** блокирующего residual нет; TD-кандидат имеет owning `T-87`/`T-80`/`T-81`/`T-82`/`T-83`; открытые TD-002/004/005/007/010 — вне scope с причиной, TD-007/TD-010 покрыты проверками детерминизма FS-028; миграция v0.4→v0.5 закрывается `T-87`.

## FS-028 — принятые трактовки и риски

- **Per-side штаб/пул (v0.5, N-10):** у каждой стороны обязательный `hqZone_s` и свой пул `K_s`; `T_leg`/`T_leg_back` — от/до штаба стороны; донесения — в штаб своей стороны; межсторонней конкуренции нет. Legacy v0.4 (единый `hqZone`/пул, alias) не поддерживается; старые сценарии мигрируются `T-87`.
- **Знание стороны:** `DeliveredReports` — общий журнал симуляции; `state.Knowledge` — только знание игрока (Blue); enemy-знание строится контроллером из Red-донесений. `rules.md §6` (раздельное знание) не ослабляется.
- **UI/логистика:** экраны игрока не показывают Red-донесения и Red-логистику (курьеры/`CourierLost`/ETA/счётчики) и не считают их; Blue-логистика остаётся. Сторона события — по `Order.ToUnitId`→`Unit.Faction`/`Courier.Faction`.
- **Нет новых типов:** расширяются существующие `Scenario`/`GameState`/`Courier`/`CourierPool`/`EnemyDoctrine`; сторона — существующий `Faction`; новый тип/проект — только через эскалацию.
- **Схема/persistence:** strict v0.5 без defaults/alias; persistence-схема расширяется до v3 (два HQ, пулы сторон, сторона курьера); v2-сейвы отклоняются с сообщением (без миграции). Продуктовый импорт старых сейвов — отдельный запрос, не блокер gate.
- **Детерминизм:** план/порядок — `unitId`/`zoneId`; обработка штабов `player`→`enemy`; RNG не влияет на порядок; id `enemy:<minute>:<unitId>`.
- **Риск «подсмотреть истину»:** инвариант `EnemyDoctrineInput` без `GameState`/`Unit`/`Zone` и hidden-truth тест обязательны; нарушение — `failed` по PI-024.
- **Курьеры:** пул per-side; AI не дублирует приказы и не отправляет косметику; Query>Order/FIFO — внутри пула стороны.
- **Производительность:** оценка ограниченная (без экспоненциального поиска/MCTS); сценарий приёмки 6–8 зон; мигрированные `test_01`/`crossing_01` не перегружаются.
- **Миграция контента:** `T-87` меняет только поля штабов/пулов 5 сценариев; `units`/`objectives`/`zones`/`staffMap` и механика не меняются (проверяется тестом на состав).
- **Процесс:** PI-036 self-check, PI-037 negative-list, PI-038 ownership, PI-039 TD, PI-040 ID, PI-042 TTY, PI-043 report, PI-044 rebuild, PI-045 handoff, PI-046 adoption — см. общий self-check ниже.

## Launch-план FS-028 (машиночитаемая часть для orchestrator)

```yaml
base: master@6e9de5d
plan_revision: r15
plan_branch: arch/fs028-029-v05-fix-r1
plan_worktree: /tmp/opencode/ks-arch-fs028-029-v05-fix-r1
feature: FS-028
wave_branch_pattern: "wave/<N>-<slug>"
task_branch_pattern: "task/T-XX-<kebab-slug>"
merge_policy: per-task-after-verified (no batch)
id_reservations:
  occupied:
    "T-67": "other branches"
    "T-68..T-71": "Wave 9 (FS-012), unmarged"
    "T-72..T-86": "Waves 8/10-12 merged or reserved (FS-028/FS-029)"
  reserved_for_fs028: [T-79, T-80, T-81, T-82, T-83, T-87]
  reserved_for_fs029: [T-84, T-85, T-86]
constraints:
  new_projects: forbidden
  new_types: forbidden
  new_mvp_namespaces: forbidden
  dual_engine: forbidden
  legacy_fallback: forbidden
  tech_debt: none
  rules_md: "v0.5 merged at 6e9de5d; waves do not change rules.md"
  agents_md: unchanged
  content_friction_reports: unchanged
  content_scenarios: "migrated to v0.5 by T-87 (HQ/pool fields only); new fs028 scenario created in v0.5"
  content_test_01_crossing_01: "migrated to v0.5 in Wave 13 (T-87); Wave 14 does not change them"
  persistence_schema: "extends to v3 (T-87); old v2 saves rejected with message"
  order_builder: unchanged
waves:
  - id: 13
    feature: FS-028
    slug: fs028-v05-foundation
    base: master@6e9de5d
    branch_pattern: "wave/13-fs028-v05-foundation"
    groups:
      - [T-87]
    merge: "T-87 only: strict scenario schema/loader, per-side GameState/Courier/CourierPool, persistence v3, migration of all 5 scenarios and mechanical test fixups; per-task verify then merge"
    seam_ref: "T-87 Scenario/GameStateFactory/CourierPool/IReportNarrator/Persistence -> T-79/T-80/T-81/T-82/T-83; production assertions: DomainInvariantsTests per-side pool/legs + TTY 5 scenarios; PI-023/PI-042"
    gate_ref: "docs/projectDocs/todo.md#wave-13--fs-028-v05-foundation-strict-схема-per-side-hqпул-миграция-контента"
  - id: 14
    feature: FS-028
    slug: fs028-ai-integration-acceptance
    depends: [13]
    base: wave/13-fs028-v05-foundation
    branch_pattern: "wave/14-fs028-ai-integration-acceptance"
    groups:
      - [T-79, T-80]
      - [T-81]
      - [T-82]
      - [T-83]
    merge: "T-79/T-80 in parallel first (knowledge/doctrine + isolation); T-81 production wiring + acceptance scenario/fixture after both; T-82 console/report/logistics filtering after T-80/T-81; T-83 acceptance C4/C6/M8/TTY last; per-task verify then merge; no batch"
    seam_ref: "T-87 per-side state -> T-79/T-80; T-79/T-81 model->production observations; T-80/T-81/T-82 knowledge/logistics isolation->player screens; T-81/T-82 scenario->TTY; T-83 full-run C4/C6/M8; PI-023/PI-042/PI-043"
    gate_ref: "docs/projectDocs/todo.md#wave-14--fs-028-знание-доктрина-интеграция-и-приёмка"
```

---

# FS-029 — Штабная карта: читаемость и качество отрисовки (BL-3) — декомпозиция r2 (plan-fix v0.5, r15)

- **Статус:** decomposition r2 (plan-fix v0.5; готово к повторному gate; ветка волны не создана).
- **Спека:** `docs/gameDocs/featureSpecs/FS-029-staff-map-rendering.md` — `ready_for_decomposition`, machine-checkable M1–M9, PI-042; актуализируется под v0.5 при необходимости (UI-слой канон не меняет).
- **Источник:** `docs/gameDocs/featureBacklog.md` `## BL-3 — улучшение карты` (BL-3 → FS-029).
- **База:** `master@6e9de5d`; волны 15–16; ветки волн создаются только после `gate_passed`. Приёмочный контент `Content/scenarios/fs027_staff_map_*.json` мигрирован в v0.5 задачей `T-87` (Wave 13) и далее read-only; FS-029 его не меняет.
- **Канон:** `docs/gameDocs/rules.md` v0.5 `§1` (детерминизм/представление), `§2` (граф), `§6` (знание из донесений; карта — представление `state.Knowledge`), `§4`/`§6` (Red-логистика/донесения не показываются; фильтр — FS-028). Правки `rules.md`/`AGENTS.md` не предусмотрены.
- **Границы:** только слой представления (`MapRenderer`/`MapCommand`, Console fixtures); без изменения симуляции, знания, приказов, сохранения, контента, `FS-005` топологического вида. Изоляция знания/логистики по стороне — scope FS-028 (`T-80`/`T-82`), FS-029 её не дублирует; миграция контента — `T-87` (до Wave 15).
- **ID-резервирование (PI-040):** `T-84`–`T-86` — FS-029 (после `T-79`–`T-83`/`T-87` FS-028); `T-68`–`T-71` (Wave 9) не занимаются; `T-87` зарезервирован за FS-028; `T-88+` не резервируются. В путях/командах — только `fs029-*`/`fs029_*`/`fs027_*` (существующий контент), без draft-ID чужих волн.
- **TD cross-check (PI-039):** см. «FS-029 — TD cross-check (PI-039)» ниже. Блокирующего открытого `TD-*` на UI-пути FS-029 нет; TD-кандидат «общий `DeliveredReports`/`PlayerKnowledge` без фильтра» — scope FS-028, не дублируется.

## Формат и правила работы (FS-029)

- Карточка: `ID`, `Волна`, `Покрывает`, `Владеет файлами`, `Зависимости`, `Что сделать`, `Как проверить`, `Готово, если`.
- File ownership: исполнитель меняет только файлы из `Владеет файлами`; внутри волны ownership не пересекается; параллельные `implementer` — только по launch-плану.
- Валидация/merge — строго по одной `T-XX`; `implementer` не мержит; `verifier` мержит после `verified`; batch запрещён. Ветки: `task/T-XX-<kebab-slug>` от ветки волны, `wave/<N>-<slug>` создаёт `architect` после `gate_passed`.
- Проверки: `dotnet build Kriegsspiel.slnx`, `dotnet test Kriegsspiel.slnx`; TTY — `script` + закоммиченный `.stdin`-fixture (PI-042). `AGENTS.md`/`rules.md`/`tech-debt.md` не меняются.
- Unit-тесты рендера не обязательны: Console вне `Kriegsspiel.Core.Tests`; новые тест-проекты запрещены; приёмка — TTY first-class (PI-042) + `ContentLoaderTests` для контента.
- Смысл не кодируется только цветом; цвет — избыточный акцент; при `NO_COLOR`/non-TTY информативность сохраняется.

## Карта волн (FS-029)

| Волна | Задачи | Зависимости | Параллельные группы (launch-план) | Сценарий проверок волны (gate) | Заметки |
|---|---|---|---|---|---|
| Wave 15 — FS-029: контракт глифов и геометрия | `T-84` | Wave 14; `T-84` без intra-wave зависимостей | G1=`T-84` | Build/test; `ContentLoaderTests` (`_10x10`); TTY `_10x10` M1–M4/M6; pathspec; PI-024 | База — ветка Wave 14 после merge; ветка `wave/15-fs029-render-foundation`; контент уже v0.5 (`T-87`), TTY-baseline после миграции; 10×10 одним блоком, без `Сектор`; ширина ≤45. |
| Wave 16 — FS-029: семантика знания, цвет и TTY-приёмка | `T-85`, `T-86` | Wave 15; `T-86` после `T-85` | G1=`T-85`; G2=`T-86` | Build/test; TTY `_10x10` M1–M9; `NO_COLOR` M7; `_30`/`_partial` M8/M9; детерминизм ×2; pathspec; PI-024 | База — ветка Wave 15 после merge; ветка `wave/16-fs029-readability-acceptance`; TTY fixtures 30/partial; FS-027 fallback/compact не деградируют; baseline учитывает per-side логистику v0.5. |

## Сценарии проверок волн (FS-029, для verifier)

Общие правила:
- Проверки — на ветке волны после merge всех задач волны, до merge в `main`; per-task — в task-ветке до merge.
- `dotnet build Kriegsspiel.slnx` — 0 ошибок; `dotnet test Kriegsspiel.slnx` — все тесты зелёные. Нет `dotnet` — ограничение с доказательствами, не успех.
- «Дублировать `Как проверить` `T-XX`» = выполнить команды/шаги задачи и подтвердить утверждения.
- **PI-024:** известное неразрешённое нарушение `rules.md` на production-пути (включая показ скрытой истины/Red-донесений на карте) — `failed`/`blocked` с эскалацией `architect`/owning `T-*`, не `passed`; «Заметки» не закрывают acceptance-остаток (PI-037).
- **Pathspec (PI-025):** для «нет новых типов/проектов» — `git diff <base>...<head> -- '*.cs'`/`'*.slnx'`/`'*.csproj'`; LSP не заменяет pathspec (PI-027).
- **Ограничения:** FS-029 не меняет `Content/scenarios/**` (уже мигрированы в v0.5 `T-87`), `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Core/**` (кроме тестов контента в `T-84`), `Kriegsspiel.Core/Persistence/**`, `Kriegsspiel.Console/Startup/**`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`.

**Контрольные negative-list (PI-037; `<base>` — база соответствующей волны):**
- `git diff --unified=0 <base>...<head> -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` — пусто.
- `git diff --name-only <base>...<head> -- '*.slnx' '*.csproj'` — пусто.
- `git diff --name-only <base>...<head> -- Content/scenarios/** Content/friction.json Content/reports.json Kriegsspiel.Core/Persistence/** Kriegsspiel.Console/Startup/** Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` — пусто.
- `git grep -nE 'U\+2302|⌂|×|·' -- Kriegsspiel.Console/Commands/MapRenderer.cs` — пусто в глифах/легенде (Cyrillic-текст и `×` в имени сценария не считать глифом; M3 scope — см. «Принятые трактовки»).
- `git grep -nE 'StaffMapLayout|state.Knowledge' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders` — пусто (раскладка/знание не читаются движком).

### Wave 15 — FS-029: контракт глифов и геометрия

- **База волны:** ветка Wave 14 после merge (`wave/14-fs028-ai-integration-acceptance` @ post-merge); ветка `wave/15-fs029-render-foundation`; волновой дифф — от базы Wave 15.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`.
- **Проверки `T-84` (M1–M4/M6):**
  - TTY `fs027_staff_map_10x10` с `fs029_staff_10x10.stdin`: `timeout 120 script -qec "stty cols 120 rows 40; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_10x10" /tmp/opencode/fs029-t84-10x10.log < Kriegsspiel.Console/Fixtures/fs029_staff_10x10.stdin` — код 0, `Сценарий завершён.`; нет строки `Сектор`; ровно 10 строк клеток; ширина каждой строки сетки ≤45 (wcwidth, без ANSI); все 10 строк одинаковой ширины; стартовые offset'ы ячеек в шапке и строках совпадают.
  - M2: в строках клеток 0 вхождений `\b[A-J](0[1-9]|10)\b`; шапка содержит `A`–`J` и `01`…`10`; деталь `F07` содержит `F07` (двузначный столбец).
  - M3: каждый глиф сетки/легенды `east_asian_width ∈ {Na,H}`, `wcwidth == 1`; нет U+2302 (`⌂`), U+00D7 (`×`), U+00B7 (`·`), U+FFFD; ни один глиф легенды не является префиксом другого.
  - M4: множество глифов сетки ⊆ легенды; легенда содержит 5 типов местности (поле/лес/деревня/река/мост), 4 типа своих подразделений (пехота/артиллерия/разведка/штаб), 4 состояния знания (нет данных/пусто/занято/устарело); клетка `F07` содержит глиф деревни.
  - M6: строка заголовка содержит `ШТАБНАЯ КАРТА` ровно один раз; имя сценария не дублируется; `×`/непечатаемые символы не дают `?`/mojibake; заголовок читается как `10x10`.
  - `ContentLoaderTests` утверждает: `_10x10` загружается, `Zones.Count == 100`, `StaffMapLayout.Count == 100`, `StaffMapRows/Columns == 10`, objectives 2, `Warnings` пуст.
- **Integration seam (PI-023):** `T-84` (MapRenderer) читает существующий `Scenario.StaffMapLayout`/`MapCommand` detail; production-путь подтверждён TTY `_10x10` (grid/header/detail `F07`), а не только unit-тестом.
- **Критерий:** общие команды успешны; M1–M4/M6 подтверждены; 10×10 одним блоком; новых типов/проектов/контента нет; `AGENTS.md`/`rules.md` не изменены; PI-024/PI-037/PI-042 соблюдены.

### Wave 16 — FS-029: семантика знания, цвет и TTY-приёмка

- **База волны:** ветка Wave 15 после merge; ветка `wave/16-fs029-readability-acceptance`; волновой дифф — от базы Wave 16.
- **Общие:** `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
- **Проверки `T-85` (M5/M7/M2 detail):**
  - TTY `_10x10` с fixture, создающим состояния знания (recon/contact + продвижение времени): клетки `нет данных`/`пусто по донесению`/`занято по донесению` дают три разных отображения; ни одна клетка не содержит одновременно маркер «нет данных» и «пусто»; устаревшее донесение (`deliveryMinute` старше 30 минут) даёт отличный маркер.
  - Деталь `F07` содержит `F07` (двузначный столбец) и `zoneId`; в сетке координаты не дублируются; `MapCommand` принимает `zoneId`/название (координатный ввод отсутствует).
  - M7: `NO_COLOR=1`/перенаправление вывода — в логе нет ANSI escape; нормализованный (ANSI-stripped) цветной и бесцветный прогоны совпадают по информационному содержанию; смысл читается без цвета.
  - `git diff <wave-15-base>...HEAD -- '*.cs'` — нет новых типов; `Content/scenarios/**`/`OrderBuilder.cs` не изменены.
- **Проверки `T-86` (M1–M9, TTY-приёмка):**
  - TTY `_10x10` (fixture `T-84`/`T-85`): M1–M9; два последовательных прогона с одинаковым fixture дают идентичный нормализованный вывод.
  - TTY `fs027_staff_map_30` с новым `fs029_staff_30.stdin`: `Зон: 30`, `Сектор`, строки `A`…`L`, пагинация секторов; ни одна зона не исчезает (все 30 `zoneId` в сетке/секторах/`Не размещено`); detail `Z30` (клетка `K10`); код 0.
  - TTY `fs027_staff_map_partial` с новым `fs029_staff_partial.stdin`: `Не размещено на карте`, `P4`, detail `P4`, exit 0.
  - TTY narrow (`stty cols 60 rows 24`) на `_30`: компактный режим/fallback без исключения; `CompactWidth`/`CompactHeight` не изменены; полный вид `КАРТА` достижим.
  - `git diff <t86-base>...HEAD --name-only` — только `Kriegsspiel.Console/Fixtures/fs029_staff_*.stdin`; `git diff ... -- AGENTS.md docs/gameDocs/rules.md Content/scenarios/**` — пусто.
- **Integration seam (PI-023):** `T-84` (grid/legend) → `T-85` (knowledge markers/color/detail) → `T-86` (TTY M1–M9) — production-путь подтверждён TTY на `_10x10`/`_30`/`_partial`, а не только `ContentLoaderTests`.
- **Критерий:** общие команды успешны; M1–M9 подтверждены; TTY ×2 детерминирован; `_30`/`_partial`/compact не деградированы; новых типов/проектов/контента нет; `AGENTS.md`/`rules.md` не изменены; PI-024/PI-037/PI-042/PI-043 соблюдены.

## Карточки задач (FS-029)

### T-84 — Контракт глифов/легенды, геометрия сетки, заголовок и координаты
- **ID:** `T-84`
- **Волна:** Wave 15
- **Покрывает:** `FS-029` §1 (слои/глифы), §2 (сетка/пропорции/10×10), §3 (легенда/терминальная совместимость), §4 (координаты/заголовок); M1–M4, M6; `rules.md §2` (граф), `§6` (карта — представление знания); PI-023/PI-042.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Fixtures/fs029_staff_10x10.stdin` (новый)
  - `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
  - Не трогать `Kriegsspiel.Console/Commands/MapCommand.cs`, `Kriegsspiel.Console/Startup/**`, `Kriegsspiel.Console/Commands/JournalRenderer.cs`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `Kriegsspiel.Core/**` (кроме `ContentLoaderTests`), `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** Wave 14 (FS-028; контент уже v0.5 после `T-87`); Wave 15 G1.
- **Что сделать:**
  1. Ввести контракт глифов ширины 1 (ASCII-safe): местность `,` Open, `^` Forest, `#` Village, `~` River, `=` Bridge; свои `I` Infantry, `A` Artillery, `R` Recon, `H` HQ, отсутствие — пробел; знание `?` Occupied, `o` Empty, `-` NoData, `!` Stale. Запрещены `⌂` (U+2302), `·` (U+00B7), `×` (U+00D7), U+FFFD; глифы попарно различны и не являются префиксами друг друга.
  2. Переработать `BuildGridMap`: клетка фиксированной ширины 3 без `zoneId`; три фиксированные позиции (местность/свои/знание); разделитель клеток — один ASCII-пробел/`|`; строка-префикс `A | ` с ASCII `|` (не U+2502); без `.TrimEnd()`-съезда; все строки одинаковой отображаемой ширины; шапка `A`–`J` и `01`…`10`.
  3. Для `rows <= 10 && columns <= 10` показывать 10×10 одним блоком без `Сектор` и переносов; ширина блока ≤45 знакомест (клетка 3 + разделитель 1, префикс ≤4); для больших раскладок сохранить `ViewportRows=9`/`ViewportColumns=12` и `Сектор` (FS-027 fallback не ухудшать).
  4. Заголовок: `ШТАБНАЯ КАРТА` ровно один раз; имя сценария без повторного `Штабная карта:`; `×` заменить на `x`/безопасный эквивалент; никаких `?`/mojibake; `ClockLabel`/`Turn` сохранить.
  5. Обновить `BuildLegend` на полный русский набор: 5 типов местности, 4 типа своих, 4 состояния знания, пояснение шапки; каждый глиф сетки присутствует в легенде; смысл не только цветом.
  6. Создать `fs029_staff_10x10.stdin`: `КАРТА` → `ДЕТАЛЬ ЗОНЫ` → ручной ввод `F07` (zoneId) → `К ВЫХОДУ`/`ВЫХОД` → `ВЫЙТИ`; зафиксировать последовательность в handoff.
  7. Дополнить `ContentLoaderTests` (существующий класс): `fs027_staff_map_10x10` загружается, 100 зон/100 координат, `StaffMapRows/Columns == 10`, objectives 2, `Warnings` пуст; `fs027_staff_map_30`/`_partial` не регрессируют.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests"`
  - TTY `_10x10` с fixture (см. Wave 15): код 0; M1/M2/M3/M4/M6 assertions (нет `Сектор`, 10 строк, ширина ≤45, глифы Na/H, легенда, `F07`, заголовок без дубля/`?`).
  - `git diff <wave-14-base>...HEAD -- '*.cs'` — нет новых типов; `Content/scenarios/**`/`OrderBuilder.cs` не изменены.
- **Готово, если:**
  - [ ] Клетка — три фиксированных слоя без `zoneId`; глифы ширины 1, без запрещённых символов/префиксов.
  - [ ] 10×10 одним блоком без `Сектор`/переносов; ширина ≤45; строки/шапка выровнены.
  - [ ] Заголовок без дублирования/`?`/mojibake; координаты только в шапке и детали `F07`.
  - [ ] Легенда полная и русская; каждый глиф расшифрован.
  - [ ] `ContentLoaderTests` покрывает `_10x10`; `_30`/`_partial` не регрессируют.
  - [ ] `fs029_staff_10x10.stdin` закоммичен; TTY проходит; новых типов/проектов/контента нет; build/test зелёные.

### T-85 — Семантика знания/устаревания, деталь клетки и опциональный цвет
- **ID:** `T-85`
- **Волна:** Wave 16
- **Покрывает:** `FS-029` §1 (семантика знания), §3 (глифы/легенда), §4 (деталь/координата), §5 (цвет/NO_COLOR); M2 detail/M5/M7; `rules.md §6`; PI-042.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Commands/MapRenderer.cs`
  - `Kriegsspiel.Console/Commands/MapCommand.cs`
  - Не трогать `Kriegsspiel.Console/Startup/**`, `Kriegsspiel.Console/Commands/JournalRenderer.cs`, `Kriegsspiel.Console/Commands/OrderBuilder.cs`, `Kriegsspiel.Console/Fixtures/**`, `Kriegsspiel.Core/**`, `Kriegsspiel.Core.Tests/**`, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать новые типы/проекты.
- **Зависимости:** `T-84`; Wave 16 G1.
- **Что сделать:**
  1. Маркеры знания строить только из `state.Knowledge`: `-` NoData, `o` Empty, `?` Occupied, `!` Stale (`state.Clock.Now - DeliveryMinute > 30`); `нет данных` ≠ `пусто`; устаревание — отдельный маркер; ни одна клетка не содержит одновременно маркеры NoData/Empty.
  2. Деталь клетки: координата `F07` (двузначный столбец) + `zoneId`; `нет данных`/`пусто по донесению`/`занято по донесению`/`устарело` читаются в детали; соседи/свои/знание сохраняются.
  3. `MapCommand`/`RenderDetail`: выбор клетки — только `zoneId`/название (координатный ввод отсутствует); деталь `F07` открывается по `zoneId`; action arrays/порядок `FS-005` не менять.
  4. Опциональный цвет: Spectre markup как избыточный акцент; при `NO_COLOR`/перенаправлении вывода/неподдерживающем терминале ANSI отсутствует; нормализованный plain-text совпадает по смыслу; `CompactWidth`/`CompactHeight` и fallback FS-027 не менять.
  5. Проверить, что карта не печатает Red-донесения/скрытую истину; источник — только `state.Knowledge`; утечка — эскалация `architect`, не правка FS-028-файлов.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - TTY `_10x10` с fixture, создающим состояния знания (recon/contact + `ВРЕМЯ`): M5 (три разных отображения; нет одновременных NoData/Empty; stale >30 отличим); M2 detail `F07`; легенда полная.
  - TTY `NO_COLOR=1`/перенаправление: нет ANSI escape; `diff` после strip пуст; смысл сохранён; M7.
  - `git diff <wave-15-base>...HEAD -- '*.cs'` — нет новых типов; `Content/scenarios/**`/`OrderBuilder.cs` не изменены.
- **Готово, если:**
  - [ ] NoData/Empty/Occupied/Stale различимы и расшифрованы; клетка не смешивает NoData/Empty.
  - [ ] Деталь `F07` содержит координату `F07` и `zoneId`; ввод координат отсутствует.
  - [ ] Цвет — избыточный акцент; `NO_COLOR`/non-TTY дают полный plain-text без ANSI.
  - [ ] `state.Knowledge` — единственный источник; Red-донесения/скрытая истина не выводятся.
  - [ ] `CompactWidth`/`CompactHeight`/`FS-005`-порядок не изменены; новых типов/проектов нет; build/test зелёные.

### T-86 — TTY-приёмка M1–M9, детерминизм и регрессия `_30`/`_partial`/compact
- **ID:** `T-86`
- **Волна:** Wave 16
- **Покрывает:** `FS-029` M8/M9, §2 (большие/частичные карты), §5 (compact); PI-042/PI-043/PI-044.
- **Владеет файлами:**
  - `Kriegsspiel.Console/Fixtures/fs029_staff_30.stdin` (новый)
  - `Kriegsspiel.Console/Fixtures/fs029_staff_partial.stdin` (новый)
  - Не трогать код/тесты/`Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`; не создавать типы/проекты.
- **Зависимости:** `T-85`; Wave 16 G2.
- **Что сделать:**
  1. Создать `fs029_staff_30.stdin`: `_30` → `КАРТА` → `ДАЛЬШЕ` (сектор 2) → `ДЕТАЛЬ ЗОНЫ`/ручной `Z30` (клетка `K10`) → `К ВЫХОДУ`/`ВЫХОД` → `ВЫЙТИ`; зафиксировать последовательность в handoff.
  2. Создать `fs029_staff_partial.stdin`: `_partial` → `КАРТА` (`Не размещено на карте`, `P4`) → `ДЕТАЛЬ ЗОНЫ`/ручной `P4` → `К ВЫХОДУ`/`ВЫХОД` → `ВЫЙТИ`.
  3. TTY M1–M9 на `_10x10` (fixture `T-84`/`T-85`), `_30`, `_partial`, narrow (`stty cols 60 rows 24`); два прогона `_10x10` с одинаковым seed — идентичный нормализованный вывод.
  4. Проверить отсутствие потери зон: все 30 `zoneId` встречаются в сетке/секторах/`Не размещено`; `P1`–`P4` в partial; `Z30` detail; `Не размещено` содержит `P4`.
  5. Проверить `M9`: `CompactWidth`/`CompactHeight` не изменены; `fs027_staff_map_30` использует секторы/видовое окно; `fs027_staff_map_partial` перечисляет неразмещённые; `dotnet build/test` зелёные.
  6. Evidence: сохранить `script`-логи в `/tmp/opencode/fs029-*`; refs — в task-отчёте; два прогона сравниваются `git diff --no-index` после нормализации. При сдвиге `master` — пересобрать merge (PI-044), не менять код вне ownership.
- **Как проверить:**
  - `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.slnx`.
  - TTY `_30`: `timeout 120 script -qec "stty cols 200 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs029-t86-30.log < Kriegsspiel.Console/Fixtures/fs029_staff_30.stdin` — код 0, `Сценарий завершён.`, `Зон: 30`, `Сектор`, detail `Z30`.
  - TTY `_partial`: `timeout 120 script -qec "stty cols 120 rows 40; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial" /tmp/opencode/fs029-t86-partial.log < Kriegsspiel.Console/Fixtures/fs029_staff_partial.stdin` — код 0, `Не размещено на карте`, `P4`, detail `P4`.
  - TTY narrow: `timeout 120 script -qec "stty cols 60 rows 24; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/opencode/fs029-t86-narrow.log < Kriegsspiel.Console/Fixtures/fs029_staff_30.stdin` — код 0, compact/fallback, `КАРТА` достижима.
  - `git diff <t86-base>...HEAD --name-only` — только `fs029_staff_30.stdin`/`fs029_staff_partial.stdin`; `git diff ... -- AGENTS.md docs/gameDocs/rules.md Content/scenarios/**` — пусто.
- **Готово, если:**
  - [ ] `fs029_staff_30.stdin`/`fs029_staff_partial.stdin` закоммичены; TTY `_30`/`_partial`/narrow проходят.
  - [ ] M8: два прогона `_10x10` дают идентичный нормализованный вывод; evidence-логи приложены.
  - [ ] M9: все 30 зон/`P1`–`P4` не теряются; `Сектор`/`Не размещено`/compact работают; пороги не изменены.
  - [ ] Новых типов/проектов/контента нет; `AGENTS.md`/`rules.md` не изменены; build/test зелёные.

## FS-029 — TD cross-check (PI-039)

Проверено по `docs/projectDocs/tech-debt.md` @ `master@6e9de5d` (TD-001…TD-010; v0.5). Статусы не переписываются (вне ownership); блокирующего открытого `TD-*` на UI-пути FS-029 нет.

| TD | Фактическое состояние на `6e9de5d` | Влияние на FS-029 | Решение / owning |
|---|---|---|---|
| `TD-001` (non-zone `PreserveStrength`) | Закрыт `T-73`; `tech-debt.md` `open` — наблюдение | Нет: карта не читает цели | Вне scope. |
| `TD-002` (`MetricCalculator.Failures`) | `open`; AAR/метрики не в UI-карте | Нет | Вне scope. |
| `TD-003` (extended scaffolding) | Закрыт `T-72`; `tech-debt.md` `open` — наблюдение | Нет | Вне scope. |
| `TD-004` (`Order.AmbiguityScore` init-only) | `open`; карта не читает приказы | Нет | Вне scope. |
| `TD-005` (`ReconResolver.ResolveContact` dedup) | `open`; карта только отображает доставленное знание | Нет | Вне scope; FS-029 не меняет знание/резолверы. |
| `TD-006` (AI-scaffolding/legacy `Report.Create`) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет | Вне scope. |
| `TD-007` (случайные `Guid`-defaults) | `open`; рендер не создаёт id | Нет | Вне scope; FS-029 сортирует по `zoneId`/координатам, не вводит случайность. |
| `TD-008` (мёртвый `Llm`) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет | Вне scope. |
| `TD-009` (extended DTO) | Фактически устранён `T-64`/`T-65`; `tech-debt.md` `open` — наблюдение | Нет: persistence v3 введён FS-028 `T-87`, FS-029 его не меняет | Вне scope; FS-029 persistence не трогает. |
| `TD-010` (RNG-контракт) | `open`; рендер не использует PRNG | Нет | Вне scope. |
| **TD-кандидат FS-028** (общий `DeliveredReports`/`PlayerKnowledge`/логистика без фильтра стороны) | **Scope FS-028** (`T-87`/`T-80`/`T-81`/`T-82`/`T-83`); FS-029 не дублирует | Нет: карта читает `state.Knowledge` как есть | Вне scope FS-029; не исправлять модель в `T-84`–`T-86`. |

**Итог PI-039:** блокирующего residual нет; FS-029 не дублирует изоляцию знания и не меняет production-модель.

## FS-029 — принятые трактовки и риски

- **M3 scope (машинно-проверяемая ширина):** M3 применяется к **глифам** сетки и легенды (первый символ/токен строки легенды) и координатной разметке, а не к русскому тексту легенды/заголовка. Иначе буквальное «каждый символ легенды» противоречит §3 («легенда на русском»: кириллица/пунктуация имеют EAW `A`). Это трактовка test-scope, не изменение канона; `verifier` при несогласии — `gate_failed` с эскалацией `analyst`.
- **M5 состояние:** три состояния знания и устаревание достигаются TTY-последовательностью на `_10x10` (recon/contact + `ВРЕМЯ`; fixture `T-84`/`T-85`), без нового контента/схемы; если состояние недостижимо — `scenario-tester` фиксирует `blocked`, не подменяет проверку «на глаз».
- **10×10 одним блоком:** для `rows <= 10 && columns <= 10` секторы отключаются; ширина ≤45 достигается клеткой 3 + разделителем 1 и ASCII-префиксом; для больших карт `ViewportRows=9`/`ViewportColumns=12` и `Сектор` сохраняются. Это не меняет `CompactWidth`/`CompactHeight`.
- **Глифы:** ASCII-safe набор; `⌂`/`·`/`×`/U+FFFD запрещены; `×` в имени сценария санитизируется в `x`; смысл не только цветом.
- **Цвет:** опциональный избыточный акцент; при `NO_COLOR`/non-TTY ANSI отсутствует, plain-text информативен.
- **Тесты:** Console вне `Kriegsspiel.Core.Tests`; новые тест-проекты/типы запрещены; приёмка — TTY first-class (PI-042) + `ContentLoaderTests` для контента. Новые тестовые классы не создаются.
- **FS-027 не переписывается:** `_30`/`_partial`/compact/fallback/`MapCommand`-порядок сохраняются; регрессия обязательна.
- **Контент v0.5:** все `fs027_staff_map_*` мигрированы `T-87` (только поля штабов/пулов); FS-029 читает их read-only; TTY-baseline снимается после миграции и учитывает per-side логистику (счётчики/события).
- **Процесс:** PI-036 self-check, PI-037 negative-list, PI-038 ownership, PI-039 TD, PI-040 ID, PI-042 TTY, PI-043 report, PI-044 rebuild, PI-045 handoff, PI-046 adoption — см. общий self-check ниже.

## Launch-план FS-029 (машиночитаемая часть для orchestrator)

```yaml
base: master@6e9de5d
plan_revision: r15
plan_branch: arch/fs028-029-v05-fix-r1
plan_worktree: /tmp/opencode/ks-arch-fs028-029-v05-fix-r1
feature: FS-029
wave_branch_pattern: "wave/<N>-<slug>"
task_branch_pattern: "task/T-XX-<kebab-slug>"
merge_policy: per-task-after-verified (no batch)
id_reservations:
  occupied:
    "T-67": "other branches"
    "T-68..T-71": "Wave 9 (FS-012), unmarged"
    "T-72..T-86": "Waves 8/10-12 merged or reserved (FS-028/FS-029)"
    "T-87": "FS-028 v0.5 foundation/migration"
  reserved_for_fs029: [T-84, T-85, T-86]
constraints:
  new_projects: forbidden
  new_types: forbidden
  new_mvp_namespaces: forbidden
  dual_engine: forbidden
  legacy_fallback: forbidden
  tech_debt: none
  rules_md: "v0.5 merged at 6e9de5d; FS-029 does not change rules.md"
  agents_md: unchanged
  content_scenarios: "read-only; already migrated to v0.5 by T-87"
  persistence: "unchanged by FS-029 (v3 introduced by T-87)"
  console_startup: unchanged
  order_builder: unchanged
  compact_thresholds: unchanged
waves:
  - id: 15
    feature: FS-029
    slug: fs029-render-foundation
    depends: [14]
    base: wave/14-fs028-ai-integration-acceptance
    branch_pattern: "wave/15-fs029-render-foundation"
    groups:
      - [T-84]
    merge: "T-84 only (glyph/legend contract + grid geometry/title/coords + _10x10 fixture); per-task verify then merge"
    seam_ref: "T-84 MapRenderer grid/legend/title -> T-85 knowledge markers/color/detail -> T-86 TTY M1-M9; production assertions: TTY _10x10 F07/no sector/width<=45/legend; PI-023/PI-042"
    gate_ref: "docs/projectDocs/todo.md#wave-15--fs-029-контракт-глифов-и-геометрия"
  - id: 16
    feature: FS-029
    slug: fs029-readability-acceptance
    depends: [15]
    base: wave/15-fs029-render-foundation
    branch_pattern: "wave/16-fs029-readability-acceptance"
    groups:
      - [T-85]
      - [T-86]
    merge: "T-85 knowledge semantics/detail/color first; T-86 TTY M1-M9/_30/_partial/compact/determinism after T-85; per-task verify then merge; no batch"
    seam_ref: "T-85 MapRenderer/MapCommand -> T-86 TTY _10x10/_30/_partial/narrow; production assertions: three knowledge states, NO_COLOR diff empty, all 30 zoneIds, Z30/P4 detail; PI-023/PI-042"
    gate_ref: "docs/projectDocs/todo.md#wave-16--fs-029-семантика-знания-цвет-и-tty-приёмка"
```

## FS-028/FS-029 — Pre-gate self-check (PI-036)

`architect` заполнил до передачи на gate; `verifier` проверяет наличие/полноту. **Результат r15:** self-check выполнен; ветки волн не создавались, код не менялся.

- [x] **База:** Wave 13 `base: master@6e9de5d` (merge v0.5); Wave 14 — `wave/13-fs028-v05-foundation` после merge; Wave 15 — `wave/14-fs028-ai-integration-acceptance` после merge; Wave 16 — `wave/15-fs029-render-foundation` после merge. Новые файлы базы: `rules.md` v0.5 + handoff `rules-auditor-enemy-hq-r1.md`; 5 сценариев мигрируются `T-87` до Wave 14; `fs027_staff_map_*` после `T-87` read-only. `rules.md` v0.5 отражает N-10 (per-side HQ/пул, strict-схема).
- [x] **Критерий вердикта (PI-024):** в сценариях Wave 13–16 есть пункт «известное нарушение `rules.md` на production-пути (скрытая истина, Red-донесения/Red-логистика игроку, legacy-дефолт схемы) — `failed`/`blocked` + эскалация/owning `T-*`, не `passed`». C5/M5/M6 FS-028 и M1–M9 FS-029 — отдельные machine-checkable проверки.
- [x] **Pathspec (PI-025):** для «нет новых типов/проектов» указаны `git diff <base>...<head> -- '*.cs'`, `-- '*.slnx' '*.csproj'` с ожидаемым результатом; несфильтрованный diff не используется (PI-027). Разрешённые изменения: `T-87` — `Content/scenarios/*.json` только поля штабов/пулов + `Persistence/**` v3; `T-83` — `Persistence/**` только при несоответствии M8.
- [x] **Diff-base:** у `T-87` — `master@6e9de5d...HEAD`; у `T-79`/`T-80` — `wave/13-fs028-v05-foundation...HEAD`; у `T-81` — task-база после merge `T-79`/`T-80`; у `T-82` — `<t82-base>` = ветка Wave 14 после merge `T-81`; у `T-83` — после merge `T-81`/`T-82`; у `T-84` — `wave/14-fs028-ai-integration-acceptance...HEAD`; у `T-85` — `wave/15-fs029-render-foundation...HEAD`; у `T-86` — `<t86-base>` = ветка Wave 16 после merge `T-85`; точечные диффы — от task-базы, а не весь волновой diff.
- [x] **Ownership:** каждый пункт «Что сделать» и каждый negative-list токен отображён в `Владеет файлами` либо в явной зависимости: FS-028 — foundation `T-87` (`Scenario`/`ContentLoader`/`ScenarioBundle`/`GameState`/`Courier`/`CourierPool`/`IReportNarrator`/`Persistence`/5 сценариев/`ContentLoaderTests`/`PersistenceTests`/`DomainInvariantsTests`/`TestContent` + механические fixups), модель/доктрина `T-79` (`EnemyDoctrine`/тесты), канал/изоляция `T-80` (`Arbiter`/тесты), production/сценарий `T-81` (`GameLoop`/новый контент/fixture/`ContentLoaderTests`), экраны/логистика `T-82` (`ReportRenderer`/`JournalRenderer`/`SituationCommand`), приёмка `T-83` (`ReportTests`/`PersistenceTests`/`Persistence` при M8/fixture); FS-029 — grid/legend/geometry `T-84` (`MapRenderer`/fixture/`ContentLoaderTests`), семантика/цвет/деталь `T-85` (`MapRenderer`/`MapCommand`), TTY `_30`/`_partial` `T-86` (fixtures). Транзитивные call-sites (`GameLoop`/`ReportRenderer`/`JournalRenderer`/`SituationCommand`/`MapRenderer`/`MapCommand`/`ContentLoaderTests`) перечислены; `OrderBuilder`/`Startup`/`Content/friction.json`/`Content/reports.json` явно «не трогать» (кроме `T-81`-контента/`T-84`-тестов).
- [x] **Миграция/схема:** 5 сценариев мигрируются `T-87` (только `hqZone*`/`courierPool.*`; значения `hqZoneRed` зафиксированы в карточке); `persistence_schema` — v3 (два HQ, пулы сторон, `Courier.Faction`); старые v2-сейвы отклоняются с сообщением (M8), миграция не планируется (продуктовый импорт — отдельный запрос, не блокер gate).
- [x] **Критерий покрытия (PI-037):** broad-строки «соперник действует только по своему знанию», «нет дублей/экономия курьеров», «детерминизм/save-load», «экраны не показывают Red-донесения/логистику», «10×10 читаема/не вытянута», «легенда полная», «ни одна зона не теряется», «NO_COLOR сохраняет смысл» разложены в negative-list/grep/TTY-assertions/exact-set (C1–C6, M1–M9, M1–M8) либо в allowed-residual с owner; «Заметки» не закрывают остаток.
- [x] **TD (PI-039):** таблицы «FS-028 — TD cross-check» и «FS-029 — TD cross-check» полны (TD-001…TD-010 + TD-кандидат + миграция v0.4→v0.5); `TD-001`/`TD-003` закрыты `T-72`/`T-73`, `TD-006`/`TD-008`/`TD-009` фактически устранены `T-64`/`T-65`; открытые TD-002/004/005/007/010 — вне scope с причиной; TD-007/TD-010 покрыты проверками детерминизма FS-028; TD-кандидат FS-028 имеет owning `T-87`/`T-80`/`T-81`/`T-82`/`T-83`. Канон v0.5 финализирован (impact-list §6–§7); `FS-028` спека актуализируется `analyst` параллельно — gate проверяет её `ready_for_decomposition` и соответствие v0.5, иначе `gate_failed`/эскалация `analyst` (не домысливание).
- [x] **ID (PI-040):** `T-79`–`T-83` — FS-028 (max(mainline `T-78` ∪ открытые plan-refs `T-67`, `T-68`–`T-71`) + 1); `T-84`–`T-86` — FS-029; `T-87` — следующий свободный после `T-86` (FS-028 foundation), `T-88+` не резервируются; `T-67`–`T-86` не занимаются повторно; в путях/командах нет draft-ID чужих волн, используются `fs028-*`/`fs029-*`/`fs027_*`.
- [x] **Adoption (PI-046):** в план внедрены PI-036 (self-check), PI-037 (negative-list/«Заметки»), PI-038 (ownership/транзитивные fixup), PI-039 (TD cross-check), PI-040 (ID), PI-042 (TTY first-class), PI-043 (per-task report до wave-tip), PI-044 (rebuild merge при сдвиге `master`), PI-045 (handoff vs docs-only), PI-046 (adoption-tracking). PI-041 (EOL) — инфраструктурное ограничение среды, не меняется этим планом; фиксируется как риск. M1–M8 impact-list встроены в критерии/тесты; legacy `hqZone`/`enemyHq`-проверки заменены положительными per-side проверками.