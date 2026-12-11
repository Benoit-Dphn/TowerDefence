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

        registry.Register(new TowerDefinition("Basic", BasicTower.Price, pos => new BasicTower(pos)));

        registry.Register(new TowerDefinition("Area", AreaTower.Price, pos => new AreaTower(pos)));

        registry.Register(new TowerDefinition("Freeze", SlowTower.Price, pos => new SlowTower(pos)));

        return registry;
    }
}