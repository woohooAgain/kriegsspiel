# Отчёт волны Wave 12 — FS-027: документация (финальная)

- **Дата:** 2026-12-08
- **Ветка волны / target:** `wave/12-fs027-docs@c010f3d9a61a7167454c811350188d276601d52d` (база волны `master@fc78fe6e2f3aaddeb591dfe792444121e120dc2f`; на момент финального merge `master` уже был `87b404a` — FS-028/BL-2 docs, не пересекается с FS-027)
- **Сценарий проверок волны (architect):** `docs/projectDocs/todo.md` r13 — карта волн `:1142`, сценарий/критерий Wave 12 `:1201-1205`, карточка `T-78` `:1343-1375`, launch-план.
- **Спека:** `docs/gameDocs/featureSpecs/FS-027-staff-map-console.md`; **Gate:** `verifier/fs027-gate-r2@31f5ce2` (`gate_passed`).
- **Worktree/branch verifier:** `/tmp/opencode/ks-verifier-wave12-r1`, `verifier/wave12-merge-r1` (от `master@fc78fe6`; merge-коммит `80c41ef`).
- **Финализировал и закоммитил (verifier, после проверок):** этот отчёт в ветке `verifier/wave12-merge-r1`.
- **Вердикт волны:** `wave_passed` — docs-only, соответствуют фактическим файлам/контрактам, код/тесты не изменены.

## Задачи волны

| T-* | Статус | Ветка/MR (refs) | Вердикт | Отчёт задачи | Примечание |
|---|---|---|---|---|---|
| `T-78` — документация FS-027 (`docs-maintainer`) | merged per-task | `task/T-78-staff-map-docs@e298215` → `wave@6fd23e6` | verified | `task-T-78-staff-map-docs.md` | `structure.md`/`readme.md`/`instructions.md` актуализированы под штабную карту; docs-only. |

## Параллелизм и ownership

- Единственная задача волны (`T-78`, роль `docs-maintainer`); ownership: `docs/projectDocs/structure.md`, `readme.md`, `docs/projectDocs/instructions.md` (+process handoff/task-report).
- Дифф task-ветки (`fc78fe6...e298215`): `instructions.md`, `structure.md`, `readme.md`, `docs-maintainer-T-78-r1.md` (handoff). Код/тесты/`Content/**`/`AGENTS.md`/`rules.md`/`todo.md` — не изменены.
- Атрибуция §8: `04a99a6`/`e298215` — `docs-maintainer@kriegsspiel.local`; merge/report `6fd23e6`/`c010f3d` — `verifier`.

