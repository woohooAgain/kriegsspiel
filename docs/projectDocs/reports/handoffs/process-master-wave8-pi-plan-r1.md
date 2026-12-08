# PI implementation plan — Wave 8 retro (PI-036…PI-041, PI-021, PI-041/EOL)

- **Роль:** `process-master`
- **Target:** план внедрения процессных мер после Wave 8 (`PI-036`…`PI-041`, решение `PI-021`, EOL-политика `PI-041`)
- **База:** `master@5a6f455` (retro-коммит уже влит: `process-improvement-log.md`, retro-handoff, `process-contract` §6)
- **Worktree / ветка:** `/tmp/opencode/ks-process-wave8-pi-plan-r1`, `process-master/wave8-pi-plan-r1`
- **Статус:** `plan_ready`; часть work items заблокирована решениями `D1`/`D2` (см. §6)
- **Границы:** только процессные docs/skills; продуктовый код, `AGENTS.md`, `docs/gameDocs/rules.md`, `todo.md` не меняются. Правки `todo.md` — только `architect`.
- **Важно:** в этом запуске **не** правились общие скиллы `task-decomposition`/`gate-checklist`/`report-writing` (зона `architect`/`verifier`, adoption по `process-contract` §1). Ниже — готовые к копированию вставки с точностью до раздела. `process-contract` §6 уже обновлён в `5a6f455` (PI-021 interim: запрет `mkdir`/`ls`).

## 0. Принципы и обозначения

- **P0** — можно делать сейчас, решений не требует; **P1** — после решения (`D1`/`D2`); **P2** — follow-up после P0/P1.
- Один work item = один owner = одна ветка запуска (`process-contract` §5.1) + атрибуция §8. Merge — `verifier`, per-item/по договорённости, без batch.
- Не дублировать gate-чеклист в `task-decomposition`: self-check ссылается на пункты gate, единственный источник деталей — `gate-checklist`. Это анти-сложность.
- Новые правила действуют для новых волн/планов; старые артефакты не переписываются.
- Проверка доковых правок: read-through + `git diff --check` + сверка якорей/заголовков; `dotnet build/test` не требуется (код не меняется).

## 1. Сводная таблица work items

