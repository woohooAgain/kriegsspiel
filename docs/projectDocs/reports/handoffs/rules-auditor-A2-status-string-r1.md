# Handoff: rules-auditor — канон строки статуса (A2/B2 из ревью T-56), round 1

- **Роль / режим:** `rules-auditor`, read-only аудит канона (правок `rules.md`/кода нет).
- **Целевой ref:** `T-56` review r1, пункты A2 (строка статуса) и B2 (`Outcome`).
- **Волна / база:** Wave 6, `wave/6-v04-core-mechanics@a07552b` (T-55 влита; T-56 не влита).
- **Ветка/ветка запуска:** `rules-auditor/A2-status-string-r1` (от `a07552b`); worktree `/tmp/opencode/ks-rules-auditor-A2-r1`.
- **Коммитов в канон/код/`todo.md` нет.** Артефакт — единственное изменение.

## 1. Вопрос и цель

Разрешить противоречие по строке статуса приказа (`Outcome`): канон (`rules.md §7`) пишет `Failed/Rejected`, а план (`todo.md` T-50/T-55/T-56/T-59) и часть кода — `FailedRejected`. Нужно: установить каноническое перечисление/значение, единое написание, согласовать `ExecutionResolver`/`CourierPool`/`UnderstandingResolver`/T-59 без изменения канона; при необходимости — рекомендовать минимальную правку `rules.md` отдельным запросом.

## 2. Рассмотренные refs

- `docs/gameDocs/rules.md` (канон):
  - §7 `:96`; строка статусов `:105`; метрики `:106`.
  - §4 `:46-55` (штаб/курьеры/запросы/потеря).
  - §5 `:68-70` (A/P), `:71-78` (Шаги 1–2, deadline).
  - §6 `:80-94` (донесения/confidence/потеря).
- `docs/projectDocs/todo.md` r5: `:48` (legacy Create), `:120-132` (Wave 6 сценарий/seam), `:182` (T-50 статус), `:340-367` (T-55), `:369-402` (T-56), `:460-485` (T-59).
- Ревью/отчёты: `docs/projectDocs/reports/task-T-56-ambiguity-understanding.md`@`a07552b` (A2, B2).
- Код (по refs):
  - `task/T-56-ambiguity-understanding@3d83021`: `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs:17-19,123-124,144-145`; `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs:44,75,147`.
  - `wave/6-v04-core-mechanics@a07552b`: `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs:304`; `Kriegsspiel.Core/Arbitration/CourierPool.cs:309`.
  - `docs/projectDocs/todo.md:182,354,388,473,474`.
  - Историческая трактовка: `docs/projectDocs/reports/handoffs/rules-auditor-rules_candidat-r4.md:50` (I-22: введены `Executed`, `Distorted`, `Failed/Rejected` как статусы).

## 3. Установленные факты

### 3.1 Канон (`rules.md`)
- §7 `:105`: «…статус (**Executed, Distorted, Failed/Rejected**)».
- §7 `:106`: «…доля приказов со статусом **Distorted или Failed/Rejected**».
- Формы `Executed`/`Distorted` бесспорны. Спорна только третья форма: `Failed/Rejected`.
- Канон **внутренне непротиворечив**: `:105` и `:106` используют одну и ту же запись `Failed/Rejected`, и метрика трактует её как **одну** категорию («Distorted **или** Failed/Rejected»), а не как два самостоятельных статуса.
- Исторический ref (I-22) подтверждает: `Failed/Rejected` введён как **один из трёх** статусов, а не как два значения `Failed` + `Rejected`.

### 3.2 План (`todo.md`, владелец `architect`)
План последовательно кодирует третий статус как **`FailedRejected`**:
- T-50 `:182`: `Outcome (Executed/Distorted/FailedRejected)`.
- T-55 `:354`: при потере курьера `Outcome=FailedRejected`.
- T-56 `:388`: `FailedRejected` при Impossible/Clarification/deadline.
- T-59 `:473` AAR: `Outcome (Executed/Distorted/FailedRejected)`; `:474` метрика «доля Distorted или **FailedRejected**».

