# Отчёт задачи T-87 — v0.5 foundation: strict-схема, per-side штаб/пул, persistence v3, миграция контента (Wave 13)

- **T-87:** `docs/projectDocs/todo.md` r15, `:1575-1629` (Wave 13, FS-028 v0.5 foundation).
- **Волна / ветка волны:** Wave 13 / `wave/13-fs028-v05-foundation@db58aff` (план r15; база плана `master@6e9de5d`, target `db58aff`).
- **Ветка задачи / MR:** `task/T-87-v05-foundation@afda7a3`; handoff `docs/projectDocs/reports/handoffs/implementer-T-87-r1.md` (`afda7a3`).
- **Раунды:** r1 — handoff `implementer-T-87-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-87-r1` (база `wave/13-fs028-v05-foundation@db58aff`, merge `9cb432e`, отчёт — коммит на этой ветке).
- **Спека/канон:** FS-028 v0.5 `C1–C6` ↔ M1–M8 (impact-list `rules-auditor-enemy-hq-r1.md` §6/§7.3); `rules.md` v0.5 N-10; gate `verifier-gate-fs028-r2.md` (`gate_passed`).

## Выполнено (по пунктам «Что сделать»)

1. **`Scenario`** — единый `HqZoneId` → `HqZoneBlueId`/`HqZoneRedId`; единый `CourierCount`/`CourierLossProbability`/`ReportLossProbability` → per-side nullable (`CourierPool{Blue,Red}{Count,CourierLossProbability,ReportLossProbability}`); отсутствие отличимо от `0`.
2. **`ContentLoader`** — удалены alias-нормализация `courierPool.*`→root и `ApplyScenarioDefaults` (HQ из `Type=HQ`); строгий разбор `hqZoneBlue`/`hqZoneRed` + `courierPool.blue/red.{count,courierLossProbability,reportLossProbability}`; ошибки называют поле; `hqZone` (v0.4) — ошибка; оба штаба проверяются на принадлежность `V`.
3. **`GameState`/`ScenarioBundle` (GameStateFactory)** — два узла штабов + per-side конфигурация пулов (nullable scalar-поля, без новых типов); `K_blue`/`K_red` курьеров с `Courier.Faction` (`B01…`/`R01…`); единый `HqZoneId` удалён.
4. **`Courier`/`CourierPool`** — `Courier.Faction`; очередь/активные/возврат/потери/`T_leg`/`T_leg_back`/вероятности потерь — по стороне; штаб `ownHQ(side)`; Query > Order и FIFO внутри стороны; межсторонней конкуренции нет; порядок обработки Blue(0) → Red(1); friction-дефолт — только при отсутствии сценарной конфигурации.
5. **`IReportNarrator.ReportDeliveryResolver`** — `ResolveLegBackMinutes` → `ownHQ(source.Faction)`; `p_report_loss` — `state.OwnReportLossProbability(source.Faction)`.
6. **`Persistence`** — DTO/mapper: `HqZoneBlueId`/`HqZoneRedId`, per-side pool config, `Courier.Faction`; `PersistenceSchema.CurrentVersion = 3`; v2-сейв отклоняется `NotSupportedException` с версией (без миграции).
7. **Миграция 5 сценариев** — только `hqZone*`/`courierPool.*`; `units`/`objectives`/`zones`/`extensions.staffMap` не менялись. `hqZoneRed`: `crossing_01=B4`, `test_01=OBJ` (единственный красный узел — цель), `fs027_staff_map_10x10=E09`, `fs027_staff_map_30=Z30`, `fs027_staff_map_partial=P4` (красный стартовый узел). Red-пул = значения Blue-пула.
8. **Тесты** — механические v0.5-fixups + M1–M4/M7/M8 (strict-негативы ×5 по каждому полю; per-side `K_s`, плечи от своего HQ, изоляция пулов, детерминизм; round-trip per-side, `CurrentVersion==3`, отказ v2).

### Обоснование `hqZoneRed` (п.6 карточки)