| WI | PI | Действие | Файл / раздел | Owner | Deps | Prio |
|---|---|---|---|---|---|---|
| WI-00 | PI-033/PI-035 (follow-up) | Вставить retro-delta в wave-report §«Ретро процесса» (из `process-master-wave8-retro-r1.md` §2); gate-артефакты Wave 8 не влиты — решить отдельно | `docs/projectDocs/reports/wave-8-report.md` §«Ретро процесса» | `verifier` | — | P0 |
| WI-01 | PI-036 | Добавить обязательный `## Pre-gate self-check (PI-036)` (8 пунктов) | `.opencode/skills/task-decomposition/SKILL.md` — между `## Правила` и `## Формат карточки` (≈ строка 31) | `architect` | — | P0 |
| WI-02 | PI-036 | Добавить `### 2.7 Pre-gate self-check (PI-036)` в шаблон + строку в выходной документ | `docs/projectDocs/templates/taskDecompositionTemplate.md` — после §2.6 (≈ строка 51) | `architect` | WI-01 | P0 |
| WI-03 | PI-037, PI-038, PI-039, PI-040 | Добавить 4 правила в `## Правила` и расширить `## Вход` (TD) | `.opencode/skills/task-decomposition/SKILL.md` | `architect` | — | P0 |
| WI-04 | PI-036, PI-037 | П.1 — проверка наличия/полноты self-check; п.2 — проверка покрытия критерия (negative-list/exact-set/allowed-residual) | `.opencode/skills/gate-checklist/SKILL.md` п.1–2 | `verifier` | WI-01/WI-03 (сверка формулировок) | P0 |
| WI-05 | PI-038 | Переписать п.4 «Полнота ownership»: existing + транзитивные call-sites/compile-fixup + непротиворечивость карточки | `.opencode/skills/gate-checklist/SKILL.md` п.4 | `verifier` | WI-03 | P0 |
| WI-06 | PI-039, PI-040 | Новый п.10 «TD cross-check»; в п.5 — проверка свободных ID/резервирования | `.opencode/skills/gate-checklist/SKILL.md` п.5, новый п.10 | `verifier` | WI-03 | P0 |
| WI-07 | PI-037 | Правило «Заметки/tech-debt не закрывают acceptance-остаток» + пометка в шаблоне task-report | `.opencode/skills/report-writing/SKILL.md` §«Evidence, seam и вердикт» и шаблон task-report §«Заметки / tech-debt» | `architect` (adoption), review `verifier` | — | P0 |
| WI-08 | PI-021 | После `D1` зафиксировать политику A/B; обновить §6 и permission-блоки ролей | `process-contract` §6 + `.opencode/agent/*` + `gate-checklist` п.8 | `process-master` (после решения `D1` — пользователь/orchestrator) | D1 | P1 |
| WI-09 | PI-041 | После `D2` добавить `.gitattributes`, зафиксировать `core.autocrlf=false`, отдельная ренормализация | `.gitattributes` (новый), `docs/projectDocs/instructions.md` (строка окружения), отдельный renorm-коммит | пользователь/orchestrator (решение), `architect` (ветка/renorm) | D2 | P1 |
| WI-10 | PI-033, PI-035 | Влить gate-артефакты Wave 8 в ветку волны/указать в отчёте; добавить post-ff evidence | gate-handoffs, `wave-8-report.md` §Merge/Итоги | `verifier` | — | P2 |
| WI-11 | PI-013/PI-015 residual | Синхронизировать `TD-007`/`TD-008` после `T-65`; правило cleanup-задач для `TD-*` | `docs/projectDocs/tech-debt.md`, `tech-debt-intake` | `architect` | — | P2 |
| WI-12 | PI-036…PI-041 | После следующей волны проверить эффект, обновить статусы (`applied`/`verified`/`regressed`), закрыть цикл `PI-001`/`PI-024` | `docs/projectDocs/process-improvement-log.md` | `process-master` | WI-01…WI-09 | P2 |

## 2. Детально по PI (точные файлы/разделы/вставки)

### PI-036 — pre-gate self-check декомпозиции

**Цель:** формальные gate-блокеры (base, PI-024, pathspec, diff-base, ownership) ловятся автором плана до gate, а не `verifier` впервые. Wave 8: 5/5 блокеров r1 — формальные, потребовался план-фикс r8 и повторный gate.

**WI-01 — `task-decomposition/SKILL.md`.** Вставить новый раздел после `## Правила` (перед `## Формат карточки`):

```md
## Pre-gate self-check (PI-036)

`architect` заполняет этот блок до передачи плана на gate и фиксирует результат в `todo.md`/handoff (refs на base/сценарий/карточки). `verifier` проверяет наличие и полноту блока, а не формулирует требования впервые.

- [ ] **База:** `base:` записи волны == целевая база (`git rev-parse <base>`); новые файлы базы, затрагивающие сценарий/ownership, перечислены.
- [ ] **Критерий вердикта (PI-024):** в сценарии волны есть пункт «известное нарушение `rules.md` на production-пути — `failed`/`blocked` + эскалация/owning `T-*`, не `passed`».
- [ ] **Pathspec (PI-025):** для каждого «нет новых типов/проектов» указана команда `git diff <base>...<head> -- '*.cs'`/`'*.slnx'`/`'*.csproj'` и ожидаемый результат.
- [ ] **Diff-base:** для docs-only/узких карточек указана явная база diff (`<wave-base>...<branch>` или точка ветвления), а не «весь волновой diff».
- [ ] **Ownership:** каждый пункт «Что сделать» и каждый negative-list токен отображается в `Владеет файлами` (включая существующие/транзитивные файлы) либо в объявленную зависимость.
- [ ] **Критерий покрытия (PI-037):** каждая broad-строка критерия волны разложена в полный negative-list/exact-set или allowed-residual с owner.
- [ ] **TD (PI-039):** open `TD-*`, касающиеся scope/production-пути, имеют owning `T-*` или явное «вне scope» с причиной; канон-неоднозначность эскалирована `rules-auditor` до gate.
- [ ] **ID (PI-040):** `ID` = max(mainline ∪ все открытые plan-refs) + 1; резервирование записано; в карточке нет посторонних draft-ID в путях/командах.
```

