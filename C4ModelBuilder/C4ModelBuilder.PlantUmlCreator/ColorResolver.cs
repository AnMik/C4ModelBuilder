using System.Text;
using System.Text.RegularExpressions;

namespace C4ModelBuilder.PlantUmlCreator;

/// <summary>
/// Определяет цвет компонента по набору правил <see cref="PlantUmlColors"/>: маска сравнивается
/// с именем компонента без учёта регистра, <c>*</c> и <c>?</c> — подстановочные знаки,
/// при пересечении масок побеждает последнее подходящее правило.
/// </summary>
internal sealed class ColorResolver
{
    private const RegexOptions MaskRegexOptions =
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline;

    private readonly List<(Regex Pattern, string Color)> _rules;

    public ColorResolver(PlantUmlColors? colors)
    {
        _rules = colors == null
            ? []
            : colors.Rules.Select(rule => (BuildMaskRegex(rule.Mask), rule.Color)).ToList();
    }

    public string? Resolve(string componentAlias)
    {
        string? effectiveColor = null;

        foreach (var (pattern, color) in _rules)
        {
            if (pattern.IsMatch(componentAlias))
            {
                effectiveColor = color;
            }
        }

        return effectiveColor;
    }

    private static Regex BuildMaskRegex(string mask)
    {
        var pattern = new StringBuilder("^");

        foreach (var symbol in mask)
        {
            switch (symbol)
            {
                case '*':
                    pattern.Append(".*");
                    break;
                case '?':
                    pattern.Append('.');
                    break;
                default:
                    pattern.Append(Regex.Escape(symbol.ToString()));
                    break;
            }
        }

        pattern.Append('$');

        return new Regex(pattern.ToString(), MaskRegexOptions);
    }
}
