using System;
using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using Xunit;

namespace TD.Tests;

public class EnemyRegistryTests
{
    private static readonly Vector2[] Path =
    {
        new(0.5, 0.5),
        new(5.5, 0.5)
    };

    [Theory]
    [InlineData("fast", typeof(FastEnemy))]
    [InlineData("tank", typeof(TankEnemy))]
    [InlineData("flying", typeof(FlyingEnemy))]
    public void Default_registry_creates_correct_enemy(
        string type, Type expectedType)
    {
        var registry = EnemyRegistry.CreateDefault();

        var factory = registry.GetFactory(type);

        Assert.IsType(expectedType, factory(Path));
    }

    [Fact]
    public void Unknown_enemy_is_rejected()
    {
        var registry = EnemyRegistry.CreateDefault();

        Assert.Throws<FormatException>(
            () => registry.GetFactory("unknown"));
    }

    [Fact]
    public void Registry_can_register_new_enemy()
    {
        var registry = new EnemyRegistry();

        registry.Register("custom", p => new FastEnemy(p));

        var factory = registry.GetFactory("custom");

        Assert.IsType<FastEnemy>(factory(Path));
    }

    [Fact]
    public void Duplicate_type_is_rejected()
    {
        var registry = EnemyRegistry.CreateDefault();

        Assert.Throws<ArgumentException>(() =>
            registry.Register("fast", p => new FastEnemy(p)));
    }
}