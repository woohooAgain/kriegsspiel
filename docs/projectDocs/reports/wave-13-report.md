# Отчёт волны Wave 13 — FS-028: v0.5 foundation (strict-схема, per-side HQ/пулы, persistence v3, миграция контента)

- **Дата:** 2026-12-09
- **Ветка волны / target:** `wave/13-fs028-v05-foundation@3638cd9e7dece36bc82f1165c639e8235be1f685` (база волны `master@db58affef3705d733eaf50f82dbe2d0cad672f71`)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r15 — карта волн `:1507`, сценарий/критерий Wave 13 `:1531-1546`, карточка `T-87` `:1575-1629`, launch-план; PI-036 self-check.
- **Спека:** `FS-028` v0.5 (C1–C6); **канон:** `docs/gameDocs/rules.md` v0.5; **impact-list:** `rules-auditor-enemy-hq-r1.md` §6–§7 (M1–M8, §7.3).
- **Gate:** `verifier-gate-fs028-r2.md`; **stale `task/T-79@0613562`** — не использован (T-79 пересоздаётся от Wave 14).
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave13-r1`, `verifier/wave13-merge-r1` (от `master@db58aff`; merge-коммит `d7715ea`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave13-merge-r1`.
- **Вердикт волны:** `wave_passed` — все обязательные проверки Wave 13 зелёные; foundation достаточен для старта Wave 14.

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-87` — v0.5 foundation: strict-схема, per-side штаб/пул, persistence v3, миграция контента | merged per-task | `task/T-87-v05-foundation@afda7a3` → `wave@9cb432e` | verified | `task-T-87-v05-foundation.md` | `Scenario`/`GameState`/`Courier`/`CourierPool`/persistence per-side; миграция 5 сценариев; тесты M1–M4/M7/M8. |

## Ownership и последовательность

- Одна задача (`T-87`, G1). Дифф `db58aff..wave` — 26 файлов, **все в `Владеет файлами` T-87**: `Core/Content/{Scenario,ContentLoader,ScenarioBundle}.cs`, `Core/Domain/{GameState,Courier}.cs`, `Core/Arbitration/CourierPool.cs`, `Core/Reporting/IReportNarrator.cs`, `Core/Persistence/{GameStateDto,GameStateMapper,CourierDtos,PersistenceSchema}.cs`, 5 `Content/scenarios/*.json`, 9 тест-классов + `TestContent.cs`, reports/handoff. `Kriegsspiel.Console/**`, `friction.json`, `reports.json`, `Arbiter`/`EnemyDoctrine`/`ExecutionResolver`/`CombatResolver`/`ReconResolver`/`UnderstandingResolver` — не тронуты (как требует карточка).
- Атрибуция §8: `afda7a3` — `implementer`; merge/report `9cb432e`/`3638cd9` — `verifier`. Коммитов в `master`/чужие ветки нет.

## Post-merge проверки (в контексте ветки волны)

- `T-87` merged `--no-ff` (`9cb432e`); post-merge сборка/тесты зелёные (см. ниже). Task-report `task-T-87-v05-foundation.md` присутствует на ветке волны.

## Wave-проверка (по сценарию architect r15; worktree `/tmp/opencode/ks-verifier-wave13-r1`, содержимое == `wave@3638cd9`)

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (полные) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 272, Skipped: 0, Total: 272** |
| 3 | Фильтр сценария | `--filter "ContentLoaderTests|PersistenceTests|DomainInvariantsTests|TransmissionResolverTests|UnderstandingResolverTests|ReportTests|ArbiterIntegrationTests|EnemyDoctrineTests"` | **183/183 passed** |
| 4 | Нет legacy `hqZone` | `git grep -n '"hqZone"' -- Content/scenarios` | **пусто (exit 1)** |
| 5 | Все 5 сценариев имеют `hqZoneRed` | `git grep -L '"hqZoneRed"' -- Content/scenarios/*.json` | **пусто (exit 1)** |
| 6 | Все 5 сценариев имеют `courierPool` | `git grep -L '"courierPool"' -- Content/scenarios/*.json` | **пусто (exit 1)**; у всех `blue`/`red` |
| 7 | Поля per-side в 5 сценариях | grep `hqZoneBlue/hqZoneRed/"blue"/"red"` | по 1 в каждом: `hqB=1 hqR=1 blue=1 red=1` |
| 8 | Миграция — только hq/pool | `git diff db58aff..HEAD -- Content/scenarios/*` | changes только `hqZone`→`hqZoneBlue`+`hqZoneRed` и `courierPool`→`blue`/`red`; `zones`/`units`/`objectives`/`edges`/`extensions.staffMap` — без изменений; `hqZoneRed` значения: crossing=B4, test=OBJ, _10x10=E09, _30=Z30, _partial=P4 |
| 9 | Нет новых типов (PI-025) | `git diff db58aff..HEAD -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | **пусто (exit 1)** |
| 10 | Нет новых/изменённых проектов | `git diff … --name-only -- '*.slnx' '*.csproj'` | **пусто (exit 0)** |
| 11 | `AGENTS.md`/`rules.md`/`friction.json`/`reports.json` не изменены | `git diff … --name-only -- AGENTS.md docs/gameDocs/rules.md Content/friction.json Content/reports.json` | **пусто (exit 0)** |
| 12 | Persistence schema v3 | `git grep -n CurrentVersion -- Kriegsspiel.Core/Persistence/PersistenceSchema.cs` | `CurrentVersion = 3` |
| 13 | M1 (5 сценариев загружаются) | `ContentLoaderTests.Load_RepositoryScenarios_AllFiveHaveMandatoryV05Fields` (Theory ×5), `…_V05_MapsBothSides` | зелёные |
| 14 | M4 strict-негативы | `MissingHqZoneRed_Throws`(×5), `MissingRedCourierPool_Throws`(×5), `MissingBlueCourierPool_Throws`(×5), `LegacyHqZoneAlias_Throws`(×5), `HqZoneRedOutsideGraph_Throws`, `PartialCourierPool_Throws`, `CourierPoolBelowOne_Throws`, `ScenarioWithoutCourierPool_Throws`, `ScenarioWithLegacyHqZoneAlias_Throws`, `Load_HqUnitDoesNotReplaceExplicitHqZone` | зелёные; `ContentValidationException` с именем поля, alias `hqZone` отклонён, legacy-дефолт отсутствует |
| 15 | M2/M3 per-side | `DomainInvariantsTests.CourierLegs_UseOwnSideHq_NotOtherSideHq`, `ReportLegBack_IsResolvedToOwnSideHq`, `CourierPools_AreIsolatedPerSide_NoCrossSideContention`, `state.Couriers.Count(c=>c.Faction==side)==K_s` (строки 397–398) | зелёные |
| 16 | M8 persistence | `PersistenceTests.RoundTrip_PreservesCouriersAndEta`, `Deserialize_RejectsUnsupportedSchemaVersion`, `Deserialize_RejectsLegacyV2Schema_WithVersionInMessage`; `GameStateMapper.cs:182` `NotSupportedException` с версией | зелёные; v2-сейв отклонён, round-trip per-side сохранён |
| 17 | M7 детерминизм (TTY) | 2 прогона каждого из 5 сценариев (ANSI/`Script`-нормализация) | crossing/grid/scale/partial — **IDENTICAL**; test_01 — отличие только в имени файла сейва (`saves/<timestamp>.json`); **save JSON двух прогонов IDENTICAL**, содержит `schemaVersion`/`hqZoneBlueId`/`hqZoneRedId`/`faction` |
| 18 | TTY 5 fixtures | `crossing_01.stdin`→crossing_01; `test_01.stdin`→test_01; `fs027_map_grid.stdin`→crossing_01; `fs027_scale_narrow.stdin`→fs027_staff_map_30 (wide 200×50); `fs027_unplaced.stdin`→fs027_staff_map_partial | **все EXIT=0**, `Сценарий завершён.` присутствует (5/5) |
| 19 | Стандартная модель у экрана | (baseline) | сценарии стартуют/играются; `.stdin` не изменялись |

**Все обязательные проверки Wave 13 — PASS.**

## Integration seam (PI-023)

- Шов `Scenario`→`GameStateFactory`→`CourierPool`/`Courier`/`Persistence` закреплён за одной задачей `T-87` (межзадачного seam нет). Production-путь подтверждён: `DomainInvariantsTests` (per-side пул/плечи/изоляция/детерминизм) + TTY 5 сценариев (exit 0) + save JSON per-side v3.

## Готовность Wave 14 (T-79–T-83)

- Foundation достаточен: `GameState` даёт `HqZoneBlueId/HqZoneRedId`, `OwnHqZoneId(side)`, `OwnCourierCount(side)`, `OwnCourierLossProbability(side)`, per-side report-loss; `Courier.Faction`; `CourierPool` обрабатывает очередь/потери по стороне (`player`→`enemy`); persistence v3 per-side. `Scenario` несёт все per-side поля; 5 сценариев мигрированы.
- Скрытых зависимостей не выявлено: `Arbiter`/`EnemyDoctrine`/резолверы/`Console` **не тронуты** `T-87`, поэтому Wave 14 (`T-79`/`T-80`) владеет ими штатно (доктрина/изоляция знания/Red-recon). Stale `task/T-79@0613562` не использован; T-79 пересоздаётся от Wave 14. Wave 14 может стартовать от результата Wave 13.

## Merge ветки волны в основную

- **Подготовлено:** merge `wave/13-fs028-v05-foundation@3638cd9` → `master@db58aff` на `verifier/wave13-merge-r1`, merge-коммит **`d7715ea2ec77073ce8ae2e1ff5ab678d1b1ef05b`** (parents `db58aff` + `3638cd9`; author/committer `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`), затем report-коммит.
- `master` на момент проверки = `db58aff`; merge чистый, fast-forward возможен (первый родитель = `db58aff`).
- **Применение к `master`:** см. Status Envelope. По `process-contract §5.1` при грязном primary ff выполняется на чистом `master`-checkout (`git merge --ff-only verifier/wave13-merge-r1`).

## Итоги

- **Build/test:** `0/0`; `272/272`; фильтр `183/183`.
- **strict-схема:** `hqZoneBlue`/`hqZoneRed` + `courierPool.blue/red` обязательны; alias `hqZone`/legacy-дефолт отклоняются; 5 сценариев мигрированы (только поля штабов/пулов).
- **per-side:** `Courier.Faction`, `T_leg`/`T_leg_back` от своего HQ, изоляция пулов, `player`→`enemy`, per-side потери.
- **persistence v3:** round-trip per-side; v2-сейвы отклоняются (`NotSupportedException` с версией).
- **Pathspec:** нет новых типов/проектов/конфиг-ключей (кроме per-side полей схемы); `AGENTS.md`/`rules.md`/`friction.json`/`reports.json` не изменены; ownership соблюдён.
- **Детерминизм:** 4 сценария TTY идентичны; test_01 — идентичен save JSON (содержимое), различие только в timestamp-имени файла сейва.
- **PI-024/PI-037/PI-042:** известных нарушений `rules.md` v0.5 на production-пути нет.
- **Вердикт:** `wave_passed`; merge-коммит `d7715ea` (ff-цель `master`); `master` финализируется ff на чистой сессии.
