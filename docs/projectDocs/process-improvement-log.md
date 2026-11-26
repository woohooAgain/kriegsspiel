# Журнал улучшений процесса (process-improvement-log)

Сквозной журнал процессных мер. Владелец: `process-master`. Назначение: фиксировать проблемы процесса, меры, критерии проверки эффекта и итог по волнам, чтобы не полагаться только на память/перечитывание старых отчётов и вовремя выявлять регрессии и циклы.

## Правила
- **Обратной силы нет:** журнал ведётся для новых волн/мер после введения процесса; прошлые волны не пересобираются. При анализе истории использовать доступные `wave-*`/`task-*` отчёты и явно отмечать пробелы в данных (что не фиксировалось ранее).
- **Не путать с техдолгом:** продуктовые/кодовые находки — в `docs/projectDocs/tech-debt.md` (`TD-*`), процессные проблемы/меры — здесь (`PI-*`) и в отчётах.
- **Детерминизм vs сложность:** каждая мера должна иметь проверяемый критерий эффекта и оценку влияния на сложность процесса. Меры, повышающие бюрократию без эффекта, упрощаются или откатываются.
- **Циклы:** если новая мера вернула проблему, устранённую ранее, фиксировать как `regressed/cycle` со ссылкой на исходную запись и волну проявления.

## Формат записи (`PI-*`)
```md
## PI-### — <краткое имя>
- **Статус:** proposed | applied | verified | regressed | rolled-back | wontfix
- **Волны/контекст:** Wave N, <T-* / refs>
- **Проблема (факты):** …
- **Причина/гипотеза:** …
- **Мера:** … (что изменено/предложено; ссылки на файлы процесса/шаблонов/промптов)
- **Критерий проверки эффекта:** … (что наблюдаем в следующих волнах)
- **Влияние на сложность:** низко/средне/высоко (+ обоснование)
- **Результат/наблюдение:** … (волна, факт; «недостаточно данных» — допустимо с пояснением)
- **Ссылки:** `wave-*-report.md`, task-отчёты, коммиты/MR/ветки, связанные PI-*
```

## Записи

<!-- Новые записи добавляются сверху или по порядку PI-### (не переиспользовать номера). -->

## PI-001 — Gate по актуальности базы плана и ownership перед стартом волны
- **Статус:** verified
- **Волны/контекст:** Wave 4 / FS-005, T-24, T-25; refs: Status Envelope (gate C r1 `gate_failed`, r2 `gate_passed` после rebase), commit `1156fba`, `docs/projectDocs/reports/wave-3-report.md` (контекст процесса).
- **Проблема (факты):** Первоначальная декомпозиция Wave 4 была в старой arch-ветке от базы `501262a`; к моменту gate в `master` уже были `3546794`, `8168b08` и `Content/scenarios/river_line_10x10.json`. Gate C вернул `gate_failed` из-за рассинхрона базы; потребовался rebase плана на `master@8168b08`, добавление `river_line_10x10.json` в масштабную проверку и `structure.md` в ownership T-25.
- **Причина/гипотеза:** Gate проверял формальную проверяемость плана, но не фиксировал явный precondition «база плана == актуальная целевая база волны» и полноту ownership относительно файлов, появившихся в базе после декомпозиции.
- **Мера:** В gate/checklist волны добавить обязательный шаг: сверить базовый commit плана с целевой базой, перечислить новые файлы/артефакты базы, затрагивающие сценарий/ownership, и подтвердить, что они отражены в плане/ownership/проверках. При расхождении — `gate_failed` до создания ветки волны.
- **Критерий проверки эффекта:** В следующих волнах нет повторного `gate_failed`/rebase плана по причине устаревшей базы или пропущенного файла в ownership; при наличии дрейфа базы он ловится на первом gate.
- **Влияние на сложность:** низко (короткая checklist-проверка с refs на base commit и diff имён файлов).
- **Результат/наблюдение:** Wave 4 — мера предложена после факта; прямые gate-артефакты r1/r2 в репозитории не найдены, факт подтверждён Status Envelope (пробел данных). Мера встроена в `gate-checklist` п.3. **Wave 5:** gate r3 (`verifier-gate-mvp-transition-r3.md`) явно сверил базу плана (`340829f`) с целевой (`90acbe6`), дельта — только plan-доки, новых кодовых/контентных файлов нет; `gate_passed` без `gate_failed` по базе. Эффект подтверждён для класса «устаревшая база/пропущенный файл ownership». **Wave 6:** фактическая база волны `3651fa4` совпала с merge-base и wave-report; отдельный gate-артефакт Wave 6 в репозитории не найден (пробел данных). Plan-поле `base: master@9d01004` не обновлено после plan-merge (`3651fa4`), но дельта — только план-доки, влияния нет; ref/base-дрейф отмечен в `PI-019`.
- **Ссылки:** `1156fba`, `8168b08`, `docs/projectDocs/todo.md` (Wave 4/FS-005), `/tmp/opencode/process-master-wave4-input.md`.

## PI-002 — Проверка UI-пути ввода/меню, а не только модели
- **Статус:** applied
- **Волны/контекст:** Wave 4 / T-24; refs: `docs/projectDocs/reports/task-T-24-scalable-knowledge-map.md`, `docs/projectDocs/reports/handoffs/implementer-T-24-r1.md`, `implementer-T-24-r2.md`.
- **Проблема (факты):** В r1 фильтр «Синие по донесениям» сбрасывался к «все зоны» из-за опечатки строки в `MapCommand` (`Синые/Синие`, `MapCommand.cs:162` по отчёту verifier r2). Probe/model-level проверки проходили, дефект проявился только в реальном CLI-пути выбора меню; verifier вернул `changes_requested`, implementer исправил в r2.
- **Причина/гипотеза:** Проверки концентрировались на модели/рендеринге и не включали воспроизводимый прогон конкретного пункта меню/ввода пользователя.
- **Мера:** Для UI/CLI-задач в `Как проверить`/handoff требовать минимум один воспроизводимый прогон каждого нового/изменённого интерактивного пути (конкретный пункт меню/ввод → наблюдаемый результат) отдельным evidence ref; model/probe-проверки не заменяют input-path.
- **Критерий проверки эффекта:** В следующих волнах дефекты класса «опечатка/расхождение строки меню и ветки обработки» ловятся implementer/verifier в r1, без отдельного `changes_requested` по тому же пути.
- **Влияние на сложность:** низко/средне (1-несколько коротких CLI/TTY-прогонов на изменённый путь; в non-TTY среде нужен script/pseudotty).
- **Результат/наблюдение:** Wave 4 — исправлено в r2, post-merge CLI-фильтр подтверждён. Мера встроена в `scenario-evidence` (раздел TTY/Spectre). **Wave 5:** интерактивных CLI/TTY-шагов в сценарии не было (TTY — Wave 7), поэтому эффект не наблюдался — недостаточно данных, не регрессия.
- **Ссылки:** `docs/projectDocs/reports/task-T-24-scalable-knowledge-map.md`, `docs/projectDocs/reports/handoffs/implementer-T-24-r2.md`, `9f6c82a`, `e369af2`.

