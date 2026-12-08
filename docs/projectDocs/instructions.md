# Общие подходы к кодингу в проекте

Документ описывает фактические конвенции рабочего дерева (канон v0.4). Источник истины — `.csproj`, `.slnx` и код; `readme.md` и `structure.md` — обзорные документы.

## 1. Структура и зависимости

- Решение `Kriegsspiel.slnx` содержит три проекта: `Kriegsspiel.Core`, `Kriegsspiel.Console`, `Kriegsspiel.Core.Tests`. Именование единое: `Kriegsspiel.*` и в путях, и в namespace. Отдельного LLM/AI-проекта нет.
- `Kriegsspiel.Core` не имеет project references; `Console` и `Tests` ссылаются только на Core. Не добавлять ссылки из Core в UI/тесты/внешние проекты.
- Контент лежит в `/Content/` (`scenarios/*.json`, `friction.json`, `reports.json`) и копируется в вывод Console через `Kriegsspiel.Console.csproj` (`..\Content\**\*`). `appsettings.json` — в `Kriegsspiel.Console/` и включён в Solution Items `Kriegsspiel.slnx`.
- `Kriegsspiel.Core/Ai/` — исторический каталог; в v0.4 в нём остаётся только `DeterministicRandomSource.cs` (namespace `Kriegsspiel.Core.Ai`). LLM-адаптеры/промпты/`Kriegsspiel.AI` отсутствуют.

## 2. Сборка и проверки

- Общие настройки в `Directory.Build.props`: `net10.0`, `Nullable=enable`, `ImplicitUsings=enable`, `LangVersion=latest`, `TreatWarningsAsErrors=true`.
- Console — `OutputType=Exe`; пакеты: `Spectre.Console 0.57.2`, `Microsoft.Extensions.Configuration.{Binder,CommandLine,Json} 11.0.0`, `Microsoft.Extensions.DependencyInjection 11.0.0`.
- Tests — `IsPackable=false`; `xunit 2.9.3`, `xunit.runner.visualstudio 3.1.4`, `Microsoft.NET.Test.Sdk 17.14.1`, `coverlet.collector 6.0.4`; global using `Xunit`.
- Отдельного lint/typecheck/CI/`.editorconfig`/`global.json` нет; роль typecheck и warning-gate выполняет сборка.
- Команды:
  - `dotnet build Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.slnx`
  - `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~<TestClass>"`
  - `dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01`
- Окружение: проверено на `dotnet 10.0.404`. Отсутствие `dotnet` фиксировать как ограничение с доказательствами, не как успех.
- TTY-прогоны консоли выполняются через `script` (util-linux) с закоммиченными keystroke-fixtures `Kriegsspiel.Console/Fixtures/{test_01,crossing_01}.stdin` (штабная карта — `{fs027_map_grid,fs027_unplaced,fs027_scale_narrow}.stdin`); redirect — в stdin самого `script`, не дочернего `dotnet run`.
- Коммиты агентов — с атрибуцией роли (`git -c user.name=<role> -c user.email=<role>@kriegsspiel.local`; канон — `process-contract` §8), только из собственного worktree в собственную ветку запуска; общий каталог не переключает HEAD и не коммитит (`process-contract` §5.1).
- Технический долг вне текущей задачи фиксируется в `docs/projectDocs/tech-debt.md`; при декомпозиции его учитывают.

## 3. Ограничения перехода v0.4 (жёсткие)

- Не добавлять новые типы (`class`, `record`, `struct`, `interface`, `enum`, включая nested/private/тестовые) и новые проекты; допустимы изменение/удаление существующих типов и добавление членов существующих.
- Не сохранять совместимость: legacy-fallback, dual-engine, `Engine=Legacy|Mvp` и «старые методы ради тестов» в итоговом состоянии запрещены.
- Тесты не являются контрактом: устаревшие проверки переписываются/удаляются; новые тестовые классы не создаются — проверки добавляются в существующие.
- Extended-механики вне `docs/gameDocs/rules.md` v0.4 не добавляются и не «доделываются»; `AGENTS.md` и `rules.md` не меняются без отдельного запроса.

## 4. Именование

- `file-scoped namespace` во всех файлах с типами; `Program.cs` — top-level без namespace.
- Шаблоны namespace: `Kriegsspiel.Core.<Domain|Arbitration|Orders|Content|Reporting|Persistence|Assessment>`; `Kriegsspiel.Console.<Startup|Commands|Rendering|Persistence>`; тесты — `Kriegsspiel.Core.Tests` (fixtures — `Kriegsspiel.Core.Tests.Fixtures`).
- Типы — `PascalCase`; интерфейсы — `I` + `PascalCase`; приватные поля — `_camelCase`; статические readonly — `PascalCase` (`Opt`); локальные переменные и параметры — `camelCase`.
- Тесты: класс `<Subject>Tests`, метод `[Fact] Method_Scenario` (например, `AdvanceTo_TickOrder_DeliveryBeforeUnderstandingBeforeMovement`), стиль Arrange-Act-Assert, детерминированный `new Random(seed)`.
- Известные расхождения, не воспроизводить в новых файлах: `Domain/Order.cs` объявляет namespace `Kriegsspiel.Core.Orders`; рендеры (`MapRenderer`, `JournalRenderer`, `ReportRenderer`) физически лежат в `Kriegsspiel.Console/Commands/`, но имеют namespace `Kriegsspiel.Console.Rendering`; часть тестовых файлов (`AmbiguityScorerTests`, `ClockTests`, `TransmissionResolverTests`, `UnderstandingResolverTests`) объявлена в глобальном namespace — новые тесты размещать в `Kriegsspiel.Core.Tests`.

## 5. Моделирование предметной области

- Сервисы и изменяемое состояние — `public sealed class` (`Clock`, `GameState`, `Unit`, `Zone`, `Order`, `Arbiter`, resolver'ы, renderer'ы, commands).
- Неизменяемые значения — `record`/`record struct` (`CommanderTraits`, `TurnResult`, `TransmissionResult`, `ScheduledAt`); события — `abstract record GameEvent` + `sealed record`-наследники; закрытые множества — `enum` (`Faction`, `UnitType`, `Posture`, `TerrainType`, `EdgeType`, `OrderIntent`, `ReportKind`, `ObjectiveType`, `ControlState`, `Misinterpretation`, `EventPhase`, `CourierState`).
- Helpers — `static class` (`AmbiguityScorer`, `ConflictResolver`, `PathPlanner`, `GameStateFactory`, `ServiceRegistration`, `TestContent`).
- Обязательные данные — `required ... { get; init; }`; меняющееся состояние симуляции — `{ get; set; }` (`GameState`, `Unit`, `Order`).
- Сторона задаётся явным `Faction` (`Blue` = игрок, `Red` = противник; `Neutral` в v0.4 не используется); префикс `ENEMY_` в новых проверках не использовать как источник стороны.
- Боевая эффективность — `Unit.IsCombatEffective` (`Strength >= 0.30 * InitialStrengthSnapshot`); порог дублируется в `IGameRules`.
- `Clock` инкапсулирует время: `PriorityQueue<GameEvent,(ScheduledAt,long)>`, `Now` с `private set`, `Schedule`, `AdvanceTo`; порядок — `(minute, EventPhase, sequence)`, планирование в прошлое запрещено.
- Приказы: `Order` (исходный, `OrderIntent` move/hold/recon, target/deadline/forbidden, `Outcome`) и `EffectiveOrder` (снимок фактически исполняемого). Статус — строковый `Outcome`; канонические значения включают `FailedRejected`.
- Донесения: единый production-путь — `IReportFactory.CreateWithHonesty` (unit-aware §6). Legacy `IReportFactory.Create` и прямой `Report.Create` вне `ReportFactory` не использовать; `ReportFactory` назначает детерминированный `Report.Id` (`R000001…`).
- Детерминизм: `IRandomSource`/`DeterministicRandomSource` (`Seed`/`State`/`Restore`/`Reset`); `Report.Id`, `EffectiveOrder.Id` (`order.Id + ":v" + OrderVersion`) и id курьеров (`C01…`) детерминированы.
- Числа-параметры выносить в `FrictionTable`/`IGameRules` или именованные константы, не оставлять inline в новом коде.

## 6. Ошибки, валидация, диагностика

