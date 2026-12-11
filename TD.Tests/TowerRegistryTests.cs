using TowerDefence.Models;
using TowerDefence.Models.Towers;

namespace TD.Tests;

public class TowerRegistryTests
{
    [Fact]
    public void Default_registry_contains_three_towers()
    {
        var registry = TowerRegistry.CreateDefault();

        Assert.Equal(3, registry.Definitions.Count);
    }

    [Fact]
    public void Registry_creates_correct_tower_types()
    {
        var registry = TowerRegistry.CreateDefault();
        var position = new GridPosition(1, 1);

        Assert.IsType<BasicTower>(
            registry.Definitions[0].Create(position));

        Assert.IsType<AreaTower>(
            registry.Definitions[1].Create(position));

        Assert.IsType<SlowTower>(
            registry.Definitions[2].Create(position));
    }

    [Fact]
    public void Registry_can_register_new_definition()
    {
        var registry = TowerRegistry.CreateDefault();

        registry.Register(
            new TowerDefinition("Custom", BasicTower.Price,
                pos => new BasicTower(pos)));

        Assert.Equal(4, registry.Definitions.Count);

        Assert.Equal("Custom",
            registry.Definitions.Last().Name);
    }

    [Fact]
    public void Definition_cost_matches_tower_cost()
    {
        var registry = TowerRegistry.CreateDefault();
        var position = new GridPosition(1, 1);

        foreach (var definition in registry.Definitions)
        {
            var tower = definition.Create(position);

            Assert.Equal(definition.Cost, tower.Cost);
        }
    }

    [Fact]
    public void Factory_creates_independent_towers()
    {
        var registry = TowerRegistry.CreateDefault();
        var definition = registry.Definitions[0];
        var position = new GridPosition(1, 1);

        var first = definition.Create(position);
        var second = definition.Create(position);

        Assert.NotSame(first, second);
    }
}