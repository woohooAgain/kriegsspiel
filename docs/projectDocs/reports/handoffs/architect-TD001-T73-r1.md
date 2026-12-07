# Handoff: TD-001 → T-73 (zone-only цели v0.4)

- **Роль:** `architect`
- **Ветка/коммит:** `arch/wave8-td001-r1` (worktree `/tmp/opencode/ks-arch-wave8-td001-r1`)
- **База:** `wave/8-cleanup-docs@8a8818b` (план r9); план обновлён до r10.
- **Основание:** `docs/projectDocs/reports/handoffs/rules-auditor-TD-001-r1.md` @ `rules-auditor/TD-001-r1@67c51a5` — вердикт `needs_change`: v0.4 `rules.md` строго zone-only (`§1 п.5 :13`, `§7 :96-103`), non-zone `PreserveStrength` в `crossing_01` — нарушение канона; `rules.md` менять не требуется. `TD-001` (`docs/projectDocs/tech-debt.md:55-66`).
- **План:** `docs/projectDocs/todo.md` r10 — карточка `T-73`, сценарий/критерий Wave 8, launch r10, triage W8-1.
- **`rules.md`/`AGENTS.md`:** не изменялись.

## Решение architect

- `TD-001` закрывается отдельной `T-73` **строго после merge `T-72`** (общие файлы `Objective.cs`/`ContentLoader.cs`/`TestContent.cs`; `T-72` удаляет `Objective.VictoryThreshold`).
- Контент `crossing_01`: единственная цель — `{ "type": "HoldZone", "zone": "B3", "weight": 1.0 }` (минимальная zone-only замена; `WinThreshold 0.7` достижим). Альтернатива `B3 0.6 + B4 0.4` не выбирается.
- `ObjectiveType` сужается до `{ HoldZone }`; non-zone поля `Objective` (`Unit`, `TargetFaction`, `UntilMinute`, `MinPercent`, `Minutes`, `ControlMinutes`, `ControlStateWeights`) удаляются; `ObjectiveEvaluator` считает только zone-контроль по `isCombatEffective`.
- `rules.md` не меняется: канон уже zone-only, чинится контент/код.

## Ownership T-73

`Kriegsspiel.Core/Content/Objective.cs`, `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs`, `Kriegsspiel.Core/Content/ContentLoader.cs`, `Kriegsspiel.Core.Tests/ObjectiveEvaluatorTests.cs`, `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`, `Kriegsspiel.Core.Tests/Fixtures/TestContent.cs`, `Content/scenarios/crossing_01.json`. Не трогать: `AGENTS.md`, `rules.md`, `todo.md`, docs/`tech-debt.md`, прочие сценарии/тесты, `Console/**`, `Scenario.cs` (VictoryThreshold уже удалён в `T-72`).

## Machine-checkable критерии (кратко)

- `git grep -nE '"type"[[:space:]]*:[[:space:]]*"(PreserveStrength|DelayEnemy|DisableEnemyStrength|NoEnemyCombatEffectiveInZone|EvacuateCivilians|BlockEvacuation)"' -- 'Content/scenarios/*.json'` — пусто.
- `ObjectiveType.NonZone`/`StrengthState` grep — пусто; non-zone поля `Objective.cs` — отсутствуют.
- `ObjectiveEvaluatorTests`: `Enum.GetNames<ObjectiveType>() == ["HoldZone"]`; zone-only `Score` (1.0/0.5/0.0); цель без `Zone` → 0/ошибка загрузчика.
- `ContentLoaderTests`: `test_01`/`crossing_01` objectives только `HoldZone` c существующей зоной, weight sum 1; `HoldZone` без зоны — контролируемая ошибка.
- TTY smoke `crossing_01` — exit 0, `Сценарий завершён.`; build/test зелёные; pathspec/`AGENTS.md`/`rules.md` — чисто.

## Последовательность

`T-72` (W8-1) merged → `T-73` (TD-001) merged → повторная wave-8 проверка (W8-1 negative lists + TD-001 zone-only + TTY `test_01`/`crossing_01`) → per-wave merge в `master` (verifier/orchestrator). Batch запрещён.
