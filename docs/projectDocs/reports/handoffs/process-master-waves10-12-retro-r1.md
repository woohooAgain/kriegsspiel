# Process retro — Waves 10–12 (FS-027 «Штабная карта»), round 1

- **Роль:** `process-master`
- **Target:** ретро процесса по Wave 10–12 (FS-027, `T-74`–`T-78`) после `wave_passed`
- **База:** `master@577197f` (`verifier/wave12-mainline-merge-r2@577197f`; wave-10 `a9f58e3`, wave-11 `5bccbd7`, wave-12 `577197f`)
- **Worktree / ветка:** `/tmp/opencode/ks-process-waves10-12-retro-r1`, `process-master/waves10-12-retro-r1`
- **Статус:** `retro_done` + `actions_proposed`
- **Не менялось:** `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, продуктовый код/тесты, primary. Правка `todo.md` — только `architect`.
- **Skills/checklists:** не редактировались (adoption `PI-036`…`PI-040` — `architect`/`verifier`, см. `process-contract` §1); ниже — готовые к копированию вставки. Правки `AGENTS.md`/`rules.md` не предлагаются.

## 1. Итог ретро (факты)

**Что сработало:**
- Per-task ownership/merge: `T-74`/`T-75` (Wave 10) и `T-76`/`T-77` (Wave 11) merged `--no-ff` по одной; batch нет; атрибуция §8 чистая (`implementer`/`docs-maintainer`/`verifier`); кросс-веточных коммитов нет.
- Gate r2 закоммичен (`verifier/fs027-gate-r2@31f5ce2`, `gate_passed`); gate r1 (`@dd6a3dd`, `gate_failed` B1–B5) — file-first, читается по ref.
- `verifier` держал PI-024: hidden truth (Red/сила) не раскрыт ни в одной волне (grid/detail B4 — `нет данных`; `3-й батальон`/сила — 0 совпадений).
- Seam (PI-023): `T-74→T-75` (layout→grid/unplaced), `T-75→T-76` (panel), `T-75→T-77` (viewport/compact) подтверждены production-путём через TTY.
- ID-резервирование (PI-040): `T-74`–`T-78` свободны, коллизий нет, draft-ID чужих волн в путях нет.
- Ref-driven (PI-019): task/scenario/handoff и gate читались по `branch@commit`; discovery чужих веток не зафиксировано.
- `AGENTS.md`/`rules.md` не менялись; `todo.md` правил только `architect`.

**Что не сработало / циклы:**
- **Gate r1 `gate_failed` B1–B5** — все формальные/проверяемости, не продуктовые: B1 TD cross-check (`PI-039`: `TD-006` отсутствовал, `TD-001/003/006/008/009` устарели), B2 hidden-truth detail B4 не воспроизводился фикстурой (`PI-024`/`PI-037`), B3 partial-layout/`Не размещено` не machine-checkable (`PI-037`), B4 заголовок/self-check r12 (`PI-036`), B5 `zoneId` vs координата (`PI-028`/`PI-038`). План-фикс r2 + повторный gate.
- **PI-036…PI-040 не внедрены после ретро Wave 8.** Это ключевой цикл: меры предложены, adoption назначен `architect`/`verifier`, но к FS-027 gate r1 не применены — дефекты повторились. Новый `PI-046` (adoption-tracking).
- **Грязный primary на каждом wave-merge.** Wave 10 — `crossing_01`/`MapRenderer`/`ContentLoader`/`Scenario`/`todo`; Wave 11 — `JournalRenderer`/`MapRenderer`/`GameLoop`; Wave 12 — `instructions`/`structure`/`readme`. `.gitattributes` нет, `core.autocrlf` не задан; ff каждый раз выполнял пользователь. `PI-041` recurrence ×3, residual `PI-005`.
- **Потерянный task-отчёт `T-76`.** Report-коммит `verifier/T-76-r1@7b9741c` не попал в `wave/11` (merge `cea73a9` влил только код `254eaec`); восстановлен cherry-pick `3a9d832`. `PI-043`.
- **Сдвиг mainline во время wave-12.** `master` `fc78fe6 → 87b404a` (FS-028/BL-2 docs); merge `80c41ef` устарел, пересобран `c398f97` (parents `87b404a`+`146d905`). `PI-044`.
- **UI без unit-тестов.** `T-75`/`T-76`/`T-77` — Console-код, `Kriegsspiel.Core.Tests` ссылается только на `Core`, `Console.Tests` нет; acceptance на TTY. `PI-042`.
- **Handoff vs docs-only (T-78).** Решено pathspec-исключением `':!docs/projectDocs/reports/handoffs/**'` (прецедент `T-66`), правило не закреплено. `PI-045`.
- **Permission-поверхность.** `timeout` вне allow-набора (`T-77`); бинарные `.stdin` создавали `script -qec "printf ..."` (`write` не передаёт управляющие байты). `PI-021` recurrence.

## 2. `PI-*` — новые записи и изменения (полные — в `process-improvement-log.md`)

**Новые (`proposed`):**
- `PI-042` — UI/Console-задачи без unit-тест-проекта: TTY-fixture как first-class evidence + явное обоснование «unit-тестов нет».
- `PI-043` — per-task report-коммит должен быть предком wave-tip до wave-merge (потеря `T-76`).
- `PI-044` — пересборка wave-merge на актуальном mainline при сдвиге `master`; фиксировать parents/ff-цель.
- `PI-045` — handoff как процессный артефакт: pathspec-исключение `handoffs/**` в docs-only acceptance.
- `PI-046` — adoption-tracking `PI-*`: не оставлять `proposed` >1 волны без owner/срока; gate проверяет статус открытых мер.

**Обновлены наблюдениями (статусы сохранены):**
- `PI-036` (self-check), `PI-037` (broad-критерий), `PI-038` (ownership/непротиворечивость), `PI-039` (TD cross-check) — recurrence на FS-027 gate r1; `PI-040` — положительно (ID без коллизий).
- `PI-041` (EOL/primary) — recurrence ×3; `PI-001` (база) — recurrence нет; `PI-005`/`PI-019`/`PI-021`/`PI-024`/`PI-028`/`PI-033`/`PI-035` — наблюдения обновлены.
- `PI-016`/`PI-021`/`PI-022`/`PI-029`/`PI-031`/`PI-032`/`PI-034` — явная отсрочка/не задействованы (диспозиция в логе).

## 3. Предложения по скиллам/чек-листам (без правок `AGENTS.md`/`rules.md`/`todo.md`)

Ниже — готовые вставки; adoption остаётся за `architect` (`task-decomposition`/`template`/`report-writing`) и `verifier` (`gate-checklist`), т.к. это их зона по `process-contract` §1. `process-master` правки не вносил.

### 3.1 `task-decomposition` — pre-gate self-check (PI-036)
Вставить после `## Правила` (перед `## Формат карточки`):

```md
## Pre-gate self-check (PI-036)

`architect` заполняет блок до передачи плана на gate и фиксирует результат в `todo.md`/handoff. `verifier` проверяет наличие и полноту, а не формулирует требования впервые.
- [ ] База: `base:` записи волны == целевая база (`git rev-parse <base>`); новые файлы базы, затрагивающие сценарий/ownership, перечислены.
- [ ] PI-024: в сценарии волны есть критерий «известное нарушение `rules.md` на production-пути — `failed`/`blocked` + эскалация/owning `T-*`, не `passed`».
- [ ] Pathspec (PI-025): для каждого «нет новых типов/проектов» — `git diff <base>...<head> -- '*.cs'`/`'*.slnx'`/`'*.csproj'` + ожидаемый результат.
- [ ] Diff-base: для docs-only/узких карточек — явная база diff (точка ветвления), не весь волновой diff.
- [ ] Ownership: каждый пункт «Что сделать» и negative-list токен → `Владеет файлами` (включая существующие/транзитивные) либо зависимость.
- [ ] Критерий покрытия (PI-037): каждая broad-строка → полный negative-list/exact-set либо allowed-residual с owner.
- [ ] TD (PI-039): open `TD-*`, касающиеся scope/production-пути, имеют owning `T-*` или «вне scope» с причиной.
- [ ] ID (PI-040): `ID` = max(mainline ∪ открытые plan-refs) + 1; резервирование записано; нет draft-ID.
```

### 3.2 `task-decomposition` — bullets в `## Правила`
- **Критерий покрытия (PI-037):** broad-формулировка обязана иметь полный machine-checkable negative-list/exact key-set/enum-set либо allowed-residual с owning `T-*`/`TD-*`; «Заметки» не закрывают acceptance-остаток.
- **Cleanup/removal ownership (PI-038):** перечислить транзитивные call-sites/compile-fixup либо явно разрешить compile-fixup; запреты «не трогать Y» не должны противоречить «сделать X».
- **ID (PI-040):** `next ID = max(mainline ∪ все открытые plan-refs) + 1`; резервирование в план; grep на draft-ID в путях логов.
- **UI/Console (PI-042):** для задач без unit-тест-проекта явно фиксировать «unit-тестов нет: Console вне `Core.Tests`, новые проекты запрещены» и требовать `.stdin`-fixture + TTY + детерминизм.
- **Docs-only (PI-045):** acceptance-diff исключает `docs/projectDocs/reports/handoffs/**` (процессный артефакт), pathspec указать в карточке.

### 3.3 `gate-checklist` — пункты
- п.1: добавить «Pre-gate self-check (PI-036): в плане есть заполненный блок; отсутствие/неполнота — `gate_failed`».
- п.2: добавить «Покрытие критерия (PI-037): broad-строка разложена в negative-list/exact-set либо allowed-residual с owner; остаток без owner — `gate_failed`».
- п.4: «Полнота ownership (PI-038): файлы, требуемые пунктами «Что сделать»/acceptance (включая транзитивные call-sites/compile-fixup), в ownership/«не трогать»; нет противоречий».
- п.5: «ID свободны по всем открытым plan-refs, переданным orchestrator'ом; резервирование записано (PI-040)».
- новый п.10: «TD cross-check (PI-039): open `TD-*`, касающиеся scope/production-пути, имеют owning `T-*` до gate или «вне scope» с причиной».
- новый п.11: «Adoption `PI-*` (PI-046): меры, назначенные на предыдущую волну, имеют `applied`/`verified` либо явную отсрочку с причиной».

### 3.4 `report-writing` — bullets
- «Заметки не закрывают acceptance-остаток (PI-037)»: раздел «Заметки / tech-debt» — только вне-scope; остаток критерия → owning `T-*`/`TD-*` или эскалация; иначе `blocked`/`failed`.
- «Per-task report в wave-tip (PI-043)»: task-отчёт — предок wave-tip до wave-merge; проверка `git merge-base --is-ancestor`/`ls-tree`.
- «Post-ff evidence (PI-035/PI-044)»: после ff — build/test на `master` + фиксация parents/ff-цели; при сдвиге mainline — rebuild merge.

### 3.5 `taskDecompositionTemplate.md`
- §2.7: сослаться на self-check (PI-036); §3: строки «Pre-gate self-check: заполнен (ref)».
- §2.1: cleanup/removal — транзитивные call-sites/compile-fixup (PI-038).
- §3 «Требования к полям»: `ID` свободен по открытым plan-refs (PI-040).

## 4. Вклад в `## Ретро процесса` wave-10/11/12-report

Секции добавлены в этой ветке (`docs/projectDocs/reports/wave-{10,11,12}-report.md`) — вклад `process-master`; канонический merge/правку выполняет `verifier`. Содержание: gate r1 B1–B5 и цикл `PI-036…PI-040` (wave-10); потеря `T-76` и UI-без-unit-тестов (wave-11); сдвиг mainline и handoff/docs-only (wave-12); общий фон — грязный primary/`PI-041`.

## 5. Пробелы данных (без догадок)

- Точная причина EOL-шума в primary (редактор/harness) не установлена; факт — 80/81 файлов EOL-only в Wave 8 и грязный primary в Wave 10–12; реальная правка `test_01.json` (`endMinute 600`) не переделывалась.
- Permission-лог/`opencode debug agent` за Wave 10–12 отсутствует; `timeout`/`write`-трение — из handoff'ов (`T-77`).
- Кто/какой командой выполнял ff `master` в Wave 10/11/12 — по артефактам не определяется; факт: ff-цели `b2fbfdb`/`5ef6cce`/`c398f97`, `master` = `577197f`.
- `task-T-76` потеря: точный момент/причина (коммит отчёта после merge) — по `wave-11-report`; сам report-коммит `7b9741c` недоступен в дереве, прочитан по ref.
- Сценарий `Content/scenarios/fs027_staff_map_10x10.json` создан untracked по запросу пользователя (вне задач) и не коммитился — вне процесса, продуктовый артефакт; не оценивался.
- `structure.md` описывает волны 0–11 (`T-01…T-77`) — минорное расхождение после Wave 12 (кандидат на уборку `architect`/`docs-maintainer`), не блокер.

## 6. Self-note (командная гигиена этого запуска)

- В этом запуске для инспекции артефактов дополнительно использовался shell-reading (`grep`/`sed`/`ls`) и `cd` — это класс `PI-018`/`PI-021` (нужно `read`/`grep`/`glob` + `workdir`, shell — только `git`/`dotnet`). На артефакты не повлияло; фиксируется как факт для честности ретро, не как норма.

## 7. Next

- `orchestrator`/`verifier`: влить ветку `process-master/waves10-12-retro-r1` (лог + retro-секции отчётов); gate-артефакты FS-027 (`verifier/fs027-gate-r1/r2`) влить в дерево (`PI-033`).
- `architect`: принять `PI-036`…`PI-040`, `PI-042`…`PI-046` в `task-decomposition`/`template`/`report-writing`; синхронизировать stale `TD-*` (`PI-015`/`PI-039`).
- `verifier`: принять `gate-checklist`-пункты; проверить adoption-статусы `PI-*` на следующем gate (`PI-046`).
- `orchestrator`/пользователь: решения `D1` (`PI-021` A/B) и `D2` (`PI-041` EOL/`.gitattributes`).
