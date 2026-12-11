using System.Collections.Generic;

namespace TowerDefence.Models.Towers;

public class TowerRegistry
{
    private readonly List<TowerDefinition> _definitions = new();

    public IReadOnlyList<TowerDefinition> Definitions
        => _definitions.AsReadOnly();

    public void Register(TowerDefinition definition)
    {
        _definitions.Add(definition);
    }

    public static TowerRegistry CreateDefault()
    {
        var registry = new TowerRegistry();

        registry.Register(new TowerDefinition("Basique", BasicTower.Price, pos => new BasicTower(pos)));

        registry.Register(new TowerDefinition("Zone", AreaTower.Price, pos => new AreaTower(pos)));

        registry.Register(new TowerDefinition("Gel", SlowTower.Price, pos => new SlowTower(pos)));

        return registry;
    }
}