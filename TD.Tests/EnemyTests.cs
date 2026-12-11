using TowerDefence.Models;
using TowerDefence.Models.Effects;
using TowerDefence.Models.Enemies;

namespace TD.Tests;

public class EnemyTests
{
    private static readonly Vector2[] Straight =
        { new(0.5, 0.5), new(10.5, 0.5) };

    [Fact]
    public void Enemy_moves_proportionally_to_time()
    {
        var enemy = new FastEnemy(Straight);   // vitesse 2.0

        enemy.Update(1.0);

        Assert.Equal(2.5, enemy.Position.X, 5);
        Assert.False(enemy.HasReachedBase);
    }

    [Fact]
    public void SpeedMultiplier_slows_the_enemy()
    {
        var enemy = new FastEnemy(Straight) { SpeedMultiplier = 0.5 };

        enemy.Update(1.0);

        Assert.Equal(1.5, enemy.Position.X, 5);
    }

    [Fact]
    public void Huge_dt_walks_the_whole_level_without_cutting_corners()
    {
        var path = PathBuilder.Build(MapParser.Parse(Levels.Level1));
        var enemy = new FastEnemy(path);

        enemy.Update(100);   // beaucoup plus que nécessaire

        Assert.True(enemy.HasReachedBase);
        Assert.Equal(path[^1], enemy.Position);
    }

    [Fact]
    public void TakeDamage_kills_at_zero_health()
    {
        var enemy = new TankEnemy(Straight);   // 200 PV

        enemy.TakeDamage(199);
        Assert.True(enemy.IsAlive);

        enemy.TakeDamage(1);
        Assert.False(enemy.IsAlive);
    }

    [Fact]
    public void Path_with_less_than_two_points_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => new FastEnemy(new[] { new Vector2(0.5, 0.5) }));
    }

    [Fact]
    public void Slowed_enemy_moves_slower()
    {
        var enemy = new FastEnemy(Straight);

        enemy.ApplyEffect(new SlowEffect(1.2));
        enemy.Update(1.0);

        Assert.Equal(1.5, enemy.Position.X, 5);
    }

    [Fact]
    public void Multiple_slows_do_not_stack()
    {
        var enemy = new FastEnemy(Straight);

        enemy.ApplyEffect(new SlowEffect(1.2));
        enemy.ApplyEffect(new SlowEffect(1.2));

        Assert.Equal(0.5, enemy.SpeedMultiplier);
    }

    [Fact]
    public void Applying_slow_again_refreshes_duration()
    {
        var enemy = new FastEnemy(Straight);

        enemy.ApplyEffect(new SlowEffect(1.2));
        enemy.Update(1.0);

        enemy.ApplyEffect(new SlowEffect(1.2));
        enemy.Update(0.5);

        Assert.Equal(0.5, enemy.SpeedMultiplier);
    }

    [Fact]
    public void FlyingEnemy_has_correct_stats()
    {
        var enemy = new FlyingEnemy(Straight);

        Assert.Equal(40, enemy.Health);
        Assert.Equal(1.2, enemy.Speed);
        Assert.Equal(20, enemy.Reward);
        Assert.Equal(2, enemy.BaseDamage);
    }

    [Fact]
    public void FlyingEnemy_ignores_path_corners()
    {
        var path = new[]
        {
            new Vector2(0, 0),
            new Vector2(0, 4),
            new Vector2(3, 4)
        };

        var enemy = new FlyingEnemy(path);

        enemy.Update(1.0);

        Assert.Equal(0.72, enemy.Position.X, 5);
        Assert.Equal(0.96, enemy.Position.Y, 5);
    }

    [Fact]
    public void FlyingEnemy_reaches_base_directly()
    {
        var path = new[]
        {
            new Vector2(0, 0),
            new Vector2(0, 4),
            new Vector2(3, 4)
        };

        var enemy = new FlyingEnemy(path);

        enemy.Update(5.0);

        Assert.True(enemy.HasReachedBase);
        Assert.Equal(path[^1], enemy.Position);
    }

    [Fact]
    public void Slow_effect_expires()
    {
        var enemy = new FastEnemy(Straight);

        enemy.ApplyEffect(new SlowEffect(1.2));

        Assert.Equal(0.5, enemy.SpeedMultiplier);

        enemy.Update(1.3);

        Assert.Equal(1.0, enemy.SpeedMultiplier);
    }

    [Fact]
    public void Slow_effect_can_be_applied_after_expiration()
    {
        var enemy = new FastEnemy(Straight);

        enemy.ApplyEffect(new SlowEffect(1.2));
        enemy.Update(1.3);

        enemy.ApplyEffect(new SlowEffect(1.2));

        Assert.Equal(0.5, enemy.SpeedMultiplier);
    }
}