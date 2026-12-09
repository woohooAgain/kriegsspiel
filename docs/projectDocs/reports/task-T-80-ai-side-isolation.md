# Отчёт задачи T-80 — Изоляция знания по сторонам и доставка Red-донесений (Wave 14)

- **T-80:** `docs/projectDocs/todo.md` r15, `:1660-1686` (Wave 14, FS-028 §1; C1/C2/C5-модель; impact-list M2/M3/M5).
- **Волна / ветка волны:** Wave 14 / `wave/14-fs028-ai-doctrine@2ae5fc8` (план r15).
- **Ветка задачи / MR:** `task/T-80-ai-doctrine@53e8c88`; handoff `docs/projectDocs/reports/handoffs/implementer-T-80-r1.md` (`53e8c88`).
- **Раунды:** r1 — handoff `implementer-T-80-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-80-r1` (база `2ae5fc8`, merge `--no-ff` task-ветки, отчёт — коммит на этой ветке; ветка волны fast-forward до неё).
- **Спека/канон:** FS-028 v0.5 `C1/C2/C5` ↔ M2/M3/M5 (impact-list `rules-auditor-enemy-hq-r1.md` §6); `rules.md` v0.5 `§2/§4/§6`; gate `verifier-gate-fs028-r2.md` (`gate_passed`).

## Выполнено (по пунктам «Что сделать»)

1. **Канал донесений и знание.** `Arbiter.DeliverReport` по-прежнему добавляет любое донесение в `state.DeliveredReports` и в `deliveredNow` (журнал симуляции), но `_knowledge.Apply(state.Knowledge, report)` вызывается только при `report.SourceFaction == Faction.Blue`. Red-донесение не пополняет `PlayerKnowledge` и не считается знанием игрока.
2. **Red recon через штатный пайплайн.** `Arbiter.RunRecon` обходит всех юнитов с `Strength > 0` (Blue и Red) в лексикографическом порядке `unit.Id`; для Red-юнита `ReconResolver.ResolveRecon` ↔ `ReportDeliveryResolver.ResolveLegBackMinutes` строит плечо до `hqZoneRed` (`GameState.OwnHqZoneId(Red)`) с `SourceFaction == Red`. Blue-поведение не изменено.
3. **`ReconResolver.ResolveContact` / TD-005 не тронуты** (не на production-пути; вне scope с причиной).
4. **Тесты в существующих классах.** `ArbiterIntegrationTests`: C1/C2/M2/M3 (per-side `Couriers.Count(c => c.Faction == side) == K_s`, `Courier.Faction`, `TLeg`/`DeliverAt` enemy-приказа от `hqZoneRed` vs Blue от `hqZoneBlue`, Red-приказ не расходует Blue-курьер/очередь, Query > Order + FIFO внутри стороны, Red recon создаёт Red-донесение без Blue-знания). `DomainInvariantsTests`: Red-донесение в `DeliveredReports`, но `state.Knowledge` пусто/неизменно; Blue-донесение по-прежнему обновляет знание.

## Изменённые/созданные файлы (только ownership)

`git diff --name-only 2ae5fc8...53e8c88`:

- `Kriegsspiel.Core/Arbitration/Arbiter.cs`
- `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
- `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
- Handoff `docs/projectDocs/reports/handoffs/implementer-T-80-r1.md` (процессный file-first артефакт).

Все три продуктовых файла входят в `Владеет файлами` карточки T-80. `FogOfWarTests.cs` (в ownership как альтернатива) не менялся — семантические Red/Blue-проверки знания размещены в `DomainInvariantsTests.cs`. Вне ownership (`Kriegsspiel.Console/**`, `Content/**`, `EnemyDoctrine.cs`, `CourierPool.cs`, `Courier.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`) не тронуто. Новых типов/проектов нет; `*.slnx`/`*.csproj` не менялись.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-80-r1`, дерево merge-коммита (= `wave/14-fs028-ai-doctrine@2ae5fc8` + `task/T-80-ai-doctrine@53e8c88`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests"` (task-ветка) → **Failed: 0, Passed: 63, Skipped: 0**.
- `dotnet test Kriegsspiel.slnx --no-build` (post-merge) → **Failed: 0, Passed: 286, Skipped: 0, Total: 286**.
- **Pathspec / negative-list (`2ae5fc8...53e8c88`):**
  - `git diff … -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum) '` → пусто (новых объявлений типов нет).
  - `git diff … --name-only -- '*.slnx' '*.csproj' AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` → пусто.
  - `git grep -n '"hqZone"' -- Content/scenarios` → пусто (exit 1); `git grep -n 'Faction Faction\|Faction Side' -- Kriegsspiel.Core/Domain/Courier.cs` → `Courier.cs:15` (per-side поле присутствует от `T-87`).