## PI-003 — Трассируемость ручного merge при отсутствии remote/gh
- **Статус:** verified
- **Волны/контекст:** Wave 4 / T-24, T-25; refs: task-отчёты T-24/T-25, Status Envelope (нет remote/gh, merge verifier вручную).
- **Проблема (факты):** MR не создавались из-за отсутствия remote/gh; merge выполнял verifier вручную (`--no-ff`) в ветку волны. Трассируемость сохранена через commit refs, handoff и task-отчёты, но отсутствует внешний MR/CI-артефакт.
- **Причина/гипотеза:** Ограничение окружения/репозитория (локальный worktree без remote/gh), а не процессный выбор.
- **Мера:** При отсутствии remote/gh считать обязательным evidence-пакет: ref ветки/commit, handoff, `verifier` task-report с вердиктом, команда/факт merge, post-merge build/test refs. Не маркировать как «MR merged», если MR не существует.
- **Критерий проверки эффекта:** В средах без remote/gh каждый merge имеет полный локальный evidence-пакет; при появлении remote/gh — возврат к обычному MR-потоку без потери дисциплины.
- **Влияние на сложность:** низко (фиксация уже существующих refs в отчёте).
- **Результат/наблюдение:** Wave 4 — наблюдалось; дисциплина evidence в T-24/T-25 выдержана. **Wave 5:** manual merge ветки волны в `master` (`79b5fa7`) выполнен в изолированном worktree с полным локальным evidence-пакетом (merge-commit, parents, атрибуция, post-merge build/test 181/181); MR/CI по-прежнему отсутствуют (ограничение окружения). Эффект подтверждён: merge трассируем без внешнего MR.
- **Ссылки:** `docs/projectDocs/reports/task-T-24-scalable-knowledge-map.md`, `docs/projectDocs/reports/task-T-25-fs005-scale-demo.md`, `e369af2`, `3e1ba9e`.

## PI-004 — Атрибуция коммитов по роли агента
- **Статус:** verified
- **Волны/контекст:** вне волны; процессная правка по запросу orchestrator (ветка `process/commit-agent-attribution-r1`).
- **Проблема (факты):** история git не фиксировала, какая роль агента сделала конкретный коммит/merge; identity бралась из общего `git config`, роли смешивались. Аудит «кто что менял» требовал догадок по путям/отчётам (пробел трассируемости процесса).
- **Причина/гипотеза:** у процесса не было обязательного механизма атрибуции; роли использовали локальную/глобальную identity без role-разметки.
- **Мера:** `process-contract` §8: основной способ — per-command identity `git -c user.name=<role> -c user.email=<role>@kriegsspiel.local` для commit/merge; резерв — trailer `Made-by-Agent: <role>` при риске потери identity (squash/cherry-pick/amend/инструменты). Роли-коммиттеры ссылаются на §8; `verifier` сверяет атрибуцию при per-task/wave проверке. Обновлены `.opencode/skills/process-contract`, агенты `analyst/architect/implementer/verifier/scenario-tester/process-master/rules-auditor/docs-maintainer`, `workflows/*`, `instructions.md`.
- **Критерий проверки эффекта:** в новых коммитах `git log` даёт email роли (`<role>@kriegsspiel.local`), для риск-коммитов — совпадающий `Made-by-Agent`; `verifier` не находит неатрибутированных коммитов в ветках задач/волн; не появляется ручных переписываний истории ради атрибуции.
- **Влияние на сложность:** низко (одна опция в команде коммита/merge + опциональный trailer; проверка одной командой `git log`).
- **Результат/наблюдение:** **Wave 5:** `git log 90acbe6..8ec2f96` даёт email роли (`implementer@`/`verifier@`/`architect@kriegsspiel.local`) и совпадающий trailer `Made-by-Agent` на всех коммитах диапазона (24/24, включая per-task merge `3b1530d`); неатрибутированных коммитов в ветках задач/волны verifier не нашёл. Эффект подтверждён. Обратной силы нет: старые коммиты не переписывались.
- **Ссылки:** `.opencode/skills/process-contract/SKILL.md` §8, `docs/projectDocs/workflows/README.md`, `docs/projectDocs/workflows/task-lifecycle.md`, `docs/projectDocs/instructions.md`, ветка `process/commit-agent-attribution-r1`, `wave-5-report.md`.

## PI-005 — Изоляция запусков агентов через отдельный git worktree
- **Статус:** verified
- **Волны/контекст:** вне волны; процессная правка по запросу (ветка `process/agent-worktrees-r1`).
- **Проблема (факты):** внешний `git checkout` в общем каталоге переключал HEAD во время работы; коммит `adb8ba4` (docs/rules) оказался в истории чужой ветки `process/commit-agent-attribution` (reflog: HEAD переключён `docs/rules-simplified-mvp` → `process/commit-agent-attribution` перед этим коммитом). `git branch --contains adb8ba4` подтверждает присутствие в `process/commit-agent-attribution` и `docs/rules-simplified-mvp`. Коллизия повторяющаяся; атрибуция §8 её не предотвращает (она про авторство, не про ветку).
- **Причина/гипотеза:** агенты работали/коммитили в общем primary checkout, у запуска не было собственной ветки/worktree; HEAD менялся внешними checkout'ами, и коммит попадал в текущую (чужую) ветку.
- **Мера:** `process-contract` §5.1 — обязательный linked worktree на запуск + собственная ветка, запрет checkout/commit в общем каталоге, проверяемая идентификация «своей» ветки, жизненный цикл worktree, handoff refs `worktree`/`branch@commit`. Ссылки на §5.1 в `.opencode/agent/*`, `file-first-handoff`, `workflows/*`, `instructions.md`; `orchestrator` требует эти refs. Имена веток и §8 сохранены; `.gitignore` игнорирует in-repo `.worktrees/`.
- **Критерий проверки эффекта:** ни один коммит нового запуска не попадает в ветку, которую запуск не создавал/не получил ref-ом; в Status Envelope есть `worktree` + `branch@commit`; `git worktree list` показывает одну ветку на worktree; в primary checkout нет checkout/commit агентов; `verifier` не находит кросс-веточных коммитов.
- **Влияние на сложность:** средне (одна команда `git worktree add/remove` на запуск + 2 refs в отчёте; убирает ручные переключения и разбор коллизий).
- **Результат/наблюдение:** **Wave 5:** все роли работали в собственных linked worktree (`/tmp/opencode/ks-implementer-T-50..T-54a-r1`, `ks-verifier-wave5-*`, `ks-scenario-wave5-r*`, `ks-arch-wave5-fix-plan`); кросс-веточных коммитов нет, `master` до штатного merge оставался `cfe3d40`. **Наблюдение (низкое):** ветка волны была вычекана в worktree архитектора с посторонним staged-изменением `todo.md` (r4→r3); verifier обошёл это отдельным worktree, но общий worktree ветки-базы нёс незакоммиченное изменение. Правило отработало (изоляция), риск остаётся для «разделяемого» worktree ветки волны — потребителям не полагаться на его рабочее дерево, только на `branch@commit`. Обратной силы нет: `adb8ba4`/история не переписываются.
- **Ссылки:** `.opencode/skills/process-contract/SKILL.md` §5.1, `.opencode/skills/file-first-handoff/SKILL.md`, `.opencode/agent/*`, `docs/projectDocs/workflows/README.md`, `docs/projectDocs/workflows/task-lifecycle.md`, `docs/projectDocs/instructions.md`, `adb8ba4`, ветка `process/agent-worktrees-r1`, `wave-5-report.md`, `task-T-54a-unit-aware-strength.md` (процесс), PI-004.

