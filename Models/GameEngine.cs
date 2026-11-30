using System.Collections.Generic;
using System.Linq;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;

namespace TowerDefence.Models;

public class GameEngine
{
    private readonly List<Enemy> _enemies = new();
    private readonly List<Tower> _towers = new();

    public Map Map { get; }
    public IReadOnlyList<Vector2> Path { get; }
    public IReadOnlyList<Enemy> Enemies => _enemies;
    public IReadOnlyList<Tower> Towers => _towers;

    public int Gold { get; private set; }
    public int BaseHealth { get; private set; }
    public GameState State { get; private set; } = GameState.Playing;

    public GameEngine(Map map, int startingGold = 100, int baseHealth = 20)
    {
        Map = map;
        Path = PathBuilder.Build(map);   // calculé une seule fois
        Gold = startingGold;
        BaseHealth = baseHealth;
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
        return true;
    }

    public void Update(double dt)
    {
        if (State != GameState.Playing) return;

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

        // 6. défaite ?
        if (BaseHealth <= 0)
        {
            BaseHealth = 0;
            State = GameState.Lost;
        }
    }
}