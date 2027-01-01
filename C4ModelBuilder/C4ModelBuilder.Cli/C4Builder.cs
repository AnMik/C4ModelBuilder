using C4ModelBuilder.Analyzer;
using C4ModelBuilder.Cli.Infrastructure;
using C4ModelBuilder.Cli.Models;
using C4ModelBuilder.PlantUmlCreator;
using Microsoft.CodeAnalysis.MSBuild;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace C4ModelBuilder.Cli;

internal sealed class C4Builder(ILogger<C4Builder> logger, IOptions<CliOptions> options)
{
    public async Task Run(CancellationToken ct)
    {
        using var workspace = MSBuildWorkspace.Create();
        var solution = await workspace.OpenSolutionAsync(options.Value.SolutionPath.FullName, cancellationToken: ct);

        var solutionAnalyzer = await SolutionAnalyzer.Create(
            logger,
            solution,
            options.Value.MaxDepth,
            options.Value.TargetProject,
            options.Value.ExcludeMask,
            options.Value.ExcludedTypes,
            ct: ct);

        var invocationTrees = solutionAnalyzer.AnalyzeComponents(ct);
        var colors = BuildColors(options.Value.ColorRules);

        await foreach (var invocationTree in invocationTrees)
        {
            logger.LogDebug("{tree}", InvocationTreeFormatter.Format(invocationTree));

            var extension = options.Value.OutputType switch
            {
                OutputType.Puml => "puml",
                OutputType.Mermaid => throw new NotImplementedException(),
                _ => "puml"
            };

            var plantUml = PlantUmlGenerator.Generate(invocationTree, colors);

            var outputPath = Path.Combine(options.Value.OutputDirectory.FullName, $"{invocationTree.NodeName}.{extension}");
            await File.WriteAllTextAsync(outputPath, plantUml, ct);
            logger.LogInformation("Created {path}.", outputPath);
        }
    }

    private static PlantUmlColors BuildColors(string[] colorRules)
    {
        var rules = colorRules
            .Select(
                value =>
                {
                    var separatorIndex = value.IndexOf(':', StringComparison.Ordinal);

                    return new PlantUmlColorRule(
                        mask: value[..separatorIndex],
                        color: value[(separatorIndex + 1)..]);
                })
            .ToList();

        return new PlantUmlColors(rules);
    }
}
