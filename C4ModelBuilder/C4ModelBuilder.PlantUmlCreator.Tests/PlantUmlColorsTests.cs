namespace C4ModelBuilder.PlantUmlCreator.Tests;

[TestFixture]
public class PlantUmlColorsTests
{
    [Test]
    public void Rule_accepts_valid_mask_and_color_and_normalizes_color_to_lowercase()
    {
        var rule = new PlantUmlColorRule("*Repository", "#1E88E5");

        Assert.That(rule.Mask, Is.EqualTo("*Repository"));
        Assert.That(rule.Color, Is.EqualTo("#1e88e5"));
    }

    [Test]
    public void Rule_throws_when_mask_is_empty_or_whitespace()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule(string.Empty, "#ffffff"));
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("   ", "#ffffff"));
    }

    [Test]
    public void Rule_throws_when_mask_contains_colon()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("a:b", "#ffffff"));
    }

    [Test]
    public void Rule_throws_when_color_has_no_hash_symbol()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("*", "ffffff"));
    }

    [Test]
    public void Rule_throws_when_color_has_wrong_length()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("*", "#fff"));
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("*", "#fffffff"));
    }

    [Test]
    public void Rule_throws_when_color_contains_non_hex_characters()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("*", "#zzzzzz"));
    }

    [Test]
    public void Rule_throws_when_color_is_null()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColorRule("*", null!));
    }

    [Test]
    public void Colors_throws_when_rules_are_null()
    {
        Assert.Throws<ArgumentNullException>(() => new PlantUmlColors(null!));
    }

    [Test]
    public void Colors_accepts_empty_rules_and_has_no_rules()
    {
        var colors = new PlantUmlColors([]);

        Assert.That(colors.Rules, Is.Empty);
    }

    [Test]
    public void Colors_throws_when_rules_contain_null()
    {
        Assert.Throws<ArgumentException>(() => new PlantUmlColors([null!]));
    }

    [Test]
    public void Colors_preserves_rule_order()
    {
        var first = new PlantUmlColorRule("*", "#eeeeee");
        var second = new PlantUmlColorRule("*Repository", "#528354");

        var colors = new PlantUmlColors([first, second]);

        Assert.That(colors.Rules, Is.EqualTo(new[] { first, second }));
    }
}
