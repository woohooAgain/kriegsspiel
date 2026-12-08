# Implementer handoff — T-74 (Wave 10, FS-027)

- **Роль:** implementer
- **Раунд:** 1
- **Target:** `T-74` — presentation-layout contract, validation и контент раскладки
- **Ветка волны (MR target):** `wave/10-fs027-map-foundation@d34d7b7`
- **Ветка задачи / MR source:** `task/T-74-map-layout@22f7187bf92a09283916aa1d35645c6eb2d40df7`
- **Worktree:** `/tmp/opencode/ks-implementer-T-74-r1`
- **База плана:** `master@c8f1b9e`; ветка создана от `wave/10-fs027-map-foundation@d34d7b7`
- **Статус:** `ready_for_verifier`
- **Покрывает:** `FS-027` §2/§4/§5, `rules.md §2/§6`; PI-024/PI-037/PI-038/PI-039. `rules.md`/`AGENTS.md` не менялись.

## Что сделано (по пунктам карточки)

1. **Формат `scenario.extensions.staffMap`** зафиксирован в коде: `{ "rows": <int?>, "columns": <int?>, "zones": { "<zoneId>": { "row": "A", "column": 1 } } }`. `rows`/`columns` опциональны; `row` — одна латинская буква (регистр не важен), `column` — целое ≥ 1; внутреннее представление — 0-based `(Row, Column)`.
2. **`Scenario`** получил runtime-only члены `StaffMapLayout` (`IReadOnlyDictionary<string,(int Row,int Column)>?`), `StaffMapRows`, `StaffMapColumns` (`[JsonIgnore]`); **`ScenarioBundle`** — `List<string> Warnings` (default пустой). Новых типов нет.
3. **`ContentLoader.ApplyStaffMapLayout`** вызывается после `ValidateScenario`. Неизвестная зона, невалидная запись, `row/column` вне объявленных `rows`/`columns`, дубликат координаты → warning в `ScenarioBundle.Warnings` + зона считается неразмещённой (валидные записи сохраняются). Отсутствие `staffMap` — штатный fallback без warning/исключения. Ошибка раскладки не бросает `ContentValidationException`. `StaffMapRows`/`StaffMapColumns` берутся из `rows`/`columns` либо из максимальных координат; при отсутствии валидных записей layout остаётся `null`.
4. **`crossing_01.json`** — добавлена раскладка `B2→(A,1)`, `B3→(B,1)`, `B4→(B,2)`, `rows=2`, `columns=2`. `test_01.json` не изменён (fallback без раскладки).
5. **`Content/scenarios/fs027_staff_map_30.json`** — 30 зон `Z1..Z30`, связный симметричный граф-путь, сетка 12×12 (`A`–`L`, `01`–`12`), все 30 зон размещены; `Z28@J5`, `Z29@L12`, `Z30@K10` (строки > `I`), `hqZone=Z1`, `courierPool`/`winThreshold`/`startMinute`/`seed`/`endMinute=720`, Blue/Red units, zone-only `HoldZone Z30`.
6. **`Content/scenarios/fs027_staff_map_partial.json`** — 4 зоны `P1`–`P4`, связный симметричный граф; раскладка `P1→(A,1)`, `P2→(A,2)`, `P3→(B,1)`, `P4` без координаты (unplaced); обязательные поля по валидатору.
7. **`ContentLoaderTests`** дополнены (существующий класс, без новых тестовых классов): позитив `crossing_01`/`fs027_staff_map_30`/`fs027_staff_map_partial`, отсутствие раскладки у `test_01`, негативы дубликата/неизвестной зоны/выхода за сетку/невалидного `staffMap`/невалидного `row|column`, и тест «layout не меняет игровые данные».

## Изменённые/созданные файлы (ownership)

- `Kriegsspiel.Core/Content/Scenario.cs` (M)
- `Kriegsspiel.Core/Content/ScenarioBundle.cs` (M)
- `Kriegsspiel.Core/Content/ContentLoader.cs` (M)
- `Kriegsspiel.Core.Tests/ContentLoaderTests.cs` (M)
- `Content/scenarios/crossing_01.json` (M)
- `Content/scenarios/fs027_staff_map_30.json` (A)
- `Content/scenarios/fs027_staff_map_partial.json` (A)
- `docs/projectDocs/reports/handoffs/implementer-T-74-r1.md` (A, handoff)

## Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 warnings, 0 errors.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --no-build --filter "FullyQualifiedName~ContentLoaderTests"` → 33/33 passed (baseline 26 + 7 новых).
- `dotnet test Kriegsspiel.slnx --no-build` → 221/221 passed, 0 failed.
- `git grep -nE 'StaffMap|staffMap' -- Kriegsspiel.Core/Arbitration Kriegsspiel.Core/Orders Kriegsspiel.Core/Domain` → пусто (exit 1).
- `git diff c8f1b9e...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (exit 1).
- `git diff c8f1b9e...HEAD --name-only -- '*.slnx' '*.csproj' Content/friction.json Content/reports.json Content/scenarios/test_01.json` → пусто.
- `git diff --diff-filter=A --name-only c8f1b9e...HEAD -- 'Kriegsspiel.Core.Tests/*.cs'` → пусто.
- `git diff c8f1b9e...HEAD --name-only -- 'Kriegsspiel.Core/Domain/**' 'Kriegsspiel.Core/Persistence/*' 'Kriegsspiel.Console/Persistence/*' AGENTS.md docs/gameDocs/rules.md Kriegsspiel.Console/Commands/OrderBuilder.cs` → пусто.
- Атрибуция коммита: `implementer <implementer@kriegsspiel.local> | implementer <implementer@kriegsspiel.local> | Made-by-Agent: implementer`.

## Утверждения (machine-checkable)

- `crossing_01`: `StaffMapLayout.Count == 3`, `B2=(0,0)`, `B3=(1,0)`, `B4=(1,1)`, `StaffMapRows=2`, `StaffMapColumns=2`, `Warnings` пуст.
- `test_01`: `StaffMapLayout == null`, `Warnings` пуст.
- `fs027_staff_map_30`: `Zones.Count == 30`, `StaffMapLayout.Count == 30`, все координаты в границах 12×12, `Z30=(10,9)`, `Warnings` пуст.
- `fs027_staff_map_partial`: `Zones.Count == 4`, `StaffMapLayout.Count == 3`, `P4` отсутствует, `Warnings` пуст.
- Дубликат/неизвестная зона/выход за сетку/невалидный `staffMap`/невалидный `row|column` → warning + fallback без `ContentValidationException`; валидные записи сохраняются, зоны без координат не удаляются.
- Layout не меняет counts/edges/units/objectives (сравнение с загрузкой без раскладки).

## TD / эскалации

- `TD-*` предложений нет. Расхождений требований/правил не обнаружено.

## Процесс (трение)

- Низкое: формат `extensions.staffMap` и правила fallback однозначны (todo.md r13 + gate r2).
- Низкое: `master@c8f1b9e` — label, не git-ревизия; в проверках использован `c8f1b9e...HEAD`.
- Низкое: gate r2 недоступен на ветке волны (артефакт на `verifier/fs027-gate-r2@31f5ce2`), прочитан по ref ветки; наблюдения учтены (`courierPool`/`winThreshold`/`startMinute` в контенте).