**WI-02 — `taskDecompositionTemplate.md`.** После §2.6 (перед `---`) добавить:

```md
### 2.7 Pre-gate self-check (PI-036)
Перед gate заполнить чек-лист `task-decomposition` §«Pre-gate self-check»: база, PI-024, pathspec, diff-base, ownership, покрытие критерия, TD, ID. Ссылку на заполненный блок — в шапку плана/выходной документ.
```

И в выходной документ (§3, после строки «(кратко, с учётом file-first, gate, ownership, launch-плана, ролей)») добавить:
`Pre-gate self-check: заполнен (ref/раздел).`

**WI-04 (часть) — `gate-checklist/SKILL.md`, п.1.** Добавить в конец п.1:

```md
   - **Pre-gate self-check (PI-036):** в плане есть заполненный self-check блок (`task-decomposition`), покрывающий базу/PI-024/pathspec/diff-base/ownership/критерий/TD/ID; отсутствие или неполнота — `gate_failed`.
```

**DoD:** раздел/чек-лист существует; gate r1 следующей волны проверяет его наличие; при отсутствии — `gate_failed` с ref на пункт.
**Сложность/риск:** низко/средне (один блок; без новых статусов). Главный риск — дублирование gate-чеклиста; поэтому self-check ссылается на `gate-checklist`, а не переписывает его.

### PI-037 — broad-критерий → machine-checkable negative-list; запрет «Заметки»

**Цель:** Wave 8 r1 `wave_failed` из-за broad-критерия против замкнутого token-списка; `T-65` закрыл остаток «Заметками». Мера должна исключить повтор.

**WI-03 (часть) — `task-decomposition/SKILL.md`, `## Правила`, блок «Сценарий проверок волны».** После bullet «Constraint-проверки (PI-025)» добавить:

```md
  - **Критерий покрытия (PI-037):** broad-формулировка («не осталось X вне v0.4») обязана иметь полный machine-checkable negative-list/exact key-set/enum-set либо явный allowed-residual список с owning `T-*`/`TD-*`; «Заметки» task-отчёта не закрывают acceptance-scope остаток.
```

**WI-04 (часть) — `gate-checklist/SKILL.md`, п.2.** После пункта PI-024 добавить:

```md
   - **Покрытие критерия (PI-037):** каждая broad-строка критерия волны разложена в полный machine-checkable negative-list/exact key-set/enum-set либо в allowed-residual с owning `T-*`/`TD-*`; остаток вне списка без owner — `gate_failed`.
```

**WI-07 — `report-writing/SKILL.md`.** В `## Evidence, seam и вердикт` после bullet PI-024 добавить:

```md
- **Заметки не закрывают acceptance-остаток (PI-037):** раздел «Заметки / tech-debt» не используется для остатка, влияющего на критерий волны/канон. Такой остаток обязан иметь owning `T-*`/`TD-*` с ref либо эскалацию `architect`; иначе вердикт — `blocked`/`failed`, не `verified`.
```

В шаблоне task-report строку `## Заметки / tech-debt` заменить на:

```md
## Заметки / tech-debt (только вне-scope; acceptance-остаток — owning T-*/эскалация, PI-037)
```

**DoD:** в следующей cleanup-волне каждая broad-строка критерия имеет machine-checkable покрытие либо allowed-residual с owner; нет `wave_failed` из-за непокрытого остатка; «Заметки» не используются как закрытие.
**Сложность/риск:** средне (требует перечисления на декомпозиции; окупается отсутствием wave-цикла). Риск — слишком широкий «allowed residual»; gate должен требовать owner и причину.

