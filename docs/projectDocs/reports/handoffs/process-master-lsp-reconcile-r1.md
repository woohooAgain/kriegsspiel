# Handoff: process-master — LSP-влияние на процессные предложения (Round 1)

## Запуск и refs
- **Роль:** process-master
- **Target:** сверка текущих `PI-*`/процессных предложений с фактом включённого LSP; исправление устаревших/противоречивых формулировок.
- **База:** `master@1234a9d` (включает `process/agent-lsp-instructions-r1@92506db`, `docs/structure-sync-code-nav-r1`).
- **Собственный worktree/ветка (process-contract §5.1):** `/tmp/opencode/ks-process-lsp-impact-r1`, `process/lsp-impact-reconcile-r1`. Коммиты только в эту ветку; `master`/чужие ветки не менялись. Итоговый commit — в Status Envelope.
- **Факты окружения (приняты как истинные):** `opencode.json:5` `"lsp": true` (все встроенные серверы, отдельных `lspServers` нет); `opencode --version` 1.18.32; .NET SDK 10.0.404 (WSL2 Ubuntu 22.04.1); `csharp-ls` 0.28.0; классические omnisharp/roslyn-ls не требуются для встроенного `csharp` LSP.
- **Обратной силы нет:** старые отчёты/handoffs не переписывались; устаревшие формулировки помечены в журнале как superseded, а не отредактированы в исторических артефактах.

## Что сделано
1. **Устранён дубль номера PI:** запись «LSP-first навигация» ошибочно переиспользовала `PI-023` (занят integration-seam). Переименована в **`PI-026`**; ссылка в `.opencode/skills/process-contract/SKILL.md` §6 обновлена `PI-023 → PI-026`.
2. **`PI-026`:** зафиксированы подтверждённые факты окружения LSP; отмечено, что историческое «LSP исключён» (`process-master-proposals-implementation-r1.md`, «Явно исключено»/§4) **устарело** (handoff не переписан); добавлена граница «LSP — навигация, не единственное evidence». Статус оставлен `applied` (эффект на поведение агентов ещё не наблюдался — не `verified`).
3. **Уточнения существующих PI (без замены мер):**
   - `PI-018` — для C#-кода порядок LSP-first, затем `read` по `file:line`; `read`/`grep`/`glob` — docs/config/fallback (PI-018 про канал, не про порядок).
   - `PI-019` — для кодовых символов устойчивый ref даёт LSP (`symbol → file:line`); docs-ref остаются ref-driven.
   - `PI-021` — LSP снижает потребность в shell-чтении, но не решает выбор политики A/B.
   - `PI-023` (integration seam) — find-references LSP помогает найти потребителей, но seam-assertion остаётся тестом/сценарием.
   - `PI-025` (pathspec) — LSP не заменяет детерминированную проверку `git diff … -- '*.cs'`.
4. **Добавлен `PI-027` (`proposed`):** LSP — навигация, а не единственный источник evidence; LSP-доступность — информация в профиле окружения gate (не блокер; fallback обязателен). Правки `gate-checklist`/`scenario-evidence`/`report-writing`/`task-decomposition` — зона `architect`.
5. **`process-contract` §6:** минимально выровнен (номер PI + командная гигиена с учётом LSP-first), без изменения инвариантов.
6. **`wave-5-report.md` → `## Ретро процесса`:** добавлен пункт «Пост-ретро, влияние LSP»; обновлены строки «Ссылки на `PI-*`» и «Маршрут ретро». Чужие секции не переписывались.

## Что НЕ менялось (явно)
- `opencode.json` (LSP уже включён — конфиг не требуется менять), `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, продуктовый код/тесты.
- `.opencode/skills/{gate-checklist,task-decomposition,scenario-evidence}/` и роли — **не правились** (эскалация ниже).
- Исторические handoffs `process-master-proposals.md`, `process-master-proposals-implementation-r1.md` — не переписывались.

## Для `architect` (принятие/эскалация)
- **`PI-027`:** принять/отклонить правки `gate-checklist` п.6 (LSP-доступность как информация окружения, не блокер), `scenario-evidence`/`report-writing` (LSP-refs вспомогательные, не единственное evidence), `task-decomposition` (seam-проверка `PI-023` + LSP find-references как помощь, assertion — в тестах).
- **`PI-023`/`PI-024`/`PI-025`** — без изменений, остаются `proposed` к принятию (как было в Wave 5 retro).
- `rules-auditor` **не требуется**: канон `rules.md` не затронут (изменений канона нет).

## Для `verifier`
- Влить `process/lsp-impact-reconcile-r1` в `master` штатным merge; канонический коммит `wave-5-report.md` — за `verifier`. В отчёте волны затронута только секция `## Ретро процесса` (вклад process-master).

## Ограничения
- `csharp-ls` 0.28.0 указан как установленный факт окружения; в этом запуске LSP-запросы к коду не выполнялись (задача — процессная сверка, не навигация). Эффект `PI-026` на поведение агентов — наблюдение в следующих волнах.
- В primary checkout на момент запуска были незакоммиченные EOL-правки (CRLF vs LF); работа велась в изолированном worktree от committed `master@1234a9d`, EOL-шум не затрагивался.
