# Отчёт задачи T-57 — бой и отступление

- **T-57:** бой/потери/ammo/readiness/удаление/отступление/уничтожение по `rules.md §7`, Contact confidence 2 через unit-aware `IReportFactory.CreateWithHonesty` с §6-strength.
- **Волна / ветка волны:** Wave 6 (G1), `wave/6-v04-core-mechanics` (база `c4a0feb`).
- **Ветка задачи / MR:** `task/T-57-combat-retreat` @ `19a3a79`; worktree implementer `/tmp/opencode/ks-implementer-T-57-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-57-r1.md` (`19a3a79`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/6-v04-core-mechanics` (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`).

## Выполнено (по пунктам «Что сделать»)
1. Бой разрешается только при `minute % 30 == 0`; в узле берутся юниты физически в узле (`LocationZoneId == zone.Id`), не на ребре (`!IsOnEdge`), `Strength > 0`, `!Captured`; recon из соседнего узла и юниты на рёбрах в бою не участвуют.
2. `Power = Strength * Readiness/100 * PostureMult * TerrainMult * AmmoMult`; Posture March 0.5 / Attack 1.0 / Defense 1.3; Terrain `1 + 0.1*DefenseBonus` только при Defense; Ammo 1.0 при `>0`, 0.5 при `==0` (значения — `FrictionTable.Combat.Position`/`TerrainDefenseFactor`).
3. При `PowerPlayer+PowerEnemy>0` — одновременные потери от pre-combat strength: `Loss = 0.25 * PowerEnemy/(sum) * Strength` (округление `AwayFromZero`); `Ammo=max(0,Ammo-1)`, `Readiness=max(0,Readiness-10)`, `LastFoughtMinute=minute`; `Strength==0` → удаление из `Zone.PresentUnitIds`/`GameState.Units`.
4. Отступление: выживший с `Strength < 0.30*InitialStrength` уходит в смежный узел без противника с минимальным `travelTime` (tie-break ordinal id), `EffectiveOrder=null`, `Posture=Defend`, движение/ребро сброшены; при отсутствии свободных смежных узлов — `Strength=0` и удаление.
5. Contact при начале боя формируют player-юниты (confidence 2) через `IReportFactory.CreateWithHonesty` (`observedZoneId=zone.Id`, `observedEnemies=`юниты enemy в узле); §6 own/enemy strength с искажением по `Traits.ReportHonesty`; delivery = `minute + ReportDeliveryResolver.ResolveLegBackMinutes`. Contact geometry/morale/pending casualties/capture-исходы не используются.
6. `CombatResolverTests` переписан под v0.4 (12 тестов); удалены расширенные проверки (morale/geometry/pending casualties/capture); добавлены §6-strength для Contact и §7-power/потерь/отступления/уничтожения/исключения recon/рёбер.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/CombatResolver.cs` (переписан под v0.4)
- `Kriegsspiel.Core.Tests/CombatResolverTests.cs` (переписан под v0.4)
- `docs/projectDocs/reports/handoffs/implementer-T-57-r1.md` (process-артефакт)
- `Kriegsspiel.Core/Arbitration/ICombatResolver.cs` — без изменений (публичная форма контракта сохранена, compile seam).
- Вне ownership: `AGENTS.md`, `docs/gameDocs/rules.md`, `todo.md`, `opencode.json`, `Mvp/*`, чужие ownership-файлы — не менялись (`git diff --name-only c4a0feb..19a3a79` = только 3 файла выше).

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-57-r1`, `task/T-57-combat-retreat` @ `19a3a79`; повторено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test ... --filter "FullyQualifiedName~CombatResolverTests"` → **12/12 passed**.
  - `dotnet test Kriegsspiel.slnx` → **188/188 passed**, 0 failed, 0 skipped.
  - Wave 6 scenario filter (`Transmission|AmbiguityScorer|Understanding|Execution|Combat|FogOfWar|ObjectiveEvaluator|EnemyDoctrine`) → **91/91 passed**.
  - `git diff --check c4a0feb..19a3a79` → чисто.
- Post-merge (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`, ветка `wave/6-v04-core-mechanics`, merge `dbaed8f`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `CombatResolverTests` → 12/12 passed; wave-фильтр → 91/91 passed.
  - `dotnet test Kriegsspiel.slnx` → 188/188 passed.

## Верификация (verifier)
- **Вердикт: verified.**
- Соответствие `rules.md §7`: бой только `t%30==0`; формула Power и множители (march 0.5/attack 1.0/defense 1.3; terrain только defense; ammo 1.0/0.5); одновременные потери по формуле, ammo−1/readiness−10/`LastFoughtMinute`; удаление при `Strength==0`; отступление `<0.30*initialStrength` в свободный смежный узел с min `travelTime` (иначе уничтожение) — подтверждены кодом и тестами (12/12).
- §6: Contact (confidence 2) идёт через unit-aware `CreateWithHonesty` с `ReportedEnemyStrength` = сумма enemy в узле и искажением по honesty; `ReportedOwnStrength` не null. Прямого `new Report`/legacy `Report.Create`/`_factory.Create` в `CombatResolver.cs` нет (grep: только `_reports.CreateWithHonesty`, стр. 193).
- Constraint (PI-025/027): `git diff --name-only c4a0feb..19a3a79 -- '*.slnx' '*.csproj'` пусто; путей `*/Mvp/*` нет; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (**NO_NEW_TYPES**).
- Compile seam (PI-023): `ICombatResolver` без изменений; `NoContactCombatResolver`@`ArbiterIntegrationTests` и `ServiceRegistration` (`ICombatResolver, CombatResolver` + зарегистрированный `IReportFactory`) компилируются и зелёные без правок вне ownership.
- Ownership/T-55/T-56: diff относительно `c4a0feb` — ровно 3 файла (2 ownership + handoff); T-55/T-56 не затронуты; канон/`AGENTS.md`/`todo.md`/`opencode.json` не менялись.
- Атрибуция: коммит task-ветки — `implementer <implementer@kriegsspiel.local>` (+ trailer); merge — `verifier <verifier@kriegsspiel.local>` (+ trailer); коммитов в чужие ветки/`master` нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-57-combat-retreat` → `wave/6-v04-core-mechanics` `--no-ff`, merge `dbaed8f`; новый tip ветки волны — `dbaed8f`.
- **Post-merge в контексте волны:** сборка / `CombatResolverTests` / wave-фильтр / full suite → PASS (см. выше).

## Процесс (трение)
- Округление потерь каноном не задано (`rules.md §7`); implementer выбрал `MidpointRounding.AwayFromZero` консистентно с кодбазой — на соответствие §7 не влияет (Loss — вещественная величина).
- Оценка доп. затрат: низко (переписан один resolver и один тест-класс, без новых типов/проектов).

## Заметки / tech-debt
- Новых `TD-*` нет.
- `CombatResolver` при фильтрации участников читает `!unit.Captured` (защитно), но каноническую механику пленения не применяет; удаление extended-поля — `T-65`.
