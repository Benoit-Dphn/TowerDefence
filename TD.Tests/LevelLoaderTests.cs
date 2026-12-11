using TowerDefence.Models;
using TowerDefence.Models.Enemies;

namespace TD.Tests;

public class LevelLoaderTests
{
    private const string ValidJson = """
    {
        "startingGold": 150,
        "baseHealth": 30,
        "map": ["S#B", "..."],
        "waves": [
            {
                "type": "fast",
                "count": 2,
                "interval": 1.0
            }
        ]
    }
    """;

    [Fact]
    public void Loader_reads_initial_stats()
    {
        var engine = LevelLoader.Parse(ValidJson);

        Assert.Equal(150, engine.Gold);
        Assert.Equal(30, engine.BaseHealth);
    }

    [Fact]
    public void Loader_reads_map()
    {
        var engine = LevelLoader.Parse(ValidJson);

        Assert.Equal(3, engine.Map.Width);
        Assert.Equal(2, engine.Map.Height);
        Assert.Equal(TileType.Spawn, engine.Map[0, 0].Type);
        Assert.Equal(TileType.Base, engine.Map[2, 0].Type);
    }

    [Theory]
    [InlineData("fast", typeof(FastEnemy))]
    [InlineData("tank", typeof(TankEnemy))]
    [InlineData("flying", typeof(FlyingEnemy))]
    public void Loader_creates_correct_enemy(
        string type, Type expectedType)
    {
        var json = ValidJson.Replace("fast", type);
        var engine = LevelLoader.Parse(json);

        engine.Start();
        engine.Update(0.016);

        Assert.IsType(expectedType,
            Assert.Single(engine.Enemies));
    }

    [Fact]
    public void Loader_rejects_unknown_enemy()
    {
        var json = ValidJson.Replace("fast", "unknown");

        Assert.Throws<FormatException>(
            () => LevelLoader.Parse(json));
    }

    [Fact]
    public void Loader_rejects_negative_gold()
    {
        var json = ValidJson.Replace("150", "-10");

        Assert.Throws<FormatException>(
            () => LevelLoader.Parse(json));
    }

    [Fact]
    public void Loader_creates_independent_games()
    {
        var first = LevelLoader.Parse(ValidJson);
        var second = LevelLoader.Parse(ValidJson);

        Assert.NotSame(first, second);
        Assert.NotSame(first.Map, second.Map);
    }

    [Fact]
    public void Loader_accepts_custom_enemy_registry()
    {
        var registry = EnemyRegistry.CreateDefault();

        registry.Register("custom", p => new TankEnemy(p));

        var json = ValidJson.Replace("fast", "custom");

        var engine = LevelLoader.Parse(json, registry);

        engine.Start();
        engine.Update(0.016);

        Assert.IsType<TankEnemy>(
            Assert.Single(engine.Enemies));
    }
}