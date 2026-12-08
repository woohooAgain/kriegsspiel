# Handoff: architect — plan-fix v0.5 для FS-028/FS-029 (plan_revision r15)

- **Роль:** architect
- **Раунд:** r1 (plan-fix v0.5)
- **Цель:** актуализировать план r14 под `rules.md` v0.5 (у каждой стороны собственный `hqZone_s` и пул `K_s`, strict-схема без legacy-дефолта, скрытая Red-логистика), добавить обязательную миграцию контента/тестов и повторно пройти gate.
- **Режим:** plan-fix; код/тесты/контент/`rules.md`/`AGENTS.md`/спеки не меняются.
- **Ветка/worktree:** `arch/fs028-029-v05-fix-r1`, `/tmp/opencode/ks-arch-fs028-029-v05-fix-r1`, база `master@6e9de5d` (merge канона v0.5).
- **Артефакты:** `docs/projectDocs/todo.md` (plan_revision `r15`) + этот handoff. Коммит — в Status Envelope.

## 1. Основание

- Канон: `docs/gameDocs/rules.md` v0.5 (N-10) @ `master@6e9de5d`; `§1 п.1/п.3/п.6`, `§2` (P-01, порядок штабов `player`→`enemy`), `§4` (пулы/плечи/видимость логистики), `§5`, `§6` (донесения в штаб своей стороны; изоляция знания/видимости), `§7` (без изменений).
- Impact-list: `docs/projectDocs/reports/handoffs/rules-auditor-enemy-hq-r1.md` §6–§7 (P-1…P-18, M1–M8, миграция §7.3).
- Решения пользователя: `hqZoneBlue`/`hqZoneRed`; пул по стороне `courierPool.blue/red`; строгая валидация (alias `hqZone` и legacy-дефолт не принимаются); Red-логистика/донесения скрыты от player.
- Спека FS-028 актуализируется `analyst` параллельно; настоящий plan-fix опирается на impact-list, спеку не правит.

## 2. Структурное решение плана

- **Новая foundation-задача `T-87` (Wave 13)** — единый ownership v0.5-фундамента, чтобы исключить межзадачный шов `Scenario`↔`GameState`↔`CourierPool`↔`Persistence`:
  - `Scenario`/`ContentLoader`/`ScenarioBundle` (strict-схема, per-side поля, отказ от `hqZone`/`ApplyScenarioDefaults`);
  - `GameState`/`Courier`/`CourierPool`/`IReportNarrator` (два штаба, `Courier.Faction`, пулы/плечи по стороне);
  - `Persistence/**` (схема v3: два HQ, пулы сторон, сторона курьера);
  - 5 сценариев `Content/scenarios/*.json` (только поля штабов/пулов);
  - `ContentLoaderTests`/`PersistenceTests`/`DomainInvariantsTests`/`TransmissionResolverTests`/`UnderstandingResolverTests`/`ReportTests`/`ArbiterIntegrationTests`/`EnemyDoctrineTests`/`Fixtures/TestContent` — механические v0.5-fixups + M1–M4/M7/M8.
- **`T-79`–`T-83` перенесены в Wave 14** (знание/доктрина/интеграция/приёмка) с зависимостью от `T-87`; Wave 15/16 FS-029 (`T-84`–`T-86`) сохранены. Это устраняет пересчёт волн FS-029 и сохраняет per-task зелёный build/test.
- **Миграция — отдельная `T-87`, а не расширение `T-81`:** strict-схема/loader/домен/persistence обязаны быть влиты до старта AI-задач; иначе `T-79`/`T-80` не соберутся и Wave 14 зависит от незапланированной задачи (P-16/P-17).
- **Сторона — существующий `Faction`** (`Blue`/`Red`), новый enum/тип не вводится (ограничение «new types forbidden»).
- **Старые пустые ветки не используются:** существующие `wave/13-fs028-ai-knowledge-foundation` и `task/T-79-ai-knowledge-model` @ `0613562` относятся к предыдущей попытке (без коммитов работ); план r15 создаёт `wave/13-fs028-v05-foundation` после `gate_passed`. Чужие ветки не удаляются/не переписываются.

## 3. Маппинг P-1…P-18 → правка плана

