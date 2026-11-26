# Implementer handoff — T-58 (round 1)

- **Target:** `T-58` — Разведка и контакт
- **Wave:** Wave 6 (G1)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-58-r1`
- **Branch:** `task/T-58-recon-contact` (от `wave/6-v04-core-mechanics@4043dca`)
- **Base / sync:** `4043dca` (= `wave/6-v04-core-mechanics`, влиты T-55/T-56/T-57, план r7).
- **MR target:** `wave/6-v04-core-mechanics` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` r7, `T-58` (`:433-458`); сценарий `:120-132`; канон `rules.md §2 шаг 3`, `§6`.

## Что сделано

`ReconResolver` переписан под v0.4 (разведка/контакт §6), `FogOfWarTests` recon-часть переписана; knowledge-часть `FogOfWarTests` не менялась.

1. **p_detect:** `DetectionProbability(observability, edgePenalty) = clamp(0.25 + 0.15*observability - (edgePenalty ? 0.15 : 0), 0.10, 0.95)`. Константы §6 в коде, не из `FrictionTable`.
2. **Каденция recon:** `ResolveRecon(observer, state, minute)` проверяет, что `EffectiveOrder.Intent == Recon`, `TargetZone != null`, юнит стоит в узле (`!IsOnEdge`), цель смежна (`TravelMinutes`), `minute >= DeliverAt`; проверка выполняется каждый 1-мин тик; `edgePenalty` = 0.15 только для offroad-ребра, 0 для road/crossing.
3. **Окно 30 мин:** первый успех → один `ReconResult` confidence 3 и остановка по приказу; при отсутствии успеха на `DeliverAt + 30` → один `ReconResult` confidence 1 и остановка. Состояние окна хранится в `ConditionalWeakTable<GameState, Dictionary<unitId,(orderId,deliverAt,completed)>>` (без новых типов): смена `orderId`/`DeliverAt` (новый приказ или pendingOrder) сбрасывает окно; `TargetZone == null` / не-recon intent снимают наблюдение без проверок.
4. **Contact:** `ResolveContact(unit, state, minute)` — при входе/прибытии в узел с enemy (`!IsOnEdge`, enemy `Strength > 0`, `!Captured`) формирует один `ReportKind.Contact` confidence 2; recon из соседнего узла не генерирует контакт в наблюдаемом узле и не добавляется в его `PresentUnitIds`. Contact при начале боя остаётся в `CombatResolver` (`T-57`).
5. **Unit-aware §6:** оба пути идут через `IReportFactory.CreateWithHonesty` + `ReportDeliveryResolver.ResolveLegBackMinutes`; `ReconResult` — `ReportedOwnStrength == null`, `ReportedEnemyStrength` 0 при провале и сумма enemy при успехе; Contact — own strength по honesty, enemy = сумма enemy в узле, `ObservedZoneId = zone.Id`. Прямого `new Report`/`Report.Create`/legacy `_factory.Create` в `ReconResolver` нет.
6. **Удалён v0.3-scaffolding** из `ReconResolver.cs`: `ReconOutcome`, `ReconObservation`, `SuccessProbability`, `UnconsciousFailProbability`, mutual-detection/camo/cover методы (заменены v0.4-механикой). Новых типов не добавлено.

### API для интеграции T-61

