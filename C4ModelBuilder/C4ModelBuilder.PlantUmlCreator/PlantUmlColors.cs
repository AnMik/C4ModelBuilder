namespace C4ModelBuilder.PlantUmlCreator;

/// <summary>
/// Набор правил окраски компонентов. Порядок правил значим: при пересечении масок побеждает
/// последнее подходящее правило.
/// </summary>
public sealed record PlantUmlColors
{
    /// <summary>
    /// Создаёт набор правил окраски и проверяет, что список не содержит null. Пустой список допустим
    /// и означает, что цвета компонентов не заданы.
    /// </summary>
    /// <param name="rules">Правила окраски в порядке применения; последнее подходящее побеждает.</param>
    public PlantUmlColors(IEnumerable<PlantUmlColorRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        var ruleList = rules.ToList();

        if (ruleList.Any(rule => rule == null))
        {
            throw new ArgumentException("Color rules must not contain null.", nameof(rules));
        }

        Rules = ruleList.AsReadOnly();
    }

    /// <summary>
    /// Правила окраски в порядке применения.
    /// </summary>
    public IReadOnlyList<PlantUmlColorRule> Rules { get; }
}
