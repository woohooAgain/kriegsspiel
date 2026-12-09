# Отчёт задачи T-79 — Модель знания и детерминированная доктрина соперника (Wave 14)

- **T-79:** `docs/projectDocs/todo.md` r15, `:1631-1658` (Wave 14, FS-028 C3/C6).
- **Волна / ветка волны:** Wave 14 / `wave/14-fs028-ai-doctrine@8353b0b` (база; после merge — fast-forward до `verifier/T-79-r1`).
- **Ветка задачи / MR:** `task/T-79-ai-knowledge-v05@2a5cb8e`; handoff `docs/projectDocs/reports/handoffs/implementer-T-79-r1.md` (`2a5cb8e`).
- **Раунды:** r1 — handoff `implementer-T-79-r1.md`, дельты нет.
- **Финализировал и закоммитил отчёт (verifier, после проверок):** `verifier/T-79-r1` (база `8353b0b`, merge `277f0d3`, отчёт — коммит на этой ветке; ветка волны fast-forward до неё).
- **Спека/канон:** FS-028 v0.5 `C1–C6` ↔ M1–M8 (impact-list `rules-auditor-enemy-hq-r1.md` §6/§7.3); `rules.md` v0.5; gate `verifier-gate-fs028-r2.md` (`gate_passed`).

## Выполнено (по пунктам «Что сделать»)

1. **Расширение view-моделей (без новых типов).** `EnemyObservation` получил `SourceFaction`, `ReportKind`, `DeliveryMinute`, вычисляемые `Age(int)` и `Presence` (переиспользован существующий enum `KnowledgePresence`); `FromReport` сохранён и заполняет новые поля. `EnemyUnitView` получил `CurrentIntent`/`CurrentTargetZoneId`/`CurrentForbiddenZoneId`/`CurrentDeadline`/`CurrentOutcome`, заполняются из `Unit.EffectiveOrder` в `From(Unit, IGameRules)` (сигнатура сохранена).
2. **Картина только по своим наблюдениям.** `EnemyDoctrine.Author` строит `picture` (зона → presence/expected/age/confidence) исключительно из `input.Observations` c `SourceFaction == input.Faction`; статическая карта/цели — как раньше; скрытое состояние противника не читается (вход не содержит `GameState`/`Unit`/`Zone`).
3. **Детерминированное распределение по целевым зонам.** Жадное распределение по «дефициту» (`weight`-доля от боеспособных + надбавка за наблюдённую угрозу), tie-break `(gap desc, weight desc, zoneId, unitId)` без RNG. Резерв (HQ/небоеспособные) держит узел; `recon`-юнит при неизвестной/угрожаемой смежной зоне выбирает `recon`, а не слепой `move`.
4. **Экономия приказов.** Эквивалентный действующий приказ (intent+target+forbidden, не failed/expired) не дублируется; failed/просроченный (`FailedRejected`/`deadline < minute`) переотправляется; порядок обхода `unitId`, id `enemy:<minute>:<unitId>` (TD-007).
5. **Допустимые интенты/цели/дедлайн.** Только `move`/`hold`/`recon`; `targetZone` — существующий узел; `forbiddenZone` — сильнейшая наблюдённая угроза (не target/start); `deadline = min(minute + 2×TurnMinutes, EndMinute)`; `IsValidOrder` сохранён.
6. **Тесты (`EnemyDoctrineTests`).** hidden-truth инвариант (расширен), позитивное Red-наблюдение меняет план, изоляция чужих (Blue) наблюдений, no-data→recon, распределение по ≥2 целевым зонам, no-duplicate, reissue после failure/просрочки, детерминизм, presence empty/no-data, `Input_DoesNotExposeHiddenTruthTypes` (включая новые члены view), сохранён `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated`.

## Изменённые/созданные файлы (только ownership)

`git diff --name-only 8353b0b...HEAD` (дерево merge-коммита `277f0d3`):

