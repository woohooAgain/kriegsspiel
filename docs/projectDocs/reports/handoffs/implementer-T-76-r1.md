# Implementer handoff — T-76 (Wave 11, FS-027)

- **Роль:** implementer
- **Раунд:** 1
- **Target:** `T-76` — штабная панель карты, компактный журнал и перерисовка
- **Ветка волны (MR target):** `wave/11-fs027-staff-screen@a9f58e3`
- **Ветка задачи / MR source:** `task/T-76-staff-panel`
- **Worktree:** `/tmp/opencode/ks-implementer-T-76-r1`
- **База:** создана от `wave/11-fs027-staff-screen@a9f58e3` (= Wave 10 merged, `master@a9f58e3`); план — `todo.md` r13, gate r2.
- **Статус:** `ready_for_verifier`
- **Покрывает:** `FS-027` §1 (постоянная карта, действия под картой, компактный журнал, перерисовка), §2 (легенда видна), §3 (возврат контекста), §4 (fallback); `rules.md §6` (журнал/знание); PI-023. `rules.md`/`AGENTS.md`/`todo.md` не менялись.

## Что сделано (по пунктам карточки)

1. `GameLoop` перед каждым `SelectionPrompt` печатает панель `MapRenderer.RenderStaffMap(_state)` и компактный журнал `JournalRenderer.RenderCompact(_state, 5)` (последние 5 записей из существующих `JournalEntry`). Меню и его порядок (`ОБСТАНОВКА`/`КАРТА`/`ПРИКАЗ`/`ЗАПРОС`/`ЖУРНАЛ`/`ВРЕМЯ`/`СОХРАНИТЬ`/`ЗАГРУЗИТЬ`/`ВЫЙТИ`) не изменены.
2. Панель перерисовывается на каждом цикле штаба — при входе, после каждого `ВРЕМЯ` (цикл возвращается), после `СОХРАНИТЬ`/`ЗАГРУЗИТЬ`. Рендер детерминирован (только `Clock.Now`/`Turn`/знание; без случайности).
3. В начале `Run` выводятся `ScenarioBundle.Warnings` (если есть) как `Предупреждение загрузки: <текст>`. Без раскладки панель печатает `Раскладка не задана — доступен топологический вид (КАРТА)` и не падает; при наличии раскладки — сетка/легенда/`Не размещено на карте` (через `MapRenderer`, не меняя его).
4. `JournalRenderer.RenderCompact(GameState, int)` переиспользует существующий `BuildEntries`/сортировку (`Minute`→`Phase`→`Sequence`), берёт хвост из `count` записей; новых семантик отчётов не вводит, скрытую истину не показывает, `Render` (полный журнал) не изменён.
5. Под панелью (не меняя пункты меню) `GameLoop` печатает подсказку `Полный вид: КАРТА`; полный вид `FS-005` по-прежнему достижим пунктом `КАРТА`.

## Изменённые/созданные файлы (ownership)

- `Kriegsspiel.Console/Startup/GameLoop.cs` (M) — ctor +2 зависимости `MapRenderer`/`JournalRenderer`, вывод warnings, `RenderStaffPanel`, подсказка.
- `Kriegsspiel.Console/Commands/JournalRenderer.cs` (M) — добавлен `RenderCompact`.
- `docs/projectDocs/reports/handoffs/implementer-T-76-r1.md` (A, handoff)

`MapRenderer.cs`/`MapCommand.cs`/`ServiceRegistration.cs`/`Program.cs`/`OrderBuilder.cs`/`Kriegsspiel.Core/**`/`Content/**`/`Kriegsspiel.Core.Tests/**`/`Fixtures/**` — не менялись. `ServiceRegistration` изменять не потребовалось: `MapRenderer`/`JournalRenderer` уже зарегистрированы как синглтоны, DI достраивает `GameLoop` по ctor. Файлы вне ownership не трогались.

## Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 warnings, 0 errors.
- `dotnet test Kriegsspiel.slnx --no-build` → 221/221 passed, 0 failed.
- TTY `test_01` (fallback, без layout), в task-worktree:
  `timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/fs027-t76-test_01.log < Kriegsspiel.Console/Fixtures/test_01.stdin`
  → exit 0, `Сценарий завершён.`; лог содержит `ШТАБНАЯ КАРТА`, `Раскладка не задана`, `Полный вид: КАРТА`, `ЖУРНАЛ (последние 5 из 45)`, все 9 пунктов меню; панель перерисована на 06:00 → 06:30 → 07:00 (≥3 вхождения с разным временем); после `СОХРАНИТЬ`/`ЗАГРУЗИТЬ` панель снова, `Сохранение загружено.` присутствует.
- TTY `crossing_01` (layout):
  `timeout 120 script -qec "stty cols 160 rows 50; dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/fs027-t76-crossing.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin`
  → exit 0, `Сценарий завершён.`; панель `ШТАБНАЯ КАРТА: Переправа у Мельницы (ХОД 0 | 06:00)` с сеткой `A │ B2 ..[I].` / `B │ B3 ==   .  B4 ♣♣   .` и легендой печатается перед меню.
- Constraint (база `wave/11-fs027-staff-screen`):
  - `git diff wave/11-fs027-staff-screen...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (новых типов нет).
  - `git diff --name-only wave/11-fs027-staff-screen...HEAD` → только `GameLoop.cs`, `JournalRenderer.cs` (+ handoff); `MapRenderer.cs`/`MapCommand.cs`/`OrderBuilder.cs` в diff отсутствуют.
- `test_01.stdin`/`crossing_01.stdin` не изменены (в diff отсутствуют), прогоны проходят; menu order/choices не сломаны.

## Утверждения (machine-checkable, по логам)

- Hidden truth: в `crossing_01` grid B4 — `.` (нет данных), имя/сила enemy без донесения не выводятся; `test_01` панель — fallback без сетки, enemy-данные появляются в журнале только после доставки Contact-донесений.
- Компактный журнал показывает не более 5 последних записей (`ЖУРНАЛ (последние 5 из N)`), заголовок `ЖУРНАЛ` присутствует.

## TD / эскалации

- `TD-*` предложений нет. Расхождений требований/правил не обнаружено; `rules.md` не менялся.

## Процесс (трение)

- Низкое: gate r2 физически лежит не в общем дереве (`docs/projectDocs/reports/handoffs/verifier-gate-fs027-r2.md` отсутствует в base); карточка `T-76` и сценарий Wave 11 взяты из `todo.md` r13 (достаточно для machine-checkable проверок).
- Низкое: прогон `test_01` создаёт `saves/*.json` (gitignored `saves/`), в diff не попадает.
