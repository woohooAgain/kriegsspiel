# Handoff implementer — T-81 (Wave 14, FS-028)

- **Раунд:** 1.
- **Target:** `T-81` — Production-wiring доктрины, приёмочный сценарий и TTY-fixture (`docs/projectDocs/todo.md` r15, `:1688-1716`).
- **Волна / база:** Wave 14 / `wave/14-fs028-ai-doctrine@34901b7` (T-79/T-80 влиты; план r15).
- **Ветка задачи / коммит:** `task/T-81-production-wiring-doctrine-scenario@386144e` (код); handoff — отдельный коммит в этой же ветке.
- **Worktree:** `/tmp/opencode/ks-implementer-T-81-r1` (только эта ветка).
- **MR:** ветка задачи → `wave/14-fs028-ai-doctrine` (merge выполняет `verifier`, не `implementer`).
- **Спека/канон:** FS-028 v0.5 C3/C6, §1–§3, «Сценарии использования» 1–5; `rules.md` v0.5 §1 п.1/п.6, §2, §4, §6; impact-list M1/M2/M5/M7; PI-023/PI-042/PI-043.

## Что сделано (по пунктам «Что сделать»)

1. **`GameLoop.AuthorEnemyOrders` — Red-наблюдения.** Добавлен `Observations`: `_state.DeliveredReports.Where(r => r.SourceFaction == Faction.Red)` → детерминированная сортировка `SourceId → Minute → Id` → `EnemyObservation.FromReport(r, Faction.Red)` (null-наблюдения отбрасываются). Own-приказы Red-юнитов уже передаются через `EnemyUnitView.From(u, _rules)` (T-79): поля `Current*` заполняются из `Unit.EffectiveOrder`, который поддерживается `state.EffectiveOrders` (`UnderstandingResolver.cs:184-185`, `ExecutionResolver.cs:159-160`); это own-state, скрытая истина во вход не попадает. `Units` (только `Faction.Red`) и `Zones` — как раньше, порядок `unitId`/`zoneId` лексикографический.
2. **`GameLoop.Advance` — только Blue-донесения игроку.** Печать `result.NewReports.Where(r => r.SourceFaction == Faction.Blue)`; Red-донесения остаются в `state.DeliveredReports`/`EventLog` (модель), но не печатаются как донесения игрока. Red-логистику `GameLoop` не печатает; отображение экранов (`ОБСТАНОВКА`/`ЖУРНАЛ`/`КАРТА`) — ownership `T-82`.
3. **`Content/scenarios/fs028_ai_doctrine.json` (новый, strict v0.5).** 7 зон, связный симметричный граф, явные `hqZoneBlue=B_HQ`/`hqZoneRed=R_HQ` (разные узлы, штабы логистически позади своих исходных рубежей), `courierPool.blue` (K=3, 0.05/0.03) и `courierPool.red` (K=2, 0.10/0.05), 2 `HoldZone`-цели `C_NORTH`/`C_SOUTH` (0.6 + 0.4 = 1.0), Blue: пехота/разведка/артиллерия (артиллерия — резерв в `B_HQ`), Red: 2 пехоты/разведка, `seed=2801`, `startMinute=360`, `endMinute=540` (кратен 30). Нет `type=HQ` юнитов, новых полей/механик. Сценарий допускает перераспределение (2 цели → Red распределяет пехоту) и `recon` при неопределённости (Red recon у смежной неизвестной зоны). Для T-82-проверок сохранены имена `2-й батальон противника` / `разъезд противника`.
4. **`Kriegsspiel.Console/Fixtures/fs028_ai.stdin` (новый).** Точная последовательность (main-меню индексы 0..8; `КАРТА` открывает подменю `MapCommand`, поэтому после неё нужен отдельный `ВЫХОД` — 7 нажатий вниз):
   `ОБСТАНОВКА (Enter) → КАРТА (↓ Enter) → ВЫХОД в подменю КАРТЫ (7×↓ Enter) → ЖУРНАЛ (4×↓ Enter) → ВРЕМЯ (5×↓ Enter) → ВРЕМЯ (5×↓ Enter) → ВЫЙТИ (8×↓ Enter)`.
   Файл — 97 байт (CR + `ESC[B` последовательности, как в существующих fixtures).
5. **`ContentLoaderTests` (существующий класс).** Новый `[Fact] Load_Fs028AiDoctrineScenario_IsValidV05Acceptance`: сценарий загружается, `Warnings` пуст, оба HQ непусты/различны и в графе, 6–8 зон, оба пула и вероятности в диапазонах, `EndMinute % 30 == 0`, `Objectives` только `HoldZone`, сумма весов 1.0, Blue (Infantry/Recon/Artillery) и Red (Infantry/Recon), нет `UnitType.HQ`.

## Изменённые/созданные файлы (только ownership)

`git diff 34901b7...HEAD --name-only`:

- `Kriegsspiel.Console/Startup/GameLoop.cs`
- `Content/scenarios/fs028_ai_doctrine.json` (новый)
- `Kriegsspiel.Console/Fixtures/fs028_ai.stdin` (новый)
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs`
- `docs/projectDocs/reports/handoffs/implementer-T-81-r1.md` (этот процессный артефакт)

Вне ownership (`AGENTS.md`, `docs/gameDocs/rules.md`, `Content/scenarios/test_01.json`, `Content/scenarios/crossing_01.json`, `Kriegsspiel.Core/**`, `ReportRenderer/JournalRenderer/SituationCommand/MapRenderer`, `*.slnx`/`*.csproj`, другие fixtures) не тронуто. Новых типов/проектов нет (`git diff … -- '*.cs'` — только правки тела `GameLoop` и новый тест).

## Проверки (команды → результаты, refs)

Worktree `/tmp/opencode/ks-implementer-T-81-r1`, ветка `task/T-81-production-wiring-doctrine-scenario@386144e` (+ handoff-коммит):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx` → **Failed: 0, Passed: 287, Skipped: 0, Total: 287**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ContentLoaderTests" --no-build` → **Failed: 0, Passed: 80, Skipped: 0**.
- **TTY ×2** `script -qec "stty cols 140 rows 45; timeout 120 dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" <...> < Kriegsspiel.Console/Fixtures/fs028_ai.stdin`:
  - логи `/tmp/opencode/fs028-t81a.log`, `/tmp/opencode/fs028-t81b.log`;
  - оба прогона: `COMMAND_EXIT_CODE="0"`, финал `Сценарий завершён.`;
  - `git diff --no-index --text` по логам — **только** 2 строки заголовка/футера `script` (timestamp); тело логов идентично (нормализация = удаление `Script started/done`), т.е. TTY-детерминизм подтверждён.
  - В логе `06:30`: compact-журнал показывает доставленные Red-донесения `R000002`/`R000003` (доставка 388), но строк печати донесений (`[yellow]минута[/] текст` из `Advance`) нет — подтверждение фильтра `NewReports` по `SourceFaction == Blue` (полный UI-фильтр экранов — `T-82`).
  - Red-поведение в прогоне: `R2_INF` прибыл в `C_SOUTH` (06:28), `R1_INF` движется в `C_NORTH` (распределение по двум целям), `R_REC` выдал `Recon`-донесение по `C_NORTH` (recon при неопределённости).
- `git grep -n '"hqZone"' -- Content/scenarios/fs028_ai_doctrine.json` → **пусто (exit 1)**.
- `git grep -n '"hqZoneRed"\|"courierPool"' -- Content/scenarios/fs028_ai_doctrine.json` → `:8` `"hqZoneRed": "R_HQ"`, `:10` `"courierPool": {`.
- `git diff 8353b0b...HEAD --name-only -- Content/scenarios/test_01.json Content/scenarios/crossing_01.json AGENTS.md docs/gameDocs/rules.md` → **пусто**.
- `git diff 34901b7...HEAD -- '*.cs'` → новых объявлений типов нет (только тело `GameLoop` + новый `[Fact]`); `*.slnx`/`*.csproj` не менялись.
- **Атрибуция:** коммит `386144e` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; handoff-коммит — та же identity. Коммитов в чужие ветки/`main`/ветку волны нет.

## Статус

`ready_for_verifier`. Замечаний предыдущих раундов нет (r1). Merge в `wave/14-fs028-ai-doctrine` — `verifier`.

## Заметки / TD

- Новых `TD-*` нет: всё в scope T-81. TD-007 (`enemy:<minute>:<unitId>`) сохраняется (doctrine не менялась); TD-010 — новый AI-путь не потребляет RNG (изменений в `EnemyDoctrine` нет).
- Замечено вне scope (для `T-82`): compact-журнал `JournalRenderer` в staff panel показывает Red-донесения/логистику (`R000002`/`R000003`, `R01/R02`) — это ровно тот фильтр, что закрывает `T-82`; `GameLoop`/`MapRenderer` в T-81 не правились.

## Процесс (трение)

- **Низко-средне:** бинарный fixture требует реальных `ESC`/`CR`; `write`-инструмент записал escape-последовательности как текст. Записано через разрешённый `script -qec "printf … > fixture"` (внешняя команда — `script`), размер проверен `git cat-file -s` = 97 байт.
- **Низко:** карточная последовательность TTY не учитывала, что `КАРТА` открывает подменю `MapCommand` (8 пунктов); в fixture добавлен шаг `ВЫХОД` (7×↓) — точная последовательность зафиксирована выше. Без этого прогон зависал (exit 124 по внутреннему `timeout`).
- **Низко:** выполнение `timeout`/`stty` сделано внутри `script -c` (внешняя команда остаётся `script *` по ограничению bash-поверхности).
- **Низко:** проверки «нет новых типов» сделаны через `git diff … -- '*.cs'` (pathspec, PI-025), а не несфильтрованным diff.
- Карточка T-81 перечисляет «текущие приказы из `_state.EffectiveOrders`/`_state.Orders`», но соответствующий seam уже реализован T-79 в `EnemyUnitView.From` (из `Unit.EffectiveOrder`, синхронного с `state.EffectiveOrders`); в `GameLoop` добавлена только проводка `Observations`. Если `verifier` трактует пункт 1 буквально (явный lookup `EffectiveOrders` в `GameLoop`), это правка r2 — сейчас поведение эквивалентно и покрыто T-79-тестами.