- **Seam-assertion (PI-023; Red recon → плечо `hqZoneRed`):** `ReportDeliveryResolver.ResolveLegBackMinutes` резолвит `GameState.OwnHqZoneId(source.Faction)` (`IReportNarrator.cs:226`, `GameState.cs:30`); тест `RunRecon_ProcessesRedReconUnit_AndCreatesRedReportWithoutKnowledge` фиксирует `DeliveryMinute - EventMinute == 5 == HR→ZR` и `SourceFaction == Red`.
- **Атрибуция:** коммит `53e8c88` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; merge — `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier`. Коммитов в чужие ветки нет.

### C1/C2/C5 (покрытие)

- **C1 (два штаба / плечи от своего HQ, M1/M2):** `AdvanceTo_OrderCourierLeg_IsResolvedFromOwnSideHq` (Red-приказ получает плечо `HR→ZR`, Blue — `HB→ZB`, и они различаются).
- **C2 (раздельные пулы/доставка по стороне, M3):** `AdvanceTo_CreatesCouriersPerSide_FromScenarioPoolCounts` (`Couriers.Count(c => c.Faction == side) == K_s`, уникальные id), `AdvanceTo_RedOrder_DoesNotConsumeBlueCourierOrQueue` (Red-приказ не вытесняет Blue из очереди), `CourierPool_PrioritizesQueriesAndKeepsFifoWithinSide` (Query > Order и FIFO внутри стороны).
- **C5 (изоляция знания в модели, M6):** `DomainInvariantsTests.AdvanceTo_RedReport_IsDeliveredButDoesNotUpdateKnowledge` (Red-донесение в `DeliveredReports`/`NewReports`, `state.Knowledge` пусто) и `AdvanceTo_BlueReport_StillUpdatesKnowledge` (Blue-донесение по-прежнему обновляет знание) — UI-скрытие Red-донесений/логистики остаётся scope `T-81`/`T-82`.
- **Red recon (C1/C2-канал):** `ArbiterIntegrationTests.RunRecon_ProcessesRedReconUnit_AndCreatesRedReportWithoutKnowledge` (Red-донесение `Kind == Recon`, `ObservedZoneId == "Y"`, доставка в `hqZoneRed`, Blue-знание не пополняется).
- **Детерминизм:** существующий `AdvanceTo_SameSeed_ProducesSameEventSequence_AndUnitState` и полный прогон `286/286` зелёные; RNG-порядок Blue-сценариев не регрессировал.

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует. Проверено соответствие `Что сделать` ↔ `Как проверить` ↔ `Готово, если`; ownership строгий; `ResolveContact`/TD-005 не расширены.
- **Merge в ветку волны:** выполнен `--no-ff` merge task-ветки (`53e8c88`) на `verifier/T-80-r1`; ветка `wave/14-fs028-ai-doctrine` fast-forward до `verifier/T-80-r1` (refs — в Status Envelope).
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0; test 286/286 (filtered 63/63).

## Процесс (трение)

- Низкое: `wave/14-fs028-ai-doctrine` занята worktree `/tmp/opencode/ks-wave14-fs028-ai-doctrine` (clean, `@2ae5fc8`) — merge выполнен на `verifier/T-80-r1` с последующим fast-forward ветки волны (прецедент `T-79`/`T-87`).
- Низкое: `FogOfWarTests.cs` числится в ownership как альтернатива `DomainInvariantsTests.cs`; выбран `DomainInvariantsTests.cs` (карточка допускает «`FogOfWarTests`/`DomainInvariantsTests`»).

## Заметки / tech-debt

- Новых `TD-*` нет: всё в scope `T-80`. TD-005 (`ReconResolver.ResolveContact` dedup) не расширялся, остаётся вне production-пути.
- Production-wiring `Observations` из `DeliveredReports` и скрытие Red-донесений/логистики в экранах игрока — scope `T-81`/`T-82` (владеют `GameLoop`/экранами); в `T-80` сознательно не трогалось.
