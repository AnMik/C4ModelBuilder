using System.Text;

namespace C4ModelBuilder.PlantUmlCreator;

/// <summary>
/// Формирует текст PlantUML (C4 Component) из внутренней модели диаграммы <see cref="C4ComponentDiagram"/>.
/// </summary>
internal static class PlantUmlRenderer
{
    public static string Render(C4ComponentDiagram diagram, PlantUmlColors? colors = null)
    {
        ArgumentNullException.ThrowIfNull(diagram);

        var colorResolver = new ColorResolver(colors);
        var renderedComponents = new List<(C4ComponentDiagram.C4Component Component, string? Color)>(diagram.Components.Count);
        var usedColors = new HashSet<string>(StringComparer.Ordinal);

        foreach (var component in diagram.Components)
        {
            var color = colorResolver.Resolve(component.ComponentAlias);
            renderedComponents.Add((component, color));

            if (color != null)
            {
                usedColors.Add(color);
            }
        }

        var sb = new StringBuilder();

        sb.AppendLine("@startuml")
          .AppendLine()
          .AppendLine("!include <C4/C4_Component.puml>");

        if (usedColors.Count > 0)
        {
            sb.AppendLine();

            foreach (var color in usedColors.Order(StringComparer.Ordinal))
            {
                sb.AppendLine($"AddElementTag(\"{TagName(color)}\", $bgColor=\"{color}\", $fontColor=\"#ffffff\")");
            }
        }

        sb.AppendLine();

        foreach (var (component, color) in renderedComponents)
        {
            var tagArg = color == null ? string.Empty : $", $tags=\"{TagName(color)}\"";

            sb.AppendLine(
                $"Component({component.ComponentAlias}, \"{component.ComponentName}\", \"{component.Technology ?? string.Empty}\", " +
                $"\"{component.Description}\"{tagArg})");
        }

        if (diagram.Components.Count > 0 && diagram.Relations.Count > 0)
        {
            sb.AppendLine();
        }

        foreach (var relation in diagram.Relations)
        {
            sb.AppendLine($"Rel({relation.FromComponentAlias}, {relation.ToComponentAlias}, \"\")");
        }

        sb.AppendLine()
          .AppendLine("@enduml");

        return sb.ToString();
    }

    private static string TagName(string color) => $"color_{color[1..]}";
}
