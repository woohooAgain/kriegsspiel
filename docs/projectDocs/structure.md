# Структура проекта

Актуальное состояние рабочего дерева: пути и краткое назначение файлов/каталогов (канон v0.4). Правила игры — в `docs/gameDocs/rules.md`.

```text
Kriegsspiel/
├── .gitignore                                  # Правила игнорирования служебных и генерируемых путей.
├── AGENTS.md                                   # Глобальные правила работы агентов и указатели на харнес.
├── opencode.json                               # Конфиг opencode ($schema, instructions, default_agent=orchestrator).
├── .opencode/                                  # Стандартные артефакты opencode: роли, скиллы, команды.
│   ├── agent/                                  # Субагенты и primary-роль orchestrator.
│   │   ├── orchestrator.md                     # Primary-агент: дирижирование циклом по статусам/refs.
│   │   ├── analyst.md                          # Роль analyst: FS-*, разрешение неоднозначностей.
│   │   ├── architect.md                        # Роль architect: декомпозиция, todo.md, сценарии, triage.
│   │   ├── implementer.md                      # Роль implementer: одна T-*, проверки, handoff.
│   │   ├── verifier.md                         # Роль verifier: gate, per-task/wave, merge, отчёты.
│   │   ├── scenario-tester.md                  # Роль scenario-tester: воспроизводимые прогоны.
│   │   ├── process-master.md                   # Роль process-master: ретро волны и PI-*.
│   │   ├── rules-auditor.md                    # Роль rules-auditor: аудит правил и трактовок.
│   │   ├── docs-maintainer.md                  # Роль docs-maintainer: актуализация structure.md и доков.
│   │   └── repo-navigator.md                   # Роль repo-navigator: read-only поиск контекста.
│   ├── command/                                # Лончеры ролей/процедур (замена прежних prompts/).
│   │   ├── orchestrator-kickoff.md             # Запуск/ведение цикла.
│   │   ├── analyst-spec.md                     # Лончер analyst.
│   │   ├── architect-decompose.md              # Лончер architect.
│   │   ├── implementer-take-task.md            # Лончер implementer.
│   │   ├── verifier-review.md                  # Лончер verifier.
│   │   ├── scenario-tester-run.md              # Лончер scenario-tester.
│   │   ├── process-master-retro.md             # Лончер process-master.
│   │   ├── rules-auditor-audit.md              # Лончер rules-auditor.
│   │   └── tech-debt-intake.md                 # Лончер приёма находки в техдолг.
│   └── skills/                                 # Переиспользуемые стандарты/шаблоны/чек-листы.
│       ├── process-contract/SKILL.md           # Канонические процессные инварианты и приоритет источников.
│       ├── status-envelope/SKILL.md            # Формат/статусы Status Envelope.
│       ├── file-first-handoff/SKILL.md         # Правила file-first handoff.
│       ├── report-writing/SKILL.md             # Шаблоны task/wave-отчётов.
│       ├── task-decomposition/SKILL.md         # Декомпозиция в волны/T-* и launch-план.
│       ├── feature-spec/SKILL.md               # Шаблон/статусы FS-*.
│       ├── tech-debt-intake/SKILL.md           # TD-* и разграничение с PI-*.
│       ├── process-retro/SKILL.md              # PI-* и замыкание петли мер.
│       ├── gate-checklist/SKILL.md             # Формальный gate проверяемости.
│       ├── scenario-evidence/SKILL.md          # Воспроизводимые прогоны и evidence.
│       └── code-navigation-lsp/SKILL.md        # LSP-first навигация по коду/символам; fallback для docs/config.
├── Directory.Build.props                       # Общие свойства сборки (net10.0, nullable, warnings-as-errors).
├── Kriegsspiel.slnx                            # Файл решения: Core, Console, Core.Tests (+ Solution Items appsettings).
├── readme.md                                   # Обзор проекта, запуск (включая штабную карту FS-027) и проверки v0.4.
├── Content/                                    # Игровые данные и сценарии.
│   ├── friction.json                           # Параметры трения v0.4 (hq/orders/combat/recon/reports).
│   ├── reports.json                            # Шаблоны текстов донесений.
│   └── scenarios/                              # Сценарии.
│       ├── crossing_01.json                    # Игровой сценарий переправы (presentation-раскладка `staffMap` 2×2).
│       ├── fs027_staff_map_30.json             # Демо-сценарий FS-027: 30 зон, раскладка 12×12 (секторы/масштаб).
│       ├── fs027_staff_map_partial.json        # Демо-сценарий FS-027: частичная раскладка, зона `P4` не размещена.
│       └── test_01.json                        # Тестовый сценарий (без раскладки — fallback на топологический вид).
├── docs/                                       # Документация проекта.
│   ├── gameDocs/                               # Игровая документация.
│   │   ├── featureBacklog.md                   # Бэклог идей и предложений по механикам (BL-*).
│   │   ├── featureSpecs/                       # Бизнес-спецификации фич (FS-*), готовит analyst.
│   │   │   ├── README.md                       # Правила и шаблон оформления FS-*.
│   │   │   ├── FS-001-commander-casualty-and-replacement.md # Выбывание и замена командиров.
│   │   │   ├── FS-002-squad-splitting.md       # Разделение отряда.
│   │   │   ├── FS-003-rally-routed-troops.md   # Сбор панически отступивших войск.
│   │   │   ├── FS-004-campaign-unit-carryover.md # Длинные кампании и перенос юнитов.
│   │   │   ├── FS-005-large-maps-console-display.md # Большие карты и отображение в консоли.
│   │   │   ├── FS-006-audio-accompaniment.md   # Звуковое сопровождение.
│   │   │   ├── FS-007-composite-units.md       # Составные подразделения.
│   │   │   ├── FS-008-complex-equipment-model.md # Более сложная модель снаряжения.
│   │   │   ├── FS-009-localization.md          # Локализация.
│   │   │   ├── FS-010-friction-table-comments.md # Понятные комментарии для таблицы трения.
│   │   │   ├── FS-011-enemy-encirclement.md    # Окружение противника.
│   │   │   └── FS-027-staff-map-console.md     # Штабная карта: сеточное представление карты в консоли.
│   │   ├── rules.md                            # Канонические правила игры v0.4 (Ядро движка, MVP-scope).
│   │   ├── rules_candidat.md                   # Кандидатная версия упрощённых правил (архив миграции в rules.md).
│   │   └── rules_extended.md                   # Прежняя расширенная версия правил, сохранённая как архив.
│   └── projectDocs/                            # Проектная и процессная документация.
│       ├── instructions.md                     # Фактические конвенции разработки, сборки и проверок.
│       ├── process-improvement-log.md          # Сквозной журнал процессных мер (PI-*), ведёт process-master.
│       ├── reports/                            # Канонические отчёты, file-first handoff и локальные черновики.
│       │   ├── README.md                       # Шаблоны, ownership и правила отчётов/handoff.
│       │   ├── handoffs/                       # File-first handoff-артефакты <role>-<target>-r<N>.md.
│       │   │   └── README.md                   # Правила именования и использования handoff-файлов.
│       │   ├── .tmp/                           # Локальные gitignored черновики (не транспорт процесса).
│       │   │   └── README.md                   # Назначение каталога локальных черновиков.
│       │   ├── task-T-XX-<slug>.md             # Отчёты по задачам волн 0–11 (T-01…T-77).
│       │   └── wave-<N>-report.md              # Отчёты по волнам 0–11.
│       ├── structure.md                        # Описание структуры репозитория и назначения файлов.
│       ├── tech-debt.md                        # Активный список технического долга.
│       ├── tech-debt-archive.md                # Архив закрытых записей технического долга.
│       ├── todo.md                             # План исполняемых задач и карточек.
│       ├── templates/                          # Шаблоны документов и декомпозиции.
│       │   └── taskDecompositionTemplate.md    # Шаблон декомпозиции работ на задачи и волны.
│       └── workflows/                          # Человекочитаемый обзор процесса (source of truth — .opencode).
│           ├── README.md                       # Обзор процесса оркестрации и правил выполнения.
│           └── task-lifecycle.md               # Жизненный цикл фичи, задачи, волны и роли.
├── Kriegsspiel.Console/                        # Консольное приложение и точка входа.
│   ├── Kriegsspiel.Console.csproj              # Проект консольного приложения (Spectre.Console, DI, конфигурация).
│   ├── Program.cs                              # Точка входа: собирает DI-контейнер и запускает GameLoop.
│   ├── appsettings.json                        # Конфигурация запуска (ContentRoot, Scenario, Seed).
│   ├── Commands/                               # Команды интерфейса, рендеринг и вспомогательные операции ввода-вывода.
│   │   ├── ICommand.cs                         # Контракт команды пользовательского интерфейса.
│   │   ├── JournalCommand.cs                   # Команда отображения журнала событий.
│   │   ├── JournalRenderer.cs                  # Формирование вывода журнала (полный и компактный журнал для штабной панели).
│   │   ├── LoadCommand.cs                      # Команда загрузки последнего сохранения.
│   │   ├── MapCommand.cs                       # Команда карты: полный вид FS-005 (обзор/фильтры/поиск/страницы/деталь/сводка), выбор зоны по `zoneId`.
│   │   ├── MapRenderer.cs                      # Рендер карты: сетка `ШТАБНАЯ КАРТА` по `staffMap`, легенда, деталь клетки, `Не размещено на карте`, секторы/компактный fallback.
│   │   ├── OrderBuilder.cs                     # Пошаговый конструктор приказа (move/hold/recon, target, deadline, forbidden).
│   │   ├── OrderCommand.cs                     # Команда ввода приказа.
│   │   ├── QueryCommand.cs                     # Команда запроса оценки приказа/передачи.
│   │   ├── ReportRenderer.cs                   # Формирование вывода донесений.
│   │   ├── SaveCommand.cs                      # Команда сохранения игры.
│   │   └── SituationCommand.cs                 # Команда отображения текущей обстановки.
│   ├── Fixtures/                               # Закоммиченные keystroke-fixtures для TTY-прогонов.
│   │   ├── crossing_01.stdin                   # Последовательность ввода для `crossing_01`.
│   │   ├── fs027_map_grid.stdin                # TTY-прогон `crossing_01`: сетка, деталь клетки B3/B4.
│   │   ├── fs027_scale_narrow.stdin            # TTY-прогон `fs027_staff_map_30`: секторы/деталь `Z30` (в т.ч. узкий терминал).
│   │   ├── fs027_unplaced.stdin                # TTY-прогон `fs027_staff_map_partial`: `Не размещено на карте`/деталь `P4`.
│   │   └── test_01.stdin                       # Последовательность ввода для `test_01`.
│   ├── Persistence/                            # Сохранение и загрузка состояния игры.
│   │   └── JsonSaveStore.cs                    # Сохранение/загрузка состояния игры в JSON-файл (saves/).
│   ├── Properties/
│   │   └── launchSettings.json                 # Профили запуска для локальной разработки (`--Scenario test_01`).
│   └── Startup/
│       ├── GameLoop.cs                         # Основной цикл: штабная панель (сетка/compact-журнал, warnings), меню, приказы, ход времени, скриптовый противник.
│       └── ServiceRegistration.cs              # Композиция и регистрация зависимостей приложения.
├── Kriegsspiel.Core/                           # Ядро симуляции, доменная модель и правила.
│   ├── Kriegsspiel.Core.csproj                 # Проект библиотеки ядра.
│   ├── Ai/                                     # Исторический каталог; LLM-проекта/адаптеров в v0.4 нет.
│   │   └── DeterministicRandomSource.cs        # Детерминированный PRNG (Seed/State/Restore/Reset).
│   ├── Arbitration/                            # Оркестрация хода и разрешение игровых подсистем.
│   │   ├── Arbiter.cs                          # Координация шага: фазы, доставка, движение, бой/отдых, победа.
│   │   ├── CombatResolver.cs                   # Разрешение боя по §7 (power, потери, отход/уничтожение).
│   │   ├── CourierPool.cs                      # Пул курьеров и диспетчеризация сообщений/запросов.
│   │   ├── EnemyDoctrine.cs                    # Детерминированный скриптовый контроллер противника.
│   │   ├── ExecutionResolver.cs                # Исполнение приказов, движение и донесения о прибытии.
│   │   ├── ICombatResolver.cs                  # Контракт разрешения боя.
│   │   ├── IExecutionResolver.cs               # Контракт исполнения приказов.
│   │   ├── ITransmissionResolver.cs            # Контракт передачи сообщений/приказов.
│   │   ├── IUnderstandingResolver.cs           # Контракт интерпретации и понимания приказов.
│   │   ├── KnowledgeUpdater.cs                 # Обновление знаний стороны по доставленным донесениям.
│   │   ├── ObjectiveEvaluator.cs               # Оценка контроля целей и победы.
│   │   ├── PathPlanner.cs                      # Построение маршрутов движения по зонам.
│   │   ├── ReconResolver.cs                    # Разведка, обнаружение и контакт.
│   │   ├── TransmissionResolver.cs             # Передача приказов/запросов, ETA курьеров, потери.
│   │   ├── TurnResult.cs                       # Результат шага: доставленные донесения и оценка.
│   │   └── UnderstandingResolver.cs            # Понимание, неоднозначность и искажение приказов.
│   ├── Assessment/                             # Оценка результатов боя и after-action отчёты.
│   │   ├── AfterActionReport.cs                # Формирование after-action отчёта.
│   │   └── MetricCalculator.cs                 # Расчёт метрик §7 (задержки, неоднозначность, сбои).
│   ├── Content/                                # Загрузка и модели игрового контента.
│   │   ├── ContentLoader.cs                    # Загрузка, нормализация и валидация сценариев/таблиц/шаблонов и presentation-раскладки `staffMap` (warning, не падение).
│   │   ├── FrictionTable.cs                    # Модель параметров трения v0.4.
│   │   ├── Objective.cs                        # Модель целей сценария (ObjectiveType/ControlState).
│   │   ├── ReportTemplates.cs                  # Набор и выбор шаблонов донесений.
│   │   ├── Scenario.cs                         # Модель сценария (runtime-раскладка `StaffMapLayout`/`StaffMapRows`/`StaffMapColumns` из `extensions.staffMap`).
│   │   └── ScenarioBundle.cs                   # Пакет загруженного контента, `Warnings` (в т.ч. ошибки раскладки) и создание начального состояния.
│   ├── Contracts/                              # Контракты ядра для взаимодействия подсистем.
│   │   ├── IGameRules.cs                       # Контракт доступа к порогам/константам v0.4.
│   │   ├── IKnowledgeUpdater.cs                # Контракт обновления знаний стороны.
│   │   ├── IRandomSource.cs                    # Контракт источника случайности.
│   │   └── IReportFactory.cs                   # Контракт единого unit-aware создания донесений.
│   ├── Domain/                                 # Доменные сущности и состояние игры.
│   │   ├── Clock.cs                            # Игровое время, `ScheduledAt` (minute/phase/sequence) и очередь событий.
│   │   ├── CommanderTraits.cs                  # Характеристики командира (Init/Caution/Pedantry/Honesty).
│   │   ├── Courier.cs                          # Модель курьера и состояний доставки.
│   │   ├── EffectiveOrder.cs                   # Снимок фактически исполняемого приказа.
│   │   ├── GameEvent.cs                        # Базовые и конкретные игровые события.
│   │   ├── GameState.cs                        # Состояние игры и его ключевые коллекции.
│   │   ├── Order.cs                            # Модель исходного приказа (intent/outcome/сроки).
│   │   ├── PlayerKnowledge.cs                  # Модель знаний стороны об обстановке.
│   │   ├── Report.cs                           # Модель донесения (kind/confidence/strength-поля).
│   │   ├── Unit.cs                             # Модель подразделения (Faction/UnitType/Posture/edge-локация).
│   │   ├── Zone.cs                             # Модель зоны местности (граф, edge-типы, оборона, обзор).
│   │   └── ZoneObject.cs                       # Модель объекта, расположенного в зоне.
│   ├── Orders/                                 # Логика оценки, конфликтов и вариантов понимания приказов.
│   │   ├── AmbiguityScorer.cs                  # Оценка неоднозначности приказа A.
│   │   ├── ConflictResolver.cs                 # Разрешение конфликтов приказа (target/forbidden).
│   │   └── Misinterpretation.cs                # Типы и варианты неверного понимания приказа.
│   ├── Persistence/                            # DTO, маппинг и сериализация состояния игры.
│   │   ├── ClockDto.cs                         # DTO игрового времени и очереди событий.
│   │   ├── CourierDtos.cs                      # DTO курьеров.
│   │   ├── GameEventDto.cs                     # DTO игровых событий.
│   │   ├── GameStateDto.cs                     # DTO полного состояния игры.
│   │   ├── GameStateMapper.cs                  # Маппинг состояния в DTO и обратно.
│   │   ├── GameStatePersistence.cs             # Сериализация/десериализация и применение сохранения.
│   │   ├── KnowledgeDtos.cs                    # DTO знаний стороны.
│   │   ├── OrderDtos.cs                        # DTO приказов и эффективных приказов.
│   │   ├── PersistenceJson.cs                  # Общие JsonSerializerOptions сохранений (camelCase).
│   │   ├── PersistenceSchema.cs                # Версия схемы сохранения.
│   │   ├── ReportDto.cs                        # DTO донесений.
│   │   ├── UnitDtos.cs                         # DTO подразделений и характеристик командиров.
│   │   └── ZoneDtos.cs                         # DTO зон и объектов в зонах.
│   └── Reporting/                              # Формирование и представление текста донесений.
│       └── IReportNarrator.cs                  # Нарратор, `ReportFactory` (CreateWithHonesty) и доставка донесений.
└── Kriegsspiel.Core.Tests/                     # Модульные и интеграционные тесты ядра.
    ├── Kriegsspiel.Core.Tests.csproj           # Проект тестов ядра (xUnit, coverlet).
    ├── AmbiguityScorerTests.cs                 # Тесты оценки неоднозначности приказов.
    ├── ArbiterIntegrationTests.cs              # Интеграционные тесты шага арбитра.
    ├── ClockTests.cs                           # Тесты игрового времени, фаз и очереди событий.
    ├── CombatResolverTests.cs                  # Тесты разрешения боя.
    ├── ContentLoaderTests.cs                   # Тесты загрузки и валидации контента.
    ├── DomainInvariantsTests.cs                # Тесты доменных инвариантов.
    ├── EnemyDoctrineTests.cs                   # Тесты скриптового контроллера противника.
    ├── ExecutionResolverTests.cs               # Тесты исполнения приказов.
    ├── FogOfWarTests.cs                        # Тесты тумана войны и знаний стороны.
    ├── ObjectiveEvaluatorTests.cs              # Тесты оценки целей.
    ├── PersistenceTests.cs                     # Тесты сохранения/загрузки состояния.
    ├── ReportTests.cs                          # Тесты формирования донесений.
    ├── TransmissionResolverTests.cs            # Тесты передачи и доставки сообщений.
    ├── UnderstandingResolverTests.cs           # Тесты понимания и искажения приказов.
    └── Fixtures/
        └── TestContent.cs                      # Вспомогательные тестовые данные и сценарии.
```

