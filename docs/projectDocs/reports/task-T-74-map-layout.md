# Отчёт задачи T-74 — Presentation-layout contract, validation и контент раскладки (FS-027)

- **T-74:** presentation-layout contract, валидация/fallback и контент раскладки; карточка `docs/projectDocs/todo.md` r13 (FS-027, Wave 10), `:1210-1246`.
- **Волна / ветка волны:** Wave 10 — `wave/10-fs027-map-foundation@d34d7b7`; база плана `master@c8f1b9e`.
- **Ветка задачи / MR:** `task/T-74-map-layout@7dfa79f` (код `22f7187`); handoff `docs/projectDocs/reports/handoffs/implementer-T-74-r1.md` (`@7dfa79f`).
- **Раунды:** r1 (настоящая верификация), без замечаний.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** ветка `verifier/T-74-r1` (база `wave/10-fs027-map-foundation@d34d7b7`), merge `ad4ffc9`; хэш report-коммита — в Status Envelope.

## Выполнено (по пунктам «Что сделать» 1–7)

1. **Формат `scenario.extensions.staffMap`** зафиксирован в коде: `{ "rows": <int?>, "columns": <int?>, "zones": { "<zoneId>": { "row": "A", "column": 1 } } }`; `row` — одна латинская буква (регистр не важен, `char.ToUpperInvariant`), `column` — целое ≥ 1; внутреннее представление — 0-based `(Row, Column)`.
2. **`Scenario`** получил runtime-only `StaffMapLayout` (`IReadOnlyDictionary<string,(int Row,int Column)>?`), `StaffMapRows`, `StaffMapColumns` (`[JsonIgnore]`); **`ScenarioBundle`** — `List<string> Warnings` (default пустой). Новых типов нет.
3. **`ContentLoader.ApplyStaffMapLayout`** вызывается после `ValidateScenario`, до `ValidateFriction`/`ValidateReports`. Неизвестная зона, невалидная запись, `row/column` вне объявленной сетки, дубликат координаты → warning в `ScenarioBundle.Warnings` + зона считается неразмещённой (валидные записи сохраняются); отсутствие `staffMap` — штатный fallback без warning/исключения; ошибка раскладки не бросает `ContentValidationException`. `StaffMapRows`/`StaffMapColumns` берутся из `rows`/`columns` либо из максимальных координат; при отсутствии валидных записей layout остаётся `null`.
4. **`crossing_01.json`** — раскладка `B2→(A,1)`, `B3→(B,1)`, `B4→(B,2)`, `rows=2`, `columns=2`; `test_01.json` не изменён (fallback без раскладки).
5. **`Content/scenarios/fs027_staff_map_30.json`** — 30 зон `Z1..Z30`, связный симметричный граф, сетка 12×12, все 30 зон размещены; `Z28@J5`, `Z29@L12`, `Z30@K10` (строки > `I`), `hqZone=Z1`, `courierPool`/`winThreshold=0.7`/`startMinute=360`/`seed=2701`/`endMinute=720`, Blue/Red units, zone-only `HoldZone Z30`.
6. **`Content/scenarios/fs027_staff_map_partial.json`** — 4 зоны `P1`–`P4`, связный симметричный граф; раскладка `P1→(A,1)`, `P2→(A,2)`, `P3→(B,1)`, `P4` без координаты (unplaced); обязательные `hqZone= P1`/`courierPool`/`winThreshold`/`startMinute=360`/units/`HoldZone P4`/`seed=2702`/`endMinute=480`.
7. **`ContentLoaderTests`** дополнены (существующий класс, без новых тестовых классов): позитив `crossing_01`/`fs027_staff_map_30`/`fs027_staff_map_partial`, отсутствие раскладки у `test_01`, негативы дубликата/неизвестной зоны/выхода за сетку/невалидного `staffMap`/невалидного `row|column`, тест «layout не меняет игровые данные».

## Изменённые/созданные файлы (ownership)

`git diff --name-status c8f1b9e...task/T-74-map-layout` (в коммите `22f7187`) — только ownership `T-74`:

