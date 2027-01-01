# Tasks

## 1. Анализатор: параметр исключаемых типов

- [ ] 1.1 В `SolutionAnalyzer.Create` добавить опциональный параметр
  `IReadOnlyCollection<string>? excludedTypes = null` и передать его в `MethodAnalyzer`;
  в `MethodAnalyzer` хранить `HashSet<string>(excludedTypes ?? [], StringComparer.Ordinal)`
  и заменить в `GetInvokedMethods` условие `fieldType.Name is not ("IMapper" or "ITaggableCache")`
  на `!_excludedTypes.Contains(fieldType.Name)`. Проверка: `dotnet build C4ModelBuilder/C4ModelBuilder.sln`.
- [ ] 1.2 В `C4ModelBuilder.Analyzer.Tests/SolutionAnalyzerTests.cs` добавить NUnit-тесты на
  наблюдаемое дерево вызовов: без параметра поле типа `IMapper` анализируется (поведение по
  умолчанию); тип из списка исключается (вызов через поле не попадает в дерево); регистр
  учитывается (`imapper` не исключает `IMapper`); список из нескольких имён исключает оба типа.
  Проверка: `dotnet test C4ModelBuilder/C4ModelBuilder.sln --filter FullyQualifiedName~SolutionAnalyzerTests`.

## 2. CLI: опция `--exclude-types` / `-x`

- [ ] 2.1 В `CliArgumentsParser` добавить повторяемую `Option<string[]>` с алиасами
  `--exclude-types`, `-x`, `Arity = ArgumentArity.OneOrMore` и
  `AllowMultipleArgumentsPerToken = false`; в `CliOptions` добавить поле `ExcludedTypes`
  (`string[]`), обрезать пробелы по краям значений и отбрасывать пустые значения; в
  `C4Builder.Run` передать результат в `SolutionAnalyzer.Create`. Проверка:
  `dotnet build C4ModelBuilder/C4ModelBuilder.sln`, вывод
  `dotnet run --project C4ModelBuilder/C4ModelBuilder.Cli/C4ModelBuilder.Cli.csproj -- --help`
  содержит `--exclude-types` и `-x`, повтор опции разбирается без ошибки, а
  `--exclude-types A B` завершается ошибкой разбора с кодом `1`.
- [ ] 2.2 Прогнать `./scripts/Invoke-Sample.ps1` без опции, с повторённой `--exclude-types`
  (добавив параметры в команду запуска вручную) и с пустым значением; проверить, что отсутствие
  опции и пустое значение не меняют диаграммы, а указанный тип поля исключает соответствующие
  связи (или убедиться по `--log-level Debug`). Проверка: успешный запуск с кодом `0` и
  сопоставление полученных `.puml`.

## 3. Версия и документация

- [ ] 3.1 Поднять `<Version>` в `C4ModelBuilder/C4ModelBuilder.Cli/C4ModelBuilder.Cli.csproj`
  с `2.0.0` до `3.0.0`; атрибуты не менять. Проверка:
  `dotnet run --project C4ModelBuilder/C4ModelBuilder.Cli/C4ModelBuilder.Cli.csproj -- --version`
  выводит `3.0.0`.
- [ ] 3.2 Обновить `README.md`: строка `--exclude-types` / `-x` в таблице параметров, переписать
  п. 15 раздела «Как элементы попадают на диаграмму» (типы полей задаются параметром, по
  умолчанию ничего не исключается), упомянуть соответствие версий CLI `3.x` и атрибутов `3.1.0`.
  Проверка: таблица и текст соответствуют дельте `cli-tool`, формулировки однозначны.
- [ ] 3.3 Обновить `AGENTS.md`: убрать `IMapper`/`ITaggableCache` из захардкоженных строк,
  описать параметр `excludedTypes` в пайплайне `SolutionAnalyzer.Create` и смену поведения по
  умолчанию. Проверка: разделы «Архитектура и границы» и «Известные точки внимания» не
  противоречат коду и спекам.

## 4. Итоговая проверка

- [ ] 4.1 Выполнить `dotnet build C4ModelBuilder/C4ModelBuilder.sln` и
  `dotnet test C4ModelBuilder/C4ModelBuilder.sln` — всё зелёное. Проверка: обе команды
  завершаются без ошибок.
- [ ] 4.2 Выполнить `openspec validate excluded-types --strict` — без ошибок и предупреждений.
  Проверка: команда завершается с кодом `0`.

## Workflow follow-up

- Заархивировать change (`/opsx-archive`) в той же ветке до мерджа: перенос в
  `openspec/changes/archive/<дата>-excluded-types/` и синк дельт `cli-tool` и
  `component-diagram-generation` в основные спеки входят в тот же PR.
