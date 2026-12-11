using System.Collections.Generic;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers;

public class BasicTower : Tower
{
    public const int Price = 50;
    public override string Color => "SlateGray";
    public BasicTower(GridPosition position) : base(position, cost: Price)
    {
        Range = 2.5;
        Damage = 10;
        FireRate = 1.5;
    }

    protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
    {
        target.TakeDamage(Damage);
    }
}