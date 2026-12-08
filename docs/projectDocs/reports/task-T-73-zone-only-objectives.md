# Отчёт задачи T-73 — TD-001: zone-only цели v0.4 (`crossing_01` + `ObjectiveType`/`ObjectiveEvaluator`)

- **T-73:** TD-001 zone-only цели v0.4 (Wave 8, корректирующая после `T-72`); карточка `docs/projectDocs/todo.md` r12 (`wave/8-cleanup-docs@d9c0f7c`, `:957-992`); критерий волны `wave/8-cleanup-docs@d9c0f7c` (`:202`, `:219-227`).
- **Волна / ветка волны:** Wave 8 — `wave/8-cleanup-docs` (база волны `master@c613f50`; база задачи `wave/8-cleanup-docs@d9c0f7c` = после merge `T-72`).
- **Ветка задачи / MR:** `task/T-73-zone-only-objectives@2c1628a` (код `56838d4`); handoff `docs/projectDocs/reports/handoffs/implementer-T-73-r1.md` (`@2c1628a`).
- **Раунды:** r1 (настоящая верификация), без замечаний.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** ветка `verifier/T-73-r1` (база `wave/8-cleanup-docs@d9c0f7c`), merge `9e06ee3`; хэш report-коммита — в Status Envelope.

## Выполнено (по пунктам «Что сделать» 1–6)

1. **Контент `crossing_01` zone-only:** `objectives` = `[{ "type": "HoldZone", "zone": "B3", "weight": 1.0 }]`; non-zone `PreserveStrength`/`unit`/`minPercent` удалены. Weight sum = 1.0; `WinThreshold` не задан → default `0.7` (`ObjectiveEvaluator.DefaultWinThreshold`); единственная цель w=1.0 даёт `Score ∈ {1.0, 0.5, 0.0}`, ≥0.7 достижимо только при `Achieved` (zone-контроль B3).
2. **`ObjectiveType` = `{ HoldZone }`:** удалены `PreserveStrength`/`DelayEnemy`/`DisableEnemyStrength`/`NoEnemyCombatEffectiveInZone`; `ControlState` сохранён (используется `ObjectiveCheck`).
3. **Non-zone поля `Objective` удалены:** `Unit`, `TargetFaction`, `UntilMinute`, `MinPercent`, `Minutes`, `ControlMinutes`, `ControlStateWeights`; остались `Type`, `Zone`, `Weight`. `VictoryThreshold` не возвращён (остаётся удалённым после `T-72`).
4. **`ObjectiveEvaluator` zone-only:** `StateScore` → `ZoneControl(objective.Zone)` при непустой зоне, иначе `(Failed, 0.0)`; `StrengthState` и non-zone ветка удалены; `Achieved 1.0 / Contested 0.5 / Failed 0.0` по `isCombatEffective`.
5. **`ContentLoader` zone-only:** `ValidateObjectiveTargets` требует существующую `Zone` (единственный тип `HoldZone`); удалены non-zone case/`RequireUnitRef`/проверки `ControlMinutes`/`TargetFaction`/`ControlStateWeights`, ставшие неиспользуемыми `Factions`/`ControlStates`/`ValidateEnumString` и `unitIds`; сумма весов = 1 сохранена; non-zone `type` отклоняется `JsonStringEnumConverter` (`ContentValidationException`).
6. **Тесты:** `ObjectiveEvaluatorTests` — `ObjectiveType_IsExactlyHoldZone`, `ObjectiveWithoutZone_IsFailedAndContributesZero`, существующий `Score_IsWeightedSumOfStateScores_AndUsesWinThreshold`/`ContestedState_CountsHalfScore` на zone-only целях; `ContentLoaderTests` — zone-only assertions `test_01`/`crossing_01` (single `HoldZone` B3 w=1.0, зона существует), `Load_HoldZoneWithoutZone_Throws`, `Load_NonZoneObjectiveType_Throws`; `TestContent` — `Objective` без non-zone полей.

## Изменённые/созданные файлы (ownership)

`git diff --name-status wave/8-cleanup-docs...task/T-73-zone-only-objectives` — только ownership `T-73`:

- `Content/scenarios/crossing_01.json`
- `Kriegsspiel.Core/Content/Objective.cs`
- `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`
- `Kriegsspiel.Core/Content/ContentLoader.cs`
- `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
- `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-73-r1.md` — процессный артефакт (не продуктовый ownership).

Вне ownership ничего не изменено: `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `tech-debt.md`, `Scenario.cs`, `Content/scenarios/test_01.json` и прочие сценарии, `Kriegsspiel.Console/**`, прочие тестовые классы — без правок. Новых `class|record|struct|interface|enum`/проектов нет.

## Проверки (evidence refs)

