# Process retro — Wave 8 (cleanup/docs), round 1

- **Роль:** `process-master`
- **Target:** Wave 8 (cleanup/docs) — ретро процесса после `wave_passed` r2
- **База:** `master@422f342` (содержит merge `c96474e`; wave `fa6cd7e`)
- **Worktree / ветка:** `/tmp/opencode/ks-process-wave8-retro-r1`, `process-master/wave8-retro-r1`
- **Статус:** `retro_done` + `actions_proposed`
- **Не менялось:** `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, продуктовый код/тесты. Правка `todo.md` — только `architect`.

## 1. Итог ретро (факты)

**Что сработало:**
- Per-task ownership/merge дисциплина: 4 задачи merged `--no-ff` по одной, batch нет; атрибуция §8 чистая (`architect`/`implementer`/`docs-maintainer`/`verifier`), кросс-веточных коммитов нет (`c613f50..422f342`).
- `verifier` поймал W8-1 (broad-критерий) и TD-001 на wave-проверке, не пропустил в `wave_passed`; `rules-auditor` дал авторитетный вердикт `needs_change`; `T-73` закрыл TD-001 за один раунд.
- Gate r1/r2 закоммичены (`verifier/wave8-gate-r1@b67044d`, `verifier/wave8-gate-r2@c3052c8`) — это первое фактическое применение меры `PI-033` (file-first gate).
- Ref-driven дисциплина: gate/task/handoff читались по `branch@commit`; discovery чужих веток не зафиксировано.
- `AGENTS.md`/`rules.md` не менялись; `T-66` docs-only diff принят через pathspec-исключение `handoffs/**`.

**Что не сработало / циклы:**
- **Gate r1 — 5 формальных блокеров (B1–B5):** base, PI-024-критерий, pathspec в `T-65`, ownership конфигурации, база diff `T-66`. Все ловятся чек-листом, но не были пойманы при декомпозиции → план-фикс r8 (`06e8603`) и повторный gate. `PI-001` переведён в `regressed`.
- **W8-1 — broad-критерий vs замкнутый токен-список:** `T-65` закрыл остаток (`fact key`/противоречия, residual `ReportKind`/`GameEvent`, extended config) в «Заметках» без owning `T-*`; wave r1 `wave_failed`; корректирующая `T-72` (38 файлов) + wave r2. Это цикл `PI-024` (Wave 5 → Wave 8) → `regressed`; усиление — `PI-037`.
- **Ownership cleanup-задач (2×):** `T-65` не владел `Content/friction.json`/`reports.json` (gate B4); `T-72` вынужденно тронул 3 файла вне ownership, а карточка внутренне противоречила («удалить `VictoryThreshold`» vs «не трогать прочие тестовые классы») → `changes_requested` только по ownership → план r11 → r2. Повтор `PI-028`/`PI-034`; усиление — `PI-038`.
- **TD-001 всплыл только на wave-проверке:** известен с Wave 6 (`tech-debt.md`), но не был cross-check'нут против критерия приёмки при декомпозиции; эскалация `rules-auditor` → план r10 → `T-73` после `T-72` → ещё один цикл. Усиление — `PI-039`.
- **ID-коллизии:** `T-68`–`T-71` заняты в незамерженной Wave 9 (FS-012), `T-67` — в других ветках; взяты `T-72`/`T-73`, в карточке `T-72` остался путь `w8-t68-test_01.log` (`todo.md:946`). Усиление — `PI-040`.
- **Merge/primary:** primary `master@c613f50` был грязный (`structure.md`/`todo.md` и др.), `verifier` не мог `ff-only` по §5.1; ff выполнил пользователь. После ff `git status` — 81 файл; `git diff --ignore-space-at-eol` оставляет только `Content/scenarios/test_01.json` (3 реальные строки), т.е. 80 файлов — чистый EOL-шум; `.gitattributes` нет, `core.autocrlf` не задан. Усиление — `PI-041`; residual `PI-005`.
- **Первый запуск `architect` отменён** из-за bash-команд в `ask` (`mkdir`/`ls` вне `git *`/`dotnet *`); повторный запуск — по явному контракту. Recurrence `PI-021`; применена промежуточная мера (см. §4).

## 2. Предлагаемая дельта для `## Ретро процесса` в `docs/projectDocs/reports/wave-8-report.md`

Канонический wave-report коммитит `verifier`; ниже — готовый блок для вставки/замены раздела (refs на `PI-*`).

```md
## Ретро процесса (process-master, wave8-retro-r1)

- **Цикл 1 (broad-критерий vs токен-список):** wave r1 `wave_failed` W8-1 — `T-65` закрыл остаток excluded-механик «Заметками» без owning `T-*`, а machine-grep покрывал только замкнутый список; корректирующая `T-72` (38 файлов) + wave r2. `PI-024` regressed (Wave 5 → Wave 8); мера — `PI-037` (критерий волны = полный negative-list/exact-set, «Заметки» не закрывают acceptance-остаток).
- **Gate r1 B1–B5 (формальные):** base/PI-024/pathspec/ownership/diff-base пойманы только на gate → план-фикс r8 (`06e8603`) и повторный gate; `PI-001` regressed. Мера — `PI-036` (pre-gate self-check декомпозиции).
- **Ownership cleanup (2×):** `T-65` — config-файлы вне ownership (B4); `T-72` — 3 вынужденных compile-fixup файла и противоречие карточки → план r11 → r2. Повтор `PI-028`/`PI-034`; мера — `PI-038`.
- **TD-001:** открыт с Wave 6, всплыл только на wave r1 → `rules-auditor` → план r10 → `T-73` после `T-72` → wave r2. Мера — `PI-039` (cross-check open TD против критерия волны до gate).
- **ID-коллизии:** `T-68`–`T-71` в незамерженной Wave 9, `T-67` в других ветках → `T-72`/`T-73`; остался `w8-t68-…` в карточке `T-72`. Мера — `PI-040`.
- **Merge/primary:** грязный primary (80/81 файлов — EOL-only, 1 файл с реальными правками) заблокировал ff; ff выполнил пользователь; post-ff evidence в отчёте нет. Мера — `PI-041` (EOL-политика), residual `PI-005` (кастодия wave-worktree).
- **Положительное:** gate-артефакты r1/r2 закоммичены (`PI-033` applied); ref-driven и атрибуция §8 выдержаны; `AGENTS.md`/`rules.md` не тронуты; `T-73` закрыл TD-001 за один раунд.
```

## 3. `PI-*` — новые записи и смена статусов

**Новые (proposed, adoption — `architect`/`verifier`, кроме PI-041):**
- `PI-036` — pre-gate self-check декомпозиции по формальным пунктам gate.
- `PI-037` — broad-критерий волны → полный machine-checkable negative-list/exact-set; «Заметки» не закрывают остаток.
- `PI-038` — cleanup ownership: транзитивные compile-fixup/call-site + непротиворечивость карточки.
- `PI-039` — cross-check открытых `TD-*` против критерия приёмки волны до gate.
- `PI-040` — ID-резервирование при параллельных незамерженных волнах.
- `PI-041` — EOL-нормализация/гигиена primary (решение пользователя/orchestrator; repo-wide).

**Смена статусов/наблюдений:**
- `PI-001` → `regressed` (Wave 8 B1 — у волны 8 не было `base`).
- `PI-024` → `regressed` (cycle Wave 5 → Wave 8; «Заметки» вместо owning `T-*`).
- `PI-033` → `applied` (gate r1/r2 закоммичены; durability — влить в ветку волны).
- `PI-035` → `applied` (merge-секция корректна; post-ff evidence отсутствует).
- `PI-005`, `PI-019`, `PI-021`, `PI-028`, `PI-031`, `PI-034` — обновлены Wave 8-наблюдениями (residual/recurrence; без нового номера).
- `PI-013`, `PI-015`, `PI-022`, `PI-025`, `PI-027`, `PI-030`, `PI-032` — подтверждены/уточнены по Wave 8; `PI-016`/`PI-029` — отсрочка сохраняется.

Полные записи — `docs/projectDocs/process-improvement-log.md`.

## 4. Предложения по скиллам/чек-листам (без правок `AGENTS.md`/`rules.md`/`todo.md`)

1. **`task-decomposition` + `taskDecompositionTemplate.md`** (`architect`):
   - обязательный **pre-gate self-check** блок (base/PI-024/pathspec/diff-base/ownership/ID) — `PI-036`;
   - для каждой broad-строки критерия — **полный negative-list/exact key-set** либо allowed-residual с owner — `PI-037`;
   - cleanup-карточки: перечислить транзитивные call-sites/compile-fixup или явно разрешить compile-fixup; запретить противоречия — `PI-038`;
   - cross-check open `TD-*` против scope/критерия волны — `PI-039`;
   - проверка свободных ID по всем открытым plan-refs — `PI-040`.
2. **`gate-checklist`** (`verifier`):
   - п.4 ownership: проверять файлы, требуемые пунктами «Что сделать»/acceptance, а не только новые файлы базы — `PI-038`;
   - gate-артефакт не только коммитить, но и вливать в ветку волны (или коммитить в ней) до `wave_passed`, чтобы он пережил merge и был виден из `master` — `PI-033`;
   - ссылка на `opencode debug agent`/permission-профиль (когда применимо) — `PI-020`.
3. **`report-writing`** (`architect`/все роли):
   - «Заметки/tech-debt» не могут содержать acceptance-scope остаток без owning `T-*`/`TD-*` или эскалации — `PI-037`.
4. **`tech-debt-intake`/cleanup** (`architect`):
   - cleanup-задача обновляет/закрывает `TD-*`, ссылающиеся на удалённый код (`TD-007`/`TD-008` после `T-65` — stale; зафиксировано `T-66`) — residual `PI-015`.
5. **EOL** (`пользователь`/`orchestrator`): `.gitattributes` + `core.autocrlf=false`; ренормализация — отдельным явным запросом, без переписывания истории — `PI-041`.

## 5. Применено в этом запуске

- `.opencode/skills/process-contract/SKILL.md` §6 (PI-018/PI-021): запрет ручного `mkdir` (worktree — `git worktree add`), листинг — `list`/`glob`, не `ls`. Снижает permission-поверхность и предотвращает отмену запуска из-за `ask`. Формат Status Envelope и правила §5.1/§8 не менялись.

## 6. Пробелы данных (без догадок)

- Отмена первого запуска `architect` из-за `mkdir`/`ls`: ref в закоммиченных артефактах отсутствует (факт передан orchestrator'ом; permission-лога нет) — `PI-020`/`PI-021`.
- Точный состав/ID незамерженной Wave 9 (FS-012): прямого plan-ref в переданных артефактах нет; факт занятости `T-68`–`T-71` — от orchestrator'а; в `git worktree list` есть ветки `verifier/wave9-*` (`194d247`, `9d69674`) — `PI-040`.
- Gate r1/r2 и `rules-auditor-TD-001-r1.md` отсутствуют в `master@422f342` (`git ls-tree` пуст); прочитаны по `branch@commit` — `PI-033`/`PI-019`.
- Кто именно и какой командой выполнил ff `master` — по артефактам не определяется; факт: `master = 422f342`, ff-цель `c96474e`.
- 80/81 «изменённых» файлов primary — EOL-only (проверено `git diff --ignore-space-at-eol`); 1 файл (`test_01.json`) содержит реальные незакоммиченные правки — не переделывались.

## 7. Next

- `verifier`: вставить §2 в `wave-8-report.md` (или учесть как delta) и решить, вливать ли gate-артефакты в ветку волны (`PI-033`).
- `architect`: принять/отклонить `PI-036`–`PI-040` в `task-decomposition`/`gate-checklist` (правки — зона `architect`); синхронизировать stale `TD-007`/`TD-008`.
- `orchestrator`/пользователь: решение по `PI-041` (EOL-политика) и `PI-021` (A/B shell allowlist).
- Продуктовые остатки — вне scope ретро; новых `TD-*` этот запуск не заводил.