- `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
- `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`
- Handoff `docs/projectDocs/reports/handoffs/implementer-T-79-r1.md` (процессный file-first артефакт).

Строго в ownership карточки: `Kriegsspiel.Console/**`, `Content/**`, `Kriegsspiel.Core/Arbitration/{Arbiter,ExecutionResolver,...}.cs`, `AGENTS.md`, `docs/gameDocs/rules.md`, `docs/projectDocs/todo.md` — не менялись. Новых типов/проектов нет.

## Проверки (evidence refs)

Worktree `/tmp/opencode/ks-verifier-T-79-r1`, дерево merge-коммита `277f0d3` (= `wave/14-fs028-ai-doctrine@8353b0b` + `task/T-79-ai-knowledge-v05@2a5cb8e`):

- `dotnet build Kriegsspiel.slnx` → **Build succeeded. 0 Warning(s), 0 Error(s)**.
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests"` (в task-ветке до merge) → **Failed: 0, Passed: 14, Skipped: 0**.
- `dotnet test Kriegsspiel.slnx --no-build` → **Failed: 0, Passed: 279, Skipped: 0, Total: 279**.
- **Pathspec / negative-list (`8353b0b...HEAD`):**
  - `git diff … --unified=0 -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'` → пусто (новых объявлений типов нет).
  - `git diff … --name-only -- '*.slnx' '*.csproj'` → пусто (проекты не менялись).
  - `git diff … --name-only -- Content/friction.json Content/reports.json AGENTS.md docs/gameDocs/rules.md` → пусто.
  - `grep -nE 'Random|NextInt|_random' EnemyDoctrine.cs` → только конструктор `EnemyDoctrine(IGameRules, IRandomSource)` (валидация non-null); RNG в `Author` не потребляется (TD-010).
- **Атрибуция:** `2a5cb8e`/`c25ff6e` — author/committer `implementer@kriegsspiel.local`; merge `277f0d3` — `verifier@kriegsspiel.local` + trailer `Made-by-Agent: verifier` (родители `8353b0b` + `2a5cb8e`); отчёт — `verifier@kriegsspiel.local`. Коммитов в чужие ветки нет.

### C3/C6 (покрытие)

- **C3 (знание только из своих донесений/изоляция):** `EnemyDoctrine.BuildPicture` фильтрует `SourceFaction == input.Faction`; `Author_IgnoresObservationsFromOtherFaction` (Blue-наблюдение не влияет на Red-план); `Author_DoesNotDependOnHiddenTruth` (сдвиг скрытой Blue-позиции/`PresentUnitIds` не меняет `Order`); `Author_DeliveringRedObservation_ChangesPlan` (позитивное Red-наблюдение меняет план); `Input_DoesNotExposeHiddenTruthTypes` (reflection по `EnemyDoctrineInput` — нет `GameState`/`Unit`/`Zone`; новые члены view присутствуют).
- **C6 (детерминизм/id):** `Author_SameSeed_IsDeterministic` + `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated` (два прогона идентичны); `Author_OnCommandPhase_ProducesOnlyV04IntentsWithValidTargets` проверяет `Id == enemy:360:<unitId>`, `Deadline == 360 + 2×30 = 420`; RNG не потребляется.
- **Модель «известно/пусто/нет данных» + recon:** `EnemyObservation_Presence_DistinguishesEmptyFromNoData` (`Empty` при confidence ≥ 2 и strength 0; `NoData` при confidence 1); `Author_UnknownAdjacentZone_ChoosesRecon_NotBlindMove` (нет данных → `Recon` в смежную зону, не слепой `Move`).
- **Распределение/резерв:** `Author_DistributesUnitsAcrossTargetZones` (B/C веса 0.5 — линия распределяется на 2 target-зоны); HQ/небоеспособные — `Hold` в своей зоне.
- **No-duplicate / reissue:** `Author_EquivalentEffectiveOrder_IsNotDuplicated` (эквивалентный действующий приказ не дублируется); `Author_FailedOrExpiredOrder_IsReissued` (`FailedRejected` и `deadline < minute` → переотправка).

## Верификация (verifier)

- **Вердикт:** `verified`.
- **Замечания/раунды:** нет; дельта r1 отсутствует.
- **Ownership:** соблюдён строго (см. «Изменённые файлы»); `EnemyDoctrine.cs` + `EnemyDoctrineTests.cs` (+ handoff вне продуктового кода). Вне ownership/`Console`/`Content`/`AGENTS.md`/`rules.md`/`todo.md` не тронуто; новых типов/проектов нет.
- **Merge в ветку волны:** выполнен `--no-ff`: merge-коммит `277f0d3` (родители `8353b0b` + `2a5cb8e`) на `verifier/T-79-r1`; ветка `wave/14-fs028-ai-doctrine` fast-forward до `verifier/T-79-r1` (refs — в Status Envelope).
- **Post-merge сборка/старт (в контексте ветки волны):** build 0/0; test 279/279.

## Процесс (трение)

- Низкое: ветка волны `wave/14-fs028-ai-doctrine` занята worktree `/tmp/opencode/ks-wave14-fs028-ai-doctrine` (clean, `@8353b0b`) — merge выполнен на `verifier/T-79-r1` с последующим fast-forward ветки волны (прецедент `T-78`/`T-87`).
- Низкое: карточка перечисляет новые члены без явного распределения по `EnemyObservation`/`EnemyUnitView`; трактовка — `SourceFaction`/`ReportKind`/`Age` на наблюдении, `Current*` на view (зафиксировано в handoff §7).

## Заметки / tech-debt

- Новых `TD-*` нет: всё в scope `T-79`. TD-007 (детерминированные id `enemy:<minute>:<unitId>`) и TD-010 (RNG не потребляется для порядка/плана) подтверждены; сами TD не закрываются (вне scope).
- Production-wiring `Observations` из `DeliveredReports` и скрытие Red-донесений игроку — scope `T-81`/`T-82` (владеют `GameLoop`/экранами); в T-79 сознательно не трогалось.
