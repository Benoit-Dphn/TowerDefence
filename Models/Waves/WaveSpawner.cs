using TowerDefence.Models.Enemies;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models.Waves;

public class WaveSpawner
{
    private readonly Queue<SpawnGroup> _groups;
    private SpawnGroup? _current;
    private int _spawnedInGroup;
    private double _timer;   // temps avant le prochain ennemi

    public WaveSpawner(IEnumerable<SpawnGroup> groups)
    {
        var list = groups.ToList();

        foreach (var g in list)
        {
            if (g.Count <= 0)
                throw new ArgumentException("Un groupe doit avoir au moins 1 ennemi.", nameof(groups));
            if (g.Interval < 0)
                throw new ArgumentException("L'intervalle ne peut pas être négatif.", nameof(groups));
        }

        _groups = new Queue<SpawnGroup>(list);
    }

    public bool IsFinished => _current == null && _groups.Count == 0;

    public IReadOnlyList<Enemy> Update(double dt, IReadOnlyList<Vector2> path)
    {
        var spawned = new List<Enemy>();
        _timer -= dt;

        while (_timer <= 0 && !IsFinished)
        {
            _current ??= StartNextGroup();

            spawned.Add(_current.Create(path));
            _spawnedInGroup++;
            _timer += _current.Interval;

            if (_spawnedInGroup >= _current.Count)
                _current = null;
        }

        return spawned;
    }

    private SpawnGroup StartNextGroup()
    {
        _spawnedInGroup = 0;
        return _groups.Dequeue();
    }
}