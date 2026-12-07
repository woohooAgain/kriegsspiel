# Отчёт волны Wave 7 — интеграция, консоль, persistence, удаление LLM (`T-61`,`T-63`,`T-62`,`T-64`,`T-67`)

- **Дата:** 2026-12-07
- **Ветка волны / target:** `wave/7-v04-integration-console-persistence` @ `4ebd6b5` (база плана `master@0244e49`; merge-base = `0244e49`) → `master` (merge **ещё не выполнен**: по указанию `orchestrator` сначала отдаётся wave-вердикт).
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md:147-164` («Wave 7 — сценарий проверок волны»); карточки `T-61`/`T-62`/`T-63`/`T-64`/`T-67` (`:558-741`); launch plan `:821-868` (G1=`T-61`→`T-63`→`T-62`→`T-64`→`T-67`).
- **Канон:** `docs/gameDocs/rules.md` v0.4 (§1–§7); не изменялся.
- **Worktree verifier (process-contract §5.1):** `/tmp/opencode/ks-verifier-wave7-r1` (ветка волны checkout, HEAD=ветка; коммит отчёта — в неё).
- **Evidence refs:** `docs/projectDocs/reports/handoffs/wave7-r1-evidence.md` (команды → наблюдаемые результаты); task-отчёты `task-T-61..T-67`; handoffs `implementer-T-61..T-67`.
- **Итог:** **`wave_passed`** — build/full-test/wave-filter/TTY `test_01`+`crossing_01`/console save-load/детерминизм saved JSON/compile seam подтверждены; новых проектов/типов нет; `AGENTS.md`/`rules.md` не изменены. Готовность к merge → `master` (без выполнения merge).

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-61` | verified, merged | `task/T-61-arbiter-tick-order` @ `f5ba1de`; merge `c641cef` | verified | `task-T-61-arbiter-tick-order.md` | Цикл §2, порядок шагов, in-transit, `TurnResult`, `OrderLost`, детерминизм EventLog, отдых +5. |
| `T-63` | verified, merged | `task/T-63-persistence-v04` @ `ae89dd6`; merge `7072c39` | verified | `task-T-63-persistence-v04.md` | Round-trip v0.4 состояния; продолжение после load детерминировано. |
| `T-62` | verified, merged | `task/T-62-console-game-loop` @ `37dee15`; merge `580ccdb` | verified | `task-T-62-console-game-loop.md` | DI/GameLoop/OrderBuilder/renderers; keystroke-fixtures `test_01`/`crossing_01`; `appsettings.json` без LLM. |
| `T-64` | verified, merged | `task/T-64-remove-llm-ai-project` @ `9ff6b64`; merge `0601c52` | verified | `task-T-64-remove-llm-ai-project.md` | Удалён `Kriegsspiel.AI` + LLM-scaffolding; `DeterministicRandomSource` сохранён. |
| `T-67` | verified, merged (r2) | `task/T-67-deterministic-report-id` @ `31a2b84` (r1)/`93665f7` (r2); merge `bcf4bdc` | verified | `task-T-67-deterministic-report-id.md` | Детерминизм `Report.Id`/`FactKey`, `EffectiveOrder.Id`, id курьеров; сохранённый JSON побайтно стабилен. |

План-правки `architect` (в ветке волны через master-sync): `b35ab40` gate-fix (merge `4fa13a5`), `98439cb` (T-67 add, merge `469460f`), `259a9a1` (T-67 r2 ownership EffectiveOrder/CourierPool, merge `98fa075`).

## Параллелизм и ownership

