# Handoff: implementer — T-79 (модель знания и детерминированная доктрина соперника)

- **Роль:** implementer
- **Target:** `T-79` (Wave 14, FS-028, C3/C6)
- **Раунд:** r1
- **Дата:** 09.12.26
- **Ветка/worktree:** `task/T-79-ai-knowledge-v05` / `/tmp/opencode/ks-implementer-T-79-v05-r1`
- **База:** `wave/14-fs028-ai-doctrine@8353b0b` (= `master@8353b0b`, Wave 13/T-87 влита)
- **Коммиты:** `c25ff6e` (реализация; handoff — отдельным коммитом этой же ветки)
- **MR:** `task/T-79-ai-knowledge-v05` → `wave/14-fs028-ai-doctrine`

## 1. Закрываемые пункты карточки (Что сделать)

1. **Расширение view-моделей (без новых типов).** `EnemyUnitView` получил `CurrentIntent`/`CurrentTargetZoneId`/`CurrentForbiddenZoneId`/`CurrentDeadline`/`CurrentOutcome`, заполняются из `Unit.EffectiveOrder` в `EnemyUnitView.From(Unit, IGameRules)` (сигнатура сохранена). `EnemyObservation` получил `SourceFaction`, `ReportKind`, `DeliveryMinute`, вычисляемый `Age(int currentMinute)` и вычисляемый `Presence` (`NoData`/`Empty`/`Occupied`, переиспользован существующий enum `KnowledgePresence`); `EnemyObservation.FromReport` сохранён и заполняет новые поля.
2. **Картина только по своим наблюдениям.** `EnemyDoctrine.Author` строит `picture` (зона → presence/expected/age/confidence) исключительно из `input.Observations` с `SourceFaction == input.Faction`; статическая карта/цели — как раньше; скрытое состояние противника не читается (вход не содержит `GameState`/`Unit`/`Zone`).
3. **Детерминированное распределение по целевым зонам.** Вместо выбора одной primary-цели юниты распределяются жадно по «дефициту» (`weight`-доля от числа боеспособных + надбавка за наблюдённую угрозу); tie-break `(gap desc, weight desc, zoneId, unitId)` без RNG. Резерв (HQ/небоеспособные) держит узел; `recon`-юнит при неизвестной/угрожаемой смежной зоне выбирает `recon`, а не слепой `move`.
4. **Экономия приказов.** Эквивалентный действующий приказ (intent+target+forbidden, не failed/expired) не дублируется; failed/просроченный (`FailedRejected`/`deadline < minute`) переотправляется; порядок обхода `unitId`, id `enemy:<minute>:<unitId>` (TD-007).
5. **Допустимые интенты/цели/дедлайн.** Только `move`/`hold`/`recon`; `targetZone` — существующий узел; `forbiddenZone` — сильнейшая наблюдённая угроза (не target/start); `deadline = min(minute + 2×TurnMinutes, EndMinute)`; `IsValidOrder` сохранён.
6. **Тесты (`EnemyDoctrineTests`).** hidden-truth инвариант (расширен), позитивное Red-наблюдение меняет план, изоляция чужих (Blue) наблюдений, no-data→recon, распределение по ≥2 целевым зонам, no-duplicate, reissue после failure/просрочки, детерминизм, presence empty/no-data, `Input_DoesNotExposeHiddenTruthTypes` (включая новые члены view), сохранён `FullRun_Test01_IsDeterministic_AndVictoryIsEvaluated`.

## 2. Изменённые/созданные файлы (ownership)

- `Kriegsspiel.Core/Arbitration/EnemyDoctrine.cs`
- `Kriegsspiel.Core.Tests/EnemyDoctrineTests.cs`

Других продуктовых файлов не трогал. `GameLoop.AuthorEnemyOrders` (production wiring `Observations`) — вне ownership (`T-81`); конструктор `EnemyDoctrine(IGameRules, IRandomSource)` сохранён для совместимости.

## 3. Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → **Build succeeded**, 0 Warning(s), 0 Error(s).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~EnemyDoctrineTests"` → **14 passed**, 0 failed.
- `dotnet test Kriegsspiel.slnx` → **279 passed**, 0 failed, 0 skipped.
- `git diff wave/14-fs028-ai-doctrine...HEAD -- '*.cs' | grep -E '^\+[^+].*\b(class|record|struct|interface|enum)\b'` → пусто (новых объявлений типов нет).
- `git diff wave/14-fs028-ai-doctrine...HEAD --name-only -- '*.slnx' '*.csproj'` → пусто.
- `git diff wave/14-fs028-ai-doctrine...HEAD --name-only` → только два owned-файла.

## 4. Решения/ограничения

- **RNG не используется** для порядка/плана (TD-010): `IRandomSource` в конструкторе только валидируется на non-null (совместимость API с `T-81`/`GameLoop`); детерминизм достигается сортировками `(weight, zoneId, unitId)`.
- **Эквивалентность приказа** трактует `deadline` как «не истёк» (а не точное равенство), поскольку `deadline` пересчитывается каждую CommandPhase; сравнение идёт по intent+target+forbidden и отсутствию failure/expiry.
- **Presence:** `EstimatedStrength > 0` → `Occupied`; `0` и `confidence >= 2` → `Empty`; `0` и `confidence == 1` (неуверенный recon) → `NoData` (не трактуем провал разведки как «пусто»).
- Новых типов/проектов/конфиг-ключей нет; `AGENTS.md`/`rules.md`/`todo.md` не менялись.

## 5. Статус

`ready_for_verifier` (T-79). Проверки карточки выполнены; C3/C6-инварианты подтверждены тестами.

## 6. TD-предложения

- Нет новых TD. TD-007 (детерминированные id) и TD-010 (RNG-контракт) подтверждены: id `enemy:<minute>:<unitId>`, RNG не потребляется.

## 7. Процесс (трение)

- **Неоднозначность карточки:** список новых членов (`SourceFaction`/`ReportKind`/`Age` + `Current*`) не указывает, какому record что принадлежит; отнёс `SourceFaction`/`ReportKind`/`Age` к `EnemyObservation`, `Current*` — к `EnemyUnitView`. Также для no-duplicate понадобился `CurrentForbiddenZoneId` сверх перечисленных `Current*` (добавлен как член, не тип).
- **Проверка «нет новых типов»** чувствительна к reorder блоков: перенос `EnemyZoneView` дал ложное `+record`. Вернул исходный порядок объявлений, чтобы pathspec-grep оставался пустым.
- **Стоимость:** низкая; discovery не требовался (refs переданы, gate r2 прочитан по ветке).
