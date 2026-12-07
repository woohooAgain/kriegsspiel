# Handoff: triage Wave 8 (W8-1) → T-72

- **Роль:** `architect`
- **Ветка/коммит:** `arch/wave8-triage-r1` (worktree `/tmp/opencode/ks-arch-wave8-triage-r1`)
- **База:** `wave/8-cleanup-docs@d1d50a6`; продуктовая база волны — `master@c613f50358d1735ee21ccff0b93b9486dd76ba4b` (не продвинут).
- **План:** `docs/projectDocs/todo.md` r9 — triage-раздел «Triage Wave 8 (wave-верификация r1, блокер W8-1)», сценарий/критерий волны 8, карточка `T-72`, launch-план r9.
- **Вход:** `docs/projectDocs/reports/wave-8-report.md` @ `verifier/wave8-mainline-merge-r1@cceddfb` §W8-1; `task-T-65-extended-scaffolding-removal.md` («Заметки / tech-debt»); `task-T-66-docs-v04.md`.
- **Вердикт triage:** residual W8-1 подтверждён и расширен в пределах того же класса причин; owning-задача — `T-72` (следующий свободный ID; `T-67` занят в незамерженных ветках).
- **`rules.md`/`AGENTS.md`:** не изменялись.

## Scope T-72

Входит:

1. `fact key`/противоречия на production-пути: домен knowledge, `Report.FactKey`, фабрика, резолверы, persistence DTO, Console renderers (`Situation`/`Report`/`Map`/`MapCommand`), `ReportTemplates`/`Content/reports.json` (`factKey`), `FrictionTable.Recon.FactKeyWindowMinutes`/`ContentLoader`.
2. residual `ReportKind`: `CivilianRumor`, `Interrogation`, `Loss`, `Contradiction`, **`CombatResult`** (architect decision: не v0.4-триггер; Contact при начале боя).
3. residual `GameEvent`: `EdgeDestroyed`, `CamouflageRevealed`, `GuardRelieved`, `OrderSuperseded`, `ZoneControlChanged`.
4. конфигурация: оставить только production-читаемые v0.4-ключи; удалить `orders.*`, `recon.*`, `combat.lethality*`, `combat.ammoConsumptionPerTick`, `reports.*` (кроме фактически читаемых; после приведения `StatusReport` к `T_leg_back` `reports`-секция удаляется), dead `Hq`-ключи; `ContentLoader`/`FrictionTable`/`AmbiguityScorer`-перегрузки с `FrictionTable`.
5. `ExecutionResolver.StatusReport`: `deliveryMinute = eventMinute + T_leg_back` (`rules.md:82`) вместо `baseDelayMinutes + jitter` — обязательное следствие удаления non-canonical ключей.
6. `TD-003`: `Scenario.VictoryThreshold`/`Objective.VictoryThreshold` (extended-поле, адресовано `T-65`).

Не входит (зафиксировано в todo.md и BLOCKERS):

- `TD-001` — non-zone `PreserveStrength`/`ObjectiveType.*` в `crossing_01` против zone-only `rules.md §7`: нужна трактовка `rules-auditor`.
- `TD-004`, `TD-005`, `TD-007`, `TD-010` — другие причины/решения, не residual W8-1.
- `Order`-поля (`TargetObjectId`/`TargetUnitId`/`TargetEdgeId`/`ReportBy`/`OriginalText`/`Explanation`/`IssuerId`/`VaguePatterns`) и `CommanderTraits.Caution/Professionalism` — dormant legacy API, не входят в перечень W8-1; отдельное решение (не закрывать заметкой, если понадобится — новый `T-*`).
- `UnderstandingOptions`/`AmbiguityBreakdown`-компоненты/`OrderScoringContext` — не входят в W8-1; удаление перегрузок `AmbiguityScorer` с `FrictionTable` обязательно только потому, что удаляется `FrictionTable.Orders`.

## Ownership и зависимости

- Полный список файлов — в карточке `T-72` (`todo.md`). Ownership сквозной: `Kriegsspiel.Core/**` (Domain/Content/Contracts/Orders/Reporting/Arbitration/Persistence), `Kriegsspiel.Console/Commands/**`, `Kriegsspiel.Core.Tests/**` (перечисленные классы + `Fixtures/TestContent.cs`), `Content/friction.json`, `Content/reports.json`.
- Запрещено: `AGENTS.md`, `rules.md`, `todo.md`, docs, `tech-debt.md`, `Content/scenarios/**`, `Console/Startup/**`, `appsettings.json`, `Fixtures/*.stdin`, прочие тесты; новые типы/проекты.
- Зависимости: `T-65` (merged, `d1d50a6`); `T-66` не блокирует. Task-ветка: `task/T-72-<kebab-slug>` от `wave/8-cleanup-docs@d1d50a6`; merge — per-task `verifier` в ветку волны, затем повторная wave-проверка.

## Machine-checkable критерии (кратко; полный список — карточка/сценарий)

- negative-list greps: `FactKey|factKey|Conflicting|OnlyConflicting|KnowledgeClaim|\.Versions\b|Contradiction`; `ReportKind.(CivilianRumor|Interrogation|Loss|Contradiction|CombatResult)`/`"…"`; `EdgeDestroyed|CamouflageRevealed|GuardRelieved|OrderSuperseded|ZoneControlChanged`; удалённые config-ключи; `VictoryThreshold`; `OrderParameters|ReconParameters|ReportParameters|…`.
- exact tests: `Enum.GetNames<ReportKind>()` = `Status, Contact, Request, Arrival, Impossible, QueryAnswer, Silence, Recon`; exact key-set `Content/friction.json`; `Content/reports.json` без `factKey`/residual kinds; `DeliveryMinute == EventMinute + T_leg_back` для Arrival/Status/Contact; knowledge без versions/merging.
- pathspec: нет новых проектов/типов; `AGENTS.md`/`rules.md` без изменений.
- smoke: TTY `test_01` из fixture, exit 0, `Сценарий завершён.`; два прогона — идентичные `saves/*.json` (регрессия `T-67`).

## Риски / замечания

- **T-67 пересечение:** `T-67` детерминировал `Report.FactKey`; после `T-72` `FactKey` удаляется, поэтому проверки `FactKey` в `ReportTests`/`PersistenceTests` переписываются. Детерминизм `Report.Id`/`EffectiveOrder.Id`/курьера/saved JSON сохраняется.
- **Поведение доставки:** `StatusReport` начнёт доставляться по `T_leg_back`, а не `20+jitter`; это канон (`rules.md:82`), но затрагивает интеграционные ожидания — тесты обновить, не сохранять legacy.
- **TD-001** остаётся блокером `wave_passed` до заключения `rules-auditor`; `T-72` его не трогает.
