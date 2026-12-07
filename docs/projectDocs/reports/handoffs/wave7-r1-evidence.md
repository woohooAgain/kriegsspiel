# Wave 7 verifier evidence (r1) — команды и наблюдаемые результаты

- **Роль:** `verifier`
- **Ветка/ref:** `wave/7-v04-integration-console-persistence@4ebd6b5` (HEAD волны; база плана `master@0244e49`)
- **Worktree:** `/tmp/opencode/ks-verifier-wave7-r1` (`dotnet 10.0.404`, linux-x64; `script`+`timeout` есть; `gh` отсутствует — ограничение)
- **Сценарий:** `docs/projectDocs/todo.md:147-164` (Wave 7)

Все команды выполнены в указанном worktree. Полные ANSI-логи TTY лежат вне ветки
(`/tmp/opencode/mvp-smoke-test_01-run1.log`, `-run2`, `mvp-smoke-crossing_01.log`);
ниже — команды и ключевые наблюдаемые результаты для воспроизведения.

## 1. Сборка/тесты (ветка волны @ `4ebd6b5`)

```
$ dotnet build Kriegsspiel.slnx
Build succeeded.  0 Warning(s)  0 Error(s)

$ dotnet test Kriegsspiel.slnx
Passed! - Failed: 0, Passed: 209, Skipped: 0, Total: 209

$ dotnet test Kriegsspiel.Core.Tests/Kriegsspiel.Core.Tests.csproj \
    --filter "FullyQualifiedName~ArbiterIntegrationTests|FullyQualifiedName~PersistenceTests"
Passed! - Failed: 0, Passed: 24, Skipped: 0, Total: 24
```

## 2. Compile seam `Arbiter`(T-61) ↔ `ServiceRegistration`(T-62)

Промежуточные merge-точки изолированно (временные worktree, удалены после проверки):

```
$ git worktree add <tmp> c641cef && (workdir) dotnet build Kriegsspiel.slnx   # merge T-61
Build succeeded.  0 Warning(s)  0 Error(s)

$ git worktree add <tmp> 580ccdb && (workdir) dotnet build Kriegsspiel.slnx   # merge T-62
Build succeeded.  0 Warning(s)  0 Error(s)
```

`new Arbiter(...)` в `Kriegsspiel.Console/Startup/ServiceRegistration.cs:64-73` соответствует
сигнатуре `Arbiter` (финальная сборка зелёная).

## 3. TTY `test_01` (script + fixture) — save/load

```
$ timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario test_01" /tmp/opencode/mvp-smoke-test_01-run1.log < Kriegsspiel.Console/Fixtures/test_01.stdin
EXIT=0
```

Наблюдаемо в логе: 9 пунктов меню (ОБСТАНОВКА/КАРТА/ПРИКАЗ/ЗАПРОС/ЖУРНАЛ/ВРЕМЯ/СОХРАНИТЬ/ЗАГРУЗИТЬ/ВЫЙТИ);
`Намерение (v0.4: move/hold/recon)`; `Предпросмотр: A = 0.15; P = 0.21`;
`Приказ player:360:1IR:1 принят в CommandPhase.`; `Сохранено: saves/<ts>.json`;
`Сохранение загружено.`; `Сценарий завершён.`

## 4. Детерминизм saved JSON (T-67) — два `test_01`, одинаковый seed

Два прогона `test_01` (одинаковый seed из сценария), `saves/` очищался между прогонами:

```
$ sha256sum wave7-test_01-run1.json wave7-test_01-run2.json
5bb081912cf972d715dec1fb4bc5bf37bb5225c09f4442e0a80d7468cee4b8ef  wave7-test_01-run1.json
5bb081912cf972d715dec1fb4bc5bf37bb5225c09f4442e0a80d7468cee4b8ef  wave7-test_01-run2.json
$ cmp run1.json run2.json  → IDENTICAL
```

Имена файлов различались (timestamp), содержимое — побайтно идентично (после нормализации имени).
Ключи saved JSON, релевантные T-67: `orders[].id` = `enemy:360:ENEMY_1`, `player:360:1IR:1`;
`effectiveOrders[].value.id` = `player:360:1IR:1:v1`, `enemy:360:ENEMY_1:v1`;
`couriers[].id` = `C01`,`C02`; `deliveredReports[].id` = `R000001/2`; `inTransitReports[].factKey` = `contact:OBJ`.

## 5. TTY `crossing_01` (script + fixture)

```
$ timeout 120 script -qec "dotnet run --no-build --project Kriegsspiel.Console/Kriegsspiel.Console.csproj -- --Scenario crossing_01" /tmp/opencode/mvp-smoke-crossing_01.log < Kriegsspiel.Console/Fixtures/crossing_01.stdin
EXIT=0
```

Наблюдаемо: `ОБСТАНОВКА` (по донесениям) → `Журнал` (таблица) → `Сценарий завершён.`

## 6. LLM/dual-engine

```
$ grep -nE '"UseLlm"|"Llm"' Kriegsspiel.Console/appsettings.json        # → пусто, exit 1
$ grep -R "Kriegsspiel.AI\|UseLlm\|Llm" -n --include='*.cs' --include='*.csproj' --include='*.slnx' --include='*.json' .
Kriegsspiel.Core.Tests/ArbiterIntegrationTests.cs:340:  Llm = new FrictionTable.LlmParameters { Enabled = false },
Kriegsspiel.Core/Content/FrictionTable.cs:14:  public LlmParameters Llm { get; init; } = new();
Kriegsspiel.Core/Content/FrictionTable.cs:192: public sealed class LlmParameters
Kriegsspiel.Core/Content/ContentLoader.cs:544: ... f.Llm.FallbackMode ...
```

`Kriegsspiel.AI`/`UseLlm` — нет; `Kriegsspiel.AI` удалён из `Kriegsspiel.slnx`/`Console.csproj`.
Остаточные `Llm`-токены — мёртвый config-scaffolding `FrictionTable` в файлах ownership `T-65`
(`Kriegsspiel.Core/Content/**`, `Kriegsspiel.Core.Tests/**`) + инициализация в `ArbiterIntegrationTests`
(`T-61`); не production-путь LLM, отложены в `T-65` (см. wave-отчёт, «Наблюдения»).

## 7. Constraint (pathspec PI-025)

```
$ git diff --name-status --diff-filter=A 0244e49...HEAD -- '*.csproj' '*.slnx'   # → пусто (нет новых проектов)
$ git diff 0244e49...HEAD -- '*.cs' | grep -E '^\+.*\b(class|record|struct|interface|enum)\b'
   … новые `private sealed class` тест-даблы внутри ArbiterIntegrationTests.cs (тест-скэффолдинг)
   … `public sealed record TurnResult(...)` — существующий тип (добавлен опциональный параметр, не новый тип)
$ git diff --name-only 0244e49...HEAD -- AGENTS.md docs/gameDocs/rules.md   # → пусто
```