## Примечания
- В описаниях указано только краткое назначение файлов и каталогов.
- Служебные и генерируемые каталоги (`.git`, `.vs`, `bin`, `obj`, `saves`) в дерево не включены.
- `Kriegsspiel.AI` (LLM-проект), `Ai/`-адаптеры/промпты и extended-типы (`Cargo`, `CivilianGroup`, `ContactGeometry`, `PendingCasualty`, `MovableObject`, `OrderBranch`, `ContactGeometryResolver`) в v0.4 отсутствуют; в `Kriegsspiel.Core/Ai/` остаётся только `DeterministicRandomSource`.
- Рендеры (`MapRenderer`, `JournalRenderer`, `ReportRenderer`) физически лежат в `Kriegsspiel.Console/Commands/`, но объявлены в namespace `Kriegsspiel.Console.Rendering`.
- Штабная карта (`FS-027`): раскладка `extensions.staffMap` — presentation-метаданные сценария, движок/pathfinding/валидация игровых данных их не читают; без раскладки или для неразмещённых зон используется топологический вид `FS-005` и список `Не размещено на карте`; узкий терминал — компактный режим, масштаб — секторы видового окна 9×12.
- Отчёты `reports/task-*.md` и `reports/handoffs/*` перечислены шаблонами путей; фактический состав каталога — источник истины.
- При добавлении, удалении или существенном изменении назначения файлов структуру необходимо актуализировать.
