using System.Text.RegularExpressions;

namespace C4ModelBuilder.PlantUmlCreator;

/// <summary>
/// Правило окраски компонентов: маска имени компонента и цвет фона в формате <c>#RRGGBB</c>.
/// </summary>
public sealed record PlantUmlColorRule
{
    private static readonly Regex HexColorRegex = new("^#[0-9a-fA-F]{6}$", RegexOptions.Compiled);

    /// <summary>
    /// Создаёт правило окраски и проверяет формат маски и цвета.
    /// </summary>
    /// <param name="mask">Непустая маска имени компонента с подстановочными знаками <c>*</c> и <c>?</c>.</param>
    /// <param name="color">Строгий hex-цвет <c>#RRGGBB</c>.</param>
    public PlantUmlColorRule(string mask, string color)
    {
        if (string.IsNullOrWhiteSpace(mask))
        {
            throw new ArgumentException("Mask must not be empty.", nameof(mask));
        }

        if (mask.Contains(':', StringComparison.Ordinal))
        {
            throw new ArgumentException("Mask must not contain ':'.", nameof(mask));
        }

        if (color == null || !HexColorRegex.IsMatch(color))
        {
            throw new ArgumentException("Color must be a strict hex color #RRGGBB.", nameof(color));
        }

        Mask = mask;
        Color = color.ToLowerInvariant();
    }

    /// <summary>
    /// Маска имени компонента.
    /// </summary>
    public string Mask { get; }

    /// <summary>
    /// Цвет фона в нижнем регистре в формате <c>#rrggbb</c>.
    /// </summary>
    public string Color { get; }
}