- Конструкторы: `ReconResolver(IReportFactory, IRandomSource)` и `ReconResolver(IReportFactory, Random)` (последний оборачивает существующий `RandomSourceAdapter`).
- `Report? ResolveRecon(Unit observer, GameState state, int minute)` — вызывать в шаге 3 §2 после движения/прибытия для юнитов с `EffectiveOrder.Intent == Recon`; возвращает 0/1 донесение (success/failure), further calls до смены приказа не дают результата.
- `Report? ResolveContact(Unit unit, GameState state, int minute)` — вызывать при входе/прибытии в узел; возвращает Contact или `null`.
- Интерфейса нет (как и прежде); `Arbiter`/`ServiceRegistration` не менялись.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/ReconResolver.cs` (переписан под v0.4)
- `Kriegsspiel.Core.Tests/FogOfWarTests.cs` (только recon-часть; knowledge-часть `T-50` не менялась)
- `docs/projectDocs/reports/handoffs/implementer-T-58-r1.md` (process-артефакт)

Вне ownership не менялись: `CombatResolver.cs`, `Arbiter.cs`, `ServiceRegistration.cs`, `IReportFactory.cs`, `Report.cs`, `rules.md`, `AGENTS.md`, `todo.md`, чужие тестовые файлы. Новых типов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~FogOfWarTests"` → **22/22 passed** (6 knowledge + 16 recon).
- `dotnet test Kriegsspiel.slnx` → **198/198 passed** (полный прогон, без регрессий T-55/T-56/T-57).
- Wave 6 scenario filter (`TransmissionResolverTests|AmbiguityScorerTests|UnderstandingResolverTests|CombatResolverTests|FogOfWarTests|ObjectiveEvaluatorTests|EnemyDoctrineTests`) → **82/82 passed**.
- Constraint (PI-025): `git diff --name-only 4043dca -- '*.slnx' '*.csproj'` → **пусто**; пути `*/Mvp/*` → **пусто**.
- Constraint (PI-025): `git diff 4043dca -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → **NO_NEW_TYPES**.
- Integration seam (PI-023): `grep -nE 'new Report|Report\.Create|_factory\.Create|\.Create\('` по `ReconResolver.cs` → **NO_LEGACY_REPORT_PATH**; оба production-пути идут через `_reports.CreateWithHonesty` (`ReconResolver.cs:108`, `:139`).
- Compile seam (PI-023): `FogOfWarTests`/full solution компилируются; `ArbiterIntegrationTests`/`ServiceRegistration` вне ownership не правились.

## Покрытие утверждений карточки (тесты)

- `Recon_DetectionProbability_UsesV04Formula` — p_detect по формуле §6 для obs 1..3 / edgePenalty on/off.
- `Recon_DetectionProbability_ClampsToBounds` — clamp 0.10/0.95.
- `Recon_OffroadObservationAppliesEdgePenalty` — offroad edgePenalty применяется (тот же roll 0.30: road успех, offroad провал).
- `Recon_SuccessProducesSingleConfidenceThreeReportAndStops` — успех → один conf 3, `ReportedOwnStrength == null`, enemy = сумма, остановка.
- `Recon_NoSuccessWithinWindowProducesSingleConfidenceOneResult` — провал за 30 мин → один conf 1, own null/enemy 0, остановка.
- `Recon_OrderChangeResetsWindow` — смена приказа сбрасывает окно (новый `DeliverAt`), старый срок не срабатывает.
- `Recon_RequiresReconIntentAndTarget` — нет проверок при не-recon intent и `TargetZone == null`.
- `Recon_FromAdjacentZoneDoesNotJoinCombat` — recon из соседнего узла не входит в наблюдаемый узел и не даёт Contact.
- `Contact_ProducesConfidenceTwoWithSectionSixStrength` — Contact conf 2, own/enemy strength по §6, `ObservedZoneId`.
- `Contact_HonestyDistortsReportedStrength` — искажение own/enemy strength при honesty < 3.
- `Contact_RequiresEnemyInSameZone` — Contact только при enemy в том же узле.

## Статус

`ready_for_verifier` — после per-task проверки и merge в `wave/6-v04-core-mechanics`.

## TD-* предложения

Нет. Legacy `IReportFactory.Create` для recon-пути больше не используется; удаление legacy-члена — `T-65`.

## Процесс (трение)

- `git worktree add -b ... wave/6-v04-core-mechanics@4043dca` не принимает `<ref>@<commit>` как ревизию; создавал от `4043dca` (сверено `rev-parse`, совпадает с HEAD ветки волны).
- «No new types» запрещает private/nested state-классы: окно recon реализовано через `ConditionalWeakTable<GameState, Dictionary<string, ValueTuple<...>>>` (существующие framework-типы), без объявления новых типов.
- §6 задаёт Contact детерминированным (confidence 2 без p_detect); p_detect применяется только к `ReconResult`, поэтому edgePenalty «при входе» не используется на Contact-пути (Contact при начале боя — `CombatResolver@T-57`).