### PI-038 — cleanup ownership: транзитивные compile-fixup + непротиворечивость карточки

**Цель:** Wave 8: `T-65` не владел `Content/friction.json`/`reports.json` (gate B4); `T-72` вынужденно тронул 3 файла и содержал противоречие «удалить `VictoryThreshold`» vs «не трогать прочие тестовые классы».

**WI-03 (часть) — `task-decomposition/SKILL.md`, `## Правила`, bullet «File ownership строго».** Добавить после него:

```md
- **Cleanup/removal ownership (PI-038):** если задача удаляет/сужает публичные типы/члены, перечислить транзитивные call-sites/compile-fixup файлы либо явно разрешить «compile-fixup в перечисленных файлах»; формулировки «сделать X» и «не трогать Y» не должны противоречить друг другу.
```

**WI-02 (часть) — `taskDecompositionTemplate.md` §2.1.** Добавить после §2.1:

```md
Для cleanup/removal-задач: перечислить транзитивные call-sites/compile-fixup файлы или явно разрешить compile-fixup; проверить, что запреты не противоречат требованиям (PI-038).
```

**WI-05 — `gate-checklist/SKILL.md`, п.4.** Заменить формулировку п.4 на:

```md
4. **Полнота ownership (PI-038):** каждый файл, требуемый пунктами «Что сделать»/acceptance (включая существующие и транзитивные call-sites/compile-fixup), либо включён в `Владеет файлами`, либо явно «не трогать» с обоснованием; для cleanup/removal-карточек нет противоречий «сделать X» vs «не трогать Y».
```

**DoD:** нет `changes_requested` только по ownership в cleanup-волнах; нет вынужденных правок вне ownership; нет противоречий карточки.
**Сложность/риск:** низко/средне (grep/LSP find-references на декомпозиции).

### PI-039 — cross-check open `TD-*` до gate

**Цель:** `TD-001` был открыт с Wave 6, но всплыл только на wave-проверке; затем `rules-auditor` → план r10 → `T-73` → ещё цикл.

**WI-03 (часть) — `task-decomposition/SKILL.md`, `## Вход`, bullet «Техдолг».** Расширить:

```md
- **Техдолг:** `docs/projectDocs/tech-debt.md` — учесть `open`/`planned` или явно зафиксировать «не включать» с причиной. Для `TD-*`, затрагивающих production-путь/критерий приёмки волны, «не включать» допустимо только с owning `T-*` или каноническим вердиктом `rules-auditor` (PI-039).
```

**WI-06 (часть) — `gate-checklist/SKILL.md`.** Добавить новый п.10 после п.9:

```md
10. **TD cross-check (PI-039):** open `TD-*`, касающиеся scope/production-пути волны, имеют owning `T-*` до gate либо явное «вне scope» с причиной; канон-неоднозначность эскалирована `rules-auditor` до gate.
```

**DoD:** ни один `TD-*` не всплывает впервые на wave-проверке; канон-неоднозначность решена до gate.
**Сложность/риск:** низко (cross-check списка TD против сценария/ownership).

### PI-040 — резервирование ID при незамерженных волнах

**Цель:** Wave 8: `T-68`–`T-71` заняты в незамерженной Wave 9, `T-67` — в других ветках; взяты `T-72`/`T-73`, в карточке `T-72` остался `w8-t68-…`.

**WI-03 (часть) — `task-decomposition/SKILL.md`, `## Правила`.** Добавить новый bullet (рядом с «Трассировка»):