## PI-013 — Единое дерево маршрутизации заметок (feature vs TD-bug/improvement vs PI)
- **Статус:** applied
- **Волны/контекст:** вне волны; источник — handoff `docs/projectDocs/reports/handoffs/process-master-proposals.md` (Тема 2); refs: `featureBacklog.md`, `tech-debt.md`, `process-improvement-log.md`, `feature-spec`, `tech-debt-intake`, `process-retro`.
- **Проблема (факты):** нет явного правила/intake, куда писать быстрые заметки; риск дублирования и смешения `PI-*`/`TD-*`/`BL-*`.
- **Причина/гипотеза:** разграничение описано по артефактам, но нет единого decision tree/intake.
- **Мера:** дерево решений и таблица маршрутизации зафиксированы в `docs/projectDocs/workflows/README.md` (раздел «Маршрутизация заметок»); ссылки/уточнения — в `feature-spec`, `tech-debt-intake`, `featureBacklog.md`, `featureSpecs/README.md`.
- **Критерий проверки эффекта:** новые заметки попадают в один «дом»; нет дублей PI↔TD↔BL; роли не спрашивают «куда писать».
- **Влияние на сложность:** низко (дерево + ссылки).
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** новых `TD-*`/`BL-*` и смешанных заметок не возникло (переход без техдолга, backlog не менялся) — данных для проверки маршрутизации мало; наблюдение продолжается.
- **Ссылки:** `docs/projectDocs/workflows/README.md` (intake), `docs/gameDocs/featureBacklog.md`, `docs/gameDocs/featureSpecs/README.md`, `.opencode/skills/feature-spec/SKILL.md`, `.opencode/skills/tech-debt-intake/SKILL.md`, PI-014, PI-015.

## PI-014 — Структурировать featureBacklog (`BL-*`) и закрепить analyst как groomer
- **Статус:** applied
- **Волны/контекст:** вне волны; источник — handoff `process-master-proposals.md` (2.4.1/2.5); refs: `featureBacklog.md` (плоский список 1..31), `featureSpecs/README.md`.
- **Проблема (факты):** backlog без ID/статуса/типа/источника/связей → дубли и потерянные связи с `FS-*`.
- **Причина/гипотеза:** исторический формат «просто список».
- **Мера:** новые записи — `BL-###` по шаблону (тип/статус/дата-источник/ценность/заметки/связи); старые пункты 1..31 не переписываются (обратной силы нет); явно указан `analyst` как caretaker/groomer, `architect` потребляет фичи через `FS-*`; связь `BL-* ↔ FS-*` зафиксирована в `featureSpecs/README.md` и `feature-spec`.
- **Критерий проверки эффекта:** новые идеи имеют `BL-*` и статус; `FS-*`, выросшие из backlog, имеют обратную ссылку на `BL-*`; нет дублирования тел.
- **Влияние на сложность:** низко/средне (шаблон + дисциплина ссылок).
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** новых идей backlog нет; `FS-* ↔ BL-*` не задействовано — недостаточно данных.
- **Ссылки:** `docs/gameDocs/featureBacklog.md`, `docs/gameDocs/featureSpecs/README.md`, `.opencode/skills/feature-spec/SKILL.md`, PI-013.

## PI-015 — Расширить `TD-*` полями Тип/Severity вместо нового bug-трекера
- **Статус:** applied
- **Волны/контекст:** вне волны; источник — handoff `process-master-proposals.md` (2.4.2); refs: `tech-debt.md` (активных записей нет), `tech-debt-intake`.
- **Проблема (факты):** баги/доработки существующей реализации не имеют явного дома; `TD-*` семантически «долг/риск».
- **Причина/гипотеза:** `TD-*` создавался как «находки вне задачи», без подтипов.
- **Мера:** добавлены поля `Тип: bug|improvement|debt` и `Severity: low|medium|high` (для `bug`); шаблон и владельцы обновлены в `docs/projectDocs/tech-debt.md` и `.opencode/skills/tech-debt-intake/SKILL.md`; отдельный `BUG-*`-трекер не вводится, пока объём мал.
- **Критерий проверки эффекта:** замечания по текущей реализации фиксируются как `TD-*` с типом; `architect` конвертирует в `T-*`; нет параллельного трекера.
- **Влияние на сложность:** низко (2 поля).
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** переход без `TD-*`; поле `Тип`/`Severity` не задействовано — недостаточно данных.
- **Ссылки:** `docs/projectDocs/tech-debt.md`, `.opencode/skills/tech-debt-intake/SKILL.md`, PI-013, PI-016.

## PI-016 — Выделить `bugs.md`/`BUG-*` при росте объёма
- **Статус:** proposed (отложено)
- **Волны/контекст:** вне волны; источник — handoff `process-master-proposals.md` (опциональный пункт).
- **Проблема (факты):** потенциальный рост числа `TD-*` с `Тип: bug` может потребовать отдельного triage/severity-борда.
- **Причина/гипотеза:** преждевременное выделение трекера повышает сложность и дублирование.
- **Мера:** не вводить `docs/projectDocs/bugs.md`/`BUG-*` сейчас; вернуться к вопросу при подтверждённом объёме багов (анти-сложность).
- **Критерий проверки эффекта:** при росте объёма `bug` появляется отдельное решение/артефакт; до этого нет параллельного трекера.
- **Влияние на сложность:** средне/высоко — поэтому отложено.
- **Результат/наблюдение:** явно отложено после Wave 5: объём `bug`-записей не вырос (переход закрыт без `TD-*`), отдельный `BUG-*`-трекер преждевременен; порог возврата — подтверждённый рост `Тип: bug`. Не «висит»: решение «не вводить сейчас» зафиксировано. **Wave 6:** рост `bug`-потока не подтверждён (в `tech-debt.md` внесены `debt`/`improvement`-находки без `bug`-потока); отдельный `BUG-*` по-прежнему преждевременен, отсрочка сохраняется.
- **Ссылки:** PI-015, `docs/projectDocs/tech-debt.md`, `wave-5-report.md`.

## PI-017 — Исправить порядок `permission.bash` во всех агентах (last-match-wins)
- **Статус:** applied
- **Волны/контекст:** Wave 5 / T-53; фактический permission-запрос `implementer`; источник — handoff `process-master-proposals.md` и `process-master-implementer-permissions-r1.md`; общая конфигурация ролей.
- **Проблема (факты):** `"*": ask` стоял после `"git *": allow`/`"dotnet *": allow`; opencode выбирает последнее совпавшее правило, поэтому allow-правила не работали. `git ls-files` → ask, `git -C ... log` → ask, `git log`/`git branch`/`git show` → ask; разрешённые `head *`, `echo *`, `git show *`, `git worktree *` — runtime-approvals, не конфиг.
- **Причина/гипотеза:** неверный порядок правил относительно семантики opencode «last matching rule wins»; широкое правило должно идти первым.
- **Мера:** во всех `.opencode/agent/*` с `bash`-правилами `"*": ask` поставлен первым, затем `git *`/`dotnet *`/`script *`; правило и проверка зафиксированы в `process-contract` §6 и `gate-checklist` п.8.
- **Критерий проверки эффекта:** на свежем процессе (без approvals) `implementer` выполняет `git status`, `git show <ref>:<path>`, `dotnet build` без `message=asking`; в логе `action.pattern="git *"`/`"dotnet *"` + `action=allow`; `opencode debug agent <role>` показывает `*: ask` до конкретных allow.
- **Влияние на сложность:** низко (конфиг, 8 файлов, без кода). Детерминизм: высокий положительный эффект; убирает зависимость от накопленных approvals.
- **Результат/наблюдение:** конфиг исправлен в ветке `process/process-master-proposals-r1`. **Wave 5:** мера появилась по факту трения T-53 и в базе Wave 5 ещё не действовала; поведение на свежем процессе не наблюдалось — эффект ожидается в Wave 6. Обратной силы нет — старые сессии/approvals не переписываются. **Wave 6:** permission-трение (блокировки `git`/`dotnet`/`ask`) в артефактах волны не зафиксировано; при этом нет ref `opencode debug agent`/permission-лога, поэтому `verified` не присваивается — наблюдается только отсутствие трения, не доказанный порядок правил.
- **Ссылки:** `.opencode/agent/{analyst,architect,docs-maintainer,implementer,process-master,rules-auditor,scenario-tester,verifier}.md`; `.opencode/skills/process-contract/SKILL.md` §6; `.opencode/skills/gate-checklist/SKILL.md`; PI-018, PI-020.

