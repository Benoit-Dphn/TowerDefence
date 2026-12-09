using System;
using System.Collections.Generic;
using System.Linq;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models;

public class GameEngine
{
    private readonly List<Enemy> _enemies = new();
    private readonly List<Tower> _towers = new();
    private readonly WaveSpawner? _spawner;

    public Map Map { get; }
    public IReadOnlyList<Vector2> Path { get; }
    public IReadOnlyList<Enemy> Enemies => _enemies;
    public IReadOnlyList<Tower> Towers => _towers;

    public int Gold { get; private set; }
    public int BaseHealth { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;

    public event Action<Tower, Vector2>? TowerFired;
    private void OnTowerFired(Tower tower, Vector2 target) => TowerFired?.Invoke(tower, target);

    public GameEngine(Map map, int startingGold = 100, int baseHealth = 20, WaveSpawner? spawner = null)
    {
        Map = map;
        Path = PathBuilder.Build(map);
        Gold = startingGold;
        BaseHealth = baseHealth;
        _spawner = spawner;
    }

    public void Spawn(Enemy enemy) => _enemies.Add(enemy);

    public bool BuildTower(Tower tower)
    {
        var p = tower.Position;

        if (State != GameState.Playing) return false;
        if (!Map.IsInside(p.X, p.Y)) return false;
        if (!Map[p.X, p.Y].CanBuild) return false;
        if (Gold < tower.Cost) return false;

        Gold -= tower.Cost;
        Map[p.X, p.Y].Tower = tower;
        _towers.Add(tower);
        tower.Fired += OnTowerFired;
        return true;
    }

    public void Update(double dt)
    {
        if (State != GameState.Playing) return;

        if (_spawner != null)
            foreach (var enemy in _spawner.Update(dt, Path))
                _enemies.Add(enemy);

        // 1. ralentissements remis à zéro (les tours le réappliquent ensuite)
        foreach (var enemy in _enemies)
            enemy.SpeedMultiplier = 1.0;

        // 2. les ennemis avancent
        foreach (var enemy in _enemies)
            enemy.Update(dt);

        // 3. ceux qui sont arrivés à la base : dégâts, puis retrait
        foreach (var enemy in _enemies.Where(e => e.HasReachedBase))
            BaseHealth -= enemy.BaseDamage;
        _enemies.RemoveAll(e => e.HasReachedBase);

        // 4. les tours tirent sur ceux qui restent
        foreach (var tower in _towers)
            tower.Update(dt, _enemies);

        // 5. les morts : récompense, puis retrait
        foreach (var enemy in _enemies.Where(e => !e.IsAlive))
            Gold += enemy.Reward;
        _enemies.RemoveAll(e => !e.IsAlive);

        if (BaseHealth <= 0)
        {
            BaseHealth = 0;
            State = GameState.Lost;
        }
        else if (_spawner != null && _spawner.IsFinished && _enemies.Count == 0)
        {
            State = GameState.Won;
        }
    }
}