- Launch-план соблюдён (последовательно по группам): `T-61` → `T-63` → `T-62` → `T-64` → `T-67`. Per-task merge `--no-ff`, batch не применялся. Merge-точки: `c641cef`(T-61) → `7072c39`(T-63) → `580ccdb`(T-62) → `0601c52`(T-64) → `bcf4bdc`(T-67).
- Продуктовый diff волны (`0244e49...4ebd6b5`, 46 путей `Kriegsspiel*`) полностью покрывается ownership карточек: `T-61` (`Arbiter.cs`,`TurnResult.cs`,`ArbiterIntegrationTests.cs`); `T-63` (`Core/Persistence/**`,`Console/Persistence/JsonSaveStore.cs`,`PersistenceTests.cs`); `T-62` (`Console/Startup/*`,`Commands/*`,`appsettings.json`,`Fixtures/*.stdin`); `T-64` (`Kriegsspiel.slnx`,`Console.csproj`,`Kriegsspiel.AI/**`,`Core/Ai/**` кроме `DeterministicRandomSource`,`AIAdapterTests.cs`); `T-67` (`Report.cs`,`EffectiveOrder.cs`,`CourierPool.cs`,`IReportNarrator.cs`,`ReportTests.cs`,`PersistenceTests.cs`). Непродуктовые пути — handoffs/task-отчёты (`process`), `todo.md` (plan), `.opencode/agent`+`skills/code-navigation-lsp` (harness-коммит `c793d43` с `master`, синхронизирован; не продуктовый код).
- Вне ownership продуктовые файлы не менялись; `AGENTS.md`/`docs/gameDocs/rules.md` — не изменены (`git diff --name-only → пусто`). Новых проектов/`*.csproj`/`*.slnx` нет.
- **Атрибуция (process-contract §8):** task-коммиты — `implementer`, merge/report — `verifier`, план — `architect`, с email роли и trailer `Made-by-Agent` (выборочно сверено: merge `bcf4bdc`→`verifier`, feat `37dee15`→`implementer`). Кросс-веточных коммитов в чужие ветки не обнаружено; `master` до merge остаётся на плановых merge-коммитах (`98fa075`).

## Post-merge проверки (в контексте ветки волны @ `4ebd6b5`)

