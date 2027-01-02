# Tasks

## 1. Цвета в PlantUmlCreator

- [x] 1.1 Добавить публичные `PlantUmlColorRule` и `PlantUmlColors` в `C4ModelBuilder.PlantUmlCreator` с валидацией маски и strict hex `#RRGGBB` (`ArgumentException` на неверном значении) и NUnit-тестами на корректные правила, пустую маску, отсутствие/неверную длину цвета, не-hex символы и регистр; проверить `dotnet test C4ModelBuilder/C4ModelBuilder.sln`.
- [x] 1.2 Удалить `C4ComponentDiagram.Type` и `ResolveComponentType` из `InvocationTreeMerger`/`C4ComponentDiagram` и обновить `InvocationTreeMergerTests` (убрать проверки типов по технологии, убедиться, что компонент без технологии и с любым именем обрабатывается одинаково); проверить `dotnet test`.
- [x] 1.3 Расширить `PlantUmlGenerator.Generate(InvocationTree, PlantUmlColors? = null)` и реализовать в `PlantUmlRenderer` матчинг масок (без учёта регистра, `*`/`?`, последнее правило побеждает) и условный вывод тегов `color_<hex>` и `AddElementTag` с белым текстом; NUnit-тестами `PlantUmlRendererTests`/`PlantUmlGeneratorTests` проверить сценарии спеки: совпадение маски, маска `*`, пересечение правил, маска по методу, маска без совпадений, один тег на несколько компонентов, отсутствие цветов; проверить `dotnet test`.

## 2. CLI

- [x] 2.1 Добавить в `CliArgumentsParser` повторяемый параметр `--colors` с проверкой формата `<маска>:<#RRGGBB>` и записью в `CliOptions`; проверить `dotnet build C4ModelBuilder/C4ModelBuilder.sln` и вручную запустить CLI с корректным правилом и с неверными значениями (`*Repository`, `:#ffffff`, `*Repository:ffffff`, `*Repository:#fff`) — убедиться в коде `1` на ошибках.
- [x] 2.2 В `C4Builder` преобразовывать значения `--colors` в `PlantUmlColors` и передавать в `PlantUmlGenerator.Generate`; проверить запуском CLI на примере (`scripts/Invoke-Sample.ps1` или команда из README) с `--colors "*Repository:#1e88e5"` — в `.puml` есть `AddElementTag("color_1e88e5", ...)` и `$tags="color_1e88e5"`, а без `--colors` строк `AddElementTag` и `$tags` нет.

## 3. Версия и документация

- [x] 3.1 Поднять `<Version>` в `C4ModelBuilder/C4ModelBuilder.Cli/C4ModelBuilder.Cli.csproj` до `4.0.0`; проверить `dotnet build` и `--version` выводит `4.0.0`.
- [x] 3.2 Обновить README (таблица параметров CLI с `--colors`, примеры масок, описание окраски компонентов, порядок версий) и AGENTS.md (убрать упоминания типизации по технологии, описать окраску по маскам); проверить `dotnet build` и `dotnet test C4ModelBuilder/C4ModelBuilder.sln`.
- [x] 3.3 Прогнать `openspec validate colors-config` и `openspec doctor`; убедиться, что все тесты зелёные.

## Workflow follow-up

- Заархивировать change в той же ветке до мерджа (`/opsx-archive`) вместе с синком дельта-спеков.