## PI-018 — Командная гигиена: `workdir` вместо `cd`, без составных цепочек
- **Статус:** applied
- **Волны/контекст:** Wave 5 / T-53; команда с `cd ... && ... | head ...`; источник — `process-master-implementer-permissions-r1.md`.
- **Проблема (факты):** `implementer` использовал `cd`, `&&`, пайпы и shell-чтение (`git ls-files | head`, `git show | head`, `echo`), хотя bash-инструмент поддерживает `workdir`, а read/grep/glob уже разрешены; один непокрытый префикс вызывает ask на всю команду.
- **Причина/гипотеза:** привычка к shell-однострочникам; в ролевых промптах не было явного правила.
- **Мера:** в `process-contract` §6 добавлено правило командной гигиены; краткая инструкция добавлена в `.opencode/agent/*` (bash-роли), `workflows/README.md`; `implementer` отдельно запрещено искать артефакты по чужим веткам.
- **Критерий проверки эффекта:** в handoff/логах нет `cd`; составные команды — только моноцелевые; permission-запросы по `cd`/`head`/`echo` не появляются на свежем процессе (при выбранной политике allowlist).
- **Влияние на сложность:** низко (текст роли/процесса); детерминизм: средне-высокий, зависит от соблюдения модели.
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** мера появилась по факту трения T-53, в базе Wave 5 не действовала; эффект — наблюдение в Wave 6. **Уточнение (LSP):** с учётом PI-026 для C#-кода порядок — LSP-first, затем `read` по `file:line`; `read`/`grep`/`glob` — docs/config и fallback. PI-018 (запрет shell-чтения) не противоречит: он про канал (инструменты vs shell), а не про порядок LSP/`read`. **Wave 6:** в handoff/evidence волны нет `cd`/`| head`/разнородных `&&`; команды моноцелевые, `workdir` указан. Нарушений не найдено; permission-логи отсутствуют → статус остаётся `applied` (не `verified` без ref).
- **Ссылки:** `.opencode/skills/process-contract/SKILL.md` §6, `.opencode/agent/*`, `docs/projectDocs/workflows/README.md`, PI-017, PI-026.

## PI-019 — Ref-driven доступ к чужим артефактам (без поиска по веткам)
- **Статус:** verified — 2026-11-26 (эффект подтверждён Wave 6; остаётся residual по линейным ref)
- **Волны/контекст:** Wave 5 / T-53; `implementer` читал `verifier/...` через `git show`, искал файлы через `git ls-files`/`ls`; источник — `process-master-implementer-permissions-r1.md`.
- **Проблема (факты):** `implementer` самостоятельно разыскивал handoff `verifier` в чужой ветке. Чтение read-only легально по §5.1, но discovery-подход недетерминирован (можно прочитать устаревший/не тот ref), тратит контекст и добавляет permission-запросы.
- **Причина/гипотеза:** `orchestrator` не передал точный ref (или артефакт не был доступен в ветке волны/базе); в ролевом промпте не было правила «чужие refs — только по переданному ref».
- **Мера:** `process-contract` §5.1/§7 и `file-first-handoff` закрепляют ref-driven (`worktree`, `branch@commit`, путь; нет ref ⇒ `blocked`); `orchestrator.md` требует передавать точные refs; `implementer.md` и другие роли получили явную инструкцию не заниматься discovery.
- **Критерий проверки эффекта:** implementer-запуски не содержат `git show` по веткам, не переданным в refs; все чтения чужих артефактов идут по `branch@commit`; при отсутствии ref — `blocked`, а не перебор веток.
- **Влияние на сложность:** низко/средне (дисциплина orchestrator + текст ролей); детерминизм: высокий положительный эффект; риск — чуть больше `blocked` при неполных refs.
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** re-gate и scenario r2 читали evidence строго по переданным `branch@commit` (без discovery чужих веток); это сработало. Остаточное трение (низкое): (a) gate-handoff `verifier-gate-mvp-transition-r3.md` отсутствовал в базе ветки волны (`90acbe6`) и читался из primary checkout; (b) handoff T-54a ссылался на строки карточки 308–343 при фактических 308–336 — дрейф номеров строк. Вывод: ref-driven дисциплина выдержана для веток, но линейные ref (номера строк) нестабильны — предпочтительны секции/заголовки или `branch@commit:path`. **Уточнение (LSP):** для кодовых символов устойчивый ref даёт LSP (`symbol → file:line`, PI-026); для docs/артефактов ref остаются ref-driven (секции/заголовки/`branch@commit:path`) — LSP их не заменяет. **Wave 6:** ref-driven дисциплина выдержана — task/scenario читались по переданным `branch@commit`, discovery чужих веток не зафиксировано → core-правило `verified`. Residual (низкое) повторился: сценарий Wave 6 передан как `todo.md:120-132`, фактический блок — `:132-146`; plan `base: master@9d01004` vs фактическая база `3651fa4`. Рекомендация (эскалация `architect`): ссылаться на заголовок-якорь (`#wave-6--сценарий-проверок-волны`) и фиксировать фактический base commit, а не номер строки.
- **Ссылки:** `.opencode/skills/process-contract/SKILL.md` §5.1/§7, `.opencode/skills/file-first-handoff/SKILL.md`, `.opencode/agent/orchestrator.md`, `.opencode/agent/implementer.md`, `implementer-T-54a-r1.md`, `wave-5-report.md`, PI-017, PI-025, PI-026.

## PI-020 — Проверка permission-детерминизма на свежем процессе
- **Статус:** applied
- **Волны/контекст:** общая harness-конфигурация; источник — `process-master-implementer-permissions-r1.md`; обнаружено, что «работает» часто означает «кто-то ранее нажал Allow always».
- **Проблема (факты):** часть команд разрешена runtime-approvals (`head *`, `echo *`, `git show *`, `git worktree *`), а не конфигом; в БД `permission` 0 строк; после перезапуска/на другой машине поведение меняется. Проверки «команда прошла» не доказывают корректность конфига.
- **Причина/гипотеза:** approvals маскируют ошибку порядка правил; нет шага проверки resolved permissions и свежего процесса.
- **Мера:** в `gate-checklist` добавлен п.8 (permission-детерминизм, ref на `opencode debug agent <role>`, smoke на свежем процессе); правило отражено в `process-contract` §6.
- **Критерий проверки эффекта:** в gate/ревью есть ref на вывод `opencode debug agent`; permission-изменения не принимаются по принципу «у меня прошло»; регрессия порядка ловится до merge.
- **Влияние на сложность:** низко (один чек + ref); детерминизм: высокий положительный эффект.
- **Результат/наблюдение:** применено в ветке `process/process-master-proposals-r1`. **Wave 5:** gate r3 прошёл до появления п.8; resolved-permissions на свежем процессе не проверялись — эффект ожидается на следующем gate/wave. Не выдаётся за успех без ref `opencode debug agent`. **Wave 6:** отдельный gate-артефакт волны в репозитории отсутствует (пробел данных), ref `opencode debug agent` не найден — эффект не подтверждён, статус остаётся `applied`; требуется включить ref в gate Wave 7.
- **Ссылки:** `.opencode/skills/gate-checklist/SKILL.md`, `.opencode/skills/process-contract/SKILL.md` §6, PI-017.

