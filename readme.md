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

Сценарий выбирается параметром `--Scenario`; доступны `test_01`, `crossing_01`, демо-сценарии штабной карты `fs027_staff_map_30` и `fs027_staff_map_partial`:

```bash
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30
dotnet run --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial
```

Параметры передаются через `Kriegsspiel.Console/appsettings.json` или аргументы командной строки (`--ContentRoot`, `--Scenario`, `--Seed`).

### Конфигурация

`Kriegsspiel.Console/appsettings.json`:

- `ContentRoot` — путь к каталогу контента (по умолчанию `Content`).
- `Scenario` — идентификатор сценария из `Content/scenarios/<id>.json` (по умолчанию `test_01`).
- `Seed` — seed детерминизма (опционально; иначе берётся `seed` сценария или `1`).

Контент сценариев/таблиц: `Content/` (`friction.json`, `reports.json`, `scenarios/test_01.json`, `scenarios/crossing_01.json`, `scenarios/fs027_staff_map_30.json`, `scenarios/fs027_staff_map_partial.json`).

### Меню консоли

`ОБСТАНОВКА`, `КАРТА`, `ПРИКАЗ`, `ЗАПРОС`, `ЖУРНАЛ`, `ВРЕМЯ`, `СОХРАНИТЬ`, `ЗАГРУЗИТЬ`, `ВЫЙТИ`.

Над меню постоянно выводится штабная панель: карта, подсказка `Полный вид: КАРТА` и компактный журнал последних донесений/приказов (см. ниже).

Приказы (`move`/`hold`/`recon` с target/deadline/forbidden) подаются только в командных фазах — минуты, кратные 30. `ВРЕМЯ` продвигает ход на 30 минут, `ЗАГРУЗИТЬ` читает последнее сохранение из `saves/`.

Сохранения записываются в каталог `saves/` (игнорируется git).

### Штабная карта (FS-027)

Перед каждым меню печатается `ШТАБНАЯ КАРТА: <сценарий> (ХОД <n> | HH:MM)`: сетка (строки — буквы, столбцы — числа; в ячейке `zoneId`, глиф местности, свои подразделения, знак знания), `ЛЕГЕНДА:` и список `Не размещено на карте`. Панель перерисовывается при входе, после `ВРЕМЯ`, после `СОХРАНИТЬ`/`ЗАГРУЗИТЬ`; рендер детерминирован.

- Карта показывает только знание штаба (`PlayerKnowledge`), не истину: `?` — занято по донесению, `!` — устаревшее (старше 30 мин), `.` — нет данных, `·` — пусто по донесению; скрытая истина о противнике не выводится.
- Полный вид `КАРТА` (`FS-005`: обзор/фильтры/поиск/страницы/сводка подразделений) сохранён; деталь клетки открывается по `zoneId`/названию (координатного ввода нет) и показывает местность, оборону/наблюдение, соседей, свои подразделения и знание.
- Раскладка сетки — presentation-метаданные сценария `extensions.staffMap`; на симуляцию, pathfinding и валидацию игровых данных не влияет. Без раскладки (`test_01`) — `Раскладка не задана — доступен топологический вид (КАРТА)`.
- Ошибки раскладки (неизвестная зона, дубликат координаты, выход за сетку) дают предупреждение при загрузке (`Предупреждение загрузки: ...`), а не падение; неразмещённые зоны попадают в список `Не размещено на карте`.
- Масштаб: сетка листается секторами видового окна 9×12 (пункт `ДАЛЬШЕ`), ни одна зона не теряется; на терминале меньше 100 колонок или 30 строк — компактный режим (`Компактный режим ...`, сводка `Зон: N` и `Не размещено`, полный вид доступен пунктом `КАРТА`).

TTY-прогоны (fixtures в `Kriegsspiel.Console/Fixtures/`, `script` из util-linux; redirect — в stdin `script`):

```bash
# сетка и деталь клетки crossing_01
timeout 150 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/fs027-crossing.log < Kriegsspiel.Console/Fixtures/fs027_map_grid.stdin
# масштаб: секторы и деталь Z30
timeout 150 script -qec "stty cols 200 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/fs027-scale.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin
# компактный режим на узком терминале
timeout 150 script -qec "stty cols 60 rows 24; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_30" /tmp/fs027-scale-narrow.log < Kriegsspiel.Console/Fixtures/fs027_scale_narrow.stdin
# частичная раскладка: Не размещено на карте / деталь P4
timeout 150 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs027_staff_map_partial" /tmp/fs027-partial.log < Kriegsspiel.Console/Fixtures/fs027_unplaced.stdin
```

Ожидаемо: код возврата 0 и `Сценарий завершён.`; в логах — `ШТАБНАЯ КАРТА`, `ЛЕГЕНДА:`, строки/секторы сетки, детали `B3`/`B4`/`Z30`/`P4`, `Не размещено на карте`; на узком терминале — `Компактный режим`.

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
- `Kriegsspiel.Console/Commands` — команды/рендеры UI (полный вид карты, сетка `ШТАБНАЯ КАРТА`, деталь клетки, журнал).
- `Kriegsspiel.Console/Startup` — DI, игровой цикл и штабная панель (карта/компактный журнал).
- `Kriegsspiel.Console/Fixtures` — keystroke-fixtures для TTY-прогонов (включая `fs027_*`).
- `Content/` — игровые данные и сценарии `test_01`/`crossing_01`/`fs027_staff_map_30`/`fs027_staff_map_partial`.
- `docs/` — правила и проектная документация.

Подробная карта — `docs/projectDocs/structure.md`.
