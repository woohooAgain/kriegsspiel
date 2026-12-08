# Отчёт задачи T-65 — удаление временного extended-scaffolding

- **T-65:** требование «без сохранения совместимости»; финальное приведение кода к `rules.md §1–§7`. Карточка: `docs/projectDocs/todo.md` (версия плана r8, `@06e8603`), `:768-812`; сценарий волны `:179-190`.
- **Волна / ветка волны:** Wave 8 (cleanup/docs), `wave/8-cleanup-docs` (база Wave-8 `master@c613f50`; точка ветвления задачи — `06e8603`).
- **Ветка задачи / MR:** `task/T-65-extended-scaffolding-removal` @ `43de1cd` (worktree implementer `/tmp/opencode/ks-implementer-T-65-r1`); MR не создавался (передача по refs), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-65-r1.md` (`43de1cd`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в ветке `verifier/T-65-r1` (worktree `/tmp/opencode/ks-verifier-T-65-r1`), затем fast-forward в `wave/8-cleanup-docs`.

## Выполнено (по пунктам «Что сделать»)

1. **Удалены extended-типы/enum-значения.** Удалены файлы `Domain/{Cargo,CivilianGroup,ContactGeometry,PendingCasualty,MovableObject}.cs`, `Orders/OrderBranch.cs`, `Arbitration/ContactGeometryResolver.cs`. Удалены extended-значения enum (`OrderIntent` — оставлены move/hold/recon; `Misinterpretation` — None/ShiftZone/ChangeIntent; `Posture` — March/Defend/Attack; `ObjectiveType.EvacuateCivilians`/`BlockEvacuation`). Удалены `GameEvent.PendingCasualties`/`PoorControlEntered`/`PoorControlExited`.
2. **Упрощены доменные типы.** `Unit` — убраны `Morale`/`Fatigue`/`Captured`/`PoorControl`/`AttentionEdgeId`/`MoveEdgeId`; `Order`/`EffectiveOrder` — убраны `MovementMode`/`Constraints`/`Branches`/`SelectedBranch`/`PoorControlInducing`; `Zone` — убраны `Cargo`/`Civilians`/`HasCargo`/`CargoAmount`; `GameState` — убраны `PendingCasualties`; `Objective` — убраны `SafeZone`/`CivilianGroupId`. `HasValidStructure` упрощён до проверки `ToUnitId` (cross-task совместимость).
3. **`ContactGeometryResolver` удалён**; ссылок из DI/резолверов/рендеров нет; `CombatResolver` не сбрасывает contact-geometry поля.
4. **Тесты extended-механик удалены/переписаны** (morale/fatigue/captured/pending casualties/PoorControl/legacy `IReportFactory.Create`); добавленных типов нет; v0.4-проверки зелёные.
5. **Единый путь создания донесений.** `IReportFactory` содержит только `CreateWithHonesty`; legacy `IReportFactory.Create`/`ReportFactory.Create` удалены. В production-коде прямой `Report.Create` остаётся только внутри `ReportFactory` (`IReportNarrator.cs:106`); статический доменный `Report.Create` (`Domain/Report.cs:117`) используется в тестах как setup (не production-путь). Все production-резолверы (`ExecutionResolver`, `UnderstandingResolver`, `ReconResolver`, `CombatResolver`, `CourierPool`/`TransmissionResolver`) используют `CreateWithHonesty` (5 call-sites + factory). `DeterministicRandomSource` сохранён. Dual-path/`Engine`-ветки нет.
6. **Конфигурация.** `Content/friction.json` очищен от extended-ключей (`movement.*`, `combat.poorControl`/`capture*`/`morale*`/extended `combatEffective`, `supply`, `capture`, `civilians`, `llm`, `difficultyProfiles`); сохранены v0.4-секции `hq`/`orders`/`combat`/`recon`/`reports`. `Content/reports.json` — без placeholders `morale`/`fatigue`. `ContentLoaderTests` зелёные.

## Изменённые/созданные файлы (только ownership)

`git diff --name-status 06e8603 43de1cd` = 48 изменённых/удалённых файлов + 1 добавленный handoff (49 всего). Все в пределах `Владеет файлами` T-65:

- `Kriegsspiel.Core/Domain/**` (M/D), `Kriegsspiel.Core/Orders/**` (M/D), `Kriegsspiel.Core/Arbitration/**` (M/D), `Kriegsspiel.Core/Assessment/**` (M), `Kriegsspiel.Core/Content/**` (M), `Kriegsspiel.Core/Contracts/**` (M), `Kriegsspiel.Core/Reporting/**` (M), `Kriegsspiel.Core/Persistence/**` (M).
- `Kriegsspiel.Console/Commands/JournalRenderer.cs` (M).
- `Kriegsspiel.Core.Tests/**` (M).
- `Content/friction.json`, `Content/reports.json` (M).
- `docs/projectDocs/reports/handoffs/implementer-T-65-r1.md` (A, process-артефакт).

Вне ownership не менялись: `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md`, `Kriegsspiel.Console/{Program.cs,Startup/**,Persistence/**,appsettings.json}`, `Content/scenarios/**`. Новых проектов/типов не добавлено.

## Проверки (evidence refs; worktree `/tmp/opencode/ks-verifier-T-65-r1`, merged HEAD)

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Passed! Failed: 0, Passed: 209, Skipped: 0, Total: 209**.
- `git diff wave/8-cleanup-docs...HEAD --name-only -- '*.slnx' '*.csproj'` → **пусто (exit 0)** (новых/изменённых проектов нет).
- `git diff wave/8-cleanup-docs...HEAD -- '*.cs'` + `grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → **пусто (exit 1)** (новых объявлений типов нет).
- `grep -R "ContactGeometry\|OrderBranch\|MovementMode\|OrderConstraint\|PendingCasualt\|Cargo\|CivilianGroup\|Morale\|Fatigue\|PoorControl\|Captured" -n --include='*.cs' Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.Core.Tests` → **пусто (exit 1)**.
- `grep -R "Report.Create(\|_reports.Create(\|_factory.Create(" -n --include='*.cs' Kriegsspiel.Core/Arbitration` → **пусто (exit 1)**.
- `grep -nE '"timeMultiplier"|"detectability"|"fatigueDelta"|"poorControl"|"moraleLossPerTenPercentStrength"|"flankMoralePenalty"|"rearMoralePenalty"|"captureBaseChance"|"captureEncircledBonus"|"captureInitiativePenalty"|"entrenchmentRatePerStep"|"entrenchmentCap"|"supply"|"capture"|"civilians"|"llm"|"difficultyProfiles"|"morale"|"fatigue"' Content/friction.json Content/reports.json` → **пусто (exit 1)**.
- Дополнительно (наблюдение gate r2): `grep -nE '"combatEffective"|"panicMorale"|"readinessDelta"|"strengthRatio"' Content/friction.json Content/reports.json` → **пусто (exit 1)**.
- `git diff 06e8603 43de1cd -- AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` → **пусто (exit 0)** (канон/план не тронуты).
- `grep -RniE 'engine|legacy|dual' --include='*.cs' Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Content` (исключая deterministic/gameengine) → **пусто (exit 1)** (dual-path/legacy-fallback нет).
- `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` → **присутствует**.

## Верификация (verifier)

- **Вердикт: verified.**
- Все пункты «Готово, если» T-65 выполнены: extended-механики/поля/типы/enum-значения удалены; устаревшие тесты переписаны/удалены, v0.4-проверки зелёные (209/209); dual-path/legacy-fallback/`Engine` нет; production-резолверы используют только `CreateWithHonesty`, legacy `IReportFactory.Create` удалён; extended-ключи в `Content/friction.json`/`Content/reports.json` удалены, JSON десериализуется (`ContentLoaderTests` зелёные); новых типов/проектов нет (pathspec).
- **Ownership:** diff `06e8603..43de1cd` — ровно ownership-файлы T-65 + handoff; `rules.md`/`AGENTS.md`/`todo.md` не менялись.
- **Scope:** расширения scope не выявлено (задача удаления/изменения, добавленных типов/проектов нет).
- **Атрибуция (§8):** task-коммит `43de1cd` — `implementer <implementer@kriegsspiel.local>` (+ trailer `Made-by-Agent: implementer`); merge `--no-ff` — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`). Коммитов в `master`/чужие ветки нет; task-ветка изолирована в собственном worktree.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-65-extended-scaffolding-removal` → `wave/8-cleanup-docs` `--no-ff`, merge-коммит `cfa35e8`.
- **Post-merge в контексте ветки волны:** `dotnet build` — Build succeeded (0/0); `dotnet test` — **209/209 passed**.

## Процесс (трение)

- **Низкое:** ветка волны `wave/8-cleanup-docs` была занята в worktree архитектора `/tmp/opencode/ks-arch-wave8-sync-r1` (HEAD `06e8603`, clean). Для per-task merge создан собственный worktree `/tmp/opencode/ks-verifier-T-65-r1` (`verifier/T-65-r1`); fast-forward волны выполнен в удерживающем ветку worktree (не удалялся, чужой worktree), ветка и рабочее дерево остались консистентны.
- **Низкое:** объём изменений — 48 файлов; удаление сквозь Core/Console/Tests в пределах ownership T-65, конфликтов с другими задачами волны нет.

## Заметки / tech-debt

- **Не блокирует (оставшийся мёртвый конфиг вне обязательного перечня):** в `Content/friction.json` остаётся `orders.ambiguity.perBranch` (и соответствующее поле `FrictionTable.Ambiguity.PerBranch` + валидация `ContentLoader.cs:452`), которое после удаления доменных `OrderBranch` в production-логике (`AmbiguityScorer`/резолверы) не используется. Ключ не входит в явный перечень удаления карточки T-65 (`todo.md:796`) и в grep-regex проверки (`todo.md:804`); на поведение не влияет. Кандидат на `TD-*`/уборку в рамках `architect`-триажа; на per-task merge T-65 не влияет.
- **Не блокирует (оставленный доменный `Report.Create` в тестах):** статический `Report.Create` (`Domain/Report.cs:117`) сохранён и используется тестами (`ReportTests`, `DomainInvariantsTests`, `FogOfWarTests`, `PersistenceTests`, `EnemyDoctrineTests`) для setup; production-код вне `ReportFactory` его не вызывает (проверено `git grep`). Формальная проверка карточки (`grep … Kriegsspiel.Core/Arbitration`, `todo.md:803`) пуста, legacy `IReportFactory.Create` удалён — требование «единый production-путь» выполнено. Если `architect` трактует «прямой `Report.Create` не осталось» строже (включая тесты), это отдельное решение о scope (вне machine-check карточки).
- **Не блокирует (оставленные event-типы вне обязательного перечня):** `GameEvent` сохраняет `EdgeDestroyed`/`CamouflageRevealed`/`GuardRelieved`/`ZoneControlChanged`/`OrderSuperseded` (используются persistence-тестами) и `ReportKind`-значения `CivilianRumor`/`Interrogation`/`Loss`/`Contradiction` — не входят в формальный перечень/токены T-65, оставлены осознанно (см. handoff implementer, раздел «TD-* предложения»). Отдельный `TD-*` не заводился.