## PI-021 — Политика read-only shell allowlist vs специализированные инструменты
- **Статус:** proposed (требует решения)
- **Волны/контекст:** после исправления PI-017 остаются ask на `cat`/`head`/`echo`/`ls`/`cd`; источник — `process-master-implementer-permissions-r1.md`.
- **Проблема (факты):** harness уже имеет allow для `read`/`grep`/`glob`/`list`, но роли продолжают использовать shell-чтение; каждый новый префикс требует approval.
- **Причина/гипотеза:** нет явной политики, что считать допустимым shell-чтением; нет единого allowlist.
- **Мера (не внедрена):** выбрать и зафиксировать один вариант: (A) только специализированные инструменты, shell — для git/dotnet/script; (B) узкий read-only allowlist (`ls`, `cat`, `head`, `tail`, `sed -n`, `grep`, `rg`, `wc`, `pwd`, `cd`) после `*: ask`. Запретить `find -exec`, `xargs`, `bash -c`, `eval`, `python -c` без отдельного анализа.
- **Критерий проверки эффекта:** одинаковый набор разрешённых read-only команд во всех ролях; отсутствие «случайных» approvals; новые роли не требуют ручных подтверждений для чтения.
- **Влияние на сложность:** средне (политика в нескольких файлах); детерминизм: высокий при варианте B, зависит от дисциплины при A.
- **Результат/наблюдение:** явно отложено после Wave 5: решение по политике безопасности (A/B) за пользователем/orchestrator, в scope ретро не входит; PI-018 временно закрывает риск дисциплиной. Не «висит» — причина отсрочки зафиксирована. **Уточнение (LSP):** LSP-first (PI-026) снижает потребность в shell-чтении (`grep`/`ls`) по коду, но не решает выбор A/B — решение остаётся за пользователем/orchestrator. **Wave 6:** выбор A/B не принят; shell-чтения в evidence не зафиксировано, PI-018 соблюдён — отсрочка сохраняется.
- **Ссылки:** PI-017, PI-018, PI-026; `.opencode/agent/*.md`; документация opencode permissions.

## PI-022 — `todo.md`: индекс волн + отдельные файлы детализации
- **Статус:** proposed (blocked: только `architect` правит `todo.md`)
- **Волны/контекст:** вне волны; источник — дополнительное уточнение в handoff `process-master-proposals.md`.
- **Проблема (факты):** `todo.md` не очищается от выполненных задач и накапливает слишком объёмные карточки; план трудно читать.
- **Причина/гипотеза:** детализация задач/волн хранится в том же файле, что и индекс плана.
- **Мера (предложение):** держать в `todo.md` список задач по волнам (короткое имя, короткий summary волны, статус), а детализацию волны — в отдельном файле (путь/формат согласовать с `architect`). Правки `todo.md` — только `architect` в отдельной ветке по спецзапросу.
- **Критерий проверки эффекта:** `todo.md` не накапливает завершённые задачи; волна имеет короткий summary и ссылку на файл детализации; трассируемость `T-*`/волн сохранена.
- **Влияние на сложность:** средне (новая структура плана + дисциплина ссылок).
- **Результат/наблюдение:** явно отложено после Wave 5: правка `todo.md` — только `architect` в отдельном запуске; в scope ретро не входит. Наблюдение Wave 5: план r4 разросся (triage-блок, явные §6-требования по T-55..T-58/T-65), что усиливает аргумент за индекс волн + отдельные файлы детализации; блокер зафиксирован. **Wave 6:** план r7 добавил `T-56a`/уточнения A1/A2; `todo.md` вырос до ~840 строк — аргумент за индекс+файлы детализации усилился; правка только `architect`, блокер сохраняется.
- **Ссылки:** `docs/projectDocs/todo.md` (read-only для process-master), `.opencode/agent/architect.md`, `process-contract` §4, `86cf112`.

## PI-023 — Интеграционная проверка на «швах» ownership в сценарии волны
- **Статус:** verified — 2026-11-26 (эффект подтверждён Wave 6)
- **Волны/контекст:** Wave 5 / T-53, T-54, T-54a; refs: `wave-5-report.md` (r1 `wave_failed` `bb0ce7a` и r2 `wave_passed`), `task-T-54-report-factory-delivery.md`, `handoffs/implementer-T-54-r1.md`, `handoffs/scenario-tester-wave5-r1.md`/`-r2.md`, triage `architect` `86cf112`, `T-54a` `474c3ac`.
- **Проблема (факты):** `ExecutionResolver.StatusReport` создавал Arrival/Impossible/Status/Contact через legacy `IReportFactory.Create`, оставляя `ReportedOwnStrength`/`ReportedEnemyStrength = null` — нарушение `rules.md §6` на живом production-пути. Разрыв не входил в ownership ни `T-53` (владелец `ExecutionResolver.cs`), ни `T-54` (владелец `ReportFactory`/`IReportNarrator`, но не `ExecutionResolver`). Per-task тесты проверяли фабрику и движение изолированно, а сценарий Wave 5 состоял из build/test/фильтров без assertion на интеграцию «резолвер → фабрика». Разрыв всплыл только на wave-gate после `verified` обеих задач; закрыт triage + `T-54a`.
- **Причина/гипотеза:** декомпозиция разрезала интерфейс (`IReportFactory`) между двумя задачами, но интеграционная точка (потребитель × новая фабрика) не получила владельца; сценарий волны проверял задачи по отдельности, а не шов.
- **Мера (предложено):** в `task-decomposition` (шаблон сценария волны) и `gate-checklist` добавить правило: если волна меняет интерфейс/фабрику и её потребителей в разных задачах, сценарий обязан содержать ≥1 assertion на production-путь через границу ownership (integration seam) либо явно закрепить шов за одной задачей; `verifier` на gate проверяет наличие такого пункта, иначе `gate_failed`.
- **Критерий проверки эффекта:** в следующих волнах при cross-task interface rewrite wave-gate не находит непокрытый интеграционный разрыв; seam-assertion присутствует в сценарии/тестах до wave-gate; нет дополнительного wave-цикла из-за «шва».
- **Влияние на сложность:** средне (1–2 integration-assertion на волну с пересечением ownership; снижает риск лишнего цикла дороже, чем сам чек). Детерминизм: положительный.
- **Результат/наблюдение:** Wave 5 — мера предложена после факта; разрыв закрыт вручную (`T-54a`), эффекта в следующей волне ещё нет. **Уточнение (LSP):** find-references/diagnostics LSP (PI-026) помогают найти потребителей интерфейса через границу ownership при декомпозиции, но seam-assertion остаётся воспроизводимым тестом/сценарием; LSP не заменяет assertion и не является evidence gate. **Принято 2026-11-26 (`architect`):** правило внедрено в `gate-checklist` п.2 (seam-пункт как условие `gate_passed`), `scenario-evidence` (seam-assertion), `report-writing` (фиксация seam в evidence) и `task-decomposition` (seam в сценарии волны). **Wave 6 (проверка эффекта):** сценарий волны содержал seam-пункт; scenario-tester/verifier подтвердили 6/6 assertion через реальную `ReportFactory` (T-55 QueryReply, T-56 Request/Status, T-57/T-58 Contact §6-strength), `grep` по production-путям резолверов — без legacy `Report.Create`/`new Report`. Свежего дефекта шва не найдено (мера превентивная), но класс «непокрытый интеграционный разрыв» не повторился и доп. волнового цикла из-за шва нет → **verified** (стоимость — 6 assertion, низко).
- **Ссылки:** `docs/projectDocs/reports/wave-5-report.md`, `docs/projectDocs/reports/task-T-54-report-factory-delivery.md`, `docs/projectDocs/reports/task-T-54a-unit-aware-strength.md`, `docs/projectDocs/reports/handoffs/implementer-T-54-r1.md`, `docs/projectDocs/reports/handoffs/scenario-tester-wave5-r1.md`, `bb0ce7a`, `86cf112`, `474c3ac`, `.opencode/skills/{gate-checklist,scenario-evidence,report-writing,task-decomposition}/SKILL.md`, PI-024, PI-026.

