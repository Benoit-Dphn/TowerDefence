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
    public GameState State { get; private set; } = GameState.Ready;
    public int Score => Gold + BaseHealth * 100;

    public event Action<Tower, Vector2>? TowerFired;
    private void OnTowerFired(Tower tower, Vector2 target) => TowerFired?.Invoke(tower, target);

    public bool CanManageTowers => State == GameState.Ready || State == GameState.Playing;

    public int GameSpeed { get; private set; } = 1;

    public void Start()
    {
        if (State == GameState.Ready)
            State = GameState.Playing;
    }

    public void Pause()
    {
        if (State == GameState.Playing)
            State = GameState.Paused;
    }

    public void Resume()
    {
        if (State == GameState.Paused)
            State = GameState.Playing;
    }

    public void SetGameSpeed(int speed)
    {
        if (speed < 1 || speed > 3)
            throw new ArgumentOutOfRangeException(nameof(speed));

        GameSpeed = speed;
    }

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

        if (State != GameState.Playing && State != GameState.Ready) return false;
        if (!Map.IsInside(p.X, p.Y)) return false;
        if (!Map[p.X, p.Y].CanBuild) return false;
        if (Gold < tower.Cost) return false;
        if (!CanManageTowers) return false;

        Gold -= tower.Cost;
        Map[p.X, p.Y].Tower = tower;
        _towers.Add(tower);
        tower.Fired += OnTowerFired;
        return true;
    }

    public void Update(double dt)
    {
        if (State != GameState.Playing) return;
        dt *= GameSpeed;

        if (_spawner != null)
            foreach (var enemy in _spawner.Update(dt, Path))
                _enemies.Add(enemy);

        foreach (var enemy in _enemies)
            enemy.Update(dt);

        foreach (var enemy in _enemies.Where(e => e.HasReachedBase))
            BaseHealth -= enemy.BaseDamage;
        _enemies.RemoveAll(e => e.HasReachedBase);

        foreach (var tower in _towers)
            tower.Update(dt, _enemies);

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

    public bool CanUpgradeTower(Tower tower)
    {
        return CanManageTowers
            && _towers.Contains(tower)
            && tower.CanUpgrade
            && Gold >= tower.UpgradeCost;
    }

    public bool UpgradeTower(Tower tower)
    {
        if (!CanUpgradeTower(tower)) return false;

        int price = tower.UpgradeCost;

        if (!tower.Upgrade()) return false;

        Gold -= price;
        return true;
    }

    public bool CanSellTower(Tower tower)
    {
        return CanManageTowers
            && _towers.Contains(tower);
    }

    public bool SellTower(Tower tower)
    {
        if (!CanSellTower(tower)) return false;

        Gold += tower.SellValue;

        tower.Fired -= OnTowerFired;
        _towers.Remove(tower);

        Map[tower.Position.X, tower.Position.Y].Tower = null;

        return true;
    }
}