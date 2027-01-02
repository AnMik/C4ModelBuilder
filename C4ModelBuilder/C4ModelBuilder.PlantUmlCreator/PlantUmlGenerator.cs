using C4ModelBuilder.Models.Analysis;

namespace C4ModelBuilder.PlantUmlCreator;

/// <summary>
/// Публичная точка входа генератора: строит PlantUML-диаграмму C4 Component из дерева вызовов.
/// Внутренние этапы разделены на <see cref="InvocationTreeMerger"/> (схлопывание дерева
/// в модель диаграммы) и <see cref="PlantUmlRenderer"/> (формирование текста PlantUML).
/// </summary>
public static class PlantUmlGenerator
{
    /// <summary>
    /// Генерирует текст C4 Component PlantUML диаграммы из дерева вызовов.
    /// </summary>
    /// <param name="tree">Дерево вызовов.</param>
    /// <param name="colors">Правила окраски компонентов; без правил компоненты выводятся без тегов.</param>
    public static string Generate(InvocationTree tree, PlantUmlColors? colors = null)
    {
        ArgumentNullException.ThrowIfNull(tree);

        var componentDiagram = InvocationTreeMerger.MergeToComponentDiagram(tree);

        return PlantUmlRenderer.Render(componentDiagram, colors);
    }
}
