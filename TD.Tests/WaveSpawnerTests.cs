using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Waves;

namespace TD.Tests;

public class WaveSpawnerTests
{
    private static readonly Vector2[] Path = { new(0.5, 0.5), new(5.5, 0.5) };

    [Fact]
    public void First_enemy_spawns_immediately()
    {
        var spawner = new WaveSpawner(new[] { new SpawnGroup(2, 1.0, p => new FastEnemy(p)) });

        var spawned = spawner.Update(0, Path);

        Assert.Single(spawned);
    }

    [Fact]
    public void Next_enemy_waits_for_the_interval()
    {
        var spawner = new WaveSpawner(new[] { new SpawnGroup(2, 1.0, p => new FastEnemy(p)) });
        spawner.Update(0, Path);                       // 1er ennemi

        Assert.Empty(spawner.Update(0.5, Path));       // trop tôt
        Assert.Single(spawner.Update(0.5, Path));      // 1,0 s écoulée
    }

    [Fact]
    public void IsFinished_only_after_every_enemy_spawned()
    {
        var spawner = new WaveSpawner(new[] { new SpawnGroup(2, 1.0, p => new FastEnemy(p)) });

        spawner.Update(0, Path);
        Assert.False(spawner.IsFinished);

        spawner.Update(1.0, Path);
        Assert.True(spawner.IsFinished);
    }

    [Fact]
    public void Groups_spawn_in_order()
    {
        var spawner = new WaveSpawner(new SpawnGroup[]
        {
            new(1, 2.0, p => new FastEnemy(p)),
            new(1, 1.0, p => new TankEnemy(p)),
        });

        Assert.IsType<FastEnemy>(Assert.Single(spawner.Update(0, Path)));
        Assert.Empty(spawner.Update(1.0, Path));       // pause entre les groupes
        Assert.IsType<TankEnemy>(Assert.Single(spawner.Update(1.0, Path)));
        Assert.True(spawner.IsFinished);
    }

    [Fact]
    public void Group_with_no_enemy_is_rejected()
    {
        Assert.Throws<ArgumentException>(() =>
            new WaveSpawner(new[] { new SpawnGroup(0, 1.0, p => new FastEnemy(p)) }));
    }

    [Fact]
    public void Multiple_groups_spawn_all_enemies_in_order()
    {
        var spawner = new WaveSpawner(new SpawnGroup[]
        {
            new(2, 1.0, p => new FastEnemy(p)),
            new(3, 1.0, p => new TankEnemy(p)),
            new(4, 1.0, p => new FlyingEnemy(p))
        });

        var enemies = spawner.Update(10.0, Path);

        Assert.Equal(9, enemies.Count);

        Assert.All(enemies.Take(2),
            e => Assert.IsType<FastEnemy>(e));

        Assert.All(enemies.Skip(2).Take(3),
            e => Assert.IsType<TankEnemy>(e));

        Assert.All(enemies.Skip(5),
            e => Assert.IsType<FlyingEnemy>(e));

        Assert.True(spawner.IsFinished);
    }
}