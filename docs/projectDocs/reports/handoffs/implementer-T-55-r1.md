# Handoff: T-55 — Курьеры, отправка, запросы и тишина, round 1

## Задача и refs
- **T-55**, Wave 6 (G1), покрывает `docs/gameDocs/rules.md` §2 шаг 1, §4, §6 (`QueryReply`/strength); трасса D/K.
- Карточка: `docs/projectDocs/todo.md` (`T-55`, строки 340–367); сценарий волны — `todo.md:120-132` (integration seam :123, compile seam :124, PI-024 :132).
- **База (ветка волны):** `wave/6-v04-core-mechanics` @ `3651fa4`.
- **Ветка задачи:** `task/T-55-couriers-query-silence`.
- **Worktree:** `/tmp/opencode/ks-implementer-T-55-r1`.
- **MR:** не создан; передача по ref ветки/коммита, per-task merge выполняет `verifier`. Merge не выполнялся.
- **Ownership:** изменены `Kriegsspiel.Core/Arbitration/CourierPool.cs`, `Kriegsspiel.Core/Arbitration/TransmissionResolver.cs`, `Kriegsspiel.Core.Tests/TransmissionResolverTests.cs` (+ этот handoff). `ITransmissionResolver.cs` не менялся — публичная форма контракта сохранена.

## Что сделано (in-place, без новых типов/проектов)
- **`CourierPool`** переделан на v0.4 §4:
  - Очередь `Order`/`Query` в существующих private-типах; приоритет `Query` > `Order`, далее FIFO по `createdMinute`, затем по sequence.
  - `T_leg`/`T_leg_back` — через существующий `PathPlanner` по `courierTime` от `HqZoneId` до узла юнита (на ребре — `ToZoneId`), минимум 5; при отсутствии `courierTimes` — fallback на `FrictionTable.Hq.Default*TimeMinutes` для промежуточной совместимости.
  - Отправка при свободном курьере в фактический `sentMinute`; `deliverAt = sent + T_leg`, `returnAt = sent + 2*T_leg`; ETA от фактической отправки.
  - Потеря курьера на `sentMinute` (`rand() < p_courier_loss`): `CourierLost`, `deliverAt = null`, возврат `sentMinute + 2*T_leg + 60`; для `Order` — `SentMinute = t`, `DeliverAt = null`, `Outcome = "FailedRejected"`; неотправленное до `EndMinute` очищается (`SentMinute = null`, `DeliverAt = null`).
  - `Query`: в `deliverAt` живой юнит формирует `QueryReply` через unit-aware `IReportFactory.CreateWithHonesty` (kind `QueryAnswer`, confidence 2, §6-поля own/enemy, `T_leg_back` фиксируется на событие); `deliveryMinute = deliverAt + T_leg_back`; `expectedReplyAt = deliverAt + T_leg_back + 15`; при потере донесения или отсутствии живого адресата — `QuerySilence`; при гибели курьера — `QuerySilence` в `sentMinute + 2*T_leg + 30`.
  - `Report`-доставка не занимает пул штаба; прямой `Report.Create`/legacy `Create` в production-пути отсутствует.
- **`TransmissionResolver`**: добавлен опциональный конструктор с `IReportFactory`; сохранены `new TransmissionResolver()` и все методы/перегрузки `ITransmissionResolver` (compile seam).
- **`TransmissionResolverTests`** переписаны под §4: приоритет Query/FIFO, фактический dispatch/ETA, `T_leg` min 5, потеря/возврат курьера, `FailedRejected`, `QueryReply` §6-strength, `ReportLost` → `QuerySilence` в `expectedReplyAt`, гибель курьера → `QuerySilence` в `sentMinute + 2*T_leg + 30`, неотправленное до `EndMinute`.

## Seam / constraints
- **Integration seam (PI-023):** `QueryReply` создаётся реальной `ReportFactory.CreateWithHonesty`; тест `QueryReply_IsFormedAtDeliverAt_WithSection6Strength` проверяет `ReportedOwnStrength == 60`, `ReportedEnemyStrength == 40`, kind `QueryAnswer`, confidence 2, event/delivery minute.
- **Compile seam (PI-023):** форма `ITransmissionResolver` и `new TransmissionResolver()` сохранены; `ArbiterIntegrationTests` и `EnemyDoctrineTests` компилируются и зелёные без правок вне ownership.
- **Новые типы/проекты:** `git diff -- '*.cs'` не содержит добавленных объявлений `class|record|struct|interface|enum`; `git diff --name-only -- '*.slnx' '*.csproj'` пусто; путей `*/Mvp/*` нет.
- **Legacy Report:** `grep -nE "Report\.Create|_reports\.Create\(|_factory\.Create\(|new Report\b"` по `CourierPool.cs`/`TransmissionResolver.cs` — нет совпадений.

## Изменённые файлы (ownership)
- `Kriegsspiel.Core/Arbitration/CourierPool.cs`
- `Kriegsspiel.Core/Arbitration/TransmissionResolver.cs`
- `Kriegsspiel.Core.Tests/TransmissionResolverTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-55-r1.md` (этот handoff)

`AGENTS.md`, `docs/gameDocs/rules.md`, `todo.md`, чужие ветки/задачи не тронуты.

## Проверки (команда → результат)
- `dotnet build Kriegsspiel.slnx` → **PASS** (0 Warning(s), 0 Error(s)).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~TransmissionResolverTests"` → **PASS** (8/8).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~TransmissionResolverTests|FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~EnemyDoctrineTests"` → **PASS** (19/19).
- `dotnet test Kriegsspiel.slnx` → **PASS** (182/182 passed, 0 failed, 0 skipped).
- `git diff --check` → чисто.
- Pathspec-проверки (PI-025) → новых типов/проектов нет (см. Seam / constraints).

## Утверждения T-55 (закрытие)
- Пул и резолвер переделаны под §4 без новых типов.
- `Query`/`QueryReply`/`SilenceDetected` и потеря курьера покрыты тестами; `T_leg >= 5`.
- ETA от фактической отправки; Report-доставка не занимает пул штаба.
- `QueryReply` создаётся через unit-aware фабрику с §6-strength; прямого `Report.Create` нет.
- Публичная форма `ITransmissionResolver`/`new TransmissionResolver()` сохранена (compile seam).
- Тесты зелёные; новых типов/проектов нет.

## TD / процесс
- Новых `TD-*` нет; задача закрывается без техдолга.
- Процессное трение: `Order.CreatedMinute` — `init`-only, поэтому пул не может проставить `createdMinute` уже созданному приказу; используется `order.CreatedMinute ?? now` для FIFO, фактический `SentMinute`/`DeliverAt` проставляются пулом.

## Для verifier
- Проверить diff `3651fa4..<task-head>` по ownership и отсутствию новых объявлений типов/проектов.
- Повторить: `dotnet build Kriegsspiel.slnx`; `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~TransmissionResolverTests"`; `dotnet test Kriegsspiel.slnx`; grep-проверки из раздела Seam.
- Merge — per-task в `wave/6-v04-core-mechanics`, затем сценарий Wave 6 (G1).
