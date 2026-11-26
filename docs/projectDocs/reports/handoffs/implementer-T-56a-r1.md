# Handoff: implementer — T-56a (G1b) статус-токен `ExecutionResolver`, round 1

- **Роль / режим:** `implementer`, реализация ровно одной задачи `T-56a`.
- **Target:** `T-56a` — приведение `ExecutionResolver.FailOrder` к каноническому токену `"FailedRejected"`.
- **Волна / base-ref:** Wave 6, `wave/6-v04-core-mechanics@0c00059`.
- **Ветка запуска:** `task/T-56a-execution-status-token` (от `0c00059`).
- **Worktree:** `/tmp/opencode/ks-implementer-T-56a-r1`.
- **MR:** task-ветка → `wave/6-v04-core-mechanics` (merge выполняет `verifier`, не implementer).
- **Ref:** commit sha ветки — в Status Envelope (`branch@commit`).

## 1. Дelta / закрытые замечания

- Ревью T-56 A2 / аудит `rules-auditor-A2-status-string-r1.md §5–6.2`: третий статус — единый бакет `Failed/Rejected`; канонический код-токен — `"FailedRejected"` (без слэша). `rules.md` не меняется.
- Предписание architect: только замена токена в `ExecutionResolver.FailOrder`, логику не трогать; тест asserts `"FailedRejected"` для Impossible/deadline.

## 2. Что сделано (по пунктам карточки)

1. `ExecutionResolver.FailOrder`: `order.Outcome = "Failed/Rejected"` → `order.Outcome = "FailedRejected"`. Логика `FailOrder` (удаление маршрута, сброс `EffectiveOrder`/`EffectiveOrderId`/`CurrentOrderId`/`PendingOrder`/`Posture`, `StatusReport(Impossible)`) не менялась.
2. `ExecutionResolverTests`:
   - `ImpossibleReport_CarriesHonestyDistortedOwnStrengthAndZeroEnemy` — добавлен assert `state.EffectiveOrders[order.Id].Outcome == "FailedRejected"` (deadline-abort).
   - `OnMove_DeadlineExpired_PedanticCommanderAborts` — добавлен assert `state.EffectiveOrders[order.Id].Outcome == "FailedRejected"` (deadline-abort).
   - Новый `FailOrder_ImpossibleTarget_SetsCanonicalFailedRejectedToken` — недостижимая цель (`"Z"`) → `ReportKind.Impossible`, `Outcome == "FailedRejected"`, и `DoesNotContain("Failed/Rejected")` по всем `EffectiveOrder.Outcome`.
   - Существующие §6-strength/движение проверки (T-53/T-54a) не менялись.
3. Production-литерал `"Failed/Rejected"` в `Kriegsspiel.Core`/`Kriegsspiel.Console` отсутствует (grep пуст). Токен `CourierPool`/T-50 (`"FailedRejected"`) не менялся.
4. Совместимость с `T-59`: единственный failure-токен — `"FailedRejected"`; alias/enum не вводились, новых типов нет.

## 3. Изменённые файлы (ownership)

- `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs` — 1 строка (токен).
- `Kriegsspiel.Core.Tests/ExecutionResolverTests.cs` — +16 строк (2 assert + 1 тест).
- `docs/projectDocs/reports/handoffs/implementer-T-56a-r1.md` — настоящий handoff.
- Другие файлы не изменялись; новых `.cs`/типов/проектов нет (pathspec `-- '*.cs'`: только 2 owned-файла в статусе `M`).

## 4. Проверки (команды → результат)

- `dotnet build Kriegsspiel.slnx` → Build succeeded, 0 Warning(s), 0 Error(s).
- `dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj --filter "FullyQualifiedName~ExecutionResolverTests" --no-build` → Passed: 20, Failed: 0, Total: 20.
- `dotnet test Kriegsspiel.slnx --no-build` → Passed: 199, Failed: 0, Total: 199.
- `grep -R "Failed/Rejected" Kriegsspiel.Core Kriegsspiel.Console` → совпадений нет (exit 1).
- `grep -R "Failed/Rejected" Kriegsspiel.Core Kriegsspiel.Console Kriegsspiel.AI` → совпадений нет (exit 1).
- `grep -R "FailedRejected" Kriegsspiel.Core/Arbitration/CourierPool.cs` → `"FailedRejected"` (токен не изменён).
- `git status --porcelain -- '*.cs'` → только `M` двух owned-файлов; новых файлов нет.
- Constraint: `git diff --stat` = 2 owned-файла (+17/−1); ownership соблюдён.

## 5. Статус

- Готово к `verifier` per-task (merge в `wave/6-v04-core-mechanics`). Не мержил.

## 6. `TD-*` предложения

- Нет. Остаточные продуктовые вопросы (например, `Outcome` для неотправленного приказа, знаменатель метрики №3) относятся к `T-59` и вне scope `T-56a`.

## 7. Процесс (трение)

- Неоднозначностей требований/канона в рамках `T-56a` нет: аудит A2 + предписание architect однозначны.
- Минорное: assert `Outcome` читается через `state.EffectiveOrders[<sourceOrderId>]` (FailOrder пишет в `EffectiveOrder`, не в `Order`) — отражено в тестах; на понимание затрат почти не повлияло (низко).
