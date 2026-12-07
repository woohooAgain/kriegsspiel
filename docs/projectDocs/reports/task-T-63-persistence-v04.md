# Отчёт задачи T-63 — Persistence v0.4

- **T-63:** `rules.md §1 п.6, §2` (детерминизм/воспроизводимость), сохранение состояния v0.4; трасса D. DTO/маппинг/JSON save-load на существующих типах; round-trip без нарушения детерминизма.
- **Волна / ветка волны:** Wave 7 (G2), `wave/7-v04-integration-console-persistence` (база `4c0520e` = tip после merge `T-61`).
- **Ветка задачи / MR:** `task/T-63-persistence-v04` @ `ae89dd6`; worktree implementer `/tmp/opencode/ks-implementer-T-63-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-63-r1.md` (`ae89dd6`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/7-v04-integration-console-persistence` (worktree `/tmp/opencode/ks-verifier-T-61-r1`, канонический checkout ветки волны), merge `7072c39`.

## Выполнено (по пунктам «Что сделать»)
1. **DTO покрывают ключевое v0.4-состояние (только существующие DTO-типы).** `GameStateDto.HqZoneId`; `ZoneDto.CourierMinutes` (к `TravelMinutes`/`EdgeTypes`); `UnitDto` — edge-локация (`IsOnEdge`/`EdgeFromZoneId`/`EdgeToZoneId`/`RemainingMinutes`/`EntryEdgeType`), `LastMovedMinute`/`LastFoughtMinute`, `PendingOrder`; `OrderDto`/`EffectiveOrderDto` — `ForbiddenZoneId`/`Outcome`/`CreatedMinute`/`SentMinute`/`DeliverAt` (deadline — `NotLaterThan`); `CourierDto` — `SentMinute`/`DeliverAt`/`ReturnAt`/`LossReturnAt`/`TLeg`/`TLegBack` (ETA — `ExpectedDeliveryMinute`/`ExpectedReturnMinute`); `ReportDto` — `ObservedZoneId`/`ReportedOwnStrength`/`ReportedEnemyStrength`.
2. **`GameStateMapper`/`GameStatePersistence`.** Маппинг домен↔DTO без сериализации живого `GameState`; `HqZoneId` восстанавливается через backing-field (init-only) вместе с `ScenarioId`; после load `PendingOrder` перепривязывается к тому же объекту из `Orders` по `Id`, `EffectiveOrder` — к объекту из `EffectiveOrders`; `PersistenceSchema.CurrentVersion` → `2`. Новых классов нет.
3. **`JsonSaveStore`.** save/load в `saves/` (gitignored), пути через `Path.Combine`, стабильные `PersistenceJson.Options`, `LatestSavePath` сортирует по имени файла (`Ordinal`). Новых классов нет.
4. **`PersistenceTests` переписаны под v0.4 round-trip** (12 тестов): часы (Now/очередь/`PendingKeys`), seed/RNG state, зоны/рёбра/`CourierMinutes`, edge-локация юнита, приказы/effective/pending/outcome, курьеры/ETA, in-transit/delivered/lost донесения, knowledge/report log, EventLog/PendingEvents, `HqZoneId`/`EndMinute`, детерминированное продолжение (Clock + RNG после load), `ApplyTo`, отказ неподдерживаемой версии схемы.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Persistence/CourierDtos.cs`
- `Kriegsspiel.Core/Persistence/GameStateDto.cs`
- `Kriegsspiel.Core/Persistence/GameStateMapper.cs`
- `Kriegsspiel.Core/Persistence/OrderDtos.cs`
- `Kriegsspiel.Core/Persistence/PersistenceSchema.cs`
- `Kriegsspiel.Core/Persistence/ReportDto.cs`
- `Kriegsspiel.Core/Persistence/UnitDtos.cs`
- `Kriegsspiel.Core/Persistence/ZoneDtos.cs`
- `Kriegsspiel.Console/Persistence/JsonSaveStore.cs`
- `Kriegsspiel.Core.Tests/PersistenceTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-63-r1.md` (process-артефакт)
- `docs/projectDocs/reports/task-T-63-persistence-v04.md` (этот отчёт)
- Вне ownership не менялись (`git diff --name-status 4c0520e...ae89dd6` = ровно эти ownership-файлы + handoff): `rules.md`, `AGENTS.md`, `todo.md`, домен, резолверы, `Arbiter`, `GameLoop`/`ServiceRegistration`, `appsettings.json`. Ни `.slnx`/`.csproj`.

## Проверки (evidence refs)
- Pre-merge (worktree implementer `/tmp/opencode/ks-implementer-T-63-r1`, ветка `task/T-63-persistence-v04` @ `ae89dd6`):
  - `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~PersistenceTests"` → **12/12 passed**.
  - `dotnet test Kriegsspiel.slnx` → **210/210 passed**, 0 failed, 0 skipped.
  - Constraint (PI-025): `git diff 4c0520e...ae89dd6 -- '*.slnx' '*.csproj'` пусто; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (**NO_NEW_TYPES_IN_DIFF**); `git diff --name-status` — только owned-файлы + handoff.
- Post-merge (worktree verifier `/tmp/opencode/ks-verifier-T-61-r1`, ветка волны @ merge `7072c39`):
  - `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
  - `dotnet test ... --filter "FullyQualifiedName~PersistenceTests"` → **12/12 passed**.
  - `dotnet test Kriegsspiel.slnx` → **210/210 passed**.
  - T-63-часть сценария волны (`todo.md:154`, round-trip/determinism) подтверждена `PersistenceTests` (round-trip всех требуемых групп состояния + `ContinuationAfterLoad_IsDeterministic`).

## Верификация (verifier)
- **Вердикт: verified.**
- **Схема vs `rules.md`:** DTO/round-trip покрывают v0.4-состояние из §1/§2/§3/§4/§5: `hqZone` (`HqZoneId`), `endMinute`, seed/PRNG state (§1 п.6); граф `Zone.CourierMinutes` + `TravelMinutes`/`EdgeTypes` (§2); локация юнита node/edge (`IsOnEdge`/from/to/remaining/entry-type) и `PendingOrder`/`EffectiveOrder` (§3); `Courier` тайминги/ETA (§4); `Order` target/forbidden/deadline/`Outcome`/времена (§5); донесения с observed/strength; knowledge/report log и EventLog.
- **Детерминизм:** `ContinuationAfterLoad_IsDeterministic` — после load очередь часов и RNG (`Restore(RngState)`) дают идентичную последовательность событий и 32 идентичных `NextInt`; `Seed`/`RngState`/`RngCallCount` сохраняются round-trip.
- **Constraint (PI-025/027):** новых DTO-типов/классов/проектов нет; pathspec `*.slnx`/`*.csproj` чист; домен/резолверы/`GameLoop`/`ServiceRegistration` не затронуты.
- **Ownership/атрибуция:** diff от `4c0520e` — только owned-файлы `T-63` + handoff; task-коммит — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет.
- **Изоляция run:** конкурирующих checkout `task/T-63-persistence-v04` нет (`git worktree list` — ветка только в worktree implementer); в общем каталоге HEAD не переключался; merge выполнен из worktree, где HEAD == ветка волны.
- **Тест-дельта:** `PersistenceTests` `4 → 12` `[Fact]` (net `+8` под v0.4-покрытие), что объясняет полный набор `202 → 210`; прочие тест-классы не менялись.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-63-persistence-v04` (`ae89dd6`) → `wave/7-v04-integration-console-persistence` `--no-ff` (merge `7072c39`).
- **Post-merge в контексте волны:** build / `PersistenceTests` / full suite → PASS.

## Процесс (трение)
- Merge выполнен из worktree `/tmp/opencode/ks-verifier-T-61-r1` (канонический checkout ветки волны): ветка волны уже занята этим worktree, повторный checkout невозможен; переиспользование оправдано, HEAD тождественен target-ref. Стоимость: низко.
- DTO расширенных сущностей (`CargoDto`/`CivilianGroupDto`/`OrderBranchDto` и т.п.) остаются, пока их типы есть в домене; удаление — ownership `T-65` (Wave 8). В v0.4-тестах не используются. Стоимость: низко.
- `ScenarioId`/`HqZoneId` init-only — восстановление через backing-field reflection (приём уже был для `ScenarioId`). Стоимость: низко.
- `PendingOrder` в домене — ссылка на `Order` из `Orders`; при load добавлена перепривязка по `Id` (иначе граф объектов расходился). Стоимость: низко.

## Заметки / tech-debt
- Новых `TD-*` нет.
- Существующий TD (`Report.Id = Guid` для побайтной воспроизводимости) относится к домену `T-50`/`T-66`, не к `T-63`.
- TTY save/load smoke (`СОХРАНИТЬ`/`ЗАГРУЗИТЬ`) — проверка `T-62`/волны; карточка `T-63` требует только build + `PersistenceTests`.
