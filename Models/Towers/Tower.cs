namespace TowerDefence.Models.Towers;

using TowerDefence.Models;
using System.Collections.Generic;
using System.Linq;
using Enemies;
using Targeting;
using System;

public abstract class Tower
{
    public GridPosition Position { get; }
    public int Level { get; private set; } = 1;
    public double Range { get; protected set; }
    public double Damage { get; protected set; }
    public double FireRate { get; protected set; }
    public int Cost { get; }
    public ITargetingStrategy Targeting { get; set; } = new NearestTargeting();
    public event Action<Tower, Vector2>? Fired;
    public virtual double AttackRadius => 0;

    private double _cooldown;

    public Vector2 Center => new(Position.X + 0.5, Position.Y + 0.5);

    public const int MaxLevel = 3;

    public bool CanUpgrade => Level < MaxLevel;
    public int UpgradeCost => Cost * Level / 2;

    public int TotalInvested { get; private set; }
    public int SellValue => TotalInvested / 2;
    public virtual string Color => "Gray";

    public bool IsInRange(Enemy enemy)
    {
        double dx = enemy.Position.X - Center.X;
        double dy = enemy.Position.Y - Center.Y;
        return dx * dx + dy * dy <= Range * Range;
    }

    protected Tower(GridPosition position, int cost)
    {
        Position = position;
        Cost = cost;
        TotalInvested = cost;
    }

    public void Update(double dt, IEnumerable<Enemy> enemies)
    {
        _cooldown -= dt;
        if (_cooldown > 0) return;

        var inRange = enemies.Where(e => e.IsAlive && IsInRange(e));
        var target = Targeting.SelectTarget(this, inRange);
        if (target == null) return;

        Attack(target, enemies);
        _cooldown = 1.0 / FireRate;
        Fired?.Invoke(this, target.Position);
    }

    protected abstract void Attack(Enemy target, IEnumerable<Enemy> allEnemies);

    internal bool Upgrade()
    {
        if (!CanUpgrade) return false;

        TotalInvested += UpgradeCost;

        Level++;
        Damage *= 1.25;
        Range *= 1.10;

        return true;
    }
}