- Nullable + `TreatWarningsAsErrors` + `required` — основная защита; `string?` для необязательных слотов приказа/целей.
- Для отсутствующих сущностей в resolver'ах использовать `TryGetValue` + early `return`/`yield break`; не добавлять `try/catch` «на всякий случай».
- Нарушения инвариантов — явные исключения с контекстом (`ArgumentNullException.ThrowIfNull`, `InvalidOperationException`); кастомный тип ошибки контента — `ContentValidationException`.
- Валидацию контента выполнять один раз в `ContentLoader` (сценарий, `friction.json`, `reports.json`), не разбрасывать по resolver'ам. `ContentLoader` также нормализует legacy-ключи (`courierPool`, `observability`→`observation`, `courierTimes`→`courierMinutes`).
- Диагностика: `GameState.EventLog` как доменный журнал, вывод через Spectre.Console, compiler warnings. Отдельного logging-слоя нет.

## 7. DI и оркестрация

- Точка композиции — `ServiceRegistration.Build(string[] args)` (`Console/Startup/ServiceRegistration.cs`): `IConfiguration` (`appsettings.json` + `AddCommandLine(args)`) → `ContentLoader` → `ScenarioBundle` → `FrictionTable` + `DeterministicRandomSource` → resolver'ы и `Arbiter` → renderer'ы, store, commands, `GameLoop`. Регистрация — `Singleton`.
- `Program.cs` только получает `GameLoop` и вызывает `Run()`.
- `--ContentRoot`/`--Scenario`/`--Seed` работают через `AddCommandLine`; `appsettings.json` содержит только `ContentRoot`, `Scenario`, `Seed`.
- `GameLoop` держит меню (`ОБСТАНОВКА`, `КАРТА`, `ПРИКАЗ`, `ЗАПРОС`, `ЖУРНАЛ`, `ВРЕМЯ`, `СОХРАНИТЬ`, `ЗАГРУЗИТЬ`, `ВЫЙТИ`), принимает приказы только в командных фазах (минуты, кратные 30) и на этих же фазах подаёт enemy-приказы через `EnemyDoctrine`.
- Сохранять архитектуру «один оркестратор хода (`Arbiter`) + узкие resolver-интерфейсы + event clock». `Arbiter` хранит `FrictionTable`/`Random` и собирает `TurnResult` с доставленными донесениями и оценкой.
- `ICommand` реализуют команды меню; `OrderCommand` используется для сборки приказа (`OrderBuilder.Build`) и не реализует `ICommand`.

## 8. Контент и данные

- JSON: camelCase-ключи, enum'ы как PascalCase-строки (`JsonStringEnumConverter`), абсолютные минуты, граф через `travelMinutes`; ID зон/юнитов заглавными, противник — `Faction.Red` в сценарии.
- `ContentLoader` (`Content`): `PropertyNameCaseInsensitive=true`, `JsonStringEnumConverter`, `ReadCommentHandling.Skip`, `AllowTrailingCommas=true`, `UnmappedMemberHandling.Skip`; валидирует диапазоны (обзор/оборона/travel/courier/вероятности/характеристики/сила), дубли id, симметрию рёбер, кратность `endMinute` 30, seed, стартовую силу/readiness/ammo.
- Шаблоны донесений сгруппированы по `ReportKind.ToString()`, плейсхолдеры вида `{unit}`, `{zone}`, `{strength}` и поля фактов; тексты пользовательские — русские.
- `GameStateFactory.FromBundle` строит словари по `Id`; `Scenario` поддерживает `WinThreshold` (порог победы).
- Persistence: `GameStatePersistence.Serialize/Deserialize/ApplyTo`, `PersistenceJson.Options` (camelCase, enum-строки), `PersistenceSchema.CurrentVersion = 2`. `JsonSaveStore` пишет `saves/{yyyyMMdd_HHmmss}.json` и загружает последнее сохранение (`LatestSavePath`).

## 9. Стиль кода

- 4 пробела, K&R-скобки, expression-bodied и primary constructors для тривиальных членов.
- Using'и — до `namespace` в одном стиле; неиспользуемые using'и удалять.
- Комментарии в `.cs` не добавлять без явной просьбы; намерения выражать именами, типами и тестами.
- Язык документации и игровых текстов — русский; внутренние рассуждения — английские (ответ пользователю — на русском).

## 10. Технический долг

Живой список находок ведётся в `docs/projectDocs/tech-debt.md` (и архив — `tech-debt-archive.md`); при расхождениях ориентироваться на него. Исторические пункты прежних версий этого документа (устаревший `readme.md`, `Kriegsspiel.AI`, `AddCommandLine`, `Transmition`/`Assesment`, LLM-ключи) в v0.4 закрыты и в списке не дублируются.