## PI-024 — Известное нарушение канона на production-пути эскалируется, а не откладывается заметкой
- **Статус:** verified — 2026-11-26 (эффект подтверждён Wave 6)
- **Волны/контекст:** Wave 5 / T-54 → `wave_failed` r1 → `T-54a`; refs: `handoffs/implementer-T-54-r1.md`, `task-T-54-report-factory-delivery.md`, `handoffs/scenario-tester-wave5-r1.md`, `wave-5-report.md` r1 (`bb0ce7a`), `86cf112`.
- **Проблема (факты):** handoff и task-отчёт T-54 зафиксировали §6-разрыв как «наблюдение (не блокирует)», перенаправив закрытие на `T-55`/`T-58`, которые не владеют `ExecutionResolver`; при этом раздел «Утверждения T-54 (закрытие)» заявлял закрытие §6 без оговорки. Scenario-tester r1 вернул `passed` с латентной находкой («вне scope Wave 5»), а verifier на том же состоянии — `wave_failed` (требование «без техдолга по переходу»). Один дефект трактовался по-разному; потребовался дополнительный wave-цикл и корректирующая задача.
- **Причина/гипотеза:** нет правила, что известное нарушение `rules.md` на production-пути нельзя оставлять неблокирующей заметкой или вердиктом `passed`; нет согласованного критерия приёмки «ноль незакрытых переходных нарушений канона» между implementer, scenario-tester и verifier.
- **Мера (предложено):** в `report-writing`, `scenario-evidence` и ролях `implementer`/`scenario-tester` закрепить: (a) известное нарушение канона на production-пути в handoff/отчёте обязано иметь либо конкретную owning-task + требование с ref, либо эскалацию `architect` как блокер; (b) `scenario-tester` не возвращает `passed`, если на production-пути остаётся известное неразрешённое нарушение `rules.md` (фиксирует `failed`/`blocked` с эскалацией); (c) «Утверждения (закрытие)» не формулируются шире фактического покрытия.
- **Критерий проверки эффекта:** в следующих волнах статус `scenario-tester` и `verifier` совпадают по известным нарушениям канона; нет «passed → wave_failed» на одном состоянии; известный §-разрыв не уходит в следующий цикл как прозаическая заметка.
- **Влияние на сложность:** низко/средне (уточнение формулировок ролей/шаблонов, без новых артефактов). Детерминизм: положительный (единый критерий вердикта).
- **Результат/наблюдение:** Wave 5 — мера предложена после факта; triage `architect` (`86cf112`) уже применил трассировку «причина → `T-54a`», но правило на будущее не зафиксировано. **Принято 2026-11-26 (`architect`):** единый критерий вердикта внедрён в `gate-checklist` п.2 (сценарий фиксирует `failed`/`blocked` + эскалацию по известному нарушению канона), `scenario-evidence` («Что считать провалом»), `report-writing` (раздел «Evidence, seam и вердикт»: owning `T-*`/эскалация, «закрытие» не шире покрытия). **Wave 6 (проверка эффекта):** scenario-tester `passed` и verifier `wave_passed` совпали на одном состоянии; граница «production-пути резолверов Wave 6 vs AI-scaffolding (`NarrationFallback`/`AiPipelines` `Report.Create`, удаление `T-64`/`T-65`)» сформулирована без расширения «закрытия»; A2 (расхождение строкового токена канона) эскалирован и закрыт через `T-56a`, а не оставлен неблокирующей заметкой → **verified**.
- **Ссылки:** `docs/projectDocs/reports/handoffs/implementer-T-54-r1.md`, `docs/projectDocs/reports/task-T-54-report-factory-delivery.md`, `docs/projectDocs/reports/handoffs/scenario-tester-wave5-r1.md`, `bb0ce7a`, `86cf112`, `474c3ac`, `.opencode/skills/{gate-checklist,scenario-evidence,report-writing}/SKILL.md`, PI-023.

## PI-025 — Constraint-проверки diff ограничивать pathspec (`-- '*.cs'`)
- **Статус:** verified — 2026-11-26 (эффект подтверждён Wave 6; остаётся residual по «новым vs изменённым» объявлениям)
- **Волны/контекст:** Wave 5 / scenario r2; refs: `handoffs/scenario-tester-wave5-r2.md` §4, `wave-5-report.md` (раздел «Ограничения волны»).
- **Проблема (факты):** проверка «нет новых объявлений `class|record|struct|interface|enum`» без `git diff -- '*.cs'` дала 19 ложных совпадений из markdown-прозы handoff/decision-документов; потребовалась ручная перепроверка с pathspec (`cs-decl-count=0`).
- **Причина/гипотеза:** grep по всему diff без фильтра по расширению; проза содержит те же ключевые слова, что и объявления типов.
- **Мера (предложено):** в `scenario-evidence`, `gate-checklist` и шаблоне сценария волны закрепить: constraint-проверки кода выполняются с pathspec (`git diff ... -- '*.cs'`), команда и результат фиксируются в evidence; несфильтрованный diff для «нет новых типов» не используется.
- **Критерий проверки эффекта:** в следующих волнах constraint-проверки не дают ложных совпадений из docs; воспроизводимая pathspec-команда присутствует в evidence.
- **Влияние на сложность:** низко (один pathspec). Детерминизм: положительный.
- **Результат/наблюдение:** Wave 5 r2 — перепроверено вручную; правило на будущее не зафиксировано. **Уточнение (LSP):** LSP-first (PI-026) не заменяет эту проверку — `git diff … -- '*.cs'` остаётся детерминированным evidence; LSP symbol/diagnostics допустимы как вспомогательная навигация, но не как единственное доказательство «нет новых типов». **Принято 2026-11-26 (`architect`):** pathspec-требование внедрено в `gate-checklist` п.9, `scenario-evidence` (constraint-проверки), `task-decomposition` (сценарий волны). **Wave 6 (проверка эффекта):** все constraint-проверки выполнялись с `-- '*.cs'`; ложных совпадений из docs нет; token/grep-проверки воспроизводимы → **verified**. **Остаточное наблюдение (низкое):** grep `^+.*(class|record|struct|interface|enum)` помечает как «новый тип» и изменённую строку объявления существующего типа; `T-59` обошёл это, не меняя строки `OrderDelayMetrics`/`MetricSnapshot` — сигнал хрупкости и риска «подгонки под проверку». Уточнение (эскалация `architect`) — `PI-031`.
- **Ссылки:** `docs/projectDocs/reports/handoffs/scenario-tester-wave5-r2.md`, `docs/projectDocs/reports/wave-5-report.md`, `.opencode/skills/{gate-checklist,scenario-evidence,task-decomposition}/SKILL.md`, PI-018, PI-026, PI-027.

