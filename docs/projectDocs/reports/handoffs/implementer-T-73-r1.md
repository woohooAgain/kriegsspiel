# Handoff: implementer — T-73 (TD-001 zone-only цели v0.4)

- **Роль:** `implementer`
- **Задача:** `T-73` — TD-001: zone-only цели v0.4 (`crossing_01` + `ObjectiveType`/`ObjectiveEvaluator`)
- **Раунд:** 1
- **Ветка запуска:** `task/T-73-zone-only-objectives`
- **Worktree:** `/tmp/opencode/ks-implementer-T-73-r1`
- **База:** `wave/8-cleanup-docs@d9c0f7c` (план r12; `T-72` уже влит)
- **Код-коммит:** `56838d4` (`T-73: zone-only objectives (TD-001)`); handoff-коммит — верхушка ветки.
- **MR:** task-ветка → `wave/8-cleanup-docs` (целевая).
- **Вердикт-основание:** `rules-auditor/TD-001-r1@67c51a5` (v0.4 строго zone-only, `rules.md §1 п.5 :13`, `§7 :103`); handoff `architect-TD001-T73-r1.md`; карточка `docs/projectDocs/todo.md` r12 `:957-992`.

## Что сделано (по «Что сделать»)

1. **Контент `crossing_01` zone-only.** `objectives` = `[{ "type": "HoldZone", "zone": "B3", "weight": 1.0 }]`; удалены `PreserveStrength`/`unit`/`minPercent`. Вес sum = 1.0; `WinThreshold 0.7` достижим только zone-контролем (единственная цель B3 w=1.0 → `Score` ∈ {1.0, 0.5, 0.0}, ≥ 0.7 при `Achieved`).
2. **`ObjectiveType` сужен до `{ HoldZone }`** (`Objective.cs`); удалены `PreserveStrength`/`DelayEnemy`/`DisableEnemyStrength`/`NoEnemyCombatEffectiveInZone`. `ControlState` оставлен (используется `ObjectiveCheck`).
3. **Non-zone поля `Objective` удалены:** `Unit`, `TargetFaction`, `UntilMinute`, `MinPercent`, `Minutes`, `ControlMinutes`, `ControlStateWeights`; остались `Type`, `Zone`, `Weight` (и `ControlState` enum). `VictoryThreshold` не возвращался.
4. **`ObjectiveEvaluator` zone-only:** `StateScore` считает только `ZoneControl(objective.Zone)` (Achieved 1.0 / Contested 0.5 / Failed 0.0 по `isCombatEffective`); цель без `Zone` → `Failed`/0. Удалены `StrengthState` и non-zone ветка.
5. **`ContentLoader` zone-only валидация:** `ValidateObjectiveTargets` требует существующую `Zone` для любой цели (единственный тип `HoldZone`); удалены non-zone case/`RequireUnitRef`/проверки `ControlMinutes`/`TargetFaction`/`ControlStateWeights` и ставшие неиспользуемыми `Factions`/`ControlStates`/`ValidateEnumString`. Сумма весов = 1 сохранена. Non-zone `type` отклоняется `JsonStringEnumConverter` (`ContentValidationException`).
6. **Тесты:** `ObjectiveEvaluatorTests` — новый `ObjectiveType_IsExactlyHoldZone` (`Enum.GetNames` == `["HoldZone"]`) и `ObjectiveWithoutZone_IsFailedAndContributesZero` (Score 0 / не победа). `ContentLoaderTests` — `Load_RepositoryScenarios_V04` утверждает zone-only цели `test_01`/`crossing_01` (single `HoldZone` B3 w=1.0 для crossing, зона существует), новые `Load_HoldZoneWithoutZone_Throws` и `Load_NonZoneObjectiveType_Throws`. `TestContent` — `Objective` без non-zone полей.

## Изменённые файлы (ownership)

- `Content/scenarios/crossing_01.json`
- `Kriegsspiel.Core/Content/Objective.cs`
- `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`
- `Kriegsspiel.Core/Content/ContentLoader.cs`
- `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
- `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`

Вне ownership ничего не менялось: `rules.md`/`AGENTS.md`/`todo.md`/`tech-debt.md`/`Scenario.cs`/`Console/**`/прочие сценарии и тесты — без изменений. Новых `class|record|struct|interface|enum`/проектов не добавлено.

## Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → **Build succeeded**, 0 warnings, 0 errors.
- `dotnet test Kriegsspiel.slnx` → **Passed: 214, Failed: 0** (включая новые zone-only/enum/absence тесты).
- `git grep -nE 'ObjectiveType\.(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone)' -- '*.cs'` → пусто.
- `git grep -n 'StrengthState' -- '*.cs'` → пусто.
- `git grep -nE 'public .* (Unit|TargetFaction|UntilMinute|MinPercent|Minutes|ControlMinutes|ControlStateWeights) \{' -- Kriegsspiel.Core/Content/Objective.cs` → пусто.
- `git grep -nE '"type"[[:space:]]*:[[:space:]]*"(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone|EvacuateCivilians|BlockEvacuation)"' -- 'Content/scenarios/*.json'` → пусто.
- TTY smoke `crossing_01`: `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/w8-t73-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin` → **EXIT=0**, лог содержит `Сценарий завершён.` (`/tmp/opencode/w8-t73-crossing_01.log`).
- Pathspec: `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` → пусто; `git diff wave/8-cleanup-docs...HEAD -- AGENTS.md docs/gameDocs/rules.md` → пусто; в `*.cs`-диффе нет новых объявлений типов.

## Статус

`ready_for_verifier`. Merge не выполнялся; коммиты только в `task/T-73-zone-only-objectives`.

## `TD-*` предложения

Нет новых. `TD-001` закрывается этой задачей (канон не менялся). Опциональный wording-clarification `rules.md §1 п.5/§7` (явная фраза «v0.4 zone-only») остаётся вне scope и требует отдельного запроса — не делался.

## Процесс (трение)

- Трение: handoff `rules-auditor-TD-001-r1.md` отсутствует в ветке волны (живёт только на `rules-auditor/TD-001-r1@67c51a5`); читал по переданному `branch@commit`+путь через `git show`, не перебором. Оценка затрат: низко.
- `JsonStringEnumConverter` не включает значение offset в текст ошибки deserialize — пришлось ослабить assert до подстроки `ObjectiveType` (детерминированно). Оценка: низко.