## Wave-проверка (по сценарию architect r13; worktree `/tmp/opencode/ks-verifier-wave12-r1`, содержимое == `wave@c010f3d`)

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (без изменений) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 221, Skipped: 0, Total: 221** |
| 3 | Docs-only (task-ветка) | `git diff fc78fe6...e298215 --name-status` | `instructions.md`, `structure.md`, `readme.md`, `docs-maintainer-T-78-r1.md` — только docs |
| 4 | Код/тесты/Content не изменены | `git diff fc78fe6..wave --name-only -- '*.cs' '*.csproj' '*.slnx' Content/` | **пусто (exit 0)** |
| 5 | `AGENTS.md`/`rules.md`/`todo.md` не изменены | `git diff fc78fe6..wave --name-only -- AGENTS.md docs/gameDocs/rules.md docs/projectDocs/todo.md` | **пусто (exit 0)** |
| 6 | Токены в `structure.md`/`readme.md` | grep `fs027_staff_map_30`, `fs027_staff_map_partial`, `fs027_map_grid.stdin`, `fs027_unplaced.stdin`, `fs027_scale_narrow.stdin`, `ШТАБНАЯ КАРТА`, `Не размещено` | все присутствуют (structure 1–2, readme 1–6); `structure.md` описывает `MapRenderer`/`GameLoop`/`JournalRenderer`/`Scenario`/`ScenarioBundle`/`ContentLoader` staff-map |
| 7 | `readme.md` запуск/проверки | grep `--Scenario fs027_staff_map_30`/`fs027_staff_map_partial`; TTY `script … < fixtures` | 4 команды запуска + 4 TTY-прогона (`fs027_map_grid`/`fs027_scale_narrow` wide/narrow/`fs027_unplaced`), ожидания (`Сценарий завершён.`, `ШТАБНАЯ КАРТА`, `ЛЕГЕНДА:`, `Не размещено`, `Компактный режим`) |
| 8 | `instructions.md` актуализирован | `git diff` | добавлены fixtures `{fs027_map_grid,fs027_unplaced,fs027_scale_narrow}.stdin` в TTY-конвенции |
| 9 | Описанные файлы существуют | `ls`/проверка наличия | все `fs027_*` сценарии/fixtures и `FS-027-staff-map-console.md` присутствуют |
| 10 | Нет выдуманных FS/файлов | actual `featureSpecs/` vs `structure.md` | множества совпадают: `FS-001..FS-011`,`FS-027` (FS-012..FS-026 физически отсутствуют) |
| 11 | Docs-строки соответствуют коду | grep по `Kriegsspiel.Console` | `Раскладка не задана`, `Предупреждение загрузки:` (`GameLoop.cs:61`), `Компактный режим`, `Полный вид`, `Зон:`, `ШТАБНАЯ КАРТА`, `Не размещено на карте`, `ЛЕГЕНДА:`, глифы `?`/`!`/`.`/`·` — присутствуют в коде (нет описания несуществующих ключей/символов) |
| 12 | Фикстуры завершаются `ВЫЙТИ` | hex-хвост `fs027_*` | `…[B\r` (навигация к последнему пункту + Enter) — все три |

**Все обязательные проверки Wave 12 — PASS.**

## Сквозная согласованность FS-027 (Wave 10+11+12: спека ↔ код ↔ документация ↔ тесты)

- **§2 layout (`extensions.staffMap`, presentation-метаданные):** спека → `Scenario.StaffMapLayout/StaffMapRows/StaffMapColumns` + `ContentLoader` (warning-fallback) + `ContentLoaderTests` → `structure.md`/`readme.md` (раскладка не влияет на симуляцию). Согласовано.
- **§2/§3 сетка/легенда/деталь клетки:** `MapRenderer.{RenderStaffMap,BuildGridMap,BuildLegend,RenderCellDetail}` → документация (`ШТАБНАЯ КАРТА`, глифы, деталь по `zoneId`), Wave 10 TTY `crossing_01` B3/B4. Согласовано.
- **§1 панель/компактный журнал/перерисовка:** `GameLoop` (`RenderStaffPanel`, warnings, перерисовка) + `JournalRenderer.RenderCompact` → `readme.md`/`structure.md`, Wave 11 TTY `test_01` (`06:00→06:30→07:00`). Согласовано.
- **§4 fallback/unplaced/compact:** `Раскладка не задана`/`Не размещено на карте`/`Компактный режим` → документация; Wave 10/11 TTY `fs027_staff_map_partial` (`P4`) и narrow (60×24). Согласовано.
- **§5 масштаб (секторы 9×12, ≥30 зон):** `MapRenderer` viewport → `readme.md`/`structure.md`; Wave 11 TTY wide (`Сектор 1/2→2/2`, `A`–`L`, 30 `zoneId`, detail `Z30`). Согласовано.
- Осиротевших/дублирующих пунктов не выявлено: каждый раздел спеки прослеживается до кода, тестов/сценариев и документации; `MapCommand`/`OrderBuilder` не задеты.

## Наблюдения (не блокируют)

