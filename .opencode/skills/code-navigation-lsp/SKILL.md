---
name: code-navigation-lsp
description: Use before navigating Kriegsspiel C# code/symbols when LSP tools are available; enforces LSP-first lookup (goToDefinition/findReferences/goToImplementation/documentSymbol/hover), one-shot grep entry point, fresh-worktree restore prerequisite, and grep/glob fallback. LSP is navigation, not evidence (PI-027).
---

# Code navigation: LSP-first

Применяется к навигации по C#-коду/символам, когда в харнессе доступен инструмент `lsp` (`csharp-ls`). Обратной силы нет: правило действует для новых запусков, старые артефакты не переделываются.

## Порядок
1. **LSP-first:** для C#-символов используй инструмент `lsp`: `goToDefinition`, `findReferences`, `goToImplementation`, `documentSymbol`, `hover` (по необходимости — diagnostics).
2. `grep`/`glob` — **только один раз** для поиска первой точки входа (`file:line`). Все дальнейшие переходы по C#-коду — строго через `lsp`, затем `read` по точному `file:line` из результата LSP.
3. `grep`/`glob`/`read` — по умолчанию для документации, конфигов, markdown, сценариев/данных; не использовать их для навигации по C#-коду, когда доступен LSP.

## Prerequisite: свежий worktree
В новом git worktree часто нет `bin/`/`obj/` (они в `.gitignore`). Без этого `csharp-ls` не поднимет MSBuild-граф и вернёт пустые результаты. Перед запуском LSP в новом worktree:
- выполни `dotnet restore` в этом worktree, **или**
- прочитай один `.cs` через `read`, чтобы инициализировать `csharp-ls` в контексте worktree.

## Fallback
Если `lsp` дважды вернул пустой результат — переходи на `grep`/`glob`/`read`. LSP — навигация, **не evidence** (согласовано с PI-027): вердикты и constraint-проверки по-прежнему опираются на воспроизводимые команды (`git diff` pathspec, build/test, runtime-пробы).

## Достаточный результат
- Символ подтверждён LSP: определение и/или использования с `file:line`.
- Перед правкой символа найти определение и все использования (`findReferences`); после — проверить diagnostics.
- В handoff/отчёте указывать refs: символ → `file:line`; если применимо — итог diagnostics.

## Запреты
- Не угадывать расположение символа и не «перебирать» файлы/каталоги через `glob`/`grep`/`git ls-files`, когда доступен LSP.
- Не выдавать чтение файла/каталога за LSP-подтверждение и не маскировать догадку под LSP-результат.
- Не заменять LSP-результатом воспроизводимые evidence-проверки (PI-027).

## Границы
- Правило не меняет ownership, ветвление, формат Status Envelope и ролевые статусы; процессные инварианты — в `process-contract`.
