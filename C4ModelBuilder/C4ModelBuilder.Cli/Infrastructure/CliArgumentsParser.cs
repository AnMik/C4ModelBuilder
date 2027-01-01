using System.CommandLine;
using System.Text.RegularExpressions;
using C4ModelBuilder.Cli.Models;
using Microsoft.Extensions.Logging;

namespace C4ModelBuilder.Cli.Infrastructure;

/// <summary>
/// Описывает командную строку инструмента: параметры, их проверки и чтение значений.
/// </summary>
internal sealed class CliArgumentsParser
{
    private static readonly Regex HexColorRegex = new("^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);

    private readonly Option<FileInfo> _solution = CreateSolutionOption();
    private readonly Option<DirectoryInfo> _output = CreateOutputOption();
    private readonly Option<int> _maxDepth = CreateMaxDepthOption();
    private readonly Option<OutputType> _outputType = CreateOutputTypeOption();
    private readonly Option<string?> _project = CreateProjectOption();
    private readonly Option<string?> _excludeMask = CreateExcludeMaskOption();
    private readonly Option<string[]> _excludeTypes = CreateExcludeTypesOption();
    private readonly Option<LogLevel> _logLevel = CreateLogLevelOption();
    private readonly Option<string[]> _colors = CreateColorsOption();

    public RootCommand CreateRootCommand()
        => new("Tool for building c4 component diagram based on project marked with c4component attributes.")
        {
            _solution,
            _output,
            _maxDepth,
            _outputType,
            _project,
            _excludeMask,
            _excludeTypes,
            _logLevel,
            _colors
        };

    public CliOptions ReadOptions(ParseResult parseResult)
        => new(
            parseResult.GetRequiredValue(_solution),
            parseResult.GetRequiredValue(_output),
            parseResult.GetRequiredValue(_maxDepth),
            parseResult.GetRequiredValue(_outputType),
            parseResult.GetRequiredValue(_logLevel),
            parseResult.GetValue(_project),
            parseResult.GetValue(_excludeMask),
            NormalizeExcludedTypes(parseResult.GetValue(_excludeTypes)),
            parseResult.GetValue(_colors) ?? []);

    private static Option<FileInfo> CreateSolutionOption()
    {
        var option = new Option<FileInfo>(aliases: ["--solution", "-s"], name: "solution")
        {
            Required = true,
            Description = "The path to solution for analyze.",
        }.AcceptLegalFilePathsOnly();

        option.Validators.Add(
            optionResult =>
            {
                var fileInfo = optionResult.GetValue(option);

                if (fileInfo?.Exists != true)
                {
                    optionResult.AddError("Solution file not exists.");
                }
                else if (fileInfo.Extension != ".sln")
                {
                    optionResult.AddError("Solution file extension is not sln.");
                }
            });

        return option;
    }

    private static Option<DirectoryInfo> CreateOutputOption()
        => new Option<DirectoryInfo>(aliases: ["--output", "-o"], name: "output")
        {
            Required = true,
            Description = "The directory path to save generated diagrams."
        }.AcceptLegalFilePathsOnly();

    private static Option<int> CreateMaxDepthOption()
        => new(aliases: ["--max-depth", "-d"], name: "max-depth")
        {
            Description = "Max recursion level to invoking tree analyse.",
            DefaultValueFactory = _ => 15
        };

    private static Option<OutputType> CreateOutputTypeOption()
        => new(aliases: ["--output-type", "-t"], name: "output-type")
        {
            Description = "The type of generated output file.",
            DefaultValueFactory = _ => OutputType.Puml
        };

    private static Option<string?> CreateProjectOption()
        => new(aliases: ["--project", "-p"], name: "project")
        {
            Description = "The specific project name in the solution to analyze (analyzes all projects by default)."
        };

    private static Option<string?> CreateExcludeMaskOption()
        => new(aliases: ["--exclude", "-e"], name: "exclude")
        {
            Description = "The mask of project names to exclude from analysis (e.g. '*tests')."
        };

    private static Option<string[]> CreateExcludeTypesOption()
        => new(aliases: ["--exclude-types", "-x"], name: "exclude-types")
        {
            Description = "The simple names of field types to exclude from analysis (repeat the option for each type, e.g. --exclude-types IMapper --exclude-types ITaggableCache).",
            Arity = ArgumentArity.OneOrMore,
            AllowMultipleArgumentsPerToken = false
        };

    private static string[] NormalizeExcludedTypes(string[]? values)
        => values?.Select(value => value.Trim())
                 .Where(value => value.Length > 0)
                 .ToArray()
           ?? [];

    private static Option<LogLevel> CreateLogLevelOption()
        => new(aliases: ["--log-level", "-l"], name: "log-level")
        {
            Description = "The minimum log level for console output.",
            DefaultValueFactory = _ => LogLevel.Warning
        };

    private static Option<string[]> CreateColorsOption()
    {
        var option = new Option<string[]>(aliases: ["--colors"], name: "colors")
        {
            Description = "Component color rule as \"<mask>:<#RRGGBB>\" (repeat the option for each rule, e.g. --colors \"*Repository:#528354\").",
            Arity = ArgumentArity.OneOrMore,
            AllowMultipleArgumentsPerToken = false
        };

        option.Validators.Add(
            optionResult =>
            {
                var values = optionResult.GetValue(option) ?? [];

                foreach (var value in values)
                {
                    if (!TryValidateColorRule(value, out var error))
                    {
                        optionResult.AddError(error);
                    }
                }
            });

        return option;
    }

    private static bool TryValidateColorRule(string value, out string error)
    {
        var separatorIndex = value.IndexOf(':', StringComparison.Ordinal);

        if (separatorIndex < 0)
        {
            error = "Color rule must have format \"<mask>:<#RRGGBB>\".";
            return false;
        }

        var mask = value[..separatorIndex];
        var color = value[(separatorIndex + 1)..];

        if (string.IsNullOrWhiteSpace(mask))
        {
            error = "Color rule mask must not be empty.";
            return false;
        }

        if (!HexColorRegex.IsMatch(color))
        {
            error = "Color rule color must be a strict hex color #RRGGBB.";
            return false;
        }

        error = string.Empty;
        return true;
    }
}
