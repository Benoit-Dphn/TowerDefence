using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.Targeting;

namespace TD.Tests;

public class TowerTests
{
    // La tour est en case (5, 5), donc son centre est (5.5, 5.5). Portée : 2.5.
    private static BasicTower NewTower() => new(new GridPosition(5, 5));

    // Un ennemi immobile à une position donnée (on n'appelle pas enemy.Update).
    private static TankEnemy EnemyAt(double x, double y)
        => new(new[] { new Vector2(x, y), new Vector2(20.5, y) });

    [Fact]
    public void Tower_damages_enemy_in_range()
    {
        var tower = NewTower();
        var enemy = EnemyAt(6.5, 5.5);   // distance 1.0

        tower.Update(0.016, new[] { enemy });

        Assert.Equal(190, enemy.Health);   // 200 - 10
    }

    [Fact]
    public void Tower_ignores_enemy_out_of_range()
    {
        var tower = NewTower();
        var enemy = EnemyAt(0.5, 0.5);   // très loin

        tower.Update(0.016, new[] { enemy });

        Assert.Equal(200, enemy.Health);
    }

    [Fact]
    public void Cooldown_prevents_firing_every_frame()
    {
        var tower = NewTower();          // cadence 1.5 tirs/s : 0,67 s entre deux tirs
        var enemy = EnemyAt(6.5, 5.5);

        tower.Update(0.016, new[] { enemy });   // tire
        tower.Update(0.016, new[] { enemy });   // recharge : pas de tir
        Assert.Equal(190, enemy.Health);

        tower.Update(1.0, new[] { enemy });     // recharge finie : tire
        Assert.Equal(180, enemy.Health);
    }

    [Fact]
    public void Tower_targets_the_nearest_enemy_by_default()
    {
        var tower = NewTower();
        var near = EnemyAt(6.5, 5.5);    // distance 1.0
        var far = EnemyAt(7.5, 5.5);     // distance 2.0, encore dans la portée

        tower.Update(0.016, new[] { far, near });   // `far` en premier, exprès

        Assert.Equal(190, near.Health);
        Assert.Equal(200, far.Health);
    }

    [Fact]
    public void Tower_raises_Fired_when_it_shoots()
    {
        var tower = NewTower();
        var enemy = EnemyAt(6.5, 5.5);
        int shots = 0;
        tower.Fired += (_, _) => shots++;

        tower.Update(0.016, new[] { enemy });

        Assert.Equal(1, shots);
    }

    [Fact]
    public void Tower_does_not_raise_Fired_without_target()
    {
        var tower = NewTower();
        int shots = 0;
        tower.Fired += (_, _) => shots++;

        tower.Update(0.016, new[] { EnemyAt(0.5, 0.5) });   // hors de portée

        Assert.Equal(0, shots);
    }

    [Fact]
    public void AreaTower_damages_multiple_enemies()
    {
        var tower = new AreaTower(new GridPosition(5, 5));
        var target = EnemyAt(6.5, 5.5);
        var nearby = EnemyAt(7.5, 5.5);

        tower.Update(0.016, new[] { target, nearby });

        Assert.Equal(185, target.Health);
        Assert.Equal(185, nearby.Health);
    }

    [Fact]
    public void AreaTower_ignores_enemies_outside_blast()
    {
        var tower = new AreaTower(new GridPosition(5, 5));
        var target = EnemyAt(6.5, 5.5);
        var other = EnemyAt(8, 5.5);

        tower.Update(0.016, new[] { target, other });

        Assert.Equal(185, target.Health);
        Assert.Equal(200, other.Health);
    }

    [Fact]
    public void SlowTower_damages_and_slows_enemy()
    {
        var tower = new SlowTower(new GridPosition(5, 5));
        var enemy = EnemyAt(6.5, 5.5);

        tower.Update(0.016, new[] { enemy });

        Assert.Equal(198, enemy.Health);
        Assert.Equal(0.5, enemy.SpeedMultiplier);
    }

    [Fact]
    public void Tower_ignores_dead_enemies()
    {
        var tower = NewTower();
        var dead = EnemyAt(6.5, 5.5);
        var alive = EnemyAt(7.5, 5.5);

        dead.TakeDamage(200);

        tower.Update(0.016, new[] { dead, alive });

        Assert.Equal(0, dead.Health);
        Assert.Equal(190, alive.Health);
    }

    [Fact]
    public void WeakestTargeting_selects_lowest_health()
    {
        var tower = NewTower();
        tower.Targeting = new WeakestTargeting();

        var near = EnemyAt(6.5, 5.5);
        var weak = EnemyAt(7.5, 5.5);

        weak.TakeDamage(100);

        tower.Update(0.016, new[] { near, weak });

        Assert.Equal(200, near.Health);
        Assert.Equal(90, weak.Health);
    }

    [Fact]
    public void WeakestTargeting_respects_range()
    {
        var tower = NewTower();
        tower.Targeting = new WeakestTargeting();

        var near = EnemyAt(6.5, 5.5);
        var weak = EnemyAt(10.5, 5.5);

        weak.TakeDamage(100);

        tower.Update(0.016, new[] { near, weak });

        Assert.Equal(190, near.Health);
        Assert.Equal(100, weak.Health);
    }

    [Fact]
    public void Tower_can_change_targeting_strategy()
    {
        var tower = NewTower();

        var near = EnemyAt(6.5, 5.5);
        var weak = EnemyAt(7.5, 5.5);

        weak.TakeDamage(100);

        tower.Update(0.016, new[] { near, weak });

        Assert.Equal(190, near.Health);

        tower.Targeting = new WeakestTargeting();

        tower.Update(1.0, new[] { near, weak });

        Assert.Equal(190, near.Health);
        Assert.Equal(90, weak.Health);
    }

    [Fact]
    public void WeakestTargeting_returns_null_without_enemies()
    {
        var strategy = new WeakestTargeting();

        Assert.Null(strategy.SelectTarget(
            NewTower(), Array.Empty<Enemy>()));
    }

    [Fact]
    public void Basic_tower_has_no_attack_radius()
    {
        var tower = new BasicTower(new GridPosition(0, 0));

        Assert.Equal(0.0, tower.AttackRadius);
    }

    [Fact]
    public void Area_tower_exposes_its_blast_radius()
    {
        var tower = new AreaTower(new GridPosition(0, 0));

        Assert.Equal(AreaTower.BlastRadius, tower.AttackRadius);
    }

    [Fact]
    public void Slow_tower_has_no_attack_radius()
    {
        var tower = new SlowTower(new GridPosition(0, 0));

        Assert.Equal(0.0, tower.AttackRadius);
    }
}