- `Kriegsspiel.Core/Content/Scenario.cs` (M)
- `Kriegsspiel.Core/Content/ScenarioBundle.cs` (M)
- `Kriegsspiel.Core/Content/ContentLoader.cs` (M)
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs` (M)
- `Content/scenarios/crossing_01.json` (M)
- `Content/scenarios/fs027_staff_map_30.json` (A)
- `Content/scenarios/fs027_staff_map_partial.json` (A)
- `docs/projectDocs/reports/handoffs/implementer-T-74-r1.md` (A, процессный артефакт)

Вне ownership ничего не изменено: `Content/scenarios/test_01.json`, `Content/friction.json`, `Content/reports.json`, `Kriegsspiel.Console/**`, `Kriegsspiel.Core/Persistence/**`, `Kriegsspiel.Core/Arbitration/**`, `Kriegsspiel.Core/Orders/**`, `Kriegsspiel.Core/Domain/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md` — без правок (todo.md менялся только architect-коммитами плана `d34d7b7`/`645ec95`/`6161234`, не задачей). Новых `class|record|struct|interface|enum`/проектов нет.

## Проверки (evidence refs)

Все команды — в `/tmp/opencode/ks-implementer-T-74-r1` (task-ветка) и `/tmp/opencode/ks-verifier-T-74-r1` (дерево merge-коммита `ad4ffc9` = `wave/10-fs027-map-foundation@d34d7b7` + `task/T-74-map-layout@7dfa79f`).

| # | Проверка | Команда | Результат |
|---|---|---|---|
| 1 | Сборка (task) | `dotnet build Kriegsspiel.slnx` | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 2 | Тесты (task) | `dotnet test Kriegsspiel.slnx --no-build` | **Failed: 0, Passed: 221, Skipped: 0, Total: 221** |
| 3 | `ContentLoaderTests` | `dotnet test ... --filter "FullyQualifiedName~ContentLoaderTests"` | **33/33 passed** (baseline 26 + 7 новых) |
| 4 | Новые типы | `git diff --unified=0 c8f1b9e...HEAD -- '*.cs' \| grep -E '^\+.*\b(class\|record\|struct\|interface\|enum)\b'` | пусто (exit 1) |
| 5 | Проекты | `git diff --name-only c8f1b9e...HEAD -- '*.slnx' '*.csproj'` | пусто |
| 6 | Новые тестовые файлы | `git diff --diff-filter=A --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core.Tests/*.cs'` | пусто |
| 7 | Защищённые файлы | `git diff --name-only c8f1b9e...HEAD -- Content/friction.json Content/reports.json Content/scenarios/test_01.json Kriegsspiel.Console/Commands/OrderBuilder.cs AGENTS.md docs/gameDocs/rules.md` | пусто |
| 8 | Домен | `git diff --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core/Domain/**'` | пусто |
| 9 | Persistence | `git diff --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core/Persistence/*' 'Kriegsspiel.Console/Persistence/*'` | пусто |
| 10 | Раскладка вне presentation | `git grep -nE 'StaffMap\|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` | пусто (exit 1) |
| 11 | `Console/**` не тронут | `git diff --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Console/**'` | пусто |
| 12 | Контент `crossing_01` | `git show HEAD:Content/scenarios/crossing_01.json` | 3 зоны; `staffMap` B2→(A,1)/B3→(B,1)/B4→(B,2), rows=columns=2 |
| 13 | Контент `fs027_staff_map_30` (parse) | `python3` (json): зоны/симметрия/связность | 30 зон, 30 размещений, симметрия 0 ошибок, связность 30/30, `Z30=K10`, `courierPool`/`winThreshold`/`startMinute` присутствуют |
| 14 | Контент `fs027_staff_map_partial` | `read` JSON | 4 зоны, layout 3 (`P1/P2/P3`), `P4` unplaced, обязательные поля присутствуют |
| 15 | Атрибуция задачи | `git log -1 --format=... 22f7187`/`7dfa79f` | `implementer`/`implementer`, trailer `Made-by-Agent: implementer` |
| 16 | Post-merge сборка | `dotnet build Kriegsspiel.slnx` (merge-дерево `ad4ffc9`) | **Build succeeded. 0 Warning(s), 0 Error(s)** |
| 17 | Post-merge тесты | `dotnet test Kriegsspiel.slnx --no-build` (merge-дерево `ad4ffc9`) | **Failed: 0, Passed: 221, Skipped: 0, Total: 221** |

Ограничение: `dotnet test` вывел предупреждение VSTEST о необнаруженной `VSTEST_ARTIFACTS_DIRECTORY` (не влияет на результат). TTY-проверки сетки/partial относятся к `T-75` (Wave 10 G2) и в scope `T-74` не входят.

## Верификация (verifier)

- **Вердикт: verified.**
- **Замечания/раунды:** нет; ownership строго в границах карточки `T-74`; критерии (layout-контракт `Scenario`/`ScenarioBundle`/`ContentLoader`, warning+fallback без `ContentValidationException`, контент `crossing_01`/`fs027_staff_map_30`/`fs027_staff_map_partial`, machine-checkable тесты, pathspec/negative-list) подтверждены воспроизводимыми командами.
- **Merge в ветку волны:** выполнен `--no-ff` (`ad4ffc9`) на ветке `verifier/T-74-r1`, база — `wave/10-fs027-map-foundation@d34d7b7`. Ветка волны **не сдвинута на месте**: `wave/10-fs027-map-foundation` checkout'нута в чужом worktree `/tmp/opencode/ks-wave10-fs027-map-foundation` (architect, чисто, `@d34d7b7`); по §5.1 ветку, занятую другим worktree, verifier не переключает. Требуется fast-forward `wave/10-fs027-map-foundation` → `ad4ffc9` (report-commit — поверх) силами владельца worktree/orchestrator.
- **Post-merge сборка/старт:** `dotnet build` — succeeded (0/0); `dotnet test` — 221/221 на дереве merge-коммита `ad4ffc9`.

## Процесс (трение)

- Ветка волны занята architect-worktree — merge оставлен на `verifier/T-74-r1` с ff-рефом (штатная изоляция §5.1). Оценка: низко.
- Handoff `implementer-T-74-r1.md` живёт в task-ветке; прочитан по ref. Оценка: низко.
- `master@c8f1b9e` — label, не git-ревизия; в проверках использован `c8f1b9e...HEAD`. Оценка: низко.

## Заметки / tech-debt

- `TD-*` предложений нет; `rules.md`/`AGENTS.md` не менялись, канон не затронут.
- Integration seam `T-74 → T-75` (layout → grid/detail/unplaced) подтверждается TTY-проверками `T-75` (`crossing_01` detail B3/B4, `fs027_staff_map_partial` «Не размещено»/P4) — вне scope per-task `T-74`, закрывается в Wave 10 G2.
