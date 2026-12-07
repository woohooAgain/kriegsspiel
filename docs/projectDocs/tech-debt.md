# Технический долг (операционный бэклог находок)

Этот файл фиксирует **находки вне текущей задачи**, которые могут «выстрелить позже» (риски, расхождения, латки, архитектурные компромиссы), а также **баги/доработки уже реализованного поведения** вне текущего scope. Он отдельно от:
- `docs/projectDocs/todo.md` — утверждённые исполняемые задачи/карточки `T-*` (план waves);
- `docs/gameDocs/featureBacklog.md` (`BL-*`) — новые идеи/фичи (caretaker `analyst`);
- `docs/projectDocs/process-improvement-log.md` (`PI-*`) — процессные проблемы/меры (`process-master`).

Активный список в этом файле должен содержать в основном записи со статусами `open` и `planned`. Закрытые записи (`done`, `wontfix`) периодически переносятся в `docs/projectDocs/tech-debt-archive.md` или очищаются по решению `architect`/`orchestrator`/`docs-maintainer` (обычно при закрытии волны, подготовке wave-report или планировании следующей волны) с сохранением трассируемости (`TD-*`, ссылки, причины).

## Как использовать
- `architect` обязан **читать этот файл перед декомпозицией**, правкой плана и triage инцидентов.
- Вносить запись может любая роль/человек; **триаж и `planned`** (включение в `todo.md`) — `architect`; закрытие — закрывшая роль с подтверждением `verifier` (ссылка `T-*`/merge/волна).
- Находки добавляются **по факту** (разработка, ревью, проверка соответствия правилам, интеграционный прогон). Не превращать сюда срочные правки, если их нужно сделать в текущей задаче по согласованию.
- Любая запись должна быть проверяемой/конкретной: ссылки на файлы, символы, разделы `docs/gameDocs/rules.md` (`§…`), связанные `T-*`, команды/наблюдения.
- Процессные фрикции (неоднозначности, лишние поиски, потери на коммуникации) фиксируются в отчётах `docs/projectDocs/reports/` (разделы трения/ретро), а в техдолг попадают только если есть продуктовая/кодовая/документационная находка вне scope.

## Правила
- Формат записи: стабильный идентификатор **`TD-###`** (по возрастанию, **не переиспользовать**).
- Для каждой записи указывать: дату фиксации, контекст (какая задача/поток: `T-*`, декомпозиция, прогон сценария, wave, triage), источник (пути/символы/команды).
- Не менять `AGENTS.md` и `docs/gameDocs/rules.md` из-за задач техдолга без отдельного запроса.
- Закрытие: ставить статус `done` и указывать ссылку на `T-*`, MR/коммит (текст), дату и/или волну закрытия при применимости; `wontfix` — только с явной причиной.
- **Очистка/архивация:** после закрытия записи перенести её в `docs/projectDocs/tech-debt-archive.md` (рекомендуется) либо удалить из активного списка по согласованному решению процесса, сохранив `TD-*` и ключевые ссылки в архиве/истории. Активный раздел `## Записи` не должен накапливать закрытые элементы без решения.

## Статусы
- `open` — зафиксировано, не запланировано.
- `planned` — включено в `todo.md` (указать `T-*` или ссылку на пункт).
- `done` — устранено (перед переносом/очисткой указать ссылки и контекст закрытия).
- `wontfix` — осознанно не делаем (причина обязательна).

## Типы (поле `Тип`)
- `bug` — дефект уже реализованного поведения (обязателен `Severity: low | medium | high`).
- `improvement` — доработка/улучшение существующего поведения вне текущей задачи.
- `debt` — риск/латка/архитектурный компромисс/расхождение.

Отдельный `BUG-*`-трекер **не вводится**, пока объём багов мал (анти-дублирование). Если объём вырастет — выделение `docs/projectDocs/bugs.md` отдельным решением (PI-015/PI-016).

## Шаблон записи
```md
## TD-### — Краткое название
- **Тип:** bug | improvement | debt
- **Severity:** low | medium | high (для bug; иначе n/a)
- **Статус:** open | planned | done | wontfix
- **Дата:** YYYY-MM-DD
- **Контекст:** T-XX / декомпозиция / прогон сценария / wave / triage / …
- **Источник:** `путь/к/файлу`, символ/секция, команда/наблюдение
- **Описание:** что обнаружено (факты)
- **Риск / почему может выстрелить:** …
- **Предлагаемые действия:** …
- **Связи:** `docs/gameDocs/rules.md §…`, `T-*`, `docs/projectDocs/…`
- **Закрытие (для done/wontfix):** T-*, MR/коммит, дата/волна, причина (для wontfix)
```

## Записи

