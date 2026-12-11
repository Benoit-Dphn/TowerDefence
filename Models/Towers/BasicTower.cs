using System.Collections.Generic;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers;

public class BasicTower : Tower
{
    public const int Price = 50;
    public override string Color => "SaltedGray";
    public BasicTower(GridPosition position)
        : base(position, cost: 50)
    {
        Range = 2.5;      // en cases, depuis le centre de la tour
        Damage = 10;
        FireRate = 1.5;   // tirs par seconde
    }

    protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
    {
        target.TakeDamage(Damage);
    }
}