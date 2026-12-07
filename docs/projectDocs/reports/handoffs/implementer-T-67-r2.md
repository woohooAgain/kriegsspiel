# Implementer handoff — T-67 (round 2)

- **Target:** `T-67` — Детерминированный `Report.Id` / `EffectiveOrder.Id` / id курьеров, saved JSON
- **Wave:** Wave 7 (G5)
- **Round:** 2
- **Worktree:** `/tmp/opencode/ks-implementer-T-67-r2`
- **Branch:** `task/T-67-deterministic-report-id-r2`
- **Base:** `wave/7-v04-integration-console-persistence@cad7748` (includes updated T-67 card: `EffectiveOrder.cs` + `CourierPool.cs` ownership + `effectiveOrders[].value.id`/`couriers[].id` checks)
- **Commits:**
  - `31a2b84` — carried-forward round-1 code (`cherry-pick 7274563`: deterministic run-scoped `Report.Id` in `ReportFactory`, tests)
  - `93665f7` — round 2: deterministic `EffectiveOrder.Id` + courier ids
- **MR target:** `wave/7-v04-integration-console-persistence` (implementer не мержит)
- **Карточка:** `docs/projectDocs/todo.md` (Wave 7, `T-67`, updated card); сценарий волны `:149-164`; канон `rules.md §2` (не редактировался).

## Дельта (round 2)

Закрыт блокер round-1: `EffectiveOrder.Id` больше не генерируется случайным `Guid`, id курьеров на production-путях создания (`EnsureCouriers`, замена потерянного) детерминированы. `Report.Id`/`FactKey` из round-1 сохранены. Saved JSON двух TTY-прогонов `test_01` стал **байт-идентичным** (ранее различался только `effectiveOrders[].value.id`).

## Что сделано (по пунктам «Что сделать»)

1. **`EffectiveOrder.Id` детерминирован.** `Kriegsspiel.Core/Domain/EffectiveOrder.cs`: `Id` по умолчанию `""` (убран `Guid.NewGuid`); `EffectiveOrder.From(order)` назначает `Id = order.Id + ":v" + OrderVersion` (инвариантная культура) — стабилен при пересоздании, различается по версии приказа.
2. **`CourierPool` id детерминированы.** `Kriegsspiel.Core/Arbitration/CourierPool.cs`: `CreateIdleCourier(string id)` проставляет `Id = id`; `EnsureCouriers` назначает `C{i+1:D2}` (`C01`, `C02`, …); замена потерянного курьера переиспользует id потерянного слота (`CreateIdleCourier(courier.Id)`). Убран неявный случайный `Guid`-id с этих путей (в owned-файлах `Guid.NewGuid` нет).
3. **Saved JSON.** Два TTY-прогона `test_01` (seed сценария 2001) идентичны; `effectiveOrders[].value.id` = `player:360:1IR:1:v1`, `enemy:360:ENEMY_1:v1`, `enemy:390:ENEMY_1:v1`; `couriers[].id` = `C01`, `C02`; `Report.Id` = `R000001..R000005`.
4. **Проверки.** Добавлены `ReportTests`: `EffectiveOrder_FromIsDeterministicFromOrderIdAndVersion`, `CourierPool_EnsureCouriersAssignsDeterministicIds`, `CourierPool_LostCourierReplacementReusesSlotId`; `PersistenceTests`: `Serialize_DeterministicIdsProduceIdenticalJson`, `RoundTrip_PreservesDeterministicEffectiveOrderAndCourierIds`.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Domain/Report.cs` (round-1, carried)
- `Kriegsspiel.Core/Reporting/IReportNarrator.cs` (round-1, carried)
- `Kriegsspiel.Core/Domain/EffectiveOrder.cs` (round-2)
- `Kriegsspiel.Core/Arbitration/CourierPool.cs` (round-2)
- `Kriegsspiel.Core.Tests/ReportTests.cs`
- `Kriegsspiel.Core.Tests/PersistenceTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-67-r2.md` (process-артефакт)

Не менялись: `PlayerKnowledge.cs`, `ReportDto.cs`, `GameStateMapper.cs`, `OrderDtos.cs`, `Courier.cs`, TTY fixtures, `rules.md`, `AGENTS.md`, `todo.md`. Новых проектов/типов нет.

## Проверки (команды → результат) — worktree r2

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Passed! Failed: 0, Passed: 209, Skipped: 0, Total: 209**.
- `dotnet test Kriegsspiel.Core.Tests/... --filter "FullyQualifiedName~ReportTests"` → **Passed: 22, Failed: 0**.
- `dotnet test Kriegsspiel.Core.Tests/... --filter "FullyQualifiedName~PersistenceTests"` → **Passed: 15, Failed: 0**.
- Pathspec vs base `cad7748`: `git diff cad7748 -- '*.cs' | grep -E '^\+\s*.*\b(class|record|struct|interface|enum)\b'` → **пусто (NO_NEW_TYPES)**; новых `*.csproj`/`*.slnx` нет; `grep Guid.NewGuid EffectiveOrder.cs CourierPool.cs` → **пусто**.
- TTY `test_01` ×2 (`script` + `Kriegsspiel.Console/Fixtures/test_01.stdin`, `--Scenario test_01`):
  - run1 → exit 0, save `saves/20261207_145314.json`, лог `/tmp/opencode/t67-r2-run1.log`, копия `/tmp/opencode/t67-r2-run1.json`.
  - run2 → exit 0, save `saves/20261207_145327.json`, лог `/tmp/opencode/t67-r2-run2.log`, копия `/tmp/opencode/t67-r2-run2.json`.
  - `diff` содержимого (`/tmp/opencode/t67-r2-save.diff`) → **0 строк**; `sha256` обоих = `5bb081912cf972d715dec1fb4bc5bf37bb5225c09f4442e0a80d7468cee4b8ef`.
  - В save: `couriers[].id` = `C01`,`C02`; `effectiveOrders[].value.id` = `*:v1`; `Report.Id` = `R000001..R000005`. Оба прогона содержат `Сохранение загружено.` и `Сценарий завершён.`.

## Статус

`ready_for_verifier` — owned-часть T-67 (rounds 1+2) реализована, тесты и TTY-детерминизм saved JSON подтверждены.

## TD-* предложения

- **TD (debt, low):** `Courier.Id` (`Kriegsspiel.Core/Domain/Courier.cs:14`) по умолчанию по-прежнему `Guid.NewGuid()`, но production-пути `CourierPool`/`ScenarioBundle` явно переопределяют `Id`. Рассмотреть удаление случайного default в `T-65` для устранения скрытой недетерминированности при прямом `new Courier()`.

## Процесс (трение)

- Round-1 блокер закрыт расширением ownership (план `arch`), повторных эскалаций не потребовалось. Стоимость: низко.
- Формат `EffectiveOrder.Id` (`<orderId>:v<version>`) выбран как минимально-детерминированный и стабильный; длина/формат не заданы карточкой — при необходимости унифицировать в `T-65`.
