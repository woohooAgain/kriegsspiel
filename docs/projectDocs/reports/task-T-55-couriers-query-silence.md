# Отчёт задачи T-55 — курьеры, отправка, запросы и тишина

- **T-55:** пул курьеров штаба и передача депеш под `rules.md` §2 шаг 1, §4, §6 (`QueryReply`/strength): очередь Order/Query, приоритет Query>Order и FIFO, `T_leg`/`T_leg_back` через `PathPlanner`, dispatch/ETA, потеря/возврат курьера, `QueryReply`/`QuerySilence`.
- **Волна / ветка волны:** Wave 6, `wave/6-v04-core-mechanics` (база `3651fa4`).
- **Ветка задачи / MR:** `task/T-55-couriers-query-silence` @ `2cee9f2`; worktree implementer `/tmp/opencode/ks-implementer-T-55-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-55-r1.md` (`2cee9f2`).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/6-v04-core-mechanics` (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`).

## Выполнено (по пунктам «Что сделать»)
1. `CourierPool` переделан под §4 на существующих private-типах: очередь `Order`/`Query`; приоритет `Query` > `Order`, далее FIFO по `createdMinute`, затем по внутренней sequence; отправка при свободном курьере в фактический тик `t` (`sentMinute=t`); состояния free/outbound/return/lost — через существующий `CourierState`.
2. `T_leg`/`T_leg_back` — через `PathPlanner.CourierLegMinutes`/`CourierLegBackMinutes` по `courierTime` от `HqZoneId` до узла юнита (на ребре — `ToZoneId`), минимум 5; `deliverAt=t+T_leg`, `returnAt=t+2*T_leg`; ETA считается от фактического `sentMinute` (пересчёт `T_leg` при отправке).
3. Потеря курьера на `sentMinute` (`rand()<p_courier_loss`): `CourierLost` в EventLog (через планировщик), `deliverAt=null`, курьер возвращается в `sentMinute+2*T_leg+60`; для `Order` — `SentMinute=t`, `DeliverAt=null`, `Outcome=FailedRejected`; неотправленное до `EndMinute` очищается (`SentMinute=null`, `DeliverAt=null`).
4. `Query`: в `deliverAt` живой юнит формирует `QueryReply` через unit-aware `IReportFactory.CreateWithHonesty` (kind `QueryAnswer`, confidence 2, §6 own/enemy strength, `T_leg_back` фиксируется на событие в facts); `deliveryMinute=deliverAt+T_leg_back`; `expectedReplyAt=deliverAt+T_leg_back+15`; при потере донесения/отсутствии живого адресата — `QuerySilence`; при гибели курьера — `QuerySilence` в `sentMinute+2*T_leg+30`.
5. `TransmissionResolverTests` переписан под §4 (8 тестов): FIFO/приоритет Query, занятые курьеры и фактический dispatch, ETA/legs, min 5, потеря/возврат/`FailedRejected`, `QueryReply` §6-strength, `ReportLost`→`QuerySilence` в `expectedReplyAt`, гибель курьера→`QuerySilence` в `sentMinute+2*T_leg+30`, неотправленное до `EndMinute`.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/CourierPool.cs`
- `Kriegsspiel.Core/Arbitration/TransmissionResolver.cs` (добавлен опциональный ctor `IReportFactory`; публичная форма сохранена)
- `Kriegsspiel.Core.Tests/TransmissionResolverTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-55-r1.md` (process-артефакт)
- `ITransmissionResolver.cs` — без изменений (публичная форма контракта сохранена, compile seam).
- Вне ownership: `AGENTS.md`, `docs/gameDocs/rules.md`, `todo.md`, `opencode.json`, чужие ownership-файлы — не менялись (`git diff --name-only 3651fa4..2cee9f2` = только 4 файла выше).

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-55-r1`, `task/T-55-couriers-query-silence` @ `2cee9f2`; повторено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test ... --filter "FullyQualifiedName~TransmissionResolverTests"` → 8/8 passed.
  - `dotnet test ... --filter "TransmissionResolverTests|ArbiterIntegrationTests|EnemyDoctrineTests"` (compile seam) → 19/19 passed.
  - `dotnet test Kriegsspiel.slnx` → 182/182 passed, 0 failed, 0 skipped.
  - `git diff --check` → чисто.
- Post-merge (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`, ветка `wave/6-v04-core-mechanics`, merge `d92ff5e`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `TransmissionResolverTests` → 8/8 passed; seam-фильтр (Transmission+Arbiter+EnemyDoctrine) → 19/19 passed.
  - `dotnet test Kriegsspiel.slnx` → 182/182 passed.

## Верификация (verifier)
- **Вердикт: verified.**
- Соответствие `rules.md` §4: очередь/приоритет Query>Order и FIFO, `T_leg`/`T_leg_back` через `PathPlanner` (min 5, edge→`ToZoneId`), `deliverAt=t+T_leg`/`returnAt=t+2*T_leg`, потеря на `sentMinute` + `CourierLost`/`deliverAt=null`/возврат `+60`, неотправленное до `EndMinute`, `QueryReply` в `deliverAt` с `deliveryMinute`/`expectedReplyAt`, `QuerySilence` (в т.ч. `sentMinute+2*T_leg+30` при гибели курьера) — подтверждены кодом и тестами.
- §6 для `QueryReply`: создаётся через unit-aware `CreateWithHonesty` (`ReportedOwnStrength != null`, `ReportedEnemyStrength` 0/сумма, confidence 2); прямого `Report.Create`/legacy `Create` в `CourierPool`/`TransmissionResolver` нет (grep пусто).
- Constraint (PI-025/027): `git diff --name-only 3651fa4..2cee9f2 -- '*.slnx' '*.csproj'` пусто; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (все типы `CourierPool` предсуществовали в базе); путей `*/Mvp/*` нет.
- Compile seam (PI-023): `ITransmissionResolver`/`new TransmissionResolver()` сохранены; `ArbiterIntegrationTests`@T-61 и `EnemyDoctrineTests`@T-60 компилируются и зелёные без правок вне ownership.
- Ownership/атрибуция: коммиты task-ветки — `implementer <implementer@kriegsspiel.local>` (+ trailer); merge — `verifier <verifier@kriegsspiel.local>` (+ trailer); коммитов в чужие ветки/`master` нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-55-couriers-query-silence` → `wave/6-v04-core-mechanics` `--no-ff`, merge `d92ff5e`; новый tip ветки волны — `d92ff5e`.
- **Post-merge в контексте волны:** сборка/`TransmissionResolverTests`/seam-фильтр/full suite → PASS (см. выше).

## Процесс (трение)
- `Order.CreatedMinute` — `init`-only (ownership T-50), поэтому пул не проставляет `createdMinute` уже созданному приказу; FIFO использует `order.CreatedMinute ?? now`, а `SentMinute`/`DeliverAt` проставляются пулом. На корректность T-55 не влияет; для AAR (`T-59`) `createdMinute` должен задаваться создателем приказа.
- Оценка доп. затрат: низко/средне (переписан один тест-класс, без новых типов/проектов).

## Заметки / tech-debt
- Новых `TD-*` нет.
- Ограничение (не блокирует, вне ownership T-55): фактическая запись `CourierLost`/`ReportDelivered` в EventLog происходит при обработке запланированных событий `Arbiter` (Wave 7, `T-61`); T-55 планирует события и покрывает formation/silence, сквозная интеграция проверяется в Wave 7.
