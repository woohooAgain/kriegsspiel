# Отчёт волны Wave 14 — FS-028 финал: знание, доктрина, интеграция и приёмка

- **Дата:** 2026-12-09
- **Ветка волны / target:** `wave/14-fs028-ai-doctrine@63d5790b435485cc24d13002beb95c77a2186c66` (база волны `master@8353b0bee654867bdaa7ece8ff4ac9eda337e16e`)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r15 — карта волн `:1508`, сценарий/критерий Wave 14 `:1547-1574`, карточки `T-79`–`T-83` (`:1631+`), launch-план; PI-036 self-check.
- **Спека:** `FS-028` v0.5 (C1–C6); **канон:** `rules.md` v0.5; **impact-list** (M1–M8, §7.3); **Gate:** `verifier-gate-fs028-r2.md`.
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave14-r1`, `verifier/wave14-merge-r1` (от `master@8353b0b`; merge-коммит `aadb01b`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave14-merge-r1`.
- **Вердикт волны:** `wave_passed` — C1–C6/M1–M8 подтверждены; изоляция сторон, детерминизм, persistence v3, регрессии Wave 13/FS-027 зелёные.

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи |
|---|---|---|---|---|
| `T-79` — модель знания и детерминированная доктрина (C3) | merged | `task/T-79-ai-knowledge-v05@2a5cb8e` → `wave@277f0d3` | verified | `task-T-79-ai-knowledge-model.md` |
| `T-80` — изоляция знания и Red-донесения (C1/C2/C5) | merged | `task/T-80-ai-doctrine@53e8c88` → `wave@34901b7` | verified | `task-T-80-ai-side-isolation.md` |
| `T-81` — production wiring, сценарий, fixture | merged | `task/T-81-production-wiring-doctrine-scenario@384c4f9` → `wave@fcf7a49` | verified | `task-T-81-production-wiring-doctrine-scenario.md` |
| `T-82` — фильтрация Red-донесений/логистики в UI игрока (C5/C6) | merged | `task/T-82-enemy-report-filtering@6f3ba1c` → `wave@bafdb33` | verified | `task-T-82-enemy-report-filtering.md` |
| `T-83` — приёмка C4/C6, persistence, TTY-детерминизм | merged | `task/T-83-acceptance@3be5580` → `wave@32e24e4` | verified | `task-T-83-acceptance.md` |

## Ownership и последовательность

- G1=`T-79`,`T-80` → G2=`T-81` → G3=`T-82` → G4=`T-83` (последовательно по зависимостям). Дифф `8353b0b..wave` — 25 файлов: `Core/Arbitration/{EnemyDoctrine,Arbiter}.cs`, `Console/{Startup/GameLoop,Commands/JournalRenderer,ReportRenderer,SituationCommand}.cs`, новый `Content/scenarios/fs028_ai_doctrine.json`, fixtures `fs028_ai.stdin`/`fs028_acceptance.stdin`, тесты (`EnemyDoctrineTests`, `ArbiterIntegrationTests`, `DomainInvariantsTests`, `FogOfWarTests`, `ContentLoaderTests`, `ReportTests`, `PersistenceTests`), отчёты/handoff. `friction.json`/`reports.json`/`test_01.json`/`crossing_01.json`/`AGENTS.md`/`rules.md` не тронуты.
- Атрибуция §8: код — `implementer`; merges/reports — `verifier`. Коммитов в `master`/чужие ветки нет.

## Wave-проверка (по сценарию architect r15; worktree `/tmp/opencode/ks-verifier-wave14-r1`, содержимое == `wave@63d5790`)

