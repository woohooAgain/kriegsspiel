# Отчёт задачи T-83 — Приёмка C4/C6, сохраняемость и TTY-детерминизм

- **T-83:** приёмка C4/C6, M8 (round-trip per-side, v2→NotSupported), TTY-детерминизм (`docs/projectDocs/todo.md` r15, `:1743-1770`).
- **Волна / ветка волны:** Wave 14 / `wave/14-fs028-ai-doctrine@bf9c6ed` (план r15).
- **Ветка задачи / MR:** `task/T-83-acceptance@3be5580` → merge в ветку волны (коммит `e54b2cb` + handoff `3be5580`).
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-83-r1.md`.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-83-r1` (worktree `/tmp/opencode/ks-verifier-T-83-r1`).
- **База:** `master@8353b0b` (= merge-base ветки волны; сдвига `master` нет — PI-044 не требуется).

## Выполнено (по пунктам «Что сделать»)

1. **`ReportTests` (существующий класс) — C4-формула доставки per-side.** 4 `[Fact]`: `ArrivesAt == EventMinute + T_leg_back(→ ownHQ(side))` для Blue (30) / Red (15) / min-clamp (5); Red-донесение `SourceFaction == Red` и доставляется в `hqZoneRed` (`Facts["tLegBack"]="15"`); `p_report_loss_s` по `CourierPoolBlue/RedReportLossProbability`; Red не сливается с Blue и не меняет `Confidence`. Вспомогательный `NewPerSideState()` (метод) с отдельными `HB`/`HR` и разными плечами.
2. **`PersistenceTests` (существующий класс) — M8/изоляция знания.** 3 `[Fact]`: `RoundTrip_KeepsRedReportsInJournal_WithoutAddingEnemyKnowledge` (Red в `DeliveredReports`, но `state.Knowledge` содержит только Blue-зону `B`); `RoundTrip_PreservesPerSideHqPoolsAndCourierFaction` (два HQ, per-side пулы/вероятности, `Courier.Faction`); `ContinuationAfterLoad_ProducesIdenticalArbiterDecisions` (реальный `Arbiter`, seed 7, `AdvanceTo(420)` — идентичные `EventLog`/`DeliveredReports`/`NewReports`/юниты, есть `OrderDelivered`). Существующий `Deserialize_RejectsLegacyV2Schema_WithVersionInMessage` (v0.4 `SchemaVersion==2` → `NotSupportedException` с версиями `2`/`3`) покрывает v2-отклонение.
3. **`fs028_acceptance.stdin` (новый, 138 байт).** `ОБСТАНОВКА → ЖУРНАЛ → КАРТА (подменю) → ВРЕМЯ ×2 → СОХРАНИТЬ → ЗАГРУЗИТЬ → ВЫЙТИ`; CR + `ESC[B` (9 Enter, 43 стрелки), записан через `script -qec "printf '%b' …"`.
4. **TTY ×2** (одинаковый seed/сценарий) — см. evidence ниже.
5. **PI-043/PI-044** — task-ветка является предком проверяемого merge-состояния; база `master` = merge-base ветки волны, пересборка merge не требуется.

## Изменённые/созданные файлы (только ownership)

`git diff bf9c6ed...HEAD --name-status`:

- `Kriegsspiel.Core.Tests/ReportTests.cs` (M)
- `Kriegsspiel.Core.Tests/PersistenceTests.cs` (M)
- `Kriegsspiel.Console/Fixtures/fs028_acceptance.stdin` (A, новый)
- `docs/projectDocs/reports/handoffs/implementer-T-83-r1.md` (A, процессный handoff)

`Kriegsspiel.Core/Persistence/**` **не менялся** (пусто в diff по `Kriegsspiel.Core`); `Content/**`, `GameLoop.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `*.slnx`/`*.csproj` — не тронуты. Новых типов/проектов нет.

## Проверки (evidence refs; seam-assertion)

Worktree `/tmp/opencode/ks-verifier-T-83-r1`, ветка `verifier/T-83-r1` (merge `task/T-83-acceptance@3be5580`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx` → **Failed: 0, Passed: 294, Skipped: 0, Total: 294** (+7 новых `[Fact]`).
- `dotnet test Kriegsspiel.Core.Tests/… --filter "FullyQualifiedName~ReportTests|FullyQualifiedName~PersistenceTests"` → **Failed: 0, Passed: 46**.
- **Seam (PI-023):** `ContinuationAfterLoad_ProducesIdenticalArbiterDecisions` прогоняет production-путь `Arbiter` (Transmission/Understanding/Execution/Combat/KnowledgeUpdater/ReportFactory) на исходном и загруженном состоянии → идентичные решения; тест **passed**.
- **TTY ×2** (`script`, `--Scenario fs028_ai_doctrine`, fixture `fs028_acceptance.stdin`):
  - оба `RUN_EXIT=0`, `Сценарий завершён.` = 1;
  - `saves/*.json` — `git hash-object` = `6a2dc76ccc206ac4ba451614ef141c91a3c80bce` у обоих (байт-идентичны);
  - нормализованные логи (ANSI/`\r`, `Script started/done`, `Using launch settings…`/хостовый `Console`, имя save-файла) — по 622 строки, `git diff --no-index` пуст;
  - Red-token grep (`2-й батальон противника`, `разъезд противника`, `R_REC`, `R1_INF`, `R2_INF`, `R01`, `R02`, `Курьер R`, `Потеря курьера`) = **0** в обоих; `B01` (Blue-курьер) присутствует; `Сохранено:`/`Сохранение загружено.` по 1.
- **Constraint/pathspec:**
  - `git diff 8353b0b...HEAD --name-only -- AGENTS.md docs/gameDocs/rules.md Content/friction.json Content/reports.json` → **пусто** (и vs `6e9de5d` — пусто);
  - `git diff 8353b0b...HEAD -- '*.cs'` → новых `class|record|struct|interface|enum` нет;
  - `git diff 8353b0b...HEAD --name-only -- '*.slnx' '*.csproj'` → **пусто**;
  - `git merge-base wave/14-fs028-ai-doctrine master` = `8353b0b` (= `master`), `git merge-base --is-ancestor task/T-83-acceptance HEAD` → true.
- **Атрибуция:** `e54b2cb`/`3be5580` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; merge-коммит — `verifier@kriegsspiel.local`. Коммитов в `main`/`master`/чужие ветки нет.

## Верификация (verifier)

- **Вердикт: verified.**
- Замечания/раунды: нет (r1). Единственный дельта-шум — хостовая строка `dotnet run` (`Using launch settings…` + `Console`) в одном прогоне; после её нормализации логи байт-идентичны; на игровой вывод не влияет.
- Merge в ветку волны: **выполнен** — `verifier/T-83-r1` (`--no-ff task/T-83-acceptance@3be5580`), затем `wave/14-fs028-ai-doctrine` fast-forward на `verifier/T-83-r1`.
- Post-merge сборка/старт: build 0/0, tests 294/294, TTY ×2 — зелёные.

## Соответствие критериям «Готово, если»

- [x] C4-формула доставки подтверждена для обеих сторон; Red-донесение `SourceFaction == Red`, доставляется в `hqZoneRed`.
- [x] M8: round-trip per-side (два HQ, пулы, сторона курьера); v2-сейв отклоняется; схема v3.
- [x] Save/load не добавляет enemy-знание в `state.Knowledge`; продолжение детерминировано.
- [x] TTY ×2 детерминирован; `fs028_acceptance.stdin` закоммичен; экраны игрока без Red-донесений/логистики.
- [x] Новых типов/проектов нет; build/test зелёные.

## Процесс (трение)

- **Низко:** хостовая строка `dotnet run` (`Console`) появляется недетерминированно в cold/warm-прогоне; при сравнении логов её нужно нормализовать дополнительно к ANSI/`\r`. На детерминизм игры не влияет, но добавляет шум в evidence TTY.
- **Низко:** `saves/` содержит `DateTime.UtcNow` в имени файла — детерминизм save-JSON проверялся по содержимому (git-hash), имя нормализовалось.

## Заметки / tech-debt

- Новых `TD-*` нет: всё в scope `T-83`. TD-005/TD-007/TD-010 не расширялись (детерминизм id и Arbiter-continuation подтверждены). Расширенная C5-проверка экранов — `T-82` (verified).
