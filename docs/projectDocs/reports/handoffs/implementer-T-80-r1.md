# Handoff: implementer — T-80 (изоляция знания по сторонам и донесения enemy)

- **Роль:** implementer
- **Target:** `T-80` (Wave 14, FS-028, C1/C2/C5; impact-list M2/M3/M5)
- **Раунд:** r1
- **Дата:** 09.12.26
- **Ветка/worktree:** `task/T-80-ai-doctrine` / `/tmp/opencode/ks-implementer-T-80-r1`
- **База:** `wave/14-fs028-ai-doctrine@2ae5fc8` (T-79 влит, план r15)
- **Коммиты:** `task/T-80-ai-doctrine` (реализация; handoff — отдельным коммитом этой же ветки)
- **MR:** `task/T-80-ai-doctrine` → `wave/14-fs028-ai-doctrine`

## 1. Закрываемые пункты карточки (Что сделать)

1. **Канал донесений и знание.** `Arbiter.DeliverReport` по-прежнему добавляет любое донесение в `state.DeliveredReports` и в `deliveredNow` (журнал), но `_knowledge.Apply(state.Knowledge, report)` вызывается только при `report.SourceFaction == Faction.Blue`. Red-донесение не пополняет `PlayerKnowledge` и не считается знанием игрока.
2. **Red recon через штатный пайплайн.** `Arbiter.RunRecon` обходит всех юнитов с `Strength > 0` (Blue и Red) в лексикографическом порядке `unit.Id`; для Red-юнита `ReconResolver.ResolveRecon` создаёт донесение с `SourceFaction == Red`, `ArrivesAt` — через `ReportDeliveryResolver.ResolveLegBackMinutes` до `hqZoneRed` (механизм плеча из `T-87`); Blue-поведение не меняется.
3. **`ResolveContact`/TD-005 не трогал** (не на production-пути, вне scope с причиной).
4. **Тесты в существующих классах:** `ArbiterIntegrationTests` — C1/C2/M2/M3 (per-side `Couriers.Count == K_s`, `Courier.Faction`, `TLeg`/`DeliverAt` от своего HQ, Red-приказ не расходует Blue-курьер/очередь, Query > Order + FIFO внутри стороны, Red recon создаёт Red-донесение без Blue-знания); `DomainInvariantsTests` — Red-донесение в `DeliveredReports`, но `state.Knowledge` пусто/неизменно; Blue-донесение по-прежнему обновляет знание.

## 2. Изменённые/созданные файлы (ownership)

- `Kriegsspiel.Core/Arbitration/Arbiter.cs`
- `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs`
- `Kriegsspiel.Core.Tests/DomainInvariantsTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-80-r1.md` (handoff-артефакт)

Других файлов не трогал. `Courier.Faction`/per-side пул/плечи уже реализованы `T-87`; `GameLoop`-wiring `Observations`/UI-фильтрация — вне ownership (`T-81`/`T-82`).

## 3. Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → **Build succeeded**, 0 Warning(s), 0 Error(s).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~DomainInvariantsTests|FullyQualifiedName~FogOfWarTests"` → **63 passed**, 0 failed, 0 skipped.
- `dotnet test Kriegsspiel.slnx` → **286 passed**, 0 failed, 0 skipped.
- `git grep -n '"hqZone"' -- Content/scenarios` → пусто (exit 1).
- `git grep -n 'Faction Faction\|Faction Side' -- Kriegsspiel.Core/Domain/Courier.cs` → `Courier.cs:15: public Faction Faction { get; init; } = Faction.Blue;`.
- `git diff HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum) '` → пусто (новых типов нет).
- `git diff wave/14-fs028-ai-doctrine...HEAD --name-only` → только три owned-файла + handoff; `*.slnx`/`*.csproj` не менялись.

## 4. Решения/ограничения

- **Знание изолировано по `SourceFaction`, а не по типу донесения.** Red recon/contact/query-answer всё равно доставляются в общий журнал (`DeliveredReports`, `NewReports`), чтобы `T-81` строил `Observations` модели; фильтрация игрока — `T-81`/`T-82`.
- **RunRecon порядок** — `unit.Id` (лексикографически), без изменений RNG-контракта; Blue-набор обрабатывается как раньше, Red-юниты без `Recon`-приказа возвращают `null`.
- **Query > Order / FIFO** проверены на уровне `CourierPool` (у `Arbiter` нет публичного query-API; запросы планируются консолью), с 1 курьером на сторону и занятым первым сообщением. Это доказывает приоритет и FIFO внутри стороны без межсторонней конкуренции.
- **Тестовая двухсторонняя карта** (`ArbiterIntegrationTests.BuildTwoSidedState`) намеренно имеет разные плечи от штабов: `HB→ZB=40`, `HR→ZR=5`, `HB→ZR=60`; тест `OrderCourierLeg` проверяет, что Red-приказ получает плечо от `hqZoneRed`, а не от Blue-штаба.
- **Red-донесение о знании** проверяется через прямой `ReportDelivered`-event с payload (без новых тест-типов) — гарантирует, что изоляция находится в `DeliverReport`, а не в конкретном резолвере.
- Новых типов/проектов/конфиг-ключей нет; `AGENTS.md`/`rules.md`/`todo.md`/`Content/**` не менялись.

## 5. Статус

`ready_for_verifier` (T-80). Проверки карточки выполнены; C1/C2/M2/M3/M5-инварианты подтверждены тестами; build/test зелёные.

## 6. TD-предложения

- Нет новых TD. TD-005 (`ReconResolver.ResolveContact` dedup) не расширялся, остаётся вне production-пути.

## 7. Процесс (трение)

- **Граница query-пайплайна:** `Arbiter` не владеет планированием запросов; приоритет Query > Order и FIFO проверены на `CourierPool` в `ArbiterIntegrationTests`, а не через `Arbiter.AdvanceTo`. Если verifier ожидает именно Arbiter-уровень — нужен отдельный seam (вне ownership T-80).
- **Раунд/база:** ветка волны и `master` разошлись (волна `2ae5fc8`, master `8353b0b`); работал от ветки волны, диффы — от неё.
- **Стоимость:** средняя; discovery не требовался (refs переданы).
