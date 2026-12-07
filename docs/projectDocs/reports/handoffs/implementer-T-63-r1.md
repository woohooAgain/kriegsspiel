# Implementer handoff — T-63 (round 1)

- **Target:** `T-63` — Persistence v0.4
- **Wave:** Wave 7 (G2)
- **Round:** 1
- **Worktree:** `/tmp/opencode/ks-implementer-T-63-r1`
- **Branch:** `task/T-63-persistence-v04` (от `wave/7-v04-integration-console-persistence@4c0520e`)
- **Base / sync:** `4c0520e667defa87e7d171c7225a942ea4ef49cc` (= `wave/7-v04-integration-console-persistence`, включает merge `T-61`).
- **MR target:** `wave/7-v04-integration-console-persistence` (implementer не мержит).
- **Карточка:** `docs/projectDocs/todo.md` (Wave 7, `T-63`, `:635-670`); launch plan `:821-832`; сценарий волны `:147-163` (persistence assertions `:154`); канон `rules.md §1 п.6, §2` (детерминизм/воспроизводимость).

## Дельта (round 1, первичная реализация)

DTO/маппер/тесты персистентности приведены к v0.4-состоянию; круговая загрузка сохраняет `HqZoneId`, `CourierMinutes`, edge-локации юнитов, `PendingOrder`, `Outcome`/времена приказов, ETA/legacy-тайминги курьеров, наблюдательные поля донесений; продолжение после load детерминировано (Clock + RNG).

## Что сделано (по пунктам «Что сделать»)

1. **DTO покрывают ключевое v0.4-состояние** (только существующие DTO-типы, без новых классов):
   - `GameStateDto`: `HqZoneId` (в дополнение к `ScenarioId`, `Seed`/`RngState`/`RngCallCount`, `Turn`, `EndMinute`).
   - `ZoneDto`: `CourierMinutes` (к `TravelMinutes`/`EdgeTypes`); зоны/рёбра/время курьера.
   - `UnitDto`: `IsOnEdge`/`EdgeFromZoneId`/`EdgeToZoneId`/`RemainingMinutes`/`EntryEdgeType`, `LastMovedMinute`/`LastFoughtMinute`, `PendingOrder` (`OrderDto?`).
   - `OrderDto`/`EffectiveOrderDto`: `ForbiddenZoneId`, `Outcome`, `CreatedMinute`/`SentMinute`/`DeliverAt` (deadline сохраняется через `NotLaterThan`).
   - `CourierDto`: `SentMinute`/`DeliverAt`/`ReturnAt`/`LossReturnAt`, `TLeg`/`TLegBack` (ETA — `ExpectedDeliveryMinute`/`ExpectedReturnMinute`).
   - `ReportDto`: `ObservedZoneId`, `ReportedOwnStrength`, `ReportedEnemyStrength`.
   - `KnowledgeDtos` уже покрывают `PlayerKnowledge`/`ZoneKnowledge`/`KnowledgeClaim` (knowledge/report log) — не менялись.
2. **`GameStateMapper`/`GameStatePersistence`.** Домен ↔ DTO без сериализации живого `GameState`; `HqZoneId` восстанавливается через backing-field (init-only) вместе с `ScenarioId`; после load `PendingOrder` связывается с тем же объектом из `Orders` (по `Id`), `EffectiveOrder` — с объектом из `EffectiveOrders`. `PersistenceSchema.CurrentVersion` поднята до `2` (схема v0.4; совместимость со старыми сейвами не требуется).
3. **`JsonSaveStore`.** Save/load в `saves/` (gitignored), пути через `Path.Combine`, стабильные JSON options через `PersistenceJson.Options`, `LatestSavePath` сортирует по имени файла (`Ordinal`). Новых классов нет.
4. **`PersistenceTests` переписаны под v0.4 round-trip.** Покрытие: часы (Now/очередь/`PendingKeys`), seed/RNG state, зоны/рёбра/`CourierMinutes`, edge-локации юнита, приказы/effective/pending/outcome, курьеры/ETA, in-transit/delivered/lost донесения, knowledge/report log, EventLog/PendingEvents, `HqZoneId`/`EndMinute`, детерминированное продолжение (Clock + RNG после load), `ApplyTo` на существующем состоянии, отказ неподдерживаемой версии схемы.

