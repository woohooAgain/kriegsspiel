# Отчёт задачи T-67 — детерминированный Report.Id / EffectiveOrder.Id / id курьеров и saved JSON

- **T-67:** детерминизм/воспроизводимость (`rules.md §2`): одинаковый seed/порядок → одинаковое состояние, включая сохраняемый JSON. Устранение недетерминизма `Report.Id`, `EffectiveOrder.Id` и id курьеров на production-пути.
- **Волна / ветка волны:** Wave 7 (G5), `wave/7-v04-integration-console-persistence` (база `cad7748`; merge `bcf4bdc`).
- **Ветка задачи / MR:** `task/T-67-deterministic-report-id-r2@620de39` (code `93665f7`; carries r1 code `31a2b84` = cherry-pick `7274563`); worktree implementer `/tmp/opencode/ks-implementer-T-67-r2`; MR не создавался (передача по refs), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-67-r1.md` (`task/T-67-deterministic-report-id@2494a94`, code `7274563`); r2 — `docs/projectDocs/reports/handoffs/implementer-T-67-r2.md` (`620de39`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/7-v04-integration-console-persistence` (worktree `/tmp/opencode/ks-verifier-T-67-r2`).

## Выполнено (по пунктам «Что сделать»)
1. **`Report.Id` детерминирован.** `Kriegsspiel.Core/Domain/Report.cs:42`: `Id` по умолчанию `""` (без `Guid.NewGuid()`); `Report.Create` не порождает случайный id. `ReportFactory` (`Kriegsspiel.Core/Reporting/IReportNarrator.cs`) присваивает `Id = "R" + (++_reportSequence).ToString("D6", InvariantCulture)` в обоих production-методах (`Create`, `CreateWithHonesty`) через `AssignId`; DI-регистрация `IReportFactory` — singleton (`ServiceRegistration.cs:45`), т.е. счётчик run-scoped.
2. **`FactKey` детерминирован.** `PlayerKnowledge.Apply` формирует `report:<Id>`; при детерминированном `Id` ключ детерминирован.
3. **`EffectiveOrder.Id` детерминирован.** `Kriegsspiel.Core/Domain/EffectiveOrder.cs`: `Id` по умолчанию `""`; `EffectiveOrder.From(order)` назначает `Id = order.Id + ":v" + OrderVersion` (invariant culture) — стабилен при пересоздании, различается по версии.
4. **id курьеров детерминированы.** `Kriegsspiel.Core/Arbitration/CourierPool.cs`: `CreateIdleCourier(string id)`; `EnsureCouriers` → `C{i+1:00}` (`C01`, `C02`, …); замена потерянного переиспользует id слота (`CreateIdleCourier(courier.Id)`). `ScenarioBundle.cs:45` задаёт `C{i+1:00}`.
5. **Saved JSON.** Два TTY-прогона `test_01` (seed сценария 2001) дают байт-идентичные `saves/*.json` после нормализации имени (совпадает и `effectiveOrders[].value.id`, и `couriers[].id`, и `Report.Id`).

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Domain/Report.cs` (M)
- `Kriegsspiel.Core/Reporting/IReportNarrator.cs` (M)
- `Kriegsspiel.Core/Domain/EffectiveOrder.cs` (M)
- `Kriegsspiel.Core/Arbitration/CourierPool.cs` (M)
- `Kriegsspiel.Core.Tests/ReportTests.cs` (M)
- `Kriegsspiel.Core.Tests/PersistenceTests.cs` (M)
- `docs/projectDocs/reports/handoffs/implementer-T-67-r2.md` (A, process-артефакт)

`git diff --name-status cad7748..620de39` = ровно перечисленные файлы. Вне ownership не менялись `PlayerKnowledge.cs`, `ReportDto.cs`, `GameStateMapper.cs`, `OrderDtos.cs`, `Courier.cs`, TTY fixtures, `rules.md`, `AGENTS.md`, `todo.md`. Новых проектов/типов нет.

## Проверки (evidence refs; seam-assertion при пересечении ownership)
- Pre-merge (worktree `/tmp/opencode/ks-verifier-T-67-r2`, detached @`620de39`, независимо пере-выполнено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test Kriegsspiel.slnx --no-build` → **209/209 passed**, 0 failed, 0 skipped.
  - `--filter "FullyQualifiedName~ReportTests"` → **22/22 passed** (детерминизм/уникальность `Report.Id`, `FactKey`, `EffectiveOrder.Id`, id курьеров).
  - `--filter "FullyQualifiedName~PersistenceTests"` → **15/15 passed** (same-seed identical JSON, round-trip сохранение id).
  - Pathspec: `git diff cad7748..620de39 -- '*.cs' | grep -E '^\+\s*.*\b(class|record|struct|interface|enum)\b'` → пусто (NO_NEW_TYPES); изменённых/новых `*.csproj`/`*.slnx` нет.
  - `grep Guid.NewGuid Kriegsspiel.Core/Domain/Report.cs Kriegsspiel.Core/Domain/EffectiveOrder.cs Kriegsspiel.Core/Arbitration/CourierPool.cs Kriegsspiel.Core/Reporting/IReportNarrator.cs` → пусто (EXIT=1).
  - Round-1 фикс сохранён: blob `Report.cs`/`IReportNarrator.cs` @`7274563` = @`31a2b84` = @`620de39` (`fc1502f…`, `4c2fd72…`).
  - TTY `test_01` ×2 (`script` + `Kriegsspiel.Console/Fixtures/test_01.stdin`, `--Scenario test_01`):
    - run1 → exit 0, `saves/20261207_145832.json`; run2 → exit 0, `saves/20261207_145839.json`; оба содержат `Сохранение загружено.` и `Сценарий завершён.`
    - sha256 обоих (после копирования) = `5bb081912cf972d715dec1fb4bc5bf37bb5225c09f4442e0a80d7468cee4b8ef`; `diff` = 0 строк.
    - JSON: `couriers[].id` = `C01`,`C02`; `effectiveOrders[].value.id` = `player:360:1IR:1:v1`, `enemy:360:ENEMY_1:v1`, `enemy:390:ENEMY_1:v1`; `Report.Id` = `R000001..R000005` (уникальны); `knowledge facts` = `report:R000001`,`report:R000002`.
