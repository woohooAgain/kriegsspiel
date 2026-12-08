# Handoff: implementer — T-87 (v0.5 foundation: strict-схема, per-side HQ/пул, persistence v3, миграция контента)

- **Роль:** implementer
- **TARGET:** `T-87` (Wave 13, FS-028 v0.5 foundation)
- **Раунд:** r1
- **Дата:** 09.12.26
- **Статус:** `ready_for_verifier`
- **Ветка/worktree:** `task/T-87-v05-foundation`, `/tmp/opencode/ks-implementer-T-87-r1`
- **База:** `wave/13-fs028-v05-foundation@db58aff` (= `master@db58aff`, план r15)
- **MR-цель:** `wave/13-fs028-v05-foundation` (merge выполняет verifier, не implementer)

## 1. Что сделано

1. **`Scenario`** — единый `HqZoneId` заменён на `HqZoneBlueId`/`HqZoneRedId` (`hqZoneBlue`/`hqZoneRed`); единые `CourierCount`/`CourierLossProbability`/`ReportLossProbability` заменены на per-side nullable поля (`CourierPool{Blue,Red}{Count,CourierLossProbability,ReportLossProbability}`), отсутствие отличимо от `0`.
2. **`ContentLoader`** — удалены alias-нормализация `courierPool.*`→root и `ApplyScenarioDefaults` (подстановка HQ из юнита `Type=HQ`); добавлены строгий разбор/валидация `hqZoneBlue`/`hqZoneRed` и `courierPool.blue/red.{count,courierLossProbability,reportLossProbability}`; ошибки называют поле (`hqZoneBlue`, `hqZoneRed`, `courierPool.<side>.<field>`); legacy `hqZone` — ошибка; оба штаба проверяются на принадлежность `V`.
3. **`GameState`/`ScenarioBundle` (GameStateFactory)** — два узла штабов + per-side конфигурация пулов (nullable scalar-поля, без новых типов); создаются `K_blue`/`K_red` курьеров с `Courier.Faction` (Blue-`B01…`, Red-`R01…`); единый `HqZoneId` удалён.
4. **`Courier`/`CourierPool`** — `Courier.Faction`; очередь/активные/возврат/потери/`T_leg`/`T_leg_back`/вероятности потерь разведены по стороне; штаб берётся `ownHQ(side)`; приоритет Query > Order и FIFO — внутри стороны; межсторонней конкуренции нет; порядок обработки сторон фиксирован `Blue(0)` → `Red(1)`; fallback на friction — только при отсутствии сценарной конфигурации (unit-тесты, Blue-only как прежде).
5. **`IReportNarrator.ReportDeliveryResolver`** — `ResolveLegBackMinutes` до `ownHQ(source.Faction)`; `p_report_loss` — по стороне источника (`state.OwnReportLossProbability`).
6. **`Persistence`** — `GameStateDto`/`CourierDto`/`GameStateMapper` расширены (`HqZoneBlueId`/`HqZoneRedId`, per-side pool config, `Courier.Faction`); `PersistenceSchema.CurrentVersion = 3`; сейв схемы v2 отклоняется `NotSupportedException` с версией в сообщении (без миграции).
7. **Миграция 5 сценариев** — только поля штабов/пулов (`hqZone…`, `courierPool.blue/red`); `units`/`objectives`/`zones`/`edges`/`extensions.staffMap` не менялись. Значения `hqZoneRed`: `crossing_01=B4`, `test_01=OBJ`, `fs027_staff_map_10x10=E09`, `fs027_staff_map_30=Z30`, `fs027_staff_map_partial=P4` (красный стартовый/разведочный узел; в `test_01`/`partial` единственный красный узел — цель/старт). Red-пул = значения Blue-пула (нет оснований иного).
8. **Тесты** — механические v0.5-fixups + M1–M4/M7/M8: `ContentLoaderTests` (все 5 сценариев, strict-негативы ×5 на каждое поле), `DomainInvariantsTests`/`TransmissionResolverTests` (per-side `K_s`, плечи от своего HQ, изоляция пулов, детерминизм), `PersistenceTests` (round-trip per-side, `CurrentVersion==3`, отказ v2).

## 2. Изменённые файлы (ownership)

- `Kriegsspiel.Core/Content/Scenario.cs`, `ContentLoader.cs`, `ScenarioBundle.cs`
- `Kriegsspiel.Core/Domain/GameState.cs`, `Courier.cs`
- `Kriegsspiel.Core/Arbitration/CourierPool.cs`
- `Kriegsspiel.Core/Reporting/IReportNarrator.cs`
- `Kriegsspiel.Core/Persistence/GameStateDto.cs`, `GameStateMapper.cs`, `CourierDtos.cs`, `PersistenceSchema.cs`
- `Content/scenarios/{crossing_01,test_01,fs027_staff_map_10x10,fs027_staff_map_30,fs027_staff_map_partial}.json`
- `Kriegsspiel.Core.Tests/{ContentLoaderTests,PersistenceTests,DomainInvariantsTests,TransmissionResolverTests,UnderstandingResolverTests,ReportTests,ArbiterIntegrationTests,EnemyDoctrineTests}.cs`, `Fixtures/TestContent.cs`
- Handoff: этот файл.

