# Handoff — analyst → architect: BL-3 → FS-029 (r1)

- **Раунд:** 1
- **Роль/владелец:** analyst
- **Target:** BL-3 → `FS-029` (декомпозиция `architect`)
- **Ветка:** `analyst/BL-3-spec-r1`
- **Worktree:** `/tmp/opencode/ks-analyst-BL3-spec-r1`
- **Коммит работы (спека + backlog):** `a965879`
- **Объявленная база:** `master@e0b1baf` («BL-3 added (map improvements)»)

## Что сделано

- Прочитаны: `docs/gameDocs/featureBacklog.md` (BL-3, BL-1, BL-2), `docs/gameDocs/rules.md` v0.4, `FS-027`, `FS-028`, `featureSpecs/README.md`, `tech-debt.md` (TD-001…TD-010), `process-improvement-log.md` (PI-040, PI-042…PI-046), `file-first-handoff`.
- Сверены факты с кодом: `MapRenderer.BuildGridMap/BuildLegend/RenderStaffMap`, `MapCommand`, `GameLoop.RenderStaffPanel`, `Scenario` (`StaffMapLayout`), приёмочные сценарии `fs027_staff_map_*`.
- Создана `docs/gameDocs/featureSpecs/FS-029-staff-map-rendering.md` — статус **ready_for_decomposition**:
  - цель/ценность, as-is факты, бизнес-поведение (слои клетки, геометрия/вписывание, глифы/легенда, координаты/заголовок, цвет);
  - scope/non-scope, 11 разрешённых неоднозначностей (BL-3 #1–#7 + заголовок/координата/фильтр стороны/канон/тесты), machine-checkable критерии M1–M9 (TTY/вывод, PI-042), «Открытые вопросы: Нет».
- Обновлён backlog: `BL-3` → `in_spec (FS-029)`; исправлена ошибочная ссылка `FS-028` и скопированные «Связи» от BL-2; добавлены связи `FS-029`/`FS-027`/`FS-005`/`FS-028`/`rules §1,§2,§6`. Тело BL-3 (вывод и замечания) не менялось.

## Изменённые/созданные файлы

- `docs/gameDocs/featureSpecs/FS-029-staff-map-rendering.md` (новый).
- `docs/gameDocs/featureBacklog.md` (2 строки: статус BL-3, «Связи» BL-3).

## Ключевые решения (кратко)

- FS-029 — **только слой представления**: симуляция, знание, приказы, канон не меняются; `rules.md`/`AGENTS.md` не тронуты.
- Не дубль FS-027: FS-027 задаёт сеточную карту/семантику; BL-3 — дефекты отрисовки уже реализованного экрана.
- Изоляция знания по стороне (TD-кандидат из FS-028/C5) — **вне scope**, только зависимость; карта читает `state.Knowledge` как есть и не печатает enemy-донесения.
- Приёмка UI — TTY-fixtures + детерминизм (PI-042); новый тест-проект не требуется/не предлагается.

## Проверки

- Docs-only diff (2 файла); `dotnet build/test` не запускались — код/контракты не менялись, baseline не затронут.
- `git -C <worktree> rev-parse --abbrev-ref HEAD` = `analyst/BL-3-spec-r1`; коммит `a965879`.
- `git diff --check HEAD~1..HEAD` — без замечаний (EOL/пробелы).

## Процесс (трение)

- **База/дрейф (PI-044-класс, низкое):** объявлена `master@e0b1baf`, но `master` уже сдвинулся до `5d9c621` (merge ретро Wave 10–12, `686c8e7`). Ветка создана от объявленной базы; расхождение — только docs ретро, конфликтов с scope нет; PI-042…PI-046 прочитаны из `master`.
- **Дефект данных backlog (низкое):** у BL-3 стоял статус `in_spec (FS-028)` и «Связи» от BL-2 — ошибка копирования при добавлении; исправлено в этой ветке.
- **PI-040:** `FS-029` — следующий свободный ID (FS-012…FS-026 в незамерженных ветках, FS-027/FS-028 в master); коллизий нет.
- **PI-043/PI-045/PI-046:** отмечены как ограничения для декомпозиции/приёмки; на этой docs-ветке handoff — процессный артефакт (PI-045: исключать из docs-only diff при проверке).

## Статус

- **ready_for_decomposition**; открытых вопросов и блокеров нет.
