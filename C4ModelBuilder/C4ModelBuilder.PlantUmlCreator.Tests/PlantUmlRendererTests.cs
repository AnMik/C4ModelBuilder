namespace C4ModelBuilder.PlantUmlCreator.Tests;

[TestFixture]
public class PlantUmlRendererTests
{
    [Test]
    public void Render_returns_only_header_and_footer_when_diagram_is_empty()
    {
        var diagram = new C4ComponentDiagram(
            Array.Empty<C4ComponentDiagram.C4Component>(),
            Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(result, Does.Contain("@startuml"));
        Assert.That(result, Does.Contain("@enduml"));
        Assert.That(result, Does.Not.Contain("Component("));
        Assert.That(result, Does.Not.Contain("Rel("));
        Assert.That(result, Does.Not.Contain("AddElementTag"));
    }

    [Test]
    public void Render_throws_when_diagram_is_null()
    {
        Assert.Throws<ArgumentNullException>(() => PlantUmlRenderer.Render(null!));
    }

    [Test]
    public void Render_renders_single_component_without_relations()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("MyApp", "MyApp", string.Empty)],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(result, Does.Contain("Component("));
        Assert.That(result, Does.Contain("\"MyApp\""));
        Assert.That(result, Does.Not.Contain("Rel("));
    }

    [Test]
    public void Render_renders_two_components_and_one_relation()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("ServiceA", "ServiceA", string.Empty),
                new C4ComponentDiagram.C4Component("ServiceB", "ServiceB", string.Empty),
            ],
            Relations: [
                new C4ComponentDiagram.C4Relation("ServiceA", "ServiceB"),
            ]);

        var result = PlantUmlRenderer.Render(diagram);

        // Два компонента
        Assert.That(result, Does.Contain("\"ServiceA\""));
        Assert.That(result, Does.Contain("\"ServiceB\""));
        // Одна связь
        Assert.That(CountStringOccurrences(result, "Rel("), Is.EqualTo(1));
    }

    [Test]
    public void Render_renders_duplicate_components_as_they_are()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("A", "A", string.Empty),
                new C4ComponentDiagram.C4Component("A", "A", string.Empty),
                new C4ComponentDiagram.C4Component("B", "B", string.Empty),
            ],
            Relations: [
                new C4ComponentDiagram.C4Relation("A", "B"),
            ]);

        var result = PlantUmlRenderer.Render(diagram);

        // Рендер выводит модель как есть (дедупликация — ответственность этапа схлопывания)
        var componentLines = result.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Count(line => line.TrimStart().StartsWith("Component("));
        Assert.That(componentLines, Is.EqualTo(3));

        // Одна связь (A → B)
        var relLines = result.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Count(line => line.TrimStart().StartsWith("Rel("));
        Assert.That(relLines, Is.EqualTo(1));
    }

    [Test]
    public void Render_renders_component_macro_with_description()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("ProductService", "Product Service", "Service for managing products")],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(
            result,
            Does.Contain("Component(ProductService, \"Product Service\", \"\", \"Service for managing products\")"));
    }

    [Test]
    public void Render_renders_relation_macro_without_description()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("A", "A", string.Empty),
                new C4ComponentDiagram.C4Component("B", "B", string.Empty),
            ],
            Relations: [
                new C4ComponentDiagram.C4Relation("A", "B"),
            ]);

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(result, Does.Contain("Rel(A, B, \"\")"));
    }

    [Test]
    public void Render_renders_component_macro_with_technology_and_description()
    {
        var diagram = new C4ComponentDiagram(
            Components:
            [
                new C4ComponentDiagram.C4Component(
                    "ProductService",
                    "Product Service",
                    "Service for managing products",
                    "ASP.NET Core")
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(
            result,
            Does.Contain("Component(ProductService, \"Product Service\", \"ASP.NET Core\", \"Service for managing products\")"));
    }

    [Test]
    public void Render_keeps_description_in_the_fourth_slot_when_technology_is_missing()
    {
        var diagram = new C4ComponentDiagram(
            Components:
            [
                new C4ComponentDiagram.C4Component("ProductService", "Product Service", "Service for managing products")
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(
            result,
            Does.Contain("Component(ProductService, \"Product Service\", \"\", \"Service for managing products\")"));
    }

    [Test]
    public void Render_renders_no_tags_and_no_element_tags_when_colors_are_not_set()
    {
        var diagram = new C4ComponentDiagram(
            Components:
            [
                new C4ComponentDiagram.C4Component(
                    "UserRepository",
                    "UserRepository",
                    "User DB",
                    "EF Core Repository")
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(result, Does.Not.Contain("AddElementTag"));
        Assert.That(result, Does.Not.Contain("$tags"));
    }

    [Test]
    public void Render_renders_technology_together_with_color_tag()
    {
        var diagram = new C4ComponentDiagram(
            Components:
            [
                new C4ComponentDiagram.C4Component(
                    "UserRepository",
                    "UserRepository",
                    "User DB",
                    "EF Core Repository")
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(
            result,
            Does.Contain("Component(UserRepository, \"UserRepository\", \"EF Core Repository\", \"User DB\", $tags=\"color_528354\")"));
    }

    [Test]
    public void Render_assigns_color_when_mask_matches_component_name()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("OrderRepository", "OrderRepository", "Orders")],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Contain("AddElementTag(\"color_528354\", $bgColor=\"#528354\", $fontColor=\"#ffffff\")"));
        Assert.That(result, Does.Contain("$tags=\"color_528354\""));
    }

    [Test]
    public void Render_applies_base_color_to_all_components_when_mask_is_asterisk()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("ServiceA", "ServiceA", string.Empty),
                new C4ComponentDiagram.C4Component("ServiceB", "ServiceB", string.Empty),
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*", "#EEEEEE")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Contain("AddElementTag(\"color_eeeeee\", $bgColor=\"#eeeeee\", $fontColor=\"#ffffff\")"));
        Assert.That(CountStringOccurrences(result, "$tags=\"color_eeeeee\""), Is.EqualTo(2));
    }

    [Test]
    public void Render_lets_last_matching_rule_win()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("OrderRepository", "OrderRepository", "Orders"),
                new C4ComponentDiagram.C4Component("OrderService", "OrderService", "Services"),
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([
            new PlantUmlColorRule("*", "#eeeeee"),
            new PlantUmlColorRule("*Repository", "#528354"),
        ]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(
            result,
            Does.Contain("Component(OrderRepository, \"OrderRepository\", \"\", \"Orders\", $tags=\"color_528354\")"));
        Assert.That(
            result,
            Does.Contain("Component(OrderService, \"OrderService\", \"\", \"Services\", $tags=\"color_eeeeee\")"));
    }

    [Test]
    public void Render_matches_mask_case_insensitively()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("OrderRepository", "OrderRepository", "Orders")],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*repository", "#1E88E5")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Contain("AddElementTag(\"color_1e88e5\", $bgColor=\"#1e88e5\", $fontColor=\"#ffffff\")"));
        Assert.That(result, Does.Contain("$tags=\"color_1e88e5\""));
    }

    [Test]
    public void Render_matches_mask_with_question_mark_wildcard()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("OrderService", "OrderService", "Orders"),
                new C4ComponentDiagram.C4Component("OrderManager", "OrderManager", "Managers"),
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("Order?ervice", "#123456")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(
            result,
            Does.Contain("Component(OrderService, \"OrderService\", \"\", \"Orders\", $tags=\"color_123456\")"));
        Assert.That(
            result,
            Does.Contain("Component(OrderManager, \"OrderManager\", \"\", \"Managers\")"));
        Assert.That(CountStringOccurrences(result, "$tags="), Is.EqualTo(1));
    }

    [Test]
    public void Render_matches_method_component_by_mask()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("HomeController.GetUsersAsync", "HomeController.GetUsersAsync", "Users"),
                new C4ComponentDiagram.C4Component("HomeController.Index", "HomeController.Index", "Index"),
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("HomeController.Get*", "#123456")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Contain("$tags=\"color_123456\""));
        Assert.That(CountStringOccurrences(result, "$tags=\"color_123456\""), Is.EqualTo(1));
    }

    [Test]
    public void Render_ignores_mask_without_matches()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("OrderService", "OrderService", "Orders")],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*NoSuchComponent", "#123456")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Not.Contain("AddElementTag"));
        Assert.That(result, Does.Not.Contain("$tags"));
    }

    [Test]
    public void Render_shares_one_tag_for_components_with_same_color()
    {
        var diagram = new C4ComponentDiagram(
            Components: [
                new C4ComponentDiagram.C4Component("OrderRepository", "OrderRepository", "Orders"),
                new C4ComponentDiagram.C4Component("UserRepository", "UserRepository", "Users"),
            ],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(CountStringOccurrences(result, "AddElementTag(\"color_528354\""), Is.EqualTo(1));
        Assert.That(CountStringOccurrences(result, "$tags=\"color_528354\""), Is.EqualTo(2));
    }

    [Test]
    public void Render_keeps_white_font_color_in_element_tag()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("OrderRepository", "OrderRepository", "Orders")],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());
        var colors = new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]);

        var result = PlantUmlRenderer.Render(diagram, colors);

        Assert.That(result, Does.Contain("$fontColor=\"#ffffff\""));
    }

    private static int CountStringOccurrences(string text, string pattern)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(pattern, index, StringComparison.Ordinal)) != -1)
        {
            count++;
            index += pattern.Length;
        }
        return count;
    }

    [Test]
    public void Render_uses_builtin_stdlib_include_instead_of_remote_url()
    {
        var diagram = new C4ComponentDiagram(
            Components: [new C4ComponentDiagram.C4Component("MyApp", "MyApp", string.Empty)],
            Relations: Array.Empty<C4ComponentDiagram.C4Relation>());

        var result = PlantUmlRenderer.Render(diagram);

        Assert.That(result, Does.Contain("!include <C4/C4_Component.puml>"));
        Assert.That(result, Does.Not.Contain("https://"));
    }
}
