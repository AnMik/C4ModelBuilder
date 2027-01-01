namespace C4ModelBuilder.PlantUmlCreator.Tests;

[TestFixture]
public class ColorResolverTests
{
    [Test]
    public void Resolve_returns_null_when_colors_are_not_set()
    {
        var resolver = new ColorResolver(null);

        Assert.That(resolver.Resolve("OrderRepository"), Is.Null);
    }

    [Test]
    public void Resolve_returns_null_when_no_rule_matches()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]));

        Assert.That(resolver.Resolve("OrderService"), Is.Null);
    }

    [Test]
    public void Resolve_returns_color_when_mask_matches_alias()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("*Repository", "#528354")]));

        Assert.That(resolver.Resolve("OrderRepository"), Is.EqualTo("#528354"));
    }

    [Test]
    public void Resolve_matches_mask_case_insensitively()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("*repository", "#1e88e5")]));

        Assert.That(resolver.Resolve("OrderRepository"), Is.EqualTo("#1e88e5"));
    }

    [Test]
    public void Resolve_matches_asterisk_as_any_sequence()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("Home*Async", "#123456")]));

        Assert.That(resolver.Resolve("HomeController.GetUsersAsync"), Is.EqualTo("#123456"));
        Assert.That(resolver.Resolve("HomeController.Index"), Is.Null);
    }

    [Test]
    public void Resolve_matches_question_mark_as_single_character()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("Order?ervice", "#123456")]));

        Assert.That(resolver.Resolve("OrderService"), Is.EqualTo("#123456"));
        Assert.That(resolver.Resolve("OrderSService"), Is.Null);
        Assert.That(resolver.Resolve("Orderervice"), Is.Null);
    }

    [Test]
    public void Resolve_lets_last_matching_rule_win()
    {
        var resolver = new ColorResolver(
            new PlantUmlColors([
                new PlantUmlColorRule("*", "#eeeeee"),
                new PlantUmlColorRule("*Repository", "#528354"),
            ]));

        Assert.That(resolver.Resolve("OrderRepository"), Is.EqualTo("#528354"));
        Assert.That(resolver.Resolve("OrderService"), Is.EqualTo("#eeeeee"));
    }

    [Test]
    public void Resolve_treats_regex_special_characters_in_mask_literally()
    {
        var resolver = new ColorResolver(new PlantUmlColors([new PlantUmlColorRule("HomeController.Get*", "#123456")]));

        Assert.That(resolver.Resolve("HomeController.GetUsersAsync"), Is.EqualTo("#123456"));
        Assert.That(resolver.Resolve("HomeControllerXGetUsersAsync"), Is.Null);
    }
}