- `crossing_01=B4` — восточный узел переправы (единственный узел за рекой; Blue-штаб `B2`, цель `B3`).
- `test_01=OBJ` — единственный красный узел (цель), альтернативы нет.
- `fs027_staff_map_10x10=E09` — красный стартовый/разведочный узел штабной карты.
- `fs027_staff_map_30=Z30` — красный стартовый узел (tie-break при наличии выбора — `zoneId`).
- `fs027_staff_map_partial=P4` — красный стартовый узел (`P4` не размещена на карте — presentation, FS-027).
- Red-пул = значения Blue-пула: нет оснований иного (симметрия сторон канона v0.5).

## Изменённые/созданные файлы (только ownership)

`git diff --name-only db58aff...HEAD` (дерево merge-коммита `9cb432e`):

- `Kriegsspiel.Core/Content/{Scenario,ContentLoader,ScenarioBundle}.cs`
- `Kriegsspiel.Core/Domain/{GameState,Courier}.cs`
- `Kriegsspiel.Core/Arbitration/CourierPool.cs`
- `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
- `Kriegsspiel.Core/Persistence/{GameStateDto,GameStateMapper,CourierDtos,PersistenceSchema}.cs`
- `Content/scenarios/{crossing_01,test_01,fs027_staff_map_10x10,fs027_staff_map_30,fs027_staff_map_partial}.json`
- `Kriegsspiel.Core.Tests/{ContentLoaderTests,PersistenceTests,DomainInvariantsTests,TransmissionResolverTests,UnderstandingResolverTests,ReportTests,ArbiterIntegrationTests,EnemyDoctrineTests}.cs`, `Fixtures/TestContent.cs`
- Handoff `docs/projectDocs/reports/handoffs/implementer-T-87-r1.md` (процессный file-first артефакт).

Строго в ownership карточки: `Kriegsspiel.Console/**`, `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Core/Arbitration/{Arbiter,EnemyDoctrine,ExecutionResolver,CombatResolver,ReconResolver,UnderstandingResolver}.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md` — не менялись. Новых типов/проектов нет.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-87-r1`, дерево merge-коммита `9cb432e` (= `wave/13-fs028-v05-foundation@db58aff` + `task/T-87-v05-foundation@afda7a3`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Failed: 0, Passed: 272, Skipped: 0, Total: 272**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --no-build --filter "FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~PersistenceTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~TransmissionResolverTests"` → **Failed: 0, Passed: 129, Skipped: 0, Total: 129**.
- **Строгая схема / negative-list:**
  - `git grep -n '"hqZone"' -- Content/scenarios` → пусто (exit 1).
  - `git grep -L '"hqZoneRed"' -- Content/scenarios/*.json` → пусто; `git grep -L '"courierPool"' -- Content/scenarios/*.json` → пусто.
  - `git diff db58aff...HEAD -- '*.cs' | grep -E '^\+.*(class|record|struct|interface|enum) '` → **NONE**; `git diff db58aff...HEAD --name-only -- '*.slnx' '*.csproj'` → пусто.
  - `git diff db58aff...HEAD -- AGENTS.md docs/gameDocs/rules.md Content/friction.json Content/reports.json` → пусто.
  - `git diff db58aff...HEAD -- Kriegsspiel.Console` → пусто.
- **TTY (5 fixtures, `script` pseudotty, exit 0, `Сценарий завершён.`):**
  - `crossing_01` + `crossing_01.stdin` → EXIT=0, `/tmp/opencode/ks-verifier-T-87-crossing.log` (`Сценарий завершён.` ×1).
  - `test_01` + `test_01.stdin` → EXIT=0, `/tmp/opencode/ks-verifier-T-87-test_01.log` (×1).
  - `crossing_01` + `fs027_map_grid.stdin` → EXIT=0, `/tmp/opencode/ks-verifier-T-87-map_grid.log` (×1).
  - `fs027_staff_map_30` + `fs027_scale_narrow.stdin` → EXIT=0, `/tmp/opencode/ks-verifier-T-87-scale_narrow.log` (×1).
  - `fs027_staff_map_partial` + `fs027_unplaced.stdin` → EXIT=0, `/tmp/opencode/ks-verifier-T-87-unplaced.log` (×1).
- **Baseline-изменение TTY:** per-side пулы дают 4 курьера в `test_01`/`crossing_01` и по `K_blue+K_red` в `fs027_*`; id курьеров `B01…`/`R01…`; в журнале/таблице пула появляются Red-курьеры. Скрытие Red-логистики — scope `T-82`/Wave 14 (C5/M6), в T-87 не трогалось (`Console` вне ownership). Механика/экраны не ломались (exit 0).
- **Атрибуция:** `afda7a3` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; merge `9cb432e` — `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier` (родители `db58aff` + `afda7a3`); отчёт — `verifier@kriegsspiel.local`. Коммитов в чужие ветки нет.

### M1–M8 / C1–C6 (покрытие)

- **M1** — `ContentLoaderTests.Load_RepositoryScenarios_AllFiveHaveMandatoryV05Fields` (+ `Load_RepositoryScenarios_V05_MapsBothSides`; загрузка всех 5).
- **M2** — `DomainInvariantsTests.CourierLegs_UseOwnSideHq_NotOtherSideHq` (`TLeg`/`DeliverAt` от своего HQ + негатив «не от чужого HQ»); `ReportLegBack_IsResolvedToOwnSideHq` (`ResolveLegBackMinutes` → `ownHQ(side)`, min 5).
- **M3** — `DomainInvariantsTests.CourierPools_AreIsolatedPerSide_NoCrossSideContention` (`K_s`, изоляция Blue/Red, очередь); `TransmissionResolverTests.Queue_PrioritizesQueryOverOrder_ThenFifo_AndUsesActualDispatchMinute` (внутри стороны).
- **M4** — strict-негативы ×5 в `ContentLoaderTests`: `MissingHqZoneRed`, `MissingRedCourierPool`, `MissingBlueCourierPool`, `LegacyHqZoneAlias`, `HqZoneRedOutsideGraph`, `CourierCountBelowOne`, `ProbabilityOutOfRange`, `PartialCourierPool` — с проверкой имени поля в сообщении.
- **M7** — `DomainInvariantsTests.CourierPool_TwoRunsWithSameInput_AreDeterministic` + `EnemyDoctrineTests.FullRun_Test01_IsDeterministic…`.
- **M8** — `PersistenceTests` (round-trip HQ/пулов/`Courier.Faction`, `CurrentVersion==3`, `Deserialize_RejectsLegacyV2Schema_WithVersionInMessage` с версией в сообщении).
- **C1/C2** — per-side штабы/пулы и плечи; **C3** — strict-схема/loader; **C6** — детерминизм/save-load.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует.
- **Ownership:** соблюдён строго (см. «Изменённые файлы»); вне ownership/`Console`/`AGENTS.md`/`rules.md`/`friction.json`/`reports.json` не тронуто; новых типов/проектов нет.
- **Merge в ветку волны:** выполнен `--no-ff`: merge-коммит `9cb432e` (родители `db58aff` + `afda7a3`) на `verifier/T-87-r1`; ветка `wave/13-fs028-v05-foundation` fast-forward до `verifier/T-87-r1` (см. refs в Status Envelope).
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0; test 272/272 (filtered 129/129); TTY 5 fixtures exit 0.

## Процесс (трение)

- Низкое: ветка волны `wave/13-fs028-v05-foundation` занята worktree `/tmp/opencode/ks-wave13-fs028-v05-foundation` (clean, `@db58aff`) — merge выполнен на `verifier/T-87-r1` с последующим ff ветки волны (прецедент `T-78`).
- Низкое: ограничение карточки «не трогать `Arbiter`/`Console`» вынуждает per-side поведение закреплять через `CourierPool`/тесты, а не production UI; C5/M6 остаются на `T-82` (ожидаемо по карточке).

## Заметки / tech-debt

- `TD-*` не создавались: всё в scope `T-87`. Скрытие Red-донесений/Red-логистики в консольных экранах (C5/M6) — обязательный scope `T-82`/Wave 14; в T-87 сознательно не трогалось (`Console` вне ownership).
- Известное наблюдение gate (`verifier-gate-fs028-r2.md`): преждевременная worktree `task/T-79-ai-knowledge-model@0613562` — вне scope T-87; на верифицируемость не влияет (эскалация `architect` уже зафиксирована в gate).