- **Seam (cross-ownership, PI-023):** изменение `ReportFactory` (`IReportNarrator.cs`) затрагивает всех потребителей `IReportFactory` (`T-55`–`T-58` резолверы, `T-61` arbiter). Assertion на production-путь: TTY `test_01` использует singleton `IReportFactory` из `ServiceRegistration` через реальные резолверы/`Arbiter`; сохранение даёт детерминированные `R000001..R000005` и байт-идентичные save двух прогонов — шов подтверждён на реальной фабрике, не model-проверкой.
- Post-merge (worktree `/tmp/opencode/ks-verifier-T-67-r2`, ветка волны @ merge `bcf4bdc`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test Kriegsspiel.slnx --no-build` → **209/209 passed**.

## Верификация (verifier)
- **Вердикт: verified.**
- Ownership: diff `cad7748..620de39` — ровно ownership-файлы T-67 (Report.cs, IReportNarrator.cs, EffectiveOrder.cs, CourierPool.cs, ReportTests.cs, PersistenceTests.cs) + handoff. Изменений в `PlayerKnowledge.cs`/`ReportDto.cs`/`GameStateMapper.cs`/`OrderDtos.cs`/`Courier.cs` нет.
- Все пункты «Готово» T-67 выполнены: `Id` детерминирован без случайного `Guid` на production-путях `Report`/`EffectiveOrder`/курьеров; `Report.Id` уникален в пределах прогона; `FactKey` детерминирован; `EffectiveOrder.Id`/id курьеров стабильны при save/load; два `test_01` прогона с одинаковым seed дают идентичные `saves/*.json` (включая `effectiveOrders[].value.id` и `couriers[].id`); build/test зелёные; новых проектов/типов нет.
- **PI-024:** известного неразрешённого нарушения `rules.md` на production-пути нет — полное равенство save двух same-seed прогонов подтверждает отсутствие остаточного недетерминизма в сохраняемом состоянии. Остаточные `Guid.NewGuid`-defaults (`Order.cs:70`, `Courier.cs:14`, `MovableObject.cs:23`, `ZoneObject.cs:20`) — вне ownership и не на production-путях сохранения (production переопределяет id; эмпирически save идентичен), вынесены как TD, не блокер.
- Атрибуция: task-коммиты — `implementer <implementer@kriegsspiel.local>` (+ trailer `Made-by-Agent: implementer`); merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); `git log --format='%ae' cad7748..bcf4bdc | sort -u` = {implementer, verifier}; коммитов в `master`/чужие ветки нет; task-ветка изолирована в собственном worktree.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-67-deterministic-report-id-r2@620de39` → `wave/7-v04-integration-console-persistence` `--no-ff` (merge `bcf4bdc`).
- **Post-merge в контексте волны:** build / full suite → PASS (209/209).

## Процесс (трение)
- Низко: r1 (`blocked`) корректно определил остаточный источник недетерминизма (`EffectiveOrder.Id` вне ownership); r2 закрыл его после расширения ownership `architect` без повторных эскалаций.
- Низко: общий primary checkout (`/mnt/d/Development/Kriegsspiel`) не чист — содержит staged-реверт `docs/projectDocs/todo.md` к до-расширенной версии (`M  todo.md`; blob рабочего дерева `3420723` vs актуальный `797122e` в `master`/wave) и незакоммиченные правки `.opencode/*`. Проверка велась по blob-у ветки волны (актуальная расширенная карточка `EffectiveOrder.cs`+`CourierPool.cs`), не по рабочему дереву primary; коммитов из primary не делалось. Рекомендация: владельцу процесса привести primary в чистое состояние (не в scope T-67).
- Низко: `dotnet run --project` пишет `saves/` в CWD worktree; для сравнения имя файла (timestamp) нормализуется.

## Заметки / tech-debt
- **TD (debt, low):** `Courier.Id` (`Kriegsspiel.Core/Domain/Courier.cs:14`) по умолчанию остаётся `Guid.NewGuid()`, но production-пути (`CourierPool`, `ScenarioBundle`) явно задают `Id`; рассмотреть удаление случайного default в `T-65` (аналогично `Order.Id`/`MovableObject.Id`/`ZoneObject.Id`). Не влияет на saved-JSON детерминизм T-67 (production-путь переопределяет id, два прогона идентичны).
- Формат `EffectiveOrder.Id = <orderId>:v<version>` выбран implementer'ом как минимально-детерминированный; карточкой длина/формат не заданы — при необходимости унифицировать в `T-65`.