### 3.3 Код
| Место | Значение | Ref |
|---|---|---|
| `CourierPool` (T-55, влита в Wave 6) | `"FailedRejected"` | `a07552b:CourierPool.cs:309` |
| `DomainInvariantsTests` (T-50, влита) | `"FailedRejected"` | `3d83021:DomainInvariantsTests.cs:144,147` |
| `UnderstandingResolver` (T-56, не влита) | `"Failed/Rejected"` (`FailedOutcome`) | `3d83021:UnderstandingResolver.cs:19,144,145` |
| `UnderstandingResolverTests` (T-56) | `"Failed/Rejected"` (3 теста) | `3d83021:UnderstandingResolverTests.cs:44,75,147` |
| `ExecutionResolver` (T-53, Wave 5 residue) | `"Failed/Rejected"` | `a07552b:ExecutionResolver.cs:304` |

`MetricCalculator`/`AfterActionReport` (T-59) ещё не переделаны (в `a07552b` — extended-версия), поэтому потребитель пока не зафиксировал токен; он появится в T-59.

## 4. Суть противоречия

1. **Семантического противоречия в каноне нет:** третья категория — единый бакет «не выполнен / отклонён».
2. **Противоречие — в уровне кодирования токена:**
   - канон рисует метку `Failed/Rejected` (слэш);
   - план фиксирует сериализованную строку `FailedRejected` (без слэша);
   - код расколот: `CourierPool`/T-50 = `FailedRejected`; `ExecutionResolver`/T-56 = `Failed/Rejected`.
3. Причина расхождения: `rules.md` задаёт **семантику** статуса прозой; точный байт-токен `Outcome` (свободная строка) каноном не закреплён. План (architect) выбрал `FailedRejected`; Wave-5 `ExecutionResolver` остался на старой прозе `Failed/Rejected`.
4. Риск: T-59, сравнивая `Outcome == "FailedRejected"` (как в `todo.md:474`), **не учтёт** провалы от `ExecutionResolver` (`"Failed/Rejected"`) → метрика доли сбоев занижена; AAR будет содержать два разных токена для одного бакета.

## 5. Авторитетное заключение канона (A2)

- **Набор значений — ровно 3:** `Executed`, `Distorted` и **единый** бакет провала/отклонения. `Failed/Rejected` в `rules.md §7` — **одна категория**, записанная через слэш как прозаическая метка, **не два отдельных статуса** `Failed` и `Rejected`. Основания: §7 `:106` считает её одной долей; I-22 вводит её как один из трёх статусов; v0.4 намеренно не различает «failed» и «rejected» (аналогично удалению extended-разделений).
- **Канонический сериализованный токен для кода — `"FailedRejected"`** (без слэша). Это кодирование той же семантики, а не изменение правила; оно уже закреплено планом (`todo.md` T-50/T-55/T-56/T-59) и двумя влитыми артефактами (`CourierPool`, `DomainInvariantsTests`). Изменение канона `rules.md` для этого **не требуется**.
- **`"Failed/Rejected"` в коде — неканонический divergent-токен**, подлежит приведению к `"FailedRejected"`.
- Альтернатива «строго по глифу канона» (стандартизировать `"Failed/Rejected"`) технически возможна, но требует правок уже влитых T-50/T-55 и `todo.md` (architect-only), переоткрытия задач и повторной верификации. **Не рекомендуется** — выше риск/стоимость без выигрыша в семантике.

## 6. Предписания

### 6.1 Implementer B2 (T-56, в пределах ownership)
- В `Kriegsspiel.Core/Arbitration/UnderstandingResolver.cs` заменить константу `FailedOutcome = "Failed/Rejected"` на `"FailedRejected"` (`:19`). Логика `Reject` (`:144-145`) не меняется.
- Обновить 3 ожидания в `Kriegsspiel.Core.Tests/UnderstandingResolverTests.cs:44,75,147` на `"FailedRejected"`.
- `Executed`/`Distorted` (`:17-18,122-124`) оставить без изменений — они каноничны.
- `ExecutionResolver.cs` **не трогать** в T-56 (вне ownership) — см. 6.2.

