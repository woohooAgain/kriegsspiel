# Отчёт задачи T-56a — приведение статус-токена `ExecutionResolver` к `"FailedRejected"`

- **T-56a:** `ExecutionResolver.FailOrder` и `ExecutionResolverTests` под `rules.md §7` (три статуса; `Failed/Rejected` — единый бакет; канонический код-токен `"FailedRejected"`); ревью T-56 A2 / `rules-auditor-A2-status-string-r1.md §5–6.2`; `rules.md` не меняется.
- **Волна / ветка волны:** Wave 6 (G1b), `wave/6-v04-core-mechanics` (база до merge `0c00059`, план r7).
- **Ветка задачи / MR:** `task/T-56a-execution-status-token` @ `f5c1601`; worktree implementer `/tmp/opencode/ks-implementer-T-56a-r1`; MR не создавался (передача по refs ветки), per-task merge выполнил `verifier`.
- **Раунды:** r1 — `docs/projectDocs/reports/handoffs/implementer-T-56a-r1.md` (`f5c1601`, verified + merged).
- **Финализировал и закоммитил отчёт (verifier, после проверок):** этот коммит в `wave/6-v04-core-mechanics` (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`).

## Выполнено (по пунктам «Что сделать»)
1. `ExecutionResolver.FailOrder`: `order.Outcome = "Failed/Rejected"` → `order.Outcome = "FailedRejected"`. Остальная логика `FailOrder` (удаление маршрута, сброс `EffectiveOrder`/`EffectiveOrderId`/`CurrentOrderId`/`PendingOrder`/`Posture`, `StatusReport(Impossible)`) не изменена.
2. `ExecutionResolverTests`:
   - `ImpossibleReport_CarriesHonestyDistortedOwnStrengthAndZeroEnemy` — добавлен assert `state.EffectiveOrders[order.Id].Outcome == "FailedRejected"` (deadline-abort).
   - `OnMove_DeadlineExpired_PedanticCommanderAborts` — добавлен assert `state.EffectiveOrders[order.Id].Outcome == "FailedRejected"` (deadline-abort).
   - Новый `FailOrder_ImpossibleTarget_SetsCanonicalFailedRejectedToken` — недостижимая цель (`"Z"`) → `ReportKind.Impossible`, `Outcome == "FailedRejected"`, `DoesNotContain("Failed/Rejected")` по всем `EffectiveOrder.Outcome`.
   - Существующие §6-strength/движение проверки (T-53/T-54a) не менялись.

## Изменённые/созданные файлы (только ownership)
- `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs` — 1 строка (токен).
- `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs` — +16 строк (2 assert + 1 тест).
- `docs/projectDocs/reports/handoffs/implementer-T-56a-r1.md` (process-артефакт).
- Вне ownership: канон `rules.md`, `AGENTS.md`, `opencode.json`, `todo.md`, чужие ownership-файлы — не менялись (`git diff --name-status 0c00059..f5c1601` = только 3 файла выше).

## Проверки (evidence refs)
- Pre-merge (worktree `/tmp/opencode/ks-implementer-T-56a-r1`, `task/T-56a-execution-status-token` @ `f5c1601`; повторено verifier):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `dotnet test ... --filter "FullyQualifiedName~ExecutionResolverTests"` → **20/20 passed**, 0 failed.
  - `dotnet test Kriegsspiel.slnx` → **199/199 passed**, 0 failed, 0 skipped.
  - `grep -rn "Failed/Rejected" Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.AI` → совпадений нет (exit 1).
  - `grep -n "FailedRejected" Kriegsspiel.Core/Arbitration/CourierPool.cs` → `"FailedRejected"` (токен не изменён).
  - `git diff --name-status 0c00059..f5c1601 -- '*.cs'` = только 2 owned-файла `M`; `-- '*.slnx' '*.csproj'` пусто.
- Post-merge (worktree `/tmp/opencode/ks-wave-6-v04-core-mechanics`, ветка `wave/6-v04-core-mechanics`, merge `af78a0a`):
  - `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
  - `ExecutionResolverTests` → **20/20 passed**; `dotnet test Kriegsspiel.slnx` → **199/199 passed**.

## Верификация (verifier)
- **Вердикт: verified.**
- Соответствие `rules.md §7`/карточке: `FailOrder` пишет канонический токен `"FailedRejected"`; Impossible/deadline → `Order.Outcome == "FailedRejected"`; тест `FailOrder_ImpossibleTarget_SetsCanonicalFailedRejectedToken` утверждает канонический токен и отсутствие `"Failed/Rejected"` в `EffectiveOrders`.
- Логика `FailOrder` не изменена (diff — ровно 1 строка присваивания токена); §6-strength/движение (T-53/T-54a) не затронуты (full 199/199 без регрессий); `UnderstandingResolver` (T-56 r2) уже использует `"FailedRejected"` — единый токен на production-пути.
- Constraint (PI-025/027): `git diff --name-status 0c00059..af78a0a -- '*.slnx' '*.csproj'` пусто; в добавленных строках `*.cs` нет новых объявлений `class|record|struct|interface|enum` (**NO_NEW_TYPE_DECLS**). Ownership соблюдён (2 owned `.cs` + handoff).
- Seam (PI-023): `ExecutionResolver` публичная форма/конструкторы не менялись; solution компилируется, `T-59` читает только `"FailedRejected"` (без alias). `CourierPool`/`T-50` токен не менялся.
- Атрибуция: коммит task-ветки — `implementer <implementer@kriegsspiel.local>`; merge — `verifier <verifier@kriegsspiel.local>` (+ trailer `Made-by-Agent: verifier`); коммитов в `master`/чужие ветки нет.
- **Merge в ветку волны:** выполнен per-task (без batch): `task/T-56a-execution-status-token` → `wave/6-v04-core-mechanics` `--no-ff`, merge `af78a0a`; новый tip ветки волны (до отчёта) — `af78a0a`.
- **Post-merge в контексте волны:** сборка / `ExecutionResolverTests` / full suite → PASS (см. выше).

## Процесс (трение)
- Неоднозначностей требований/канона в рамках `T-56a` нет: аудит A2 + предписание architect однозначны; задача минимальна (1 строка prod + тест-asserts).
- Оценка доп. затрат: низко (замена одного строкового литерала + 3 тест-утверждения, без новых типов/проектов).

## Заметки / tech-debt
- Новых `TD-*` нет. Остаточные продуктовые вопросы (например, `Outcome` для неотправленного приказа, знаменатель метрики №3) относятся к `T-59` и вне scope `T-56a`.