- `structure.md` в описании отчётов указывает «волн 0–11 (T-01…T-77)»; после приёмки Wave 12 фактический состав пополнится `task-T-78`/`wave-12-report.md`. Формулировка «фактический состав каталога — источник истины» присутствует; минорное расхождение, не блокер. Кандидат на уборку — `process-master`/`architect`.

## Merge ветки волны в основную

- **Подготовлено (на базе волны `fc78fe6`):** merge `wave/12-fs027-docs@c010f3d` → `fc78fe6` на `verifier/wave12-merge-r1`, merge-коммит `80c41ef73e2ae2091538c0f31a0488fd8603d3a3` (parents `fc78fe6` + `c010f3d`; author/committer `verifier`, trailer `Made-by-Agent: verifier`) + report-коммит `146d905`.
- **Финальный mainline-merge (актуальный `master`):** к моменту merge `master` сдвинулся `fc78fe6 → 87b404a` (FS-028 spec/backlog, docs; пересечения с FS-027 нет). Пересобран merge на ветке `verifier/wave12-mainline-merge-r2` (от `87b404a`): merge-коммит **`c398f97ad0f37589a88a80b21700856793d05828`** (parents `87b404a` + `146d905`; author/committer `verifier`, trailer `Made-by-Agent: verifier`) — чистый (`ort`), включает wave-12 report; post-merge build `0/0`, tests `221/221`. `master` может быть fast-forward на `c398f97`.
- **Применение к `master`:** см. Status Envelope. Ограничение окружения: primary checkout `master` содержит предсуществующие незакоммиченные правки (общий dirty-набор), а сам `master` уже `87b404a` (ff от него возможен); по `process-contract §5.1` primary — read-only (stash/reset запрещены), ff — на чистом `master`-checkout: `git merge --ff-only verifier/wave12-mainline-merge-r2` (или, эквивалентно, `--no-ff verifier/wave12-merge-r1`).

## Ретро процесса (вклад process-master, waves10-12-retro-r1)

- **Сдвиг mainline во время проверки:** `master` ушёл `fc78fe6 → 87b404a` (FS-028/BL-2 docs) между Wave 11 и 12; подготовленный merge `80c41ef` (от `fc78fe6`) перестал быть ff-целью, потребовалась пересборка merge r2 `c398f97` (parents `87b404a`+`146d905`). Мера — `PI-044` (rebuild merge на актуальном mainline, фиксировать parents/ff-цель).
- **Handoff vs docs-only:** `T-78` требует docs-only diff, процесс — file-first handoff; решено pathspec-исключением `':!docs/projectDocs/reports/handoffs/**'` (прецедент `T-66`), но правило не закреплено — `PI-045`.
- **Merge/primary:** primary грязный (`instructions`/`structure`/`readme`), ff отложен/выполнен пользователем — `PI-005`/`PI-041`.
- **Положительное:** docs соответствуют фактическим файлам/коду; `AGENTS.md`/`rules.md`/`todo.md`/код не изменены; `structure.md` описывает волны 0–11 — минорное расхождение (кандидат на уборку `architect`/`docs-maintainer`), не блокер.

## Итоги

- **Build/test:** `0/0`; `221/221` (код/тесты не менялись).
- **Docs:** `structure.md`/`readme.md`/`instructions.md` отражают `fs027_*` сценарии/fixtures, `MapRenderer` staff-map, панель/compact/секторы/fallback/unplaced; описания соответствуют коду; выдуманных типов/ключей/FS нет.
- **Pathspec:** docs-only; `AGENTS.md`/`rules.md`/`todo.md`/код/`Content` не изменены.
- **PI-024:** известных нарушений `rules.md` на production-пути нет.
- **FS-027 итог (Wave 10–12):** foundation (layout+grid) → staff screen (panel+compact/scale) → docs; сквозная согласованность подтверждена.
- **Вердикт:** `wave_passed`; merge-коммит `80c41ef` (ff-цель `master`); `master` финализируется ff на чистой сессии.