## Изменённые файлы (ownership)

- `Kriegsspiel.Core/Persistence/ClockDto.cs` (не менялся)
- `Kriegsspiel.Core/Persistence/CourierDtos.cs`
- `Kriegsspiel.Core/Persistence/GameEventDto.cs` (не менялся)
- `Kriegsspiel.Core/Persistence/GameStateDto.cs`
- `Kriegsspiel.Core/Persistence/GameStateMapper.cs`
- `Kriegsspiel.Core/Persistence/GameStatePersistence.cs` (не менялся)
- `Kriegsspiel.Core/Persistence/KnowledgeDtos.cs` (не менялся)
- `Kriegsspiel.Core/Persistence/OrderDtos.cs`
- `Kriegsspiel.Core/Persistence/PersistenceJson.cs` (не менялся)
- `Kriegsspiel.Core/Persistence/PersistenceSchema.cs`
- `Kriegsspiel.Core/Persistence/ReportDto.cs`
- `Kriegsspiel.Core/Persistence/UnitDtos.cs`
- `Kriegsspiel.Core/Persistence/ZoneDtos.cs`
- `Kriegsspiel.Console/Persistence/JsonSaveStore.cs`
- `Kriegsspiel.Core.Tests/PersistenceTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-63-r1.md` (process-артефакт)

Вне ownership не менялись: `rules.md`, `AGENTS.md`, `todo.md`, домен, резолверы, `GameLoop`/`ServiceRegistration`, `appsettings.json`. Новых типов/классов/проектов нет.

## Проверки (команды → результат) — worktree r1

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~PersistenceTests" --no-build` → **12/12 passed**.
- `dotnet test Kriegsspiel.slnx --no-build` → **210/210 passed** (без регрессий).
- `git diff --name-only` → изменены только owned-файлы `T-63` (см. выше) + handoff.

## Замечания / ограничения (не блок)

- DTO расширенных сущностей (`CargoDto`/`CivilianGroupDto`/`OrderBranchDto`, `MovementMode`/`OrderConstraint`) пока остаются, т.к. домен ещё содержит эти типы; их удаление — ownership `T-65` (`Kriegsspiel.Core/Persistence/**`, Wave 8). В v0.4-тестах они не используются.
- `JsonSaveStore.Save` использует имя с точностью до секунды; два прогона в одну секунду перезапишут файл. Детерминизм-проверка волны нормализует имя и сравнивает содержимое — не влияет.
- TTY save/load smoke — проверка `T-62`/волны; `T-63`-карточка требует только build + `PersistenceTests`.

## Статус

`ready_for_verifier` — per-task проверка и merge в `wave/7-v04-integration-console-persistence` (после `T-61`, до `T-62`).

## TD-* предложения

- Не выявлено новых вне-scope продуктовых находок, требующих `TD-*`. (Существующий TD `Report.Id = Guid` для побайтной воспроизводимости относится к домену `T-50`/`T-66`.)

## Процесс (трение)

- DTO-файлы содержат много extended-полей, которые ещё компилируются; пришлось точечно добавлять v0.4-поля, не удаляя расширенные, чтобы не задеть ownership `T-65`. Стоимость: низко.
- `ScenarioId`/`HqZoneId` — init-only в `GameState`; для `ApplyTo` сохранён приём с backing-field reflection (как было для `ScenarioId`). Стоимость: низко.
- `PendingOrder` в домене — ссылка на `Order` из `Orders`; при load добавлена перепривязка по `Id`, иначе граф объектов расходился бы с исходным (мутации pending не отражались бы в `Orders`). Стоимость: низко.
- Проверки `T-63` не требуют TTY; полный TTY save/load прогон не запускался (это `T-62`/волна, `GameLoop` на базе ещё не переделан). Стоимость: низко.
