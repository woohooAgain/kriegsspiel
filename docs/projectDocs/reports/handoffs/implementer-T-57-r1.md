# Implementer handoff — T-57 (round 1)

- **Target:** `T-57` — Бой и отступление
- **Wave:** Wave 6 (G1)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-57-r1`
- **Branch:** `task/T-57-combat-retreat` (от `wave/6-v04-core-mechanics@c4a0feb`)
- **Base / sync:** `c4a0feb` (= `wave/6-v04-core-mechanics`, влиты T-55/T-56, план r7).
- **MR target:** `wave/6-v04-core-mechanics` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` r7, `T-57` (`:404-431`); сценарий `:104`, `:120-132`; канон `rules.md §2 шаг 4`, `§6`, `§7`.

## Что сделано

`CombatResolver` переписан под v0.4 (боевая механика §7), `ICombatResolver` не менялся.

1. **Тик и участники:** бой разрешается только при `minute % 30 == 0`; в узле берутся юниты физически в узле (`LocationZoneId == zone.Id`), `!IsOnEdge`, `Strength > 0`, `!Captured`. Recon из соседнего узла в бою не участвует (он не в `PresentUnitIds` наблюдаемого узла); юниты на рёбрах исключены.
2. **Power (§7):** `Strength * Readiness/100 * PostureMult * TerrainMult * AmmoMult`; Posture из `FrictionTable.Combat.Position` (March 0.5 / Attack 1.0 / Defense 1.3); Terrain `1 + 0.1*DefenseBonus` только при `Posture.Defend`; Ammo 1.0 при `Ammo > 0`, 0.5 при `Ammo == 0`.
3. **Потери:** при `Power_player + Power_enemy > 0` — одновременные потери `0.25 * Power_enemy/(sum) * Strength_i` (расчёт от pre-combat strength, округление `AwayFromZero`); `Ammo = max(0, Ammo-1)`, `Readiness = max(0, Readiness-10)`, `LastFoughtMinute = minute`.
4. **Удаление/отступление:** юниты с `Strength == 0` удаляются из `Zone.PresentUnitIds` и `GameState.Units`; выживший с `Strength < 0.30*InitialStrength` отступает в смежный свободный от противника узел с минимальным `travelTime` (tie-break по ordinal id), `EffectiveOrder = null`, `Posture = Defend`, движение/ребро сброшены; если свободных смежных узлов нет — `Strength = 0` и удаление.
5. **Contact (§6):** при начале боя player-юнит формирует `ReportKind.Contact` (confidence 2) через unit-aware `IReportFactory.CreateWithHonesty` с `ReportedOwnStrength` по §6 (по `Traits.ReportHonesty`) и `ReportedEnemyStrength` = сумма enemy в узле; `ObservedZoneId = zone.Id`; delivery = `minute + ReportDeliveryResolver.ResolveLegBackMinutes`. Прямого `new Report`/legacy `Report.Create` нет. Contact geometry/morale/pending casualties/capture не используются.
6. **Конструктор:** `CombatResolver(IReportFactory reports)` — единственный публичный, DI-совместим с `ServiceRegistration` (`IReportFactory` зарегистрирован). `ICombatResolver.Resolve(CombatTick, GameState, FrictionTable, Random)` не менялся — stub `NoContactCombatResolver` в `ArbiterIntegrationTests@T-61` компилируется без правок.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/CombatResolver.cs` (переписан под v0.4)
- `Kriegsspiel.Core.Tests/CombatResolverTests.cs` (переписан под v0.4)
- `docs/projectDocs/reports/handoffs/implementer-T-57-r1.md` (process-артефакт)

`ICombatResolver.cs` — в ownership, но не менялся. Вне ownership не менялись: `ContactGeometryResolver.cs`, `Arbiter.cs`, `ServiceRegistration.cs`, `rules.md`, `AGENTS.md`, `todo.md`, чужие тестовые файлы. Новых типов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~CombatResolverTests"` → **12/12 passed**.
- `dotnet test Kriegsspiel.slnx` → **188/188 passed** (полный прогон, без регрессий T-55/T-56).
- Wave 6 scenario filter (`TransmissionResolverTests|AmbiguityScorerTests|UnderstandingResolverTests|ExecutionResolverTests|CombatResolverTests|FogOfWarTests|ObjectiveEvaluatorTests|EnemyDoctrineTests`) → **91/91 passed**.
- Constraint (PI-025): `git diff --name-only c4a0feb -- '*.slnx' '*.csproj'` → **пусто**; пути `*/Mvp/*` → **пусто**.
- Constraint (PI-025): `git diff c4a0feb -- '*.cs' | grep '^+'` по объявлениям `class|record|struct|interface|enum` → **NO_NEW_TYPES**.
- Integration seam (PI-023): `grep -nE 'new Report|Report\.Create|_factory\.Create\('` по `CombatResolver.cs` → **NO_LEGACY_REPORT_PATH**; Contact идёт через `_reports.CreateWithHonesty` (`CombatResolver.cs:193`).
- Compile seam (PI-023): `ICombatResolver` без изменений; full build компилирует `ArbiterIntegrationTests`/`ServiceRegistration` без правок вне ownership.

## Покрытие утверждений карточки (тесты)

- `Resolve_DoesNothing_WhenMinuteIsNotMultipleOfThirty` — бой только `t%30==0`.
- `Resolve_ComputesPowerAndSimultaneousLosses` — Power/потери §7, ammo−1, readiness−10, `LastFoughtMinute`, без pending casualties/morale.
- `Resolve_TerrainBonus_OnlyAppliesWhenDefending` — terrain только defense, при attack бонус не применяется.
- `Resolve_AmmoZero_HalvesPower` — ammo 0 → 0.5.
- `Resolve_MarchPosture_LowersPower` — PostureMult march 0.5 / attack 1.0.
- `Resolve_RetreatsToNearestFreeAdjacentZone` — отступ в смежный узел с min travelTime, `EffectiveOrder = null`.
- `Resolve_DestroysUnit_WhenNoFreeAdjacentZone` — уничтожение при отсутствии свободного узла.
- `Resolve_RemovesUnitsAlreadyAtZeroStrength` — `Strength == 0` → удаление.
- `Resolve_EmitsContactThroughUnitAwareFactory_WithSectionSixStrength` / `Resolve_Contact_HonestyDistortsReportedStrength` — Contact confidence 2, §6 own/enemy strength.
- `Resolve_ExcludesReconFromNeighbor_AndUnitsOnEdges` — recon из соседнего узла и юниты на рёбрах не участвуют.
- `Resolve_IsDeterministic` — детерминизм.

## Статус

`ready_for_verifier` — после per-task проверки и merge в `wave/6-v04-core-mechanics`.

## TD-* предложения

Нет. Задача закрывается без техдолга; legacy `IReportFactory.Create` для боевого пути больше не используется, удаление legacy-члена — `T-65`.

## Процесс (трение)

- `git worktree add -b ... wave/6-v04-core-mechanics@c4a0feb` не принимает `<ref>@<commit>` как ревизию; создавал от `c4a0feb` (проверено `git rev-parse`, совпадает с HEAD ветки волны).
- Дисперсия округления потерь в правилах не задана; выбран `MidpointRounding.AwayFromZero` (консистентно с кодбазой). Стоимость: низкая.