## PI-026 — LSP-first навигация по коду в инструкциях ролей
- **Статус:** applied
- **Волны/контекст:** вне волны; harness-инструкции для субагентов, работающих с кодом; ветка `process/agent-lsp-instructions-r1`. **Окружение подтверждено (факт):** `opencode.json:5` — `"lsp": true` (включены все встроенные серверы; отдельных `lspServers` нет); `opencode --version` = 1.18.32; .NET SDK 10.0.404 в PATH (WSL2 Ubuntu 22.04.1); `csharp-ls` 0.28.0 (`~/.dotnet/tools/csharp-ls`). Классические omnisharp/roslyn-ls/`Microsoft.CodeAnalysis.LanguageServer` отсутствуют, но для встроенного `csharp` LSP не требуются; прямой запуск сервера не нужен. **Номер:** прежняя запись ошибочно переиспользовала `PI-023` (уже занят integration-seam) — исправлено на `PI-026`.
- **Проблема (факты):** до меры ролевые карточки/скиллы не задавали порядок навигации; для поиска C#-символов оставались `grep`/`glob`/`read`, что даёт перебор файлов, лишний контекст и недетерминированный результат вместо точных `file:line`/diagnostics. Исторический handoff `process-master-proposals-implementation-r1.md` («Явно исключено», §4) фиксировал исключение LSP по решению пользователя — это состояние **устарело**: LSP теперь включён (см. окружение выше); исторический артефакт не переписывается (обратной силы нет), актуальный факт — здесь.
- **Причина/гипотеза:** правило отсутствовало в каноническом процессе; роли не имели короткой ссылки на LSP-first, а каждая карточка отдельно описывала только гигиену `read`/`grep`/`glob`.
- **Мера:** новый скилл `.opencode/skills/code-navigation-lsp/SKILL.md` (LSP-first порядок, fallback для docs/config, достаточный результат, запрет угадывания/перебора); короткая ссылка в `.opencode/skills/process-contract/SKILL.md` §6 и карточках `implementer`/`verifier`/`scenario-tester`/`repo-navigator`; лончеры `implementer-take-task`/`verifier-review`/`scenario-tester-run` загружают скилл и фиксируют LSP-first в промпте. **Граница (детерминизм):** LSP — навигация/поиск, а не единственное evidence; вердикты и constraint-проверки по-прежнему опираются на воспроизводимые команды (`git diff` pathspec, build/test, runtime-пробы), см. PI-025/PI-027.
- **Критерий проверки эффекта:** в новых запусках поиск C#-символов начинается с LSP (definition/references/symbols) и даёт `file:line` (+ diagnostics при правках); `grep`/`glob` используются для docs/config или как fallback; нет перебора файлов/`git ls-files` при доступном LSP; при недоступном LSP ограничение фиксируется явно.
- **Влияние на сложность:** низко (один короткий скилл + ссылки; без новых статусов/permission-правил; формат Status Envelope не меняется). Детерминизм: положительный для навигации; на evidence не влияет (см. границу).
- **Результат/наблюдение:** мера внедрена в ветке `process/agent-lsp-instructions-r1` и влита в `master`. Окружение LSP подтверждено (opencode 1.18.32 / `"lsp": true` / .NET SDK 10.0.404 / csharp-ls 0.28.0). Эффект на поведение агентов (LSP-first в новых запусках) пока не наблюдался — данных применения нет, статус не выдаётся за `verified`. **Обратной силы нет:** старые артефакты/инструкции не переписываются, правило действует с момента изменения. **Wave 6:** LSP-профиль зафиксирован (`PI-027`), но фактическое поведение навигации агентов (LSP-first vs grep/glob) в артефактах не evidenced — недостаточно данных, статус остаётся `applied`.
- **Ссылки:** `.opencode/skills/code-navigation-lsp/SKILL.md`, `.opencode/skills/process-contract/SKILL.md` §6, `.opencode/agent/{implementer,verifier,scenario-tester,repo-navigator}.md`, `.opencode/command/{implementer-take-task,verifier-review,scenario-tester-run}.md`, `process/agent-lsp-instructions-r1@92506db`, `opencode.json:5`, PI-018, PI-025, PI-027.

## PI-027 — LSP как навигация, а не единственный источник evidence; фиксировать LSP в профиле окружения
- **Статус:** verified — 2026-11-26 (эффект подтверждён Wave 6)
- **Волны/контекст:** вне волны; следствие включения LSP (PI-026); затрагивает `gate-checklist`, `scenario-evidence`, `report-writing`, `task-decomposition`; ветка `process/lsp-impact-reconcile-r1`.
- **Проблема (факты):** после включения LSP часть инструкций/чек-листов ещё не различает «навигация по коду» и «evidence верификации». Есть риск прочитать `code-navigation-lsp` как разрешение заменить воспроизводимые проверки (`git diff` pathspec, build/test, runtime-пробы) на LSP-результаты, либо сделать доступность LSP условием gate. Обратный риск — не зафиксировать LSP в профиле окружения и потерять контекст при разборе прогонов.
- **Причина/гипотеза:** LSP-first добавлен в роли/скилл (PI-026), но шаблоны gate/scenario/report про LSP молчат; граница «навигация vs evidence» явно не зафиксирована.
- **Мера (предложено; вне scope этого запуска):** (a) `gate-checklist` п.6 — добавить LSP-доступность в профиль окружения как **информацию** (не блокер; fallback `grep`/`glob` обязателен); (b) `scenario-evidence`/`report-writing` — LSP `file:line`/diagnostics допустимы как вспомогательные refs, но вердикт/constraint-проверки опираются на воспроизводимые команды; LSP не единственный источник; (c) `task-decomposition` — при seam-проверке (PI-023) find-references LSP помогает найти потребителей, но assertion остаётся в тестах/сценарии; (d) `process-contract` §6 — уже содержит LSP-first (PI-026), отдельной правки не требуется.
- **Критерий проверки эффекта:** ни один gate не падает и не проходит только из-за LSP; evidence содержит воспроизводимую команду + результат; LSP-refs не подменяют build/test/pathspec; профиль окружения фиксирует LSP-доступность при её наличии.
- **Влияние на сложность:** низко (уточнения в 3 скиллах + профиль окружения; без новых артефактов/статусов). Детерминизм: защитный (предотвращает дрейф evidence к недетерминированному источнику).
- **Результат/наблюдение:** предложено; правки `gate-checklist`/`scenario-evidence`/`report-writing`/`task-decomposition` — зона `architect` (принятие PI); `rules-auditor` не требуется (`docs/gameDocs/rules.md` не затронут). Эффект — наблюдение в следующих волнах. **Принято 2026-11-26 (`architect`):** (a) `gate-checklist` п.6 — LSP-доступность как информация профиля (не блокер, fallback обязателен); (b) `scenario-evidence`/`report-writing` — LSP `file:line`/diagnostics только вспомогательные refs, вердикт/constraint на воспроизводимых командах; (c) `task-decomposition` — LSP find-references помогает найти потребителей при seam-проверке, assertion остаётся в тестах/сценарии. `PI-026` остаётся наблюдением (обязательной мерой не становится). **Wave 6 (проверка эффекта):** профиль окружения wave-report фиксирует `opencode.json "lsp": true`; evidence строился на воспроизводимых командах (build/test/pathspec/grep), LSP не подменял вердикт; gate не зависел от LSP → **verified**.
- **Ссылки:** `.opencode/skills/gate-checklist/SKILL.md`, `.opencode/skills/scenario-evidence/SKILL.md`, `.opencode/skills/report-writing/SKILL.md`, `.opencode/skills/task-decomposition/SKILL.md`, PI-023, PI-025, PI-026.

