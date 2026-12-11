using System.Collections.Generic;
using TowerDefence.Models.Effects;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers;

public class SlowTower : Tower
{
    public const int Price = 60;
    public override string Color => "DeepSkyBlue";

    public SlowTower(GridPosition position)
        : base(position, cost: Price)
    {
        Range = 2.5;
        Damage = 2;
        FireRate = 1;
    }

    protected override void Attack(Enemy target, IEnumerable<Enemy> allEnemies)
    {
        target.TakeDamage(Damage);
        target.ApplyEffect(new SlowEffect(1.2));
    }
}