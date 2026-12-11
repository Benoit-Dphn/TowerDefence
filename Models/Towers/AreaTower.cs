using System.Collections.Generic;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers;

public class AreaTower : Tower
{
    public const int Price = 75;
    public const double BlastRadius = 1.2;
    public override double AttackRadius => BlastRadius;
    public override string Color => "DarkOrange";

    public AreaTower(GridPosition position)
        : base(position, cost: Price)
    {
        Range = 3;
        Damage = 15;
        FireRate = 0.8;
    }

    protected override void Attack(
        Enemy target, IEnumerable<Enemy> allEnemies)
    {
        foreach (var enemy in allEnemies)
        {
            double dx = enemy.Position.X - target.Position.X;
            double dy = enemy.Position.Y - target.Position.Y;

            if (enemy.IsAlive &&
                dx * dx + dy * dy <= BlastRadius * BlastRadius)
            {
                enemy.TakeDamage(Damage);
            }
        }
    }
}