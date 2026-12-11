using System;
using System.Collections.Generic;

namespace TowerDefence.Models.Enemies;

public class EnemyRegistry
{
    private readonly Dictionary<string, Func<IEnumerable<Vector2>, Enemy>> _factories = new();

    public void Register(string type, Func<IEnumerable<Vector2>, Enemy> factory)
    {
        _factories.Add(type, factory);
    }

    public Func<IEnumerable<Vector2>, Enemy> GetFactory(string type)
    {
        if (!_factories.TryGetValue(type, out var factory))
        {
            throw new FormatException(
                $"Ennemi inconnu : {type}");
        }

        return factory;
    }

    public static EnemyRegistry CreateDefault()
    {
        var registry = new EnemyRegistry();

        registry.Register("fast", p => new FastEnemy(p));
        registry.Register("tank", p => new TankEnemy(p));
        registry.Register("flying", p => new FlyingEnemy(p));

        return registry;
    }
}