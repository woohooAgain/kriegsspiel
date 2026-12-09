# Handoff implementer — T-83 (Wave 14, FS-028)

- **Раунд:** 1.
- **Target:** `T-83` — приёмка C4/C6, сохраняемость и TTY-детерминизм (`docs/projectDocs/todo.md` r15, `:1743-1770`).
- **Волна / база:** Wave 14 / `wave/14-fs028-ai-doctrine@bf9c6ed` (T-79–T-82 влиты; план r15).
- **Ветка задачи / коммит:** `task/T-83-acceptance@e54b2cb` (код + fixture); handoff — отдельный коммит в этой же ветке.
- **Worktree:** `/tmp/opencode/ks-implementer-T-83-r1` (только эта ветка; primary checkout не трогался).
- **MR:** ветка задачи → `wave/14-fs028-ai-doctrine` (merge выполняет `verifier`, не `implementer`).
- **Спека/канон:** FS-028 v0.5 C4/C6, §6, «Сценарии использования» 5; `rules.md` v0.5 §1 п.1/п.6, §4, §6; impact-list M5/M7/M8; PI-042/PI-043/PI-044; PI-024.

## Что сделано (по пунктам «Что сделать»)

1. **`ReportTests` (существующий класс) — C4-формула доставки по стороне.** Добавлены 4 `[Fact]`:
   - `Delivery_ArrivesAt_EqualsEventMinutePlusLegBack_ToOwnSideHq` — при разных HQ (`HqZoneBlueId=HB`, `HqZoneRedId=HR`) `ResolveLegBackMinutes` = 30 (Blue→HB), 15 (Red→HR), 5 (min-clamp); `Report.ArrivesAt == EventMinute + T_leg_back(→ ownHQ(side))` для обеих сторон; плечи Blue≠Red.
   - `Delivery_RedReport_KeepsSourceFaction_AndUsesRedHqLegBack` — Red-донесение доставляется с `SourceFaction == Red`, `ArrivesAt - EventMinute == 15 == T_leg_back(→hqZoneRed)`, `Facts["tLegBack"]="15"`, не равно Blue-плечу.
   - `Delivery_ReportLoss_UsesPerSideProbability` — при `CourierPoolBlueReportLossProbability=0`, `CourierPoolRedReportLossProbability=1` Red-донесение уходит в `LostReports`, Blue — в `InTransitReports` (`p_report_loss_s` по `courierPool.blue/red`).
   - `Delivery_RedReport_DoesNotMergeWithBlue_AndKeepsConfidence` — Blue и Red донесения остаются раздельными (2 уникальных id), `SourceFaction` и `Confidence` не сливаются/не меняются.
   - Вспомогательный `NewPerSideState()` (метод, не тип) с отдельными `HB`/`HR` и разными плечами.
2. **`PersistenceTests` (существующий класс) — M8/изоляция знания.** Добавлены 3 `[Fact]`:
   - `RoundTrip_KeepsRedReportsInJournal_WithoutAddingEnemyKnowledge` — после save/load `DeliveredReports` содержит Blue и Red (`SourceFaction`, `Confidence` сохранены), Red-донесение есть в общем журнале, но `state.Knowledge` содержит только Blue-зону `B` (зона `R` Red-донесения не появилась) — enemy-знание не добавляется.
   - `RoundTrip_PreservesPerSideHqPoolsAndCourierFaction` — round-trip сохраняет `HqZoneBlueId="HB"`/`HqZoneRedId="HR"`, per-side `CourierPool*Count`/`*Probability`, `Courier.Faction` (B01 Blue, R01 Red).
   - `ContinuationAfterLoad_ProducesIdenticalArbiterDecisions` — реальный `Arbiter` (`TransmissionResolver`/`UnderstandingResolver`/`ExecutionResolver`/`CombatResolver`/`KnowledgeUpdater`/`ReportFactory`, seed 7) на исходном и загруженном состоянии после `AdvanceTo(420)` даёт идентичные `EventLog`, `DeliveredReports`, `NewReports` и состояние юнитов; подтверждён `OrderDelivered` (нетривиальное решение).
   - Существующий `Deserialize_RejectsLegacyV2Schema_WithVersionInMessage` (v0.4 `SchemaVersion==2` → `NotSupportedException` с версиями `2`/`3`) не менялся — требование M8 «v2-сейв отклоняется с сообщением» уже покрыто.
3. **`fs028_acceptance.stdin` (новый, 138 байт).** Точная последовательность (main-меню индексы 0..8, каждый `SelectionPrompt` сбрасывается на index 0; `КАРТА` открывает подменю `MapCommand` с 8 пунктами `ВЫХОД` index 7):
   `ОБСТАНОВКА (Enter) → ЖУРНАЛ (4×↓ Enter) → КАРТА (↓ Enter) → ВЫХОД в подменю КАРТЫ (7×↓ Enter) → ВРЕМЯ (5×↓ Enter) → ВРЕМЯ (5×↓ Enter) → СОХРАНИТЬ (6×↓ Enter) → ЗАГРУЗИТЬ (7×↓ Enter) → ВЫЙТИ (8×↓ Enter)`. Файл — CR + `ESC[B` (9 Enter, 43 стрелки), записан через `script -qec "printf '%b' … > fixture"` (как в T-81).
4. **TTY ×2 (одинаковый seed/сценарий).** `--Scenario fs028_ai_doctrine`; оба прогона `EXIT 0`, финал `Сценарий завершён.` (по 1). После нормализации (снятие ANSI/`\r`, удаление `Script started/done on …`, замена `saves/<timestamp>.json` → `saves/SAVE.json`) тела логов идентичны (по 634 строки, `git diff --no-index` = пусто). `saves/*.json` обоих прогонов **байт-идентичны** (одинаковый git-hash `6a2dc76…`). Экраны игрока без Red-донесений/логистики (grep Red-токенов = 0; Blue-логистика `B01` видна).
5. **PI-043/PI-044 (по карточке — только отразить, код не менять).** Это меры `verifier`/wave-merge, на этапе `implementer` неприменимы: `task/T-83-acceptance` ещё не влита в ветку волны; `git merge-base --is-ancestor <report-commit> <wave-tip>` и пересборку merge при сдвиге `master` выполняет `verifier`. В handoff зафиксировано; `master`/`wave`/`main` не менялись.

## Изменённые/созданные файлы (только ownership)

`git diff bf9c6ed --name-status` (task-база → task-tip `e54b2cb`):

- `Kriegsspiel.Core.Tests/ReportTests.cs` (M)
- `Kriegsspiel.Core.Tests/PersistenceTests.cs` (M)
- `Kriegsspiel.Console/Fixtures/fs028_acceptance.stdin` (A, новый)
- `docs/projectDocs/reports/handoffs/implementer-T-83-r1.md` (A, процессный file-first артефакт; отдельный коммит)

`Kriegsspiel.Core/Persistence/**` **не менялся** — несоответствий M8 после `T-87` не выявлено (схема v3, per-side round-trip уже работают). Вне ownership (`Kriegsspiel.Core/**` кроме тестов, `Kriegsspiel.Console/**` кроме нового fixture, `Content/**`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md`, `*.slnx`/`*.csproj`) не тронуто. Новых типов/проектов нет.

## Проверки (команды → результаты, refs)

Worktree `/tmp/opencode/ks-implementer-T-83-r1`, ветка `task/T-83-acceptance@e54b2cb` (+ handoff-коммит):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.slnx` → **Failed: 0, Passed: 294, Skipped: 0, Total: 294** (было 287; +7 новых `[Fact]`).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ReportTests|FullyQualifiedName~PersistenceTests"` → **Failed: 0, Passed: 46, Skipped: 0**.
- **TTY ×2** `script -qec "stty cols 140 rows 45; timeout 120 dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario fs028_ai_doctrine" < Kriegsspiel.Console/Fixtures/fs028_acceptance.stdin`:
  - логи `/tmp/opencode/fs028-accept-1.log`, `/tmp/opencode/fs028-accept-2.log`; оба `RUN_EXIT=0`, `Сценарий завершён.` = 1;
  - save-файлы: `saves/20261209_122116.json` (run1), `saves/20261209_122129.json` (run2); `git diff --no-index` пуст, `git hash-object` = `6a2dc76ccc206ac4ba451614ef141c91a3c80bce` у обоих;
  - нормализованные логи `/tmp/opencode/fs028-accept-{1,2}.norm` — по 634 строки, `git diff --no-index` = пусто;
  - Red-token grep (`2-й батальон противника`, `разъезд противника`, `R_REC`, `R1_INF`, `R2_INF`, `R01`, `R02`, `Курьер R`, `Потеря курьера`) по обоим логам = **0**; `B01` (Blue-курьер) присутствует; `Сохранено: saves/SAVE.json` и `Сохранение загружено.` по 1.
- **Constraint/pathspec:**
  - `git diff 6e9de5d...HEAD -- '*.cs'` → новых объявлений `class|record|struct|interface|enum` нет (только тела тестовых методов).
  - `git diff 6e9de5d...HEAD --name-only -- AGENTS.md docs/gameDocs/rules.md Content/friction.json Content/reports.json` → **пусто**.
  - `git diff 6e9de5d...HEAD --name-only -- '*.slnx' '*.csproj'` → **пусто**.
  - `git merge-base --is-ancestor 6e9de5d HEAD` → true (база v0.5 — предок).
- **Атрибуция:** коммит `e54b2cb` — author/committer `implementer@kriegsspiel.local` + trailer `Made-by-Agent: implementer`; handoff-коммит — та же identity. Коммитов в `main`/ветку волны/чужие ветки нет.

## Соответствие критериям `Готово, если`

- [x] C4-формула доставки подтверждена для обеих сторон (`ArrivesAt == EventMinute + T_leg_back(→ ownHQ(side))`); Red-донесение `SourceFaction == Red` и доставляется по плечу `hqZoneRed`.
- [x] M8: round-trip per-side (2 HQ, пулы, `Courier.Faction`); v2-сейв отклоняется (`Deserialize_RejectsLegacyV2Schema_WithVersionInMessage`); схема v3 (`PersistenceSchema.CurrentVersion == 3`).
- [x] Save/load не добавляет enemy-знание в `state.Knowledge` (Red-донесение в журнале, знание Blue-only); продолжение после load детерминировано (Arbiter-решения идентичны).
- [x] TTY ×2 детерминирован (логи и save-JSON идентичны); `fs028_acceptance.stdin` закоммичен; экраны игрока без Red-донесений/логистики.
- [x] Новых типов/проектов нет; build/test зелёные.

## Статус

`ready_for_verifier`. Замечаний предыдущих раундов нет (r1). Merge в `wave/14-fs028-ai-doctrine` — `verifier`.

## Заметки / TD

- Новых `TD-*` нет: всё в scope `T-83`. TD-005 (`ResolveContact`) не расширялся; TD-007/TD-010 проверены детерминизмом (Arbiter continuation, id `enemy:<minute>:<unitId>` не затрагивались).
- `fs028_ai_doctrine` в приёмке на первых 60 игровых минут не порождает Blue-приказов (только навигация + `ВРЕМЯ`): ОБСТАНОВКА/ЖУРНАЛ/КАРТА на 06:00 пусты, Red-утечки нет; после `ВРЕМЯ` staff-panel (`RenderCompact`/Blue-фильтр T-82) также без Red. Расширенная C5-проверка экранов — `T-82` (verified), здесь регрессия подтверждена.

## Процесс (трение)

- **Низко:** карточная TTY-последовательность не учитывает, что `КАРТА` открывает подменю `MapCommand` (8 пунктов) — в fixture добавлен шаг `ВЫХОД` (7×↓) внутри подменю; точная последовательность зафиксирована выше (как в T-81).
- **Низко:** бинарный fixture записан через `script -qec "printf '%b' … > fixture"` (внешняя команда остаётся `script *`); размер 138 байт проверен `git cat-file -s`.
- **Низко:** `saves/*.json` содержат `DateTime.UtcNow` в имени файла (`JsonSaveStore`), поэтому детерминизм сравнивался после нормализации имени (по карточке); содержимое байт-идентично. `LatestSavePath` при последовательных прогонах выбирает собственный save каждого прогона — load детерминирован.
- **Низко:** «suite 294» включает +7 новых `[Fact]` (4 в `ReportTests`, 3 в `PersistenceTests`); существующие тесты не переписывались/не удалялись.