| # | Проверка | Команда/ref | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (полные) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 294, Skipped: 0, Total: 294** |
| 3 | Фильтр сценария | `--filter "EnemyDoctrineTests|ArbiterIntegrationTests|DomainInvariantsTests|FogOfWarTests|ContentLoaderTests|ReportTests|PersistenceTests"` | **203/203 passed** |
| 4 | Нет новых типов (PI-025) | `git diff 8353b0b..HEAD -- '*.cs' \| grep '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | **пусто (exit 1)** |
| 5 | Нет новых/изменённых проектов | `git diff … --name-only -- '*.slnx' '*.csproj'` | **пусто (exit 0)** |
| 6 | `AGENTS.md`/`rules.md` не изменены | `git diff … --name-only -- AGENTS.md docs/gameDocs/rules.md` | **пусто (exit 0)** |
| 7 | `test_01`/`crossing_01`/config не изменены | `git diff … --name-only -- Content/scenarios/{test_01,crossing_01}.json Content/{friction,reports}.json` | **пусто (exit 0)** |
| 8 | **C3** `EnemyDoctrineInput` без скрытой истины | `EnemyDoctrineInput` = Faction/Minute/EndMinute/`EnemyUnitView`/`EnemyZoneView`/`EnemyObservation`/`EnemyObjectiveView`; `EnemyDoctrineTests.Input_DoesNotExposeHiddenTruthTypes` | нет `GameState/Unit/Zone`; зелёный |
| 9 | **C3** доктрина детерминирована/наблюдение-driven | `Author_SameSeed_IsDeterministic`, `Author_DoesNotDependOnHiddenTruth`, `Author_DeliveringRedObservation_ChangesPlan`, `Author_IgnoresObservationsFromOtherFaction`, `Author_UnknownAdjacentZone_ChoosesRecon_NotBlindMove`, `Author_DistributesUnitsAcrossTargetZones`, `EnemyObservation_FromReport_ExposesOnlyReportedKnowledge` | зелёные |
| 10 | **C1/C2/C5** изоляция знания | `FogOfWarTests.Knowledge_DoesNotExposeHiddenUnitOrZoneTruth`; `PersistenceTests.RoundTrip_KeepsRedReportsInJournal_WithoutAddingEnemyKnowledge` | Red-донесение в `DeliveredReports`, `state.Knowledge` не меняется; Blue-донесение знание обновляет; зелёные |
| 11 | **C4/M5** доставка по стороне | `ReportTests.Delivery_ArrivesAt_EqualsEventMinutePlusLegBack_ToOwnSideHq`, `Delivery_RedReport_KeepsSourceFaction_AndUsesRedHqLegBack`, `Delivery_RedReport_DoesNotMergeWithBlue_AndKeepsConfidence` | `ArrivesAt == EventMinute + TLegBack(→ownHQ)`, Red `SourceFaction==Red`; зелёные |
| 12 | **M2/M3** per-side пул/плечо | `DomainInvariantsTests.CourierLegs_UseOwnSideHq_NotOtherSideHq`, `ReportLegBack_IsResolvedToOwnSideHq`, `CourierPools_AreIsolatedPerSide_NoCrossSideContention`; `ArbiterIntegrationTests` (Red-приказ не меняет Blue) | зелёные |
| 13 | **M8** persistence v3 per-side | `PersistenceTests.RoundTrip_PreservesPerSideHqPoolsAndCourierFaction`, `Deserialize_RejectsLegacyV2Schema_WithVersionInMessage` | round-trip per-side; v2 отклонён с версией; зелёные |
| 14 | strict-сценарий `fs028_ai_doctrine` | `ContentLoaderTests` (загружается, objectives только HoldZone, sum weight 1.0, Warnings пуст, Blue/Red units, EndMinute×30) | зелёный; сценарий задаёт `hqZoneBlue`+`hqZoneRed`+`courierPool.blue/red` |
| 15 | **C6/UI** фильтрация Red (TTY `fs028_ai`) | `script … fs028_ai.stdin`; grep экранов | **EXIT=0**, `Сценарий завершён.`; `2-й батальон противника`/`разъезд противника`/`CourierLost`/`красные` — **0**; меню/`ШТАБНАЯ КАРТА`/журнал присутствуют |
| 16 | **C6/M7** TTY-детерминизм `fs028_ai` ×2 | 2 прогона, ANSI/`Script`-нормализация | **IDENTICAL** |
| 17 | **C6/M8** приёмка TTY `fs028_acceptance` ×2 | `fs028_acceptance.stdin`; `ОБСТАНОВКА`→`ЖУРНАЛ`→`КАРТА`→`ВРЕМЯ`×2→`СОХРАНИТЬ`→`ЗАГРУЗИТЬ`→`ВЫЙТИ` | **EXIT=0**, `Сценарий завершён.`, `Сохранение загружено.`; Red-leak в экранах **0**; два `saves/*.json` после нормализации имени — **IDENTICAL**; save содержит `schemaVersion`/`hqZoneBlueId`/`hqZoneRedId`/`faction`/`deliveredReports` (`sourceFaction:"Red"`×14) |
| 18 | Регрессии Wave 13 / FS-027 | TTY `test_01`, `crossing_01`, `fs027_map_grid`→crossing_01, `fs027_scale_narrow`→fs027_staff_map_30 (wide), `fs027_unplaced`→fs027_staff_map_partial | **5/5 EXIT=0**, `Сценарий завершён.`; `ШТАБНАЯ КАРТА`/`Не размещено`/`Компактный режим` на месте |

**Все обязательные проверки Wave 14 — PASS.**

## Integration seam (PI-023)

- `T-87`→`T-79`/`T-80` (per-side состояние/пул → доктрина/изоляция), `T-79`→`T-81` (модель получает `Observations` из `DeliveredReports` Red), `T-80`→`T-81`/`T-82` (изоляция знания/логистики→UI), `T-81`→`T-82` (сценарий/fixture), `T-82`→`T-83` (TTY-приёмка) — каждый шов подтверждён TTY/тестом: `GameLoop.AuthorEnemyOrders` собирает `Observations` только из Red-донесений (#8 evidence), `GameLoop` печатает `result.NewReports.Where(SourceFaction==Blue)` (#15), `ReportRenderer`/`SituationCommand`/`JournalRenderer` фильтруют `SourceFaction==Blue` (Red-логистика/донесения скрыты).

## Регрессия Wave 13 foundation и FS-027

- Wave 13 (v0.5 foundation) не нарушена: 294 теста зелёные (включая M1–M4/M7/M8, `ContentLoaderTests` 5 сценариев strict, per-side пул/плечи); TTY `test_01`/`crossing_01` exit 0; save JSON per-side v3.
- FS-027 (штабная карта) не нарушена: TTY `fs027_map_grid`/`fs027_scale_narrow`/`fs027_unplaced` exit 0, `ШТАБНАЯ КАРТА`/`Не размещено`/`Компактный режим` присутствуют; `MapRenderer`/`Fixture`-контент FS-027 не тронуты.

## Наблюдения (не блокируют)

- Известный `T-83`-шум `dotnet run` в одном TTY-прогоне — **не игровой**; на повторе все 4 fs028-прогона (`fs028_ai`/`fs028_acceptance` ×2) завершились `EXIT=0`/`Сценарий завершён.`.
- `saves/*.json` содержат Red-донесения (`sourceFaction:"Red"`) — это корректно (общий журнал состояния), экраны игрока их не показывают (проверено grep = 0).

## Merge ветки волны в основную

- **Подготовлено:** merge `wave/14-fs028-ai-doctrine@63d5790` → `master@8353b0b` на `verifier/wave14-merge-r1`, merge-коммит **`aadb01b64154a285d153722a2a46bd249772b049`** (parents `8353b0b` + `63d5790`; author/committer `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`), затем report-коммит.
- `master` на момент проверки = `8353b0b`; merge чистый, fast-forward возможен (первый родитель = `8353b0b`).
- **Применение к `master`:** см. Status Envelope. По `process-contract §5.1` при грязном primary ff выполняется на чистом `master`-checkout (`git merge --ff-only verifier/wave14-merge-r1`).

## Итоги

- **Build/test:** `0/0`; `294/294`; фильтр `203/203`.
- **C1–C6 / M1–M8:** подтверждены (знание/изоляция, доктрина детерминирована и наблюдение-driven, per-side доставка/пулы/логистика, UI-фильтрация Red, persistence v3, save/load детерминизм).
- **Pathspec:** нет новых типов/проектов/конфиг-ключей; `AGENTS.md`/`rules.md`/`friction.json`/`reports.json`/`test_01`/`crossing_01` не изменены.
- **PI-024/PI-037/PI-042/PI-043:** известных нарушений `rules.md` v0.5 на production-пути нет (скрытая истина/Red-логистика не утекают в экраны игрока).
- **Регрессии:** Wave 13 foundation и FS-027 — зелёные.
- **Вердикт:** `wave_passed`; merge-коммит `aadb01b` (ff-цель `master`); `master` финализируется ff на чистой сессии.