Повторено verifier независимо (worktree `/tmp/opencode/ks-verifier-wave7-r1`, `dotnet 10.0.404`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded, 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx` → **Failed: 0, Passed: 209, Skipped: 0, Total: 209**.
- Wave filter `FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~PersistenceTests` → **24/24 passed**.
- Промежуточные сборки (изолированные worktree на merge-точках): build зелёный после merge `T-61` (`c641cef`) и после merge `T-62` (`580ccdb`) — compile seam подтверждён.

## Wave-проверка (по сценарию `architect`, на `4ebd6b5`)

### T-61 (арбитр/тик) — `ArbiterIntegrationTests`
Покрыто именами тестов (24/24 зелёные): порядок шагов (`AdvanceTo_TickOrder_DeliveryBeforeUnderstandingBeforeMovement`), CommandPhase-граница, in-transit/`TurnResult` только доставленное, `OrderLost` не доставляется, `QuerySilence` как событие, отдых +5 на 30-мин границе, бой в каждой спорной зоне на `t%30`, вызов `ReconResolver`, тот же seed → тот же EventLog/состояние.

### T-62 (UI/DI) — build + TTY из keystroke-fixture
- Меню 9 пунктов в логе; доступны только move/hold/recon ({targetZone, deadline, forbiddenZone}); предпросмотр A/P (`A = 0.15; P = 0.21`).
- `test_01` (fixture `Kriegsspiel.Console/Fixtures/test_01.stdin`): `EXIT=0`, дошёл до `Сценарий завершён.`; `СОХРАНИТЬ`→`ЗАГРУЗИТЬ` через TTY-путь `SaveCommand`/`LoadCommand` (`Сохранено: saves/<ts>.json`, `Сохранение загружено.`).
- `crossing_01`: `EXIT=0`, `ОБСТАНОВКА`→`ЖУРНАЛ`(таблица)→`Сценарий завершён.`.
- `grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json` → пусто (exit 1).
- Карта/журнал/обстановка читают только `Faction.Blue`-юниты и knowledge/донесения (проверено по `MapRenderer`: own units `Faction.Blue`, противник — «только знание/донесения»; скрытая истина не раскрывается).

### T-63 (persistence) — `PersistenceTests`
Покрыто: round-trip минуты/очереди часов, зон/рёбер/courierTime, edge-локации, orders/pending/effective/outcome, курьеров/ETA, in-transit/delivered/lost отчётов, knowledge/report log, EventLog; продолжение после load детерминировано (`ContinuationAfterLoad_IsDeterministic`); schema-version guard.

### T-64 (удаление LLM) — build/test + grep
`Kriegsspiel.AI` удалён из `Kriegsspiel.slnx` и ссылок `Console.csproj`; LLM-классы/промпты/`AIAdapterTests` удалены; `DeterministicRandomSource` сохранён; `UseLlm`/`Kriegsspiel.AI` живых ссылок нет. `appsettings.json` без LLM-ключей. Остаток буквального `Llm`-grep — см. «Наблюдения».

### T-67 (детерминизм `Report.Id`/saved JSON) — `ReportTests`+`PersistenceTests`+TTY ×2
`ReportTests`: `Report.Id` детерминирован при одинаковом seed/порядке, уникален в прогоне, `FactKey` детерминирован; `EffectiveOrder_FromIsDeterministicFromOrderIdAndVersion`; `CourierPool_EnsureCouriersAssignsDeterministicIds`, `CourierPool_LostCourierReplacementReusesSlotId`. `PersistenceTests`: `Serialize_ReportsFromSameSeedProduceIdenticalSavedJson`, `Serialize_DeterministicIdsProduceIdenticalJson`, `RoundTrip_PreservesDeterministicEffectiveOrderAndCourierIds`.
TTY ×2 `test_01` (одинаковый seed): сохранённые `saves/*.json` **побайтно идентичны** (sha256 `5bb0819…b8ef` в обоих прогонах; имена файлов различались) — включая `orders[].id`, `effectiveOrders[].value.id` (`…:v1`), `couriers[].id` (`C01`,`C02`), `deliveredReports[].id` (`R000001/2`), `inTransitReports[].factKey` (`contact:OBJ`).

### Compile/integration seam `Arbiter`(T-61)↔`ServiceRegistration`(T-62)
`dotnet build` зелёный после merge `T-61` (`c641cef`) и после `T-62` (`580ccdb`); `new Arbiter(...)` в `ServiceRegistration.cs:64-73` соответствует сигнатуре `Arbiter.cs`; финальная сборка зелёная.

### Constraint (pathspec PI-025) и охват
- Новых `*.csproj`/`*.slnx`: нет. Новых **production**-объявлений `class|record|struct|interface|enum` в `*.cs`: нет (в diff добавлен только `private sealed` тест-дабл внутри `ArbiterIntegrationTests.cs` — тест-скэффолдинг; `TurnResult` — существующий тип, добавлен опциональный параметр `Evaluation`). Путей `*/Mvp/*` нет. `AGENTS.md`/`rules.md` не изменены.

### Критерий вердикта (PI-024)
Общие команды, `T-61`–`T-64`, `T-67`, TTY-прогоны из keystroke-fixture, console save/load, детерминизм `Report.Id`/`FactKey`/`EffectiveOrder.Id`/id курьера и saved-JSON, compile seam `Arbiter↔ServiceRegistration` — **подтверждены**; новых проектов/типов нет. **Известного неразрешённого нарушения `rules.md` на production-пути нет** (детерминизм saved JSON подтверждён эмпирически; рендеры не раскрывают скрытую истину). «Закрытие» не шире фактического покрытия: буквальная repo-wide grep-строка `Llm` **не пуста** (ниже) — это мёртвый scaffolding ownership `T-65`, а не LLM/dual-engine на production-пути; критерий LLM-отсутствия по существу (`Kriegsspiel.AI`/`UseLlm`/dual-engine) выполнен.

## Наблюдения / вне-scope остатки (не блокеры волны; адресованы `T-65`/`architect`)

1. **Мёртвые `Llm`-токены (ownership `T-65`):** `Kriegsspiel.Core/Content/FrictionTable.cs:14,192` (`LlmParameters`), `Kriegsspiel.Core/Content/ContentLoader.cs:544` (валидация `f.Llm.FallbackMode`), инициализация в `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340` (`T-61`). Поле нигде не читается для поведения (`Enabled=false` по умолчанию), production-путь LLM отсутствует. Буквальный grep сценария/`T-64` не может стать пустым в пределах ownership `T-64`; отложено в `T-65` (Content/ContentLoader) + тест `T-61`. **Решение для `architect`:** `T-65` удаляет `LlmParameters` + валидацию + тест-инициализацию, либо сценарий сужает grep-скоуп.
2. **Латентные `Guid`-defaults:** `Order.cs:70`, `Courier.cs:14`, `MovableObject.cs:23`, `ZoneObject.cs:20` (вне ownership `T-67`). На production-путях сохранения переопределяются (OrderBuilder — детерминированный `Id`; зоны/юниты — из content JSON; enemy-приказы детерминированы), что подтверждено побайтно идентичным saved JSON. не на save-пути; TD-заметка `T-67`, кандидат `T-65`.
3. **Extended-scaffolding в saved DTO:** `pendingCasualties`/`pendingEvents` присутствуют в сохранённом JSON (DTO `T-63`), удаление механизма `PendingCasualty` — scope `T-65` (Wave 8); вне критерия Wave 7.
4. **RNG-контракт (TD `T-61`):** `rules.md §1 п.6` «единый seed-PRNG» реализован единым `new Random(seed)` + `DeterministicRandomSource`(IRandomSource); контракты резолверов принимают `System.Random`. Детерминизм подтверждён (одинаковый EventLog, одинаковый saved JSON); это план/контракт-вопрос, не нарушение production-поведения — на `T-65`.

## Merge ветки волны в основную

- **Статус: НЕ выполнен.** По указанию `orchestrator` сначала отдаётся wave-вердикт; merge `wave/7-v04-integration-console-persistence@4ebd6b5` → `master` выполнять после подтверждения. **Готово к merge** штатным `--no-ff` (атрибуция `verifier`, trailer `Made-by-Agent: verifier`) в изолированном worktree; прямых коммитов в `master` нет.
- Post-merge build/test — стандартно после merge (результат — в Status Envelope).

## Ретро процесса (вклад process-master / факты участников)

- **Вклад `process-master`:** ретро Wave 7 **ещё не выполнено** (запускается после wave-вердикта). Здесь — только факты для ретро: последовательная интеграция `T-61→T-63→T-62→T-64→T-67` прошла без конфликтов; nit: буквальная grep-строка `Llm` (`T-64`/сценарий) планово нереализуема до `T-65` и породила перенос-acceptance (кросс-задачная зависимость проверки от `T-65`) — стоит вынести в `PI-*`/уточнить gate-сверку grep-скоупа с ownership.
- **Что сработало:** file-first/per-task merge без batch; независимое повторение build/test/wave-filter/TTY/determinism; изолированный compile-seam (промежуточные merge-точки); эскалация недетерминизма `Report.Id` (TD `T-61`/`T-62`) доведена до corrective `T-67` (r2 с расширением ownership `architect`).
- **Циклы/регрессии:** `T-67` r1→r2 — штатный review-loop (r1 выявил остаточный `EffectiveOrder.Id`/курьеров вне ownership; закрыто расширением ownership без переписывания истории). Регрессий закрытых дефектов не выявлено.
- **Ссылки:** `docs/projectDocs/reports/handoffs/wave7-r1-evidence.md` (этот запуск), task-отчёты/handoffs `T-61..T-67`, `docs/projectDocs/process-improvement-log.md` (обновит `process-master`).

## Итоги

- **Закрыто задач: 5/5** (`T-61`,`T-63`,`T-62`,`T-64`,`T-67`) — verified, per-task merged в ветку волны; post-merge проверки зелёные.
- **Build:** 0 errors / 0 warnings; **full suite:** 209/209; **Wave 7 filter:** 24/24; compile seam: build зелёный на merge-точках `T-61`/`T-62`; **детерминизм saved JSON:** sha256-идентичность двух `test_01` (одинаковый seed).
- **Ограничения волны:** нет новых проектов/типов; `AGENTS.md`/`rules.md` не изменены; LLM/dual-engine по существу отсутствуют (`Kriegsspiel.AI`/`UseLlm`/dual-engine); остатки `Llm`-scaffolding/`Guid`-defaults — ownership `T-65`, наблюдения.
- **Вердикт:** **`wave_passed`**; готово к merge → `master` (merge не выполнялся по указанию).
- **Блокеры:** нет. **Новые `T-*`/`TD-*`:** нет (остатки покрыты плановым `T-65`). Продуктовый код/тесты verifier не правил; `todo.md` verifier не изменял.
- **Маршрут:** далее — подтверждение `orchestrator` на merge (при желании — ретро Wave 7 `process-master`).