Все команды — в `/tmp/opencode/ks-verifier-T-73-r1` (дерево merge-коммита `9e06ee3` = `wave/8-cleanup-docs@d9c0f7c` + `task/T-73-zone-only-objectives@2c1628a`).

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты | `dotnet test Kriegsspiel.slnx` | **Failed: 0, Passed: 214, Skipped: 0, Total: 214** |
| 3 | Non-zone `type` в сценариях | `git grep -nE '"type"[[:space:]]*:[[:space:]]*"(PreserveStrength\|DelayEnemy\|DisableEnemyStrength\|NoEnemyCombatEffectiveInZone\|EvacuateCivilians\|BlockEvacuation)"' -- 'Content/scenarios/*.json'` | пусто (exit 1) |
| 4 | Non-zone `ObjectiveType` в коде | `git grep -nE 'ObjectiveType\.(PreserveStrength\|DelayEnemy\|DisableEnemyStrength\|NoEnemyCombatEffectiveInZone)' -- '*.cs'` | пусто (exit 1); все ссылки — только `ObjectiveType.HoldZone` |
| 5 | `StrengthState` | `git grep -n 'StrengthState' -- '*.cs'` | пусто (exit 1) |
| 6 | Non-zone поля `Objective` | `git grep -nE 'public .* (Unit\|TargetFaction\|UntilMinute\|MinPercent\|Minutes\|ControlMinutes\|ControlStateWeights) \{' -- Kriegsspiel.Core/Content/Objective.cs` | пусто (exit 1) |
| 7 | Non-zone JSON-поля целей | `git grep -niE '"(minPercent\|unit\|targetFaction\|untilMinute\|minutes\|controlMinutes\|controlStateWeights)"[[:space:]]*:' -- 'Content/scenarios/*.json'` | пусто (exit 1) |
| 8 | Остатки loader | `git grep -n 'ValidateEnumString\|RequireUnitRef\|ControlStateWeights\|ControlMinutes\|TargetFaction\|MinPercent\|UntilMinute' -- '*.cs' '*.json'` | пусто (exit 1) |
| 9 | Zone-only enum/scoring/weight-sum тесты | `ObjectiveEvaluatorTests.ObjectiveType_IsExactlyHoldZone`/`ObjectiveWithoutZone_IsFailedAndContributesZero`/`Score_IsWeightedSumOfStateScores_AndUsesWinThreshold`; `ContentLoaderTests` `Load_RepositoryScenarios_V04` (оба сценария: `Sum(Weight)=1.0`, только `HoldZone`, зона существует)/`Load_HoldZoneWithoutZone_Throws`/`Load_NonZoneObjectiveType_Throws` | зелёные (часть прогона #2) |
| 10 | `crossing_01` содержимое | `git show HEAD:Content/scenarios/crossing_01.json` | `objectives` = `[{ "type": "HoldZone", "zone": "B3", "weight": 1.0 }]`; `WinThreshold` отсутствует → default 0.7 достижим zone-only |
| 11 | Проекты/типы | `git diff wave/8-cleanup-docs...task/T-73-zone-only-objectives --name-only -- '*.slnx' '*.csproj'`; `git diff ... -- '*.cs' \| grep -E '^\+[^+].*\b(class\|record\|struct\|interface\|enum)\b'` | пусто (exit 1) |
| 12 | `AGENTS.md`/`rules.md` | `git diff wave/8-cleanup-docs...task/T-73-zone-only-objectives -- AGENTS.md docs/gameDocs/rules.md` | пусто (exit 0, без diff) |
| 13 | `TD-003` не откатан | `git grep -n 'VictoryThreshold' -- '*.cs' '*.json'` | пусто (exit 1) |
| 14 | TTY smoke `crossing_01` | `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/w8-t73-verifier-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` | **EXIT=0**, лог содержит `Сценарий завершён.`, меню/ОБСТАНОВКА/ЖУРНАЛ отрисованы |
| 15 | Атрибуция задачи | `git log --format='%ae' d9c0f7c..HEAD` | `implementer@kriegsspiel.local`, `verifier@kriegsspiel.local`; merge `9e06ee3` — author/committer `verifier` + trailer `Made-by-Agent: verifier` |

Ограничения: TTY-лог и keystroke-fixture остаются в `/tmp/opencode` / репозитории (fixture — `Kriegsspiel.Console/Fixtures/crossing_01.stdin`, владелец `T-62`); прогон воспроизводим командой #14. `dotnet test` вывел предупреждение VSTEST о необнаруженной `VSTEST_ARTIFACTS_DIRECTORY` (не влияет на результат).

## Верификация (verifier)

- **Вердикт: verified.**
- **Замечания/раунды:** нет; ownership строго в границах карточки `T-73`; критерии TD-001 (`crossing_01` zone-only, `ObjectiveType = {HoldZone}`, удаление non-zone полей/evaluator/loader-веток, negative greps пусты, zone-only scoring/weight-sum тесты, TTY `crossing_01` exit 0) подтверждены воспроизводимыми командами.
- **Merge в ветку волны:** выполнен `--no-ff` (`9e06ee3`) на ветке `verifier/T-73-r1`, база — `wave/8-cleanup-docs@d9c0f7c`. Ветка волны **не сдвинута на месте**: `wave/8-cleanup-docs` checkout'нута в чужом worktree `/tmp/opencode/ks-arch-wave8-r9-sync` (architect, чисто, `@d9c0f7c`); по §5.1 ветку, занятую другим worktree, verifier не переключает. Требуется fast-forward `wave/8-cleanup-docs` → `9e06ee3` (report-commit — поверх, см. Status Envelope) силами владельца worktree/orchestrator; после этого волновая проверка продолжится на ветке волны.
- **Post-merge сборка/старт:** `dotnet build` — succeeded (0/0); `dotnet test` — 214/214; TTY `crossing_01` — exit 0, `Сценарий завершён.` (на дереве merge-коммита).

## Процесс (трение)

- `git grep` в worktree до merge смотрит рабочее дерево (старую ревизию); greps выполнены по ref задачи (`git grep <pattern> task/T-73-... -- paths`). Оценка: низко.
- Ветка волны занята architect-worktree — merge оставлен на `verifier/T-73-r1` с ff-рефом. Оценка: низко (штатная изоляция §5.1).
- Handoff `implementer-T-73-r1.md` отсутствует на ветке волны (живёт в task-ветке); прочитан по ref. Оценка: низко.

## Заметки / tech-debt

- `TD-001` закрыт в рамках `T-73`; `rules.md` не менялся, канон не затронут.
- Опциональное wording-clarification `rules.md §1 п.5/§7` («v0.4 zone-only» явной фразой) остаётся вне scope (требует отдельного запроса на изменение `rules.md`); новых `TD-*` не предлагается.