## TD-001 — Non-zone цель `PreserveStrength` в `crossing_01` (контент vs v0.4 zone-only §7)
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / верификация `T-59`; источник — `task-T-59-victory-aar-metrics.md` («Заметки / tech-debt»); контент `T-52`.
- **Источник:** `Content/scenarios/crossing_01.json:76` (`type: PreserveStrength`, `minPercent: 60`, `weight: 0.4`); `Kriegsspiel.Core/Arbitration/ObjectiveEvaluator.cs:94`; `Kriegsspiel.Core/Content/Objective.cs:6`, `ContentLoader.cs:375`.
- **Описание:** `crossing_01` содержит non-zone цель `PreserveStrength` (вес 0.4), тогда как v0.4 `rules.md §7` оценивает контроль узлов через `IsCombatEffective`. `T-59` обрабатывает эту цель бинарно (`IsCombatEffective`/`minPercent`), чтобы порог победы 0.7 оставался достижимым; zone-цели считаются строго по §7.
- **Риск / почему может выстрелить:** если v0.4-канон допускает только zone-цели, это скрытый контент-спецкейс в механике победы; будущий контент может опираться на non-zone цели, а семантика победы — расходиться с каноном.
- **Предлагаемые действия:** `architect`/`rules-auditor` подтвердить, допускает ли v0.4 non-zone цели; если нет — исправить контент (`T-52`) либо запланировать изменение в `T-65`/`T-60`; зафиксировать решение.
- **Связи:** `docs/gameDocs/rules.md §7`; `T-52`, `T-59`, `T-60`, `T-65`.
- **Закрытие:** n/a (open).

## TD-002 — `MetricCalculator.Failures` переиспользует `AmbiguityMetrics` (семантический долг)
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / `T-59`; ограничение «ровно 3 метрики + нет новых типов».
- **Источник:** `Kriegsspiel.Core/Assessment/MetricCalculator.cs:19` (`AmbiguityMetrics(int TotalOrders, int AmbiguousOrders, double Share)`), `:73-74` (`MetricSnapshot` поля `Ambiguity`/`Failures`), `:117-123` (`Failures` возвращает `AmbiguityMetrics`).
- **Описание:** третья метрика §7 (`Failures`) возвращает `AmbiguityMetrics`, т.е. поле `AmbiguousOrders` несёт число failure-приказов. Семантика имени не соответствует значению; сделано из-за запрета новых типов.
- **Риск / почему может выстрелить:** потребители/читатели могут неверно интерпретировать `AmbiguousOrders` в `Failures`; расширение метрик упрётся в неверный тип.
- **Предлагаемые действия:** при снятии ограничения/чистке `T-65` ввести отдельный тип для failure-метрики (или переименовать поле), сохранив публичную форму или обновив потребителей.
- **Связи:** `docs/gameDocs/rules.md §7`; `T-59`, `T-65`; PI-025/PI-031 (запрет новых типов).
- **Закрытие:** n/a (open).

## TD-003 — Extended-скаффолдинг v0.4: record-типы, `VictoryThreshold`, `Captured` (удаление `T-65`)
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / `T-59`, `T-57`, `T-58`; переход v0.4 без «пакетного» сохранения extended-механик.
- **Источник:** `Kriegsspiel.Core/Assessment/MetricCalculator.cs:23` (`ReactionMetrics` и др. extended record-типы); `Kriegsspiel.Core/Content/Scenario.cs:25`/`ContentLoader.cs:184` (`VictoryThreshold`, больше не читается — используется `WinThreshold`); `Kriegsspiel.Core/Arbitration/CombatResolver.cs:39,165`, `ExecutionResolver.cs:359`, `ReconResolver.cs:159` (защитное чтение `!unit.Captured` без канонической механики пленения).
- **Описание:** после перехода на v0.4 остались extended record-типы и поля (`Scenario.VictoryThreshold`), а также защитные чтения `Captured`, не соответствующие реализованной механике. Часть оставлена как scaffolding ради compile seam/запрета новых типов.
- **Риск / почему может выстрелить:** мёртвые поля/типы усложняют чтение и создают ложное впечатление поддержки extended-механик; `VictoryThreshold` может быть случайно прочитан как источник истины.
- **Предлагаемые действия:** плановая чистка `T-65` (удаление extended record-типов/полей/`VictoryThreshold`; убрать или легитимизировать `Captured`-чтения) с сохранением компиляции и тестов.
- **Связи:** `T-57`, `T-58`, `T-59`, `T-65`; `docs/projectDocs/todo.md` (Wave 8).
- **Закрытие:** n/a (open).

