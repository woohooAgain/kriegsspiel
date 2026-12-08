# Handoff — architect → verifier: FS-028/FS-029 decomposition (r1)

- **Роль:** `architect`
- **Target:** декомпозиция `FS-028` (продвинутый ИИ-соперник) и `FS-029` (читаемость штабной карты)
- **База:** `master@e223621` (`git rev-parse e223621` = `e223621`)
- **Ветка:** `arch/fs028-029-decomp-r1`
- **Worktree:** `/tmp/opencode/ks-arch-fs028-029-decomp-r1`
- **Правка:** только `docs/projectDocs/todo.md` (`plan_revision: r14`); этот handoff — процессный артефакт.
- **Статус:** `decomposition_done`, готово к gate; ветки волн не созданы, код не менялся.

## Что добавлено

- `FS-028`: Wave 13–14, `T-79`–`T-83`; модель знания/доктрины, изоляция знания по сторонам, production-wiring, UI-фильтрация enemy-донесений, C4/C6/TTY-приёмка.
- `FS-029`: Wave 15–16, `T-84`–`T-86`; контракт глифов/легенды и геометрия 10×10, семантика знания/деталь/цвет, TTY M1–M9/`_30`/`_partial`/compact.
- Launch-планы YAML и общий Pre-gate self-check (PI-036) — в `todo.md` (разделы `Launch-план FS-028`, `Launch-план FS-029`, `FS-028/FS-029 — Pre-gate self-check`).

## Ключевые решения

- FS-028 не вводит enemy-HQ/отдельный пул: единый `hqZone`/пул `K` (аудит B1, Q1–Q3); enemy-знание строится из Red-донесений, `state.Knowledge` остаётся знанием игрока (C5).
- TD-кандидат FS-028 («общий `DeliveredReports`/`PlayerKnowledge` без фильтра стороны») закрывается owning `T-80`/`T-81`/`T-82`/`T-83`; отдельный `TD-*` не создаётся.
- FS-029 — только представление; знание/симуляция/контент/persistence не меняются; `fs027_staff_map_10x10.json` фактически tracked в `e0b1baf`/`e223621` и используется read-only.
- FS-029 M3 трактуется как проверка **глифов** сетки/легенды (и координатной разметки), а не русского текста легенды: иначе literal M3 конфликтует с §3 («легенда на русском», кириллица/пунктуация EAW `A`). Трактовка зафиксирована в `todo.md`; при несогласии `verifier` — `gate_failed` с эскалацией `analyst`.
- PI-036…PI-040, PI-042…PI-046 внедрены в план; PI-041 (EOL) — инфраструктурный риск, не меняется этим планом.

## Проверки/ограничения

- `docs-only` diff; `git diff --check` — без замечаний.
- `dotnet build/test` не запускались: код/контракты/контент не менялись; это ограничение, не успех.
- `Content/scenarios/fs027_staff_map_10x10.json` не коммитился/не удалялся; в план не входит ownership.
- Gate refs: `FS-028` — `#wave-13...`/`#wave-14...`; `FS-029` — `#wave-15...`/`#wave-16...` в `todo.md`.

## Next

- `verifier`: gate FS-028/FS-029 по `todo.md` (PI-036 block, C1–C6, M1–M9); при `gate_passed` — команда `architect` на создание `wave/13-...`, затем последовательно 14–16.
