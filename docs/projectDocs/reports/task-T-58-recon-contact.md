# Отчёт задачи T-58 — разведка и контакт

- **T-58:** разведка/контакт по `rules.md §2 шаг 3, §6`: `p_detect`, каденция 1-мин, 30-мин окно (success conf 3 / fail conf 1), Contact conf 2, unit-aware `IReportFactory.CreateWithHonesty`.
- **Волна / ветка волны:** Wave 6 (G1), `wave/6-v04-core-mechanics` (база до merge `4043dca`, план r7).
- **Ветка задачи / MR:** `task/T-58-recon-contact` @ `72e3fb7`; worktree implementer `/tmp/opencode/ks-implementer-T-58-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-58-r1.md` (`72e3fb7`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/6-v04-core-mechanics` (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`).

## Выполнено (по пунктам «Что сделать»)
1. `DetectionProbability(observability, edgePenalty) = clamp(0.25 + 0.15*observability - (edgePenalty ? 0.15 : 0), 0.10, 0.95)`; константы §6 заданы в коде. `edgePenalty` = 0.15 при recon через ребро `Offroad`, 0 при road/crossing (периодическая проверка в узле).
2. Recon-каденция: при `EffectiveOrder.Intent == Recon`, `TargetZone != null`, `!IsOnEdge`, `minute >= DeliverAt` и достижимости `TargetZone` по одному ребру (`observerZone.TravelMinutes`) выполняется проверка в каждый 1-мин тик; в наблюдаемый узел юнит не входит (`PresentUnitIds` не меняется).
3. Окно: первый успех → один `ReconResult` confidence 3 и стоп; иначе на `DeliverAt + 30` → один `ReconResult` confidence 1 и стоп. Состояние окна (`orderId`, `deliverAt`, `completed`) — в `ConditionalWeakTable<GameState, Dictionary<...>>` без новых типов; смена `SourceOrderId`/`DeliverAt` (новый приказ или применённый pendingOrder) сбрасывает окно; не-recon intent / `TargetZone == null` снимают наблюдение.
4. Contact: `ResolveContact` при входе/прибытии в узел с enemy (`!IsOnEdge`, `Strength > 0`, `!Captured`, другой фракции) → `ReportKind.Contact` confidence 2, `ObservedZoneId`. Recon из соседнего узла не даёт Contact и не участвует в бою (Contact при начале боя остаётся в `CombatResolver`@`T-57`).
5. Unit-aware §6: оба production-пути идут через `_reports.CreateWithHonesty(...)` + delivery через `ReportDeliveryResolver.ResolveLegBackMinutes`; `ReconResult` — `ReportedOwnStrength == null`, `ReportedEnemyStrength` 0 при провале / сумма enemy при успехе; Contact — own strength с honesty-искажением, enemy = сумма enemy в узле. Прямого `new Report`/`Report.Create`/legacy `_factory.Create` в `ReconResolver.cs` нет.
6. Recon-часть `FogOfWarTests` переписана под §6 (16 recon-тестов + 6 knowledge без изменений): формула/clamp/edgePenalty, success conf 3/стоп, fail 30 мин conf 1, сброс по смене приказа, отсутствие проверок без recon-интента/цели, recon не в бою, Contact conf 2 + §6-strength и honesty-искажение, Contact только при enemy в том же узле.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/ReconResolver.cs` (переписан под v0.4)
- `Kriegsspiel.Core.Tests/FogOfWarTests.cs` (только recon-часть; knowledge-часть `T-50` не менялась)
- `docs/projectDocs/reports/handoffs/implementer-T-58-r1.md` (process-артефакт)
- Вне ownership: `CombatResolver`, `Arbiter`, `ServiceRegistration`, `IReportFactory`, `Report`, `rules.md`, `AGENTS.md`, `todo.md`, `opencode.json`, `Mvp/*`, чужие ownership-файлы — не менялись (`git diff --name-status 4043dca..72e3fb7` = только 3 файла выше).

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-58-r1`, `task/T-58-recon-contact` @ `72e3fb7`; повторено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test ... --filter "FullyQualifiedName~FogOfWarTests"` → **22/22 passed** (6 knowledge + 16 recon).
  - `dotnet test Kriegsspiel.slnx` → **198/198 passed**, 0 failed, 0 skipped.
  - Wave 6 scenario filter (`Transmission|AmbiguityScorer|Understanding|Combat|FogOfWar|ObjectiveEvaluator|EnemyDoctrine`) → **82/82 passed**.
  - `git diff --check 4043dca..72e3fb7` → чисто.
- Post-merge (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`, ветка `wave/6-v04-core-mechanics`, merge `53ddee2`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `FogOfWarTests` → **22/22 passed**; wave-фильтр → **82/82 passed**.
  - `dotnet test Kriegsspiel.slnx` → **198/198 passed**.

## Верификация (verifier)
- **Вердикт: verified.**
- Соответствие `rules.md §6`/карточке: `p_detect=clamp(0.25+0.15*observability-edgePenalty,0.10,0.95)`; edgePenalty 0.15 только для offroad-recon, 0 при периодической проверке в узле; каденция каждый 1-мин тик с `DeliverAt` при смежности/`!IsOnEdge`; success → один conf 3/стоп; 30-мин окно → один conf 1; сброс по смене приказа; Contact conf 2 — подтверждены кодом и 22 тестами.
- §6-strength: `ReconResult.ReportedOwnStrength == null`, enemy 0/сумма; Contact own/enemy по honesty (тесты `Contact_HonestyDistortsReportedStrength` 124/46). Оба пути через unit-aware `CreateWithHonesty`; legacy-путь отсутствует (grep: только `_reports.CreateWithHonesty`, стр. 108/139).
- Constraint (PI-025/027): `git diff --name-only 4043dca..72e3fb7 -- '*.slnx' '*.csproj'` пусто; путей `*/Mvp/*` нет; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (**NO_NEW_TYPES**). Состояние окна — framework-типы (`ConditionalWeakTable`/`ValueTuple`), без новых типов.
- Seam (PI-023/027): `ReconResolver` без интерфейса, production-интеграция — `T-61`; в `ArbiterIntegrationTests`/`ServiceRegistration` не инстанцируется, правок вне ownership не потребовалось, solution компилируется. Sсenario-фильтр подтверждает отсутствие `new Report`/`Report.Create`/legacy `_factory.Create` в production-пути.
- Ownership/T-55/T-56/T-57: diff относительно `4043dca` — ровно 3 файла (2 ownership + handoff); T-55/T-56/T-57 не затронуты (full 198/198 без регрессий).
- Атрибуция: коммит task-ветки — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-58-recon-contact` → `wave/6-v04-core-mechanics` `--no-ff`, merge `53ddee2`; новый tip ветки волны (до отчёта) — `53ddee2`.
- **Post-merge в контексте волны:** сборка / `FogOfWarTests` / wave-фильтр / full suite → PASS (см. выше).

## Процесс (трение)
- Расхождение wave-фильтра `91/91` (отчёт T-57) vs `82/82` (T-58) объяснено арифметикой, не регрессией: фильтр T-57 включал `ExecutionResolverTests` (19 тестов), фильтр T-58 его не включает (`101` при том же наборе с `Execution` − `19` = `82`); при этом `FogOfWarTests` вырос с 12 до 22 (+10 recon). `91 + 10 − 19 = 82` — сходится.
- Оценка доп. затрат: низко (переписан один resolver и recon-часть одного тест-класса, без новых типов/проектов).

## Заметки / tech-debt
- Новых `TD-*` нет.
- Legacy `IReportFactory.Create` для recon-пути больше не используется; удаление legacy-члена — `T-65`.
- `ResolveContact` не дедуплицирует повторные вызовы в одном узле; дедуп/каденция вызова — ответственность интеграции `T-61` (в scope T-58 не входило).