## TD-004 — `Order.AmbiguityScore`/`CreatedMinute` — `init`-only; A и AAR зависят от снимка/создателя
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / `T-56` A1, `T-55`, `T-59`.
- **Источник:** `Kriegsspiel.Core/Domain/Order.cs:91` (`AmbiguityScore { get; init; }`), `:81` (`CreatedMinute { get; init; }`); `handoffs/architect-T-56-a1-resolution-r1.md`; `task-T-55-couriers-query-silence.md` («Процесс»).
- **Описание:** `A` нельзя записать в исходный `Order` после доставки (`init`), поэтому хранится снимком в `EffectiveOrder.AmbiguityScore`, а `T-59` пересчитывает через `AmbiguityScorer.Score(Order)`. `CourierPool` не может проставить `CreatedMinute` уже созданному приказу — AAR полагается на создателя приказа.
- **Риск / почему может выстрелить:** если создатель не задаёт `CreatedMinute`, метрика задержки (`DeliverAt − CreatedMinute`) искажается; второй источник A (`EffectiveOrder` vs пересчёт) требует дисциплины.
- **Предлагаемые действия:** решить при `T-65`/Wave 8: сделать `set`/переносить `A` в `Order` либо оставить пересчёт и гарантировать `CreatedMinute` на creation-пути; задокументировать контракт.
- **Связи:** `docs/gameDocs/rules.md §5/§7`; `T-55`, `T-56`, `T-59`, `T-65`.
- **Закрытие:** n/a (open).

## TD-005 — `ReconResolver.ResolveContact` без дедупликации повторных вызовов в узле
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / `T-58`; интеграция — `T-61`.
- **Источник:** `Kriegsspiel.Core/Arbitration/ReconResolver.cs` (`ResolveContact`), `task-T-58-recon-contact.md` («Заметки / tech-debt»).
- **Описание:** `ResolveContact` создаёт Contact при входе/прибытии в узел с enemy, но не дедуплицирует повторные вызовы в одном узле; каденция/дедуп отнесены к интеграции `T-61`.
- **Риск / почему может выстрелить:** без дедупа возможны повторные Contact-донесения при нескольких вызовах в один момент; зависит от оркестрации `Arbiter`.
- **Предлагаемые действия:** при `T-61` обеспечить однократность/каденцию Contact (или явно закрепить ответственность) и покрыть интеграционной проверкой; при необходимости — seam-assertion (PI-023).
- **Связи:** `docs/gameDocs/rules.md §6`; `T-58`, `T-61`; PI-023.
- **Закрытие:** n/a (open).

## TD-006 — AI-scaffolding `NarrationFallback`/`AiPipelines` использует legacy `Report.Create`
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-11-26
- **Контекст:** Wave 6 / scenario r1 (вне production-путей резолверов Wave 6).
- **Источник:** `Kriegsspiel.Core/Ai/NarrationFallback.cs:32` (`Report.Create`), `Kriegsspiel.Core/Ai/AiPipelines.cs:165,168`; `handoffs/scenario-tester-wave6-r1.md` («Факты вне scope»).
- **Описание:** legacy `Report.Create` остаётся в AI-scaffolding (`NarrationFallback`), вызываемом из `AiPipelines`; это не production-путь резолверов Wave 6 и не нарушает критерий волны, но расходится с unit-aware путём `IReportFactory.CreateWithHonesty`.
- **Риск / почему может выстрелить:** если AI-путь станет production/UI-путём, донесения пойдут мимо §6 unit-aware полей; двойной способ создания `Report`.
- **Предлагаемые действия:** удалить/перевести на `IReportFactory` в `T-64`/`T-65`; до этого не использовать `NarrationFallback` на production-пути.
- **Связи:** `docs/gameDocs/rules.md §6`; `T-64`, `T-65`; PI-024.
- **Закрытие:** n/a (open).

## TD-007 — Латентные случайные `Guid`-defaults в id доменных типов
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-12-07
- **Контекст:** Wave 7 / `T-67` r2; residual после детерминизма saved JSON.
- **Источник:** `Kriegsspiel.Core/Domain/Order.cs:70`, `Kriegsspiel.Core/Domain/Courier.cs:14`, `Kriegsspiel.Core/Domain/MovableObject.cs:23`, `Kriegsspiel.Core/Domain/ZoneObject.cs:20`; `task-T-67-deterministic-report-id.md` («Заметки / tech-debt»), `handoffs/implementer-T-67-r2.md`.
- **Описание:** у части доменных типов `Id` по умолчанию остаётся `Guid.NewGuid()`. Production-пути сохранения переопределяют id (`OrderBuilder`, content JSON, `CourierPool`/`ScenarioBundle`), два `test_01`-прогона дают байт-идентичный save; однако прямой `new`-путь или новая persistence-точка без переопределения снова внесёт недетерминизм.
- **Риск / почему может выстрелить:** скрытая случайность в default может попасть в сохраняемое/сравниваемое состояние при новом production-пути; нарушение `rules.md §1 п.6/§2` проявится не сразу.
- **Предлагаемые действия:** убрать случайные defaults или сделать id обязательным/explicit-factory; покрыть аудитом persist-путей (`PI-032`); кандидат — `T-65`.
- **Связи:** `docs/gameDocs/rules.md §1 п.6/§2`; `T-50`, `T-67`, `T-65`; PI-032.
- **Закрытие:** n/a (open).