## PI-028 — Feasibility-проверка требований карточки против типов/ownership на декомпозиции
- **Статус:** proposed
- **Волны/контекст:** Wave 6 / `T-56` A1; refs: `handoffs/architect-T-56-a1-resolution-r1.md`, `task-T-56-ambiguity-understanding.md`, `handoffs/implementer-T-56-r1.md`.
- **Проблема (факты):** карточка `T-56` требовала «A сохранять в `Order`», но `Order.AmbiguityScore` — `init`-only (`Order.cs:91`), а `Order.cs` вне ownership `T-56`. Требование невыполнимо без нарушения ownership; обнаружено на review r1 (A1), потребовало эскалации `architect` и правки плана r6 (A хранится снимком в `EffectiveOrder`, T-59 считает через `AmbiguityScorer.Score`).
- **Причина/гипотеза:** декомпозиция не сверяет требования «писать в существующий тип/поле» с фактическим контрактом типа (`init`/`set`, интерфейс) и ownership файла.
- **Мера (эскалация `architect`):** в `task-decomposition`/`gate-checklist` добавить шаг: для каждого требования «мутировать существующий тип/поле» проверить, что член/тип в ownership и допускает запись; иначе уточнить карточку/ownership до `gate_passed`.
- **Критерий проверки эффекта:** в следующих волнах нет review-блокеров класса «требование невыполнимо при данном ownership/типе»; не появляется новая эскалация A1-типа.
- **Влияние на сложность:** низко/средне (чтение типов + ownership на этапе декомпозиции; предотвращает цикл review/эскалации).
- **Результат/наблюдение:** Wave 6 — предложено после факта; цикл architect/implementer сработал (минимальное решение без расширения ownership), но лучший эффект — предотвращать на декомпозиции. Эффект — наблюдение.
- **Ссылки:** `docs/projectDocs/reports/handoffs/architect-T-56-a1-resolution-r1.md`, `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md`, `Kriegsspiel.Core/Domain/Order.cs:91`, PI-023, PI-024.

## PI-029 — Единый источник кодирования строковых токенов канона + сверка существующих producers
- **Статус:** proposed
- **Волны/контекст:** Wave 6 / `T-56` B2, `T-56a`; refs: `handoffs/rules-auditor-A2-status-string-r1.md`, `task-T-56-ambiguity-understanding.md`, `task-T-56a-execution-status-token.md`.
- **Проблема (факты):** канон §7 пишет `Failed/Rejected`, план кодирует `FailedRejected`, код расколот: `ExecutionResolver` (`"Failed/Rejected"`, наследие Wave 5 T-53) vs `CourierPool`/`DomainInvariantsTests` (`"FailedRejected"`). Это дало review-блокер B2 в `T-56` и отдельную задачу `T-56a`.
- **Причина/гипотеза:** канон задаёт семантику прозой/глифом, сериализованный строковый токен не закреплён единым источником; декомпозиция не сверяет токены существующих producers.
- **Мера (эскалация `architect`/`rules-auditor`):** при декомпозиции/планировании явно фиксировать канонический строковый токен в плане и сверять с существующими producers (grep); при неоднозначности глифа — эскалация `rules-auditor` (авторитетное заключение). Wording-clarification `rules.md` — только отдельным запросом с подтверждением (не менять молча).
- **Критерий проверки эффекта:** нет review-блокеров/доп. задач класса «расхождение сериализованного токена канона»; все producers едины до появления потребителя (метрики/AAR).
- **Влияние на сложность:** низко (grep токенов + явная запись в плане; без новых артефактов).
- **Результат/наблюдение:** Wave 6 — аудит A2 дал авторитетное решение (`FailedRejected`, `rules.md` не меняется), `T-56a` закрыла 1 строку до `T-59`; утечки алиаса в Wave 7 нет. Эффект на будущее — наблюдение.
- **Ссылки:** `docs/projectDocs/reports/handoffs/rules-auditor-A2-status-string-r1.md`, `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md`, `docs/projectDocs/reports/task-T-56a-execution-status-token.md`, `docs/gameDocs/rules.md §7`, PI-024.

## PI-030 — Единый авторитетный состав фильтра волны + фиксация дельт счётчиков тестов
- **Статус:** proposed
- **Волны/контекст:** Wave 6 / `T-57`/`T-58`/`T-60`, scenario r1; refs: `wave-6-report.md` (Wave-проверка), task-отчёты `T-57`/`T-58`/`T-59`/`T-60`, `handoffs/scenario-tester-wave6-r1.md`.
- **Проблема (факты):** «Wave 6 filter» существовал в двух составах: scenario-tester r1 — 79 (без `ExecutionResolverTests`), план/verifier — 99 (с ним); счётчики шли 91→82→79 и full suite 199→197→196. Дельты объяснены (переписывание тест-классов 8→6, 8→7; арифметика фильтра), но состав фильтра варьировался между ролями/задачами.
- **Причина/гипотеза:** канонический фильтр задан строкой в плане, но роли собирают его по-разному; нет явного требования копировать фильтр дословно и фиксировать дельту состава/счётчика.
- **Мера (эскалация `architect`):** в `task-decomposition`/`scenario-evidence`/`gate-checklist` закрепить: фильтр волны копируется из плана дословно; изменение состава — evidence фиксирует причину; счётчик тестов трактуется только после сверки дельты (какие тест-классы переписаны/удалены) до вердикта.
- **Критерий проверки эффекта:** scenario-tester/verifier/implementer используют идентичный фильтр; счётчики совпадают или дельта объяснена; нет «оптимизации» фильтра под зелёный результат.
- **Влияние на сложность:** низко (дословный фильтр + короткий параграф в сценарии/evidence).
- **Результат/наблюдение:** Wave 6 — дельты объяснены и перепроверены verifier; риск «оптимизации фильтра» реализован не был, но два состава сосуществовали. Эффект — наблюдение.
- **Ссылки:** `docs/projectDocs/reports/wave-6-report.md`, `docs/projectDocs/reports/task-T-57-combat-retreat.md`, `task-T-58-recon-contact.md`, `task-T-59-victory-aar-metrics.md`, `task-T-60-scripted-enemy.md`, `docs/projectDocs/todo.md#wave-6--сценарий-проверок-волны`.

## PI-031 — Constraint-check «нет новых типов»: различать новые и изменённые объявления
- **Статус:** proposed
- **Волны/контекст:** Wave 6 / `T-59`; refs: `task-T-59-victory-aar-metrics.md` («Процесс (трение)»), PI-025.
- **Проблема (факты):** pathspec-grep `^+.*(class|record|struct|interface|enum)` по `git diff -- '*.cs'` помечает как «новый тип» и изменённую строку объявления существующего типа. `T-59` не менял строки `OrderDelayMetrics`/`MetricSnapshot`, чтобы проверка не дала ложный `+record`; реальных новых типов нет, но это сигнал хрупкости и стимул «подгонять» diff под проверку.
- **Причина/гипотеза:** проверка смотрит только на добавленные строки и не отличает новое имя типа от изменения/переформатирования существующего объявления.
- **Мера (эскалация `architect`):** уточнить constraint-проверку: сравнивать имена объявлений в base и target (или `--diff-filter=A` для новых файлов + проверка новых имён), фиксировать команду/результат; изменение существующего объявления не считать «новым типом».
- **Критерий проверки эффекта:** в следующих волнах нет ложных «новых типов» из изменённых объявлений; нет необходимости избегать правок строк объявлений; реальные новые типы по-прежнему ловятся.
- **Влияние на сложность:** низко/средне (одна уточнённая команда/скрипт; повышает честность constraint-check).
- **Результат/наблюдение:** Wave 6 — обнаружено на `T-59`; правило на будущее не зафиксировано; эскалация `architect`.
- **Ссылки:** `docs/projectDocs/reports/task-T-59-victory-aar-metrics.md`, PI-025, PI-027.

## Зарезервированные номера (не переиспользовать)
- **PI-006 … PI-012** — кандидаты из `docs/projectDocs/reports/handoffs/process-master-proposals-r1.md` (merge-контур: владелец merge/no-orphan-branch, tighten `ready_to_merge`, inventory веток, gate-остатки, `main`/`master`, merge vs push; EOL-шум). В этом запуске **не внедрялись**: требуют решений Q1–Q3/Q6 (человек/orchestrator) и/или отдельного scope. Номера зарезервированы, чтобы не переиспользовать; обратной силы нет.