| P | Правка |
|---|---|
| P-1/P-2/P-3 | FS-028 ссылается на `rules.md` v0.5; убрано «enemy-HQ/пул не вводятся»; волны реализуют v0.5, канон не меняют. |
| P-4 | Удалён инвертированный `git grep 'enemyHq'`; добавлены положительные проверки `hqZoneRed`/`courierPool.red`/per-side. |
| P-5 | Проверка «у курьера нет стороны» заменена на `Courier.Faction` (M3). |
| P-6 | `T-80`/`T-87`: `K_s`, `ownHQ(side)`, раздельные пулы, strict-негативы M1–M4. |
| P-7 | `T-79`: дефицит **своего** пула, межсторонней конкуренции нет. |
| P-8 | Per-side домен/пул отнесён к `T-87` (единый ownership фундамента); `T-80` — Arbiter/изоляция + тесты. |
| P-9 | `T-81`: `fs028_ai_doctrine` в strict v0.5 (`hqZoneBlue`+`hqZoneRed`+оба пула). |
| P-10 | `T-87` владеет `Scenario`/`ContentLoader`/DTO; негативные loader-тесты — `T-87`. |
| P-11 | `T-82`: скрыта Red-логистика (курьеры/`CourierLost`/ETA/счётчики), не только тексты донесений; сторона — по `Faction`. |
| P-12 | `T-87`/`T-83`: persistence-схема расширяется до v3; round-trip `hqZoneRed`/пулов/стороны курьера; «схема не меняется» удалено. |
| P-13 | Launch-план: `base: master@6e9de5d`, `persistence_schema: extends`, `content_test_01_crossing_01: migrated to v0.5`. |
| P-14 | База пересчитана на `6e9de5d`; в критерии волн встроены M1–M8. |
| P-15 | Раздельные пулы + видимость только Blue (модель и UI). |
| P-16 | Schema/миграция — Wave 13 (`T-87`) до Wave 14. |
| P-17 | `T-87` владеет всеми 5 сценариями и связанными тестами. |
| P-18 | Acceptance-чеклист: «test_01/crossing_01 не меняются» → «мигрированы в v0.5 (только поля штабов/пулов)»; TTY-baseline пересчитан. |

## 4. Миграция контента (§7.3)

- 5 сценариев получают `hqZoneBlue` (прежний `hqZone`), `hqZoneRed`, `courierPool.blue` (прежние значения), `courierPool.red`.
- Значения `hqZoneRed`: `crossing_01`=`B4`, `test_01`=`OBJ`, `fs027_staff_map_10x10`=`E09`, `fs027_staff_map_30`=`Z30`, `fs027_staff_map_partial`=`P4` (красный стартовый узел; при отсутствии — ближайший нецелевой, tie-break `zoneId`; финальное значение и обоснование — в task-отчёте `T-87`).
- Red-пул: `count`/`p_*` = значения Blue, если task-отчёт не обоснует иное.
- `units`/`objectives`/`zones`/`edges`/`extensions.staffMap` и механика сценария не меняются (проверяется тестом на состав).
- TTY: существующие 5 `.stdin` проходят; изменения счётчиков/логистики фиксируются как новый baseline.

## 5. Судьба старых сейвов v0.4 (M8) — решение architect

- Схема сохранения расширяется: `PersistenceSchema.CurrentVersion` 2→3; в DTO/mapper — `HqZoneBlueId`/`HqZoneRedId`, per-side pool config, `Courier.Faction`.
- Старые сейвы v0.4 (`SchemaVersion == 2`) **не мигрируются**, а отклоняются `NotSupportedException` с сообщением, называющим версию (текущий `Validate` уже так делает).
- Продуктовый импорт/миграция старых сейвов — отдельный запрос; для gate-а не блокер (канон требует v0.5-полей). Если пользователь хочет миграцию — это отдельная задача, не додумывается.

## 6. Pre-gate self-check (PI-036) — итог r15

- База: Wave 13 `master@6e9de5d`; Wave 14 — `wave/13-fs028-v05-foundation`; Wave 15 — `wave/14-fs028-ai-integration-acceptance`; Wave 16 — `wave/15-fs029-render-foundation`.
- Критерий вердикта PI-024: скрытая истина/Red-донесения/Red-логистика/legacy-дефолт на production-пути — `failed`/`blocked`, не `passed`.
- Pathspec и negative-list обновлены (положительные per-side проверки вместо `enemyHq`/«Courier без стороны»).
- Ownership полный; `T-87` — foundation, `T-79`–`T-83` — Wave 14, `T-84`–`T-86` — Wave 15/16.
- TD cross-check: TD-009 не переоткрывается (persistence v3 — M8); TD-кандидат FS-028 имеет owning `T-87`/`T-80`/`T-81`/`T-82`/`T-83`.
- ID: `T-87` — следующий свободный после `T-86`; `T-67`–`T-86` не занимаются; `T-88+` не резервируются.

## 7. Ограничения

- Правки только `docs/projectDocs/todo.md` + этот handoff; код/тесты/контент/`rules.md`/`AGENTS.md`/спеки не менялись.
- `dotnet build/test` не запускались (doc-only plan-fix); фактическая реализация v0.5 — `T-87` и последующие задачи.
- FS-028 спека актуализируется `analyst`; при расхождении с v0.5 — `gate_failed` и эскалация `analyst`.

## 8. Ref

- Ветка: `arch/fs028-029-v05-fix-r1` (worktree `/tmp/opencode/ks-arch-fs028-029-v05-fix-r1`), база `master@6e9de5d`.
- Артефакты: `docs/projectDocs/todo.md` (`plan_revision: r15`), `docs/projectDocs/reports/handoffs/architect-fs028-029-v05-fix-r1.md`.
- Impact-list: `docs/projectDocs/reports/handoffs/rules-auditor-enemy-hq-r1.md` §6–§7.