Новых типов/проектов/конфиг-ключей нет; `AGENTS.md`, `docs/gameDocs/rules.md`, `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Console/**`, `Arbiter`/`EnemyDoctrine`/`ExecutionResolver`/`CombatResolver`/`ReconResolver`/`UnderstandingResolver` не менялись.

## 3. Проверки (команды → результаты)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 warnings / 0 errors.
- `dotnet test Kriegsspiel.slnx` → Passed: 272 / 0 failed / 0 skipped.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests|FullyQualifiedName~PersistenceTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~TransmissionResolverTests"` → Passed: 129 / 0 failed.
- `git grep -n '"hqZone"' -- Content/scenarios` → пусто (exit 1).
- `git grep -L '"hqZoneRed"' -- Content/scenarios/*.json` → пусто; `git grep -L '"courierPool"' -- Content/scenarios/*.json` → пусто.
- `git diff db58aff -- <5 scenarios>` → изменения только в `hqZone*`/`courierPool.*` (см. §1).
- `git diff db58aff -- '*.cs' | grep -E '^\+.*(class|record|struct|interface|enum) '` → none; `git diff db58aff --name-only -- '*.slnx' '*.csproj'` → пусто.
- TTY (5 `.stdin`, exit 0, `Сценарий завершён.`):
  - `crossing_01` + `crossing_01.stdin` → exit 0, `/tmp/opencode/ks-t87-crossing.log`.
  - `test_01` + `test_01.stdin` → exit 0, `/tmp/opencode/ks-t87-test_01.log`.
  - `crossing_01` + `fs027_map_grid.stdin` → exit 0, `/tmp/opencode/ks-t87-fs027_map_grid.log`.
  - `fs027_staff_map_30` + `fs027_scale_narrow.stdin` → exit 0, `/tmp/opencode/ks-t87-fs027_scale_narrow.log`.
  - `fs027_staff_map_partial` + `fs027_unplaced.stdin` → exit 0, `/tmp/opencode/ks-t87-fs027_unplaced.log`.
- **Baseline-изменение TTY:** per-side пулы дают 4 курьера в `test_01`/`crossing_01` и по `K_blue+K_red` в `fs027_*`; id курьеров теперь `B01…`/`R01…`; в журнале/таблице пула появляются строки Red-курьеров (скрытие Red-логистики — scope `T-82`/Wave 14, не T-87). Fixture-команды не менялись.

## 4. M1–M8 / C1–C6 (покрытие проверками)

- **M1** — `ContentLoaderTests.Load_RepositoryScenarios_AllFiveHaveMandatoryV05Fields` (+ загрузка всех 5).
- **M2** — `DomainInvariantsTests.CourierLegs_UseOwnSideHq_NotOtherSideHq` (`TLeg`/`DeliverAt` от своего HQ, негативный «не от другого HQ»); `ReportLegBack_IsResolvedToOwnSideHq` (`ResolveLegBackMinutes` → `ownHQ(side)`, min 5).
- **M3** — `DomainInvariantsTests.CourierPools_AreIsolatedPerSide_NoCrossSideContention` (`K_s`, изоляция Blue/Red, очередь); `TransmissionResolverTests.Queue_PrioritizesQueryOverOrder_ThenFifo_AndUsesActualDispatchMinute`.
- **M4** — strict-негативы ×5 сценариев в `ContentLoaderTests` (нет `hqZoneRed`/`courierPool.red`/`courierPool.blue`, alias `hqZone`, `hqZoneRed ∉ V`, `K_s<1`, вероятность ∉ [0,1], частичный пул) + base-scenario.
- **M7** — `DomainInvariantsTests.CourierPool_TwoRunsWithSameInput_AreDeterministic` + существующий `EnemyDoctrineTests.FullRun_Test01_IsDeterministic...`.
- **M8** — `PersistenceTests` (round-trip HQ/пулов/`Courier.Faction`, `CurrentVersion==3`, отказ v2 с версией в сообщении).
- **C1/C2** — per-side штабы/пулы и плечи; **C3** — strict-схема; **C6** — детерминизм/save-load.

## 5. TD/эскалации

- `TD-*` не создавались: всё в scope `T-87`. Скрытие Red-логистики в консольных экранах (C5/M6) — обязательный scope `T-82`/Wave 14; в T-87 сознательно не трогалось (Console вне ownership).

## 6. Процесс (трение)

- Ограничение T-87 «не трогать `Arbiter`/`Console`» вынуждает per-side поведение закреплять через `CourierPool`/тесты, а не через production UI; C5/M6 остаются на `T-82`. Ожидаемо по карточке.
