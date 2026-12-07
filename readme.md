# Kriegsspiel

Консольная симуляция тактического командования (штабной кригсшпиль) на .NET 10. Игрок управляет подразделениями через приказы и запросы с задержками, туманом войны, донесениями и оценкой выполнения задач.

Правила игры (канон v0.4, упрощённый MVP-scope) — `docs/gameDocs/rules.md`. Рабочие документы разработки — `docs/projectDocs/`; фактическая карта файлов — `docs/projectDocs/structure.md`.

## Проекты решения

- `Kriegsspiel.Core` — доменная модель, арбитраж/резолверы, контракты, контент, персистентность, оценка.
- `Kriegsspiel.Console` — консольный shell (Spectre.Console), меню, сохранения.
- `Kriegsspiel.Core.Tests` — модульные и интеграционные тесты (xUnit).

Решение: `Kriegsspiel.slnx`. Отдельного LLM/AI-проекта в v0.4 нет.

## Требования

- .NET SDK 10.0+ (проверено на `10.0.404`).

## Сборка и тесты

```bash
dotnet build Kriegsspiel.slnx
dotnet test Kriegsspiel.slnx
```

Точечно — по фильтру тестового класса:

```bash
dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ArbiterIntegrationTests"
```

## Запуск

```bash
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj
```

Сценарий выбирается параметром `--Scenario`; доступны `test_01` и `crossing_01`:

```bash
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01
```

Параметры передаются через `Kriegsspiel.Console/appsettings.json` или аргументы командной строки (`--ContentRoot`, `--Scenario`, `--Seed`).

### Конфигурация

`Kriegsspiel.Console/appsettings.json`:

- `ContentRoot` — путь к каталогу контента (по умолчанию `Content`).
- `Scenario` — идентификатор сценария из `Content/scenarios/<id>.json` (по умолчанию `test_01`).
- `Seed` — seed детерминизма (опционально; иначе берётся `seed` сценария или `1`).

Контент сценариев/таблиц: `Content/` (`friction.json`, `reports.json`, `scenarios/test_01.json`, `scenarios/crossing_01.json`).

### Меню консоли

`ОБСТАНОВКА`, `КАРТА`, `ПРИКАЗ`, `ЗАПРОС`, `ЖУРНАЛ`, `ВРЕМЯ`, `СОХРАНИТЬ`, `ЗАГРУЗИТЬ`, `ВЫЙТИ`.

Приказы (`move`/`hold`/`recon` с target/deadline/forbidden) подаются только в командных фазах — минуты, кратные 30. `ВРЕМЯ` продвигает ход на 30 минут, `ЗАГРУЗИТЬ` читает последнее сохранение из `saves/`.

Сохранения записываются в каталог `saves/` (игнорируется git).

## Ограничения v0.4 (MVP-scope)

- Только три интента приказа (`move`, `hold`, `recon`); расширенные механики (ветви, режимы движения, груз, гражданские, мораль/усталость, плен, отложенные потери и т.п.) не входят в v0.4.
- Противник — детерминированный скриптовый контроллер `EnemyDoctrine`; LLM/AI-адаптеров, `UseLlm`/`Llm`-конфигурации и dual-engine/legacy-fallback нет.
- Стороны: `Blue` (игрок) и `Red` (противник); `Neutral` в v0.4 не используется.
- Детерминизм: `IRandomSource`/`DeterministicRandomSource`, детерминированные `Report.Id`/`EffectiveOrder.Id`/идентификаторы курьеров; одинаковый seed и порядок событий дают одинаковый результат.

## Структура (кратко)

- `Kriegsspiel.Core/Domain` — сущности и состояние игры.
- `Kriegsspiel.Core/Arbitration` — арбитр и резолверы (передача, понимание, исполнение, бой, разведка, противник, цели).
- `Kriegsspiel.Core/Orders` — оценка неоднозначности и конфликтов приказов.
- `Kriegsspiel.Core/Contracts` — интерфейсы ядра.
- `Kriegsspiel.Core/Content` — загрузка/валидация контента и параметров трения.
- `Kriegsspiel.Core/Persistence` — DTO и сериализация состояния.
- `Kriegsspiel.Core/Reporting` — наррация и единая фабрика донесений.
- `Kriegsspiel.Core/Assessment` — after-action отчёт и метрики §7.
- `Kriegsspiel.Core/Ai` — только детерминированный PRNG.
- `Kriegsspiel.Console/Commands` — команды/рендеры UI.
- `Kriegsspiel.Console/Startup` — DI и игровой цикл.
- `Kriegsspiel.Console/Fixtures` — keystroke-fixtures для TTY-прогонов.
- `Content/` — игровые данные и сценарии `test_01`/`crossing_01`.
- `docs/` — правила и проектная документация.

Подробная карта — `docs/projectDocs/structure.md`.
