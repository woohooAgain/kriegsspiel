# Отчёт волны Wave 8 — cleanup/docs (удаление scaffolding + документация v0.4), повторная проверка r2

- **Дата:** 2026-12-08
- **Ветка волны / target:** `wave/8-cleanup-docs@fa6cd7e1e8383f3a61c1d9d97c03f227f54625e6` (база волны `master@c613f50358d1735ee21ccff0b93b9486dd76ba4b`, не двигался)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r12 — сценарий/критерий `:202,219-227`, карта волн `:144`, карточки `T-72`/`T-73`; triage W8-1 `:63-80`; launch-план r12 `:1077-1082`.
- **Предыдущий wave-отчёт (r1, `wave_failed`):** `docs/projectDocs/reports/wave-8-report.md` @ `verifier/wave8-mainline-merge-r1@cceddfb`.
- **Аудит `TD-001`:** `docs/projectDocs/reports/handoffs/rules-auditor-TD-001-r1.md` @ `rules-auditor/TD-001-r1@67c51a5` (`needs_change`, v0.4 zone-only).
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave8-r2`, `verifier/wave8-mainline-merge-r2` (от `master@c613f50`; merge-коммит `c96474e`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave8-mainline-merge-r2` (коммит отчёта — см. Status Envelope).
- **Вердикт волны:** `wave_passed` — все обязательные проверки r12 зелёные; блокеры r1 (`W8-1`/`TD-001`) закрыты owning-задачами `T-72`/`T-73`.

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-65` — удаление extended-scaffolding | merged per-task | `task/T-65-extended-scaffolding-removal@43de1cd` → `wave@cfa35e8` | verified | `task-T-65-extended-scaffolding-removal.md` | Остаток W8-1 закрыт `T-72`. |
| `T-66` — документация v0.4 (`docs-maintainer`) | merged per-task | `task/T-66-docs-v04@8f77179` → `wave@aebd892` | verified | `task-T-66-docs-v04.md` | Docs-only diff; `AGENTS.md`/`rules.md` не тронуты. |
| `T-72` — закрытие W8-1 (`fact key`/противоречия, `ReportKind`/`GameEvent`/конфиг, `VictoryThreshold`/`TD-003`) | merged per-task | `task/T-72-v04-residuals@4fbbcd7` → `wave@0d152ee` | verified (r2 после ownership-фикса r11) | `task-T-72-v04-residuals.md` | Negative-list W8-1 пуст; delivery `eventMinute + T_leg_back`; `TD-003` закрыт. |
| `T-73` — `TD-001` zone-only цели (`crossing_01` + `ObjectiveType`/`ObjectiveEvaluator`) | merged per-task | `task/T-73-zone-only-objectives@2c1628a` → `wave@9e06ee3` | verified | `task-T-73-zone-only-objectives.md` | `crossing_01` = `HoldZone` B3 w=1.0; `ObjectiveType` = `{HoldZone}`; `TD-001` закрыт. |

## Параллелизм и ownership

- Launch-план G1=`T-65` → G2=`T-66` → G3=`T-72` (корректирующая после `wave_failed` W8-1) → G4=`T-73` (строго после merge `T-72`); batch не применялся, каждая задача merged per-task.
- Ownership: `T-72` — сквозная механика `fact key` (Domain/Content/Console/Persistence/Tests/`Content/*.json`), ownership-дельта r11 (3 файла-фиксапа) согласована; `T-73` — `Content/Objective.cs`, `ObjectiveEvaluator`, `ContentLoader` objective-валидация, `crossing_01.json`, `Objective/ContentLoader` тесты. Пересечений внутри волны нет.
- Атрибуция §8: коммиты `c613f50..wave` — авторы `architect` (plan r9–r12), `implementer` (`T-65`/`T-72`/`T-73` код+handoff), `docs-maintainer` (`T-66`), `verifier` (merge/report-коммиты). Коммитов в `master`/чужие ветки нет (`master` = `c613f50`).

## Post-merge проверки по задачам (в контексте ветки волны)

- `T-65`/`T-66`/`T-72`/`T-73` merged `--no-ff` в `wave/8-cleanup-docs` (`cfa35e8`, `aebd892`, `0d152ee`, `9e06ee3`); post-merge сборка/тесты зелёные (см. ниже). `T-72` post-merge `210/210`; `T-73` и волновой итог `214/214`.

## Wave-проверка (по сценарию architect r12, на ветке волны; worktree `/tmp/opencode/ks-verifier-wave8-r2`, содержимое == `wave/8-cleanup-docs@fa6cd7e`)

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (полные) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 214, Skipped: 0, Total: 214** |
| 3 | Нет новых/изменённых проектов | `git diff --name-only c613f50..wave/8-cleanup-docs -- '*.slnx' '*.csproj'` | пусто (exit 0) |
| 4 | Нет новых объявлений типов (PI-025) | `git diff c613f50..wave/8-cleanup-docs -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | пусто (exit 1) |
| 5 | Нет `*/Mvp/*` | `git diff --name-only … \| grep '/Mvp/'` | пусто (exit 1) |
| 6 | `AGENTS.md`/`rules.md` не изменены | `git diff --name-only c613f50..wave/8-cleanup-docs -- AGENTS.md docs/gameDocs/rules.md` | пусто (exit 0) |
| 7 | **W8-1 negative-list `fact key`/противоречия** | `git grep -nE 'FactKey\|factKey\|Conflicting\|OnlyConflicting\|KnowledgeClaim\|\.Versions\b\|Contradiction' -- '*.cs' '*.json'` | **пусто (exit 1)** |
| 8 | **W8-1 negative-list residual `ReportKind`** | `git grep -nE 'ReportKind\.(CivilianRumor\|Interrogation\|Loss\|Contradiction\|CombatResult)\|"(…)"' -- '*.cs' '*.json'` | **пусто (exit 1)** |
| 9 | **W8-1 negative-list residual `GameEvent`** | `git grep -nE 'EdgeDestroyed\|CamouflageRevealed\|GuardRelieved\|OrderSuperseded\|ZoneControlChanged' -- '*.cs' '*.json'` | **пусто (exit 1)** |
| 10 | **W8-1 negative-list конфигурации** | `git grep -nE '"…(courierReplacementMinutes\|…\|observerError\|querySilenceMinutes\|impossibleReactionPenaltyMinutes\|factKey)"' -- Content/friction.json Content/reports.json` | **пусто (exit 1)** |
| 11 | Модель/loader без удалённых конфиг-типов | `git grep -nE 'OrderParameters\|ReconParameters\|…\|PerBranch\|MissingReportTime' -- '*.cs' '*.json'` | пусто (exit 1) |
| 12 | `VictoryThreshold` (`TD-003`) отсутствует | `git grep -n 'VictoryThreshold' -- '*.cs' '*.json'` | пусто (exit 1) |
| 13 | Delivery без `BaseDelayMinutes/JitterMinutes` | `git grep -nE 'BaseDelayMinutes\|JitterMinutes' -- '*.cs'` | пусто (exit 1) |
| 14 | Точный `ReportKind`-набор | `Report.cs` enum + `ReportTests.ReportKind_MatchesV04Set` | `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon` |
| 15 | Точный key-set `Content/friction.json` | файл + `ContentLoaderTests.Load_RepositoryFriction_ExactV04KeySet` | `hq.{courierLossBase,couriers,defaultDeliveryTimeMinutes,defaultReturnTimeMinutes,reportLossBase}`, `combat.position.{attack,defense,march}`, `combat.terrainDefenseFactor` |
| 16 | `Content/reports.json` без residual kinds/`factKey` | файл + `ContentLoaderTests.Load_RepositoryReports_ExactV04KindsWithoutLegacyPlaceholders` | kinds = `Arrival, Contact, Impossible, Request, Status`; `factKey`/`CombatResult` отсутствуют |
| 17 | Delivery `eventMinute + T_leg_back` | `ExecutionResolverTests` (`DeliveryMinute == EventMinute + 5`) | строки 194/214/263: `362+5`, `360+5` — ок |
| 18 | Knowledge без слияния/приоритизации | `ReportTests.Knowledge_LatestReportOverwritesZoneWithoutKeepingVersions` | зелёный (в прогоне #2) |
| 19 | **TD-001 zone-only контент** | `git grep -nE '"type"\s*:\s*"(PreserveStrength\|DelayEnemy\|DisableEnemyStrength\|NoEnemyCombatEffectiveInZone\|EvacuateCivilians\|BlockEvacuation)"' -- 'Content/scenarios/*.json'` | **пусто (exit 1)**; `crossing_01` = `[{ "type":"HoldZone","zone":"B3","weight":1.0 }]` |
| 20 | TD-001 non-zone `ObjectiveType`/`StrengthState` | `git grep -nE 'ObjectiveType\.(PreserveStrength\|…)' -- '*.cs'`; `git grep -n 'StrengthState' -- '*.cs'` | оба **пусто (exit 1)** |
| 21 | TD-001 `Objective.cs` без non-zone полей | `git grep -nE '\b(Unit\|TargetFaction\|UntilMinute\|MinPercent\|Minutes\|ControlMinutes\|ControlStateWeights)\b' -- …/Objective.cs` | пусто (exit 1); поля `Type/Zone/Weight`; `ObjectiveType` = `{HoldZone}` |
| 22 | TD-001 zone-only evaluator (тест) | `ObjectiveEvaluatorTests` (`ObjectiveType_IsExactlyHoldZone`, `ObjectiveWithoutZone_IsFailedAndContributesZero`, `Score_IsWeightedSum…`, `ContestedState_CountsHalfScore`) | зелёные |
| 23 | TD-001 zone-only loader (тест) | `ContentLoaderTests` (оба сценария: single `HoldZone`, `Sum(Weight)=1`, зона существует; `Load_NonZoneObjectiveType_Throws`) | зелёные |
| 24 | TTY smoke `test_01` | `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/w8-r2-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin` | **EXIT=0**, `Сценарий завершён.` присутствует |
| 25 | TTY smoke `crossing_01` | `… -- --Scenario crossing_01 … /tmp/opencode/w8-r2-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` | **EXIT=0**, `Сценарий завершён.` присутствует |
| 26 | Детерминизм `test_01` (`T-67`) | два прогона `test_01`, сравнение `saves/*.json` (нормализация имени) | **IDENTICAL** (`saves/20261208_090612.json` vs `…090559.json`) |

Итог проверок: основная часть (1–26) — **PASS**. Фильтрованный прогон `ReportTests|ContentLoaderTests|ObjectiveEvaluatorTests|DomainInvariantsTests|ExecutionResolverTests|FogOfWarTests` — `120/120` passed.

## Закрытие блокеров r1 (PI-024)

- **W8-1** (`fact key`/противоречия, residual `ReportKind`/`GameEvent`, extended/мёртвые ключи конфигурации, delivery, `VictoryThreshold`) — закрыт owning-задачей `T-72` (negative-list #7–#13 пусты; точные enum/config key-set #14–#16; delivery #17). «Заметки» более не используются как закрытие.
- **TD-001** (non-zone `PreserveStrength` в `crossing_01` против zone-only `rules.md §1 п.5/§7`) — закрыт owning-задачей `T-73` (проверки #19–#23). Канон `rules.md` не менялся.

## Merge ветки волны в основную

- **Подготовлено:** merge `wave/8-cleanup-docs@fa6cd7e` → `master@c613f50` на ветке `verifier/wave8-mainline-merge-r2` merge-коммитом **`c96474ec660a77c6d1d83fe39b74b613ac17c0b3`** (parents `c613f50` + `fa6cd7e`; author/committer `verifier@kriegsspiel.local`, trailer `Made-by-Agent: verifier`), затем report-коммит.
- `master` на момент проверки = `c613f50`; merge чистый (без конфликтов), fast-forward возможен (первый родитель = `c613f50`).
- **Применение ff к `master`:** см. Status Envelope. Ограничение окружения: primary checkout `master@c613f50` содержит незакоммиченные правки (в т.ч. `docs/projectDocs/{structure,todo}.md`), пересекающиеся с диффом волны; по `process-contract §5.1` primary — read-only (stash/reset запрещены), поэтому ff `master` применяется на чистом `master`-checkout силами orchestrator; ветка `verifier/wave8-mainline-merge-r2` готова к `git merge --ff-only`.

## Ретро процесса (вклад process-master / факты участников)

- **Низкое:** r1 → r2 потребовал двух корректирующих задач (`T-72`, `T-73`) и двух plan-правок (r9–r12); основной источник — broad-критерий `T-65` против замкнутого списка machine-токенов. В r12 это устранено machine-checkable negative-list + exact enum/config key-set тестами (проверки #7–#16), что исключает повторный «Заметки вместо owning-фикса».
- **Низкое:** ветка волны удерживалась checkout'ом в arch-verifier worktree; per-task merge выполнялся на собственных ветках с ff ветки волны владельцем checkout'а — соответствует §5.1.
- **Низкое:** ff `master` из этого запуска технически заблокирован грязным primary (harness-правки, совпадающие с диффом волны); финальный ff — на чистой master-сессии orchestrator.

## Итоги

- **Build/test:** `0/0`; `214/214`.
- **Pathspec (нет новых проектов/типов, нет `*/Mvp/*`):** чисто.
- **W8-1 negative-list:** пуст (`fact key`/противоречия, residual `ReportKind`/`GameEvent`/конфигурация, `VictoryThreshold`).
- **TD-001 zone-only:** контент (`crossing_01` = `HoldZone` B3 w=1.0), enum (`{HoldZone}`), evaluator/loader zone-only, тесты — подтверждены.
- **Docs (`T-66`):** консистентны; `AGENTS.md`/`rules.md` не изменены.
- **TTY/детерминизм:** `test_01` и `crossing_01` — exit 0, `Сценарий завершён.`; два `test_01` — идентичные `saves/*.json`.
- **Вердикт:** `wave_passed`; merge-коммит `c96474e` (ff-цель `master`); `master` финализируется ff на чистой сессии.