### 6.2 `ExecutionResolver` (решение `architect`, вне ownership T-56)
`ExecutionResolver.cs:304` (`FailOrder` → `"Failed/Rejected"`) не входит ни в одну карточку Wave 6. Нужно решение architect:
- **Предпочтительно:** выделить правку токена `"Failed/Rejected"`→`"FailedRejected"` (1 строка) в отдельную малую задачу/fix-раунд с владением `Kriegsspiel.Core/Arbitration/ExecutionResolver.cs` (+ `ExecutionResolverTests.cs`, если там есть assert на строку — сейчас нет) и выполнить до wave-gate Wave 6. Тогда все производители едины.
- **Если правка откладывается:** T-59 обязан трактовать **оба** написания как один бакет (см. 6.3) до исправления `ExecutionResolver`; alias убрать в `T-65`.

### 6.3 T-59 (чтение метрики/статуса)
- Читать `Outcome` как строку; допустимые канонические значения: `"Executed"`, `"Distorted"`, `"FailedRejected"`. Новые статусы/`enum` не вводить (запрет новых типов, `todo.md:56`).
- AAR: фиксировать `Outcome` «как есть» (без перевода), для каждого приказа.
- Метрика №3 §7 `:106`: доля приказов с `Outcome == "Distorted"` **или** `Outcome == "FailedRejected"` (единый failure-бакет).
- **Устойчивость (обязательна, если 6.2 не закрыт до T-59):** сравнивать с набором `{"FailedRejected", "Failed/Rejected"}` как одним бакетом; после исправления `ExecutionResolver` (6.2) оставить только `"FailedRejected"`. Явно пометить alias как временный, удаление — `T-65`.
- Не полагаться на `rules.md`-глиф `Failed/Rejected` как на единственный литерал.

## 7. Нужна ли правка `rules.md`

- **Для реализации — не требуется:** канон семантически полон и непротиворечив; расхождение — уровень кодирования токена.
- **Рекомендация (необязательно, отдельным явным запросом):** минимально уточнить §7 `:105/:106`, заменив прозу `Failed/Rejected` на однозначную формулировку (например, «`FailedRejected` (объединяет невыполнение и отклонение)»), чтобы устранить будущую неоднозначность глифа. Это wording-clarification, не изменение семантики. Без отдельного запроса+подтверждения `rules.md` **не менять**.

## 8. Остаточные пробелы (для architect/T-59, не блок A2)
- **Неотправленный до `EndMinute` приказ:** `todo.md:354` фиксирует `SentMinute=null`, `DeliverAt=null`, но не задаёт `Outcome`. Для метрики доли сбоев нужно решить: считать ли такой приказ failure-бакетом и кто выставляет `FailedRejected` (producer vs T-59 при пустом `Outcome`). Иначе знаменатель/числитель метрики неопределён.
- **Знаменатель метрики №3:** «доля приказов…» — от всех `state.Orders` или только доставленных? Канон `:106` не уточняет; зафиксировать в T-59.
- **A в `Order` (A1 из ревью):** `Order.AmbiguityScore` `init`-only, `Order.cs` вне ownership T-56 → `MetricCalculator.Ambiguity` (T-59) по `Order` даст 0. Отдельное решение architect (эскалация A1), не относится к A2, но связано с T-59-метрикой №2.

## 9. Блокеры / нехватка данных

- Блокеров по A2/B2 нет: канон прочитан, токен определён.
- Ожидает решения `architect`: ownership/способ исправления `ExecutionResolver.cs:304` (6.2) и трактовка неотправленного `Outcome`/знаменателя (раздел 8).

## 10. Итог для реализации

- Единый набор: `Executed` / `Distorted` / `FailedRejected`.
- B2 (T-56): `FailedOutcome = "FailedRejected"` + 3 теста.
- `ExecutionResolver`: привести к `"FailedRejected"` (architect — назначить владельца).
- T-59: считать failure-бакет по `"FailedRejected"` (+ временно `"Failed/Rejected"` как alias, если 6.2 не закрыт).
- `rules.md` не менять; при желании — отдельный запрос на wording-clarification.