```md
- **ID (PI-040):** `next ID = max(mainline ∪ все открытые plan-refs, переданные orchestrator'ом) + 1`; резервирование фиксировать в плане; перед сдачей карточки — grep на посторонние draft-ID в командах/путях логов.
```

**WI-02 (часть) — `taskDecompositionTemplate.md` §3 «Требования к полям».** Заменить строку про `ID`:

```md
- `ID` стабилен, уникален и свободен по всем открытым plan-refs; резервирование записано (PI-040). `Покрывает` трассируем к `FS-*`/`§…`.
```

**WI-06 (часть) — `gate-checklist/SKILL.md`, п.5.** В конец п.5 добавить:

```md
   - ID задач свободны по всем открытым plan-refs, переданным orchestrator'ом; резервирование записано (PI-040).
```

**DoD:** нет ID-коллизий между параллельными волнами; в новых карточках нет draft-ID в путях/командах.
**Сложность/риск:** низко (одна сверка ID + grep). Данные: точный состав Wave 9 — по refs orchestrator'а (в Wave 8 прямого plan-ref не было — пробел).

### PI-021 — политика shell allowlist: варианты A/B

**Контекст:** первый запуск `architect` в Wave 8 отменён из-за `mkdir`/`ls` вне `git *`/`dotnet *`; повторный запуск — по явному контракту. `process-contract` §6 уже запрещает ручной `mkdir`/`ls` (interim, `5a6f455`).

**Вариант A — strict tool-only.**
- Конфиг: `"*": ask`; allow только `git *`, `dotnet *`, `script *`; read-only shell allowlist не добавляется.
- Плюсы: минимальная permission-поверхность; нет дублей `read`/`glob`/`list`; максимальный детерминизм; нельзя «случайно» расширить allow.
- Минусы: evidence-команды `sha256sum`/`cmp`/`diff`/`wc` (используются в PI-032/PI-035, Wave 7/8) потребуют approval или обхода; verifier медленнее; риск, что агент начнёт искать workaround.
- Где: `process-contract` §6 (политика), permission-блоки остаются как есть; `gate-checklist` п.8 — проверка `opencode debug agent`.

**Вариант B — narrow evidence allowlist.**
- Конфиг: `"*": ask`; allow `git *`, `dotnet *`, `script *` + `sha256sum *`, `cmp *`, `diff *`, `wc *`. Явно **не** добавлять `mkdir`, `ls`, `cat`, `head`, `tail`, `cd`, `find`, `xargs`, `bash -c`, `python -c`.
- Плюсы: детерминированный evidence (хеши/диффы/счётчики) без approvals; поверхность остаётся маленькой (4 команды); навигация — только инструменты (`read`/`glob`/`list`), без дублей.
- Минусы: 4 правила × 8 агентов; нужно удерживать allowlist минимальным; `diff`/`cmp` читают произвольные файлы (read-only, но поверхность чуть шире A).
- Где: `process-contract` §6 (политика + точный allowlist), `.opencode/agent/*` (permission-блоки), `gate-checklist` п.8 (ref `opencode debug agent` + smoke).

**Рекомендация:** **B-minimal** (4 evidence-команды), потому что A не покрывает воспроизводимый evidence для PI-032/PI-035 (`sha256sum`/`diff`), а B-wide (`ls`/`cat`/`grep`) не нужен — эти задачи закрывают `list`/`read`/`grep`-инструменты. Если пользователь выбирает A, добавить только `sha256sum`/`cmp`/`diff`/`wc` как явные exceptions — это фактически B-minimal.
**Решение:** `D1` — пользователь/orchestrator. После решения `process-master` делает один коммит в своей ветке; `verifier` проверяет `opencode debug agent` (PI-020) на свежем процессе.

### PI-041 — EOL-политика primary

**Факты Wave 8:** primary после ff на `422f342` показывает 81 изменённый файл; `git diff --ignore-space-at-eol` оставляет только `Content/scenarios/test_01.json` (3 реальные строки), т.е. 80 файлов — EOL-only. `.gitattributes` нет, `core.autocrlf` не задан. Это блокировало `merge --ff-only` (плюс реальные локальные правки), ff выполнил пользователь.

**Вариант A — единый LF в репозитории и worktree.**
- `.gitattributes`: `* text=auto eol=lf`.
- Плюсы: просто; одинаковый worktree на всех ОС; `git status` чист; нет платформенной вариативности.
- Минусы: Windows-редакторы должны уметь LF (современные умеют); тесты/скрипты не зависят от CRLF.

**Вариант B — явный LF по типам + бинарные исключения.**
- `.gitattributes`:
  ```gitattributes
  * text=auto eol=lf
  *.cs text eol=lf
  *.csproj text eol=lf
  *.slnx text eol=lf
  *.props text eol=lf
  *.json text eol=lf
  *.md text eol=lf
  *.yml text eol=lf
  *.yaml text eol=lf
  *.sh text eol=lf
  *.png binary
  *.jpg binary
  *.ico binary
  ```
- Плюсы: точный контроль; бинарные файлы не ломаются; одинаково на всех ОС; `core.autocrlf=false` фиксируется в инструкциях.
- Минусы: больше строк; нужно поддерживать при новых типах; ренормализация может дать большой коммит.

**Вариант C — `* text=auto` + `core.autocrlf=true` на Windows.**
- Плюсы: нативная CRLF в Windows-worktree.
- Минусы: worktree зависит от платформы; риск EOL-шума при смене настроек; хуже для детерминизма/скриптов; не рекомендуется.

**Вариант D — status quo + дисциплина.**
- Плюсы: нет изменений.
- Минусы: EOL-шум остаётся, primary снова «грязный», ff блокируется; не durable.

**Рекомендация:** **B** (явный `eol=lf` для текстовых типов + `-text` для бинарных; `core.autocrlf=false` в `instructions.md`). A допустим как упрощение, если не хочется многострочного файла. C не рекомендуется.
**Порядок:** `D2` — решение пользователя/orchestrator. Затем:
1. сохранить реальную локальную правку `Content/scenarios/test_01.json` (не терять);
2. добавить `.gitattributes` + строку про `core.autocrlf=false`;
3. отдельным явным запросом — ренормализация в чистом worktree (`git add --renormalize .`) **отдельным коммитом**, без переписывания истории; primary не трогать;
4. проверить в свежем worktree: `git status` чист, `git diff --ignore-space-at-eol` без EOL-строк.
**Сложность/риск:** средне/высоко (repo-wide; ренормализация шумная). Не смешивать с правками скиллов.

## 3. Порядок, зависимости, исполнители

**Phase 0 (P0, без решений):**
1. `architect`: WI-01/WI-02/WI-03/WI-07 (один branch, отдельные коммиты по файлам/темам).
2. `verifier`: WI-04/WI-05/WI-06 — после того как `architect` зафиксирует формулировки (читать по `branch@commit`, не discovery); либо параллельно с последующей сверкой. Рекомендуется последовательность architect → verifier, чтобы gate-пункты ссылались на реальные разделы.
3. `verifier`: WI-00 — независимо (retro-delta в wave-report).
4. Совместная сверка: `grep` по заголовкам/пунктам, отсутствие дублей; `git diff --check`.

**Phase 1 (P1, после решений):**
5. `D1` → WI-08 (`process-master`): process-contract §6 + permission-блоки; `verifier` проверяет `opencode debug agent` (PI-020).
6. `D2` → WI-09 (`architect` + пользователь): `.gitattributes`, инструкция, отдельная ренормализация; проверка в свежем worktree.

**Phase 2 (P2, follow-up):**
7. WI-10 (`verifier`): влить gate-артефакты Wave 8 в ветку волны/отчёт; post-ff evidence.
8. WI-11 (`architect`): `TD-007`/`TD-008` sync + правило cleanup-TD.
9. WI-12 (`process-master`): после следующей волны — эффект-чек и статусы.

**Зависимости-граф:**
`WI-01/02/03/07` → `WI-04/05/06` → `WI-12`.
`D1` → `WI-08` → `WI-12`.
`D2` → `WI-09` → `WI-12`.
`WI-10/11` — независимы (P2).

## 4. DoD и проверка эффекта (сводно)

- **PI-036:** следующий gate r1 не даёт `gate_failed` по base/PI-024/pathspec/diff-base/ownership; self-check блок присутствует.
- **PI-037:** нет `wave_failed` из-за непокрытого broad-критерия; «Заметки» не закрывают acceptance-остаток.
- **PI-038:** нет `changes_requested` только по ownership в cleanup-волнах; нет противоречий карточки.
- **PI-039:** ни один open `TD-*` не всплывает впервые на wave-проверке.
- **PI-040:** нет ID-коллизий; нет draft-ID в карточках.
- **PI-021:** первый запуск роли не отменяется из-за `ask` на `mkdir`/`ls`; `opencode debug agent` подтверждает порядок правил; evidence-команды доступны (если B).
- **PI-041:** `git status` в primary/свежем worktree чист; ff/merge не блокируется EOL-only диффом.
- **PI-033/PI-035:** gate-артефакт достижим из ветки волны; wave-report содержит post-ff evidence.
- **PI-001/PI-024:** после следующей волны без recurrence — перевести из `regressed` в `verified` с датой.

## 5. Риски и анти-сложность

- **Дублирование gate-чеклиста:** self-check в `task-decomposition` — короткий чек-лист со ссылками, детали остаются в `gate-checklist`.
- **Слишком широкий allowed-residual (PI-037):** gate требует owner + причину; иначе `gate_failed`.
- **Permission-конфиг (PI-021):** менять все агенты одним branch; проверять `opencode debug agent`, не «у меня прошло».
- **EOL-ренормализация (PI-041):** самый рискованный пункт; отдельный явный запрос/коммит, не в одном branch со скиллами; не переписывать историю.
- **Роль-границы:** `task-decomposition`/`gate-checklist`/`report-writing` — adoption `architect`/`verifier`; `process-contract`/agents — `process-master`; `todo.md` — только `architect`.

## 6. Решения, требующие пользователя/orchestrator

- **D1 (PI-021):** A (strict tool-only) или B (narrow evidence allowlist). Рекомендация — **B-minimal** (`sha256sum`/`cmp`/`diff`/`wc`; без `mkdir`/`ls`/`cat`/`cd`).
- **D2 (PI-041):** A (`* text=auto eol=lf`), B (явный LF по типам + binaries), C (native CRLF) или D (status quo). Рекомендация — **B** (A как упрощение; C не рекомендуется).
- **D3:** подтвердить adoption `PI-036`…`PI-040` (`architect` — task-decomposition/template/report-writing; `verifier` — gate-checklist).
- **D4:** вливать ли gate-артефакты Wave 8 в ветку волны задним числом (PI-033) — file-first, без переписывания истории.

## 7. Пробелы данных / ограничения

- Точный состав незамерженной Wave 9 (ID `T-68`–`T-71`) в переданных refs отсутствует; правило PI-040 опирается на plan-refs от orchestrator'а.
- PI-041: точная причина CRLF в primary — рабочее дерево/редактор; факт: 80/81 файлов EOL-only + 1 файл с реальными правками (`test_01.json`). Реальную правку не перезаписывать.
- PI-021: permission-лог/ref `opencode debug agent` за Wave 8 отсутствует; отмена запуска `architect` — факт от orchestrator'а (data gap).
- Продуктовые остатки вне scope; новых `TD-*` этот план не заводит.

## 8. Next

- `orchestrator`: распределить WI-00…WI-07 (P0) между `architect`/`verifier`; вынести `D1`/`D2` пользователю.
- `architect`: принять/отклонить `PI-036`…`PI-040` и внести правки в своём branch; `todo.md` — только при отдельном запросе.
- `verifier`: gate-checklist + retro-delta; проверить `opencode debug agent` после WI-08.
- `process-master`: после решений — PI-021/PI-041 правки; после следующей волны — WI-12.