## TD-008 — Мёртвый `Llm`-scaffolding в файлах ownership `T-65` после удаления LLM
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-12-07
- **Контекст:** Wave 7 / `T-64` (LLM removal), wave-verification; wave-7-report «Наблюдения» §1.
- **Источник:** `Kriegsspiel.Core/Content/FrictionTable.cs:14,192` (`LlmParameters`), `Kriegsspiel.Core/Content/ContentLoader.cs:544` (валидация `f.Llm.FallbackMode`), `Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340` (инициализация `LlmParameters`); `handoffs/wave7-r1-evidence.md` §6.
- **Описание:** после удаления `Kriegsspiel.AI` буквальный grep `Llm` находит только мёртвый config-scaffolding `FrictionTable` и его потребителей; `Enabled=false` по умолчанию, для поведения не читается, production-путь LLM отсутствует. Файлы не входят в ownership `T-64`, поэтому остались; acceptance `T-64` выполнен по существу (нет `Kriegsspiel.AI`/`UseLlm`/dual-engine), буквальная repo-wide grep-строка — нет.
- **Риск / почему может выстрелить:** мёртвые поля вводят в заблуждение (кажется, что LLM-путь есть), ломают буквальные acceptance-проверки и усложняют чтение контента.
- **Предлагаемые действия:** `T-65` удаляет `LlmParameters` + валидацию + тест-инициализацию; либо `architect` сужает grep-скоуп сценария (triage — `PI-034`).
- **Связи:** `docs/gameDocs/rules.md` (v0.4 без LLM); `T-61`, `T-64`, `T-65`; PI-034.
- **Закрытие:** n/a (open).

## TD-009 — Extended-scaffolding в сохраняемом DTO (`pendingCasualties`/`pendingEvents`)
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-12-07
- **Контекст:** Wave 7 / `T-63` persistence; wave-7-report «Наблюдения» §3.
- **Источник:** сохранённый `saves/*.json` (DTO `T-63`, `GameStateDto`/`GameStateMapper`); `task-T-63-persistence-v04.md`; `handoffs/wave7-r1-evidence.md`.
- **Описание:** в сохранённом JSON присутствуют `pendingCasualties`/`pendingEvents` — extended-scaffolding; механизм `PendingCasualty` не входит в v0.4 и подлежит удалению в `T-65` (Wave 8). Round-trip их сохраняет, критерий Wave 7 их не покрывает.
- **Риск / почему может выстрелить:** persisted-схема закрепляет не-v0.4 понятия; будущие потребители могут опереться на мёртвые поля; схема засоряется.
- **Предлагаемые действия:** `T-65` удаляет поля/маппинг (при необходимости — bump схемы), сохранив детерминизм saved JSON; сверить с `TD-003`.
- **Связи:** `T-63`, `T-65`; `TD-003`; PI-032.
- **Закрытие:** n/a (open).

## TD-010 — RNG-контракт: `System.Random` в контрактах резолверов vs «единый seed-PRNG» §1 п.6
- **Тип:** debt
- **Severity:** n/a
- **Статус:** open
- **Дата:** 2026-12-07
- **Контекст:** Wave 7 / `T-61`; wave-7-report «Наблюдения» §4.
- **Источник:** `Kriegsspiel.Core/Arbitration/Arbiter.cs` (единый `new Random(seed)`), контракты резолверов принимают `System.Random`; `Kriegsspiel.Core/Ai/DeterministicRandomSource.cs` (`IRandomSource`); `handoffs/implementer-T-61-r1.md` (TD RNG-контракт).
- **Описание:** `rules.md §1 п.6` требует единый детерминированный seed-PRNG; фактически `Arbiter` использует единый `System.Random`, а `DeterministicRandomSource` (`IRandomSource`) не является типом контрактов резолверов. Детерминизм подтверждён тестами/идентичным save, но контрактная форма расходится с формулировкой канона.
- **Риск / почему может выстрелить:** будущий резолвер может использовать независимый/не-seeded источник; два PRNG-абстракции затрудняют аудит детерминизма.
- **Предлагаемые действия:** унифицировать контракт (`IRandomSource`/детерминированный адаптер) либо задокументировать допустимость `System.Random` с единым seed; решить на `T-65`/планировании; связать с аудитом `PI-032`.
- **Связи:** `docs/gameDocs/rules.md §1 п.6`; `T-50`, `T-51`, `T-61`, `T-65`; PI-028, PI-032.
- **Закрытие:** n/a (open).
