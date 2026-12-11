using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TD.Tests;

public class GameEngineTests
{
    // Carte minimale : spawn, chemin, base, plus une rangée constructible.
    private static GameEngine NewEngine(int gold = 100, int baseHealth = 20)
        => new(MapParser.Parse(new[] { "S#B", "..." }), gold, baseHealth);

    [Fact]
    public void BuildTower_costs_gold_and_occupies_the_tile()
    {
        var engine = NewEngine(gold: 100);

        bool built = engine.BuildTower(new BasicTower(new GridPosition(1, 1)));

        Assert.True(built);
        Assert.Equal(50, engine.Gold);                 // BasicTower coûte 50
        Assert.Single(engine.Towers);
        Assert.NotNull(engine.Map[1, 1].Tower);
    }

    [Fact]
    public void BuildTower_refused_on_path_tile()
    {
        var engine = NewEngine();

        Assert.False(engine.BuildTower(new BasicTower(new GridPosition(1, 0))));
        Assert.Equal(100, engine.Gold);                // rien n'a été dépensé
    }

    [Fact]
    public void BuildTower_refused_without_enough_gold()
    {
        var engine = NewEngine(gold: 10);

        Assert.False(engine.BuildTower(new BasicTower(new GridPosition(1, 1))));
        Assert.Empty(engine.Towers);
    }

    [Fact]
    public void BuildTower_refused_on_occupied_tile()
    {
        var engine = NewEngine(gold: 200);
        engine.BuildTower(new BasicTower(new GridPosition(1, 1)));

        Assert.False(engine.BuildTower(new BasicTower(new GridPosition(1, 1))));
        Assert.Equal(150, engine.Gold);                // une seule tour payée
    }

    [Fact]
    public void Enemy_reaching_base_hurts_it_and_is_removed()
    {
        var engine = NewEngine(baseHealth: 20);
        engine.Start();
        engine.Spawn(new FastEnemy(engine.Path));      // dégâts : 1

        engine.Update(10);                             // largement assez pour arriver

        Assert.Equal(19, engine.BaseHealth);
        Assert.Empty(engine.Enemies);
    }

    [Fact]
    public void Dead_enemy_gives_gold_and_is_removed()
    {
        var engine = NewEngine(gold: 0);
        engine.Start();
        var enemy = new FastEnemy(engine.Path);        // récompense : 10
        engine.Spawn(enemy);
        enemy.TakeDamage(999);

        engine.Update(0.016);

        Assert.Equal(10, engine.Gold);
        Assert.Empty(engine.Enemies);
    }

    [Fact]
    public void Game_is_lost_when_base_health_reaches_zero()
    {
        var engine = NewEngine(baseHealth: 1);
        engine.Start();
        engine.Spawn(new FastEnemy(engine.Path));

        engine.Update(10);

        Assert.Equal(GameState.Lost, engine.State);
        Assert.Equal(0, engine.BaseHealth);
    }

    [Fact]
    public void Game_is_won_when_all_waves_are_done_and_no_enemy_is_left()
    {
        var map = MapParser.Parse(new[] { "S#B", "..." });
        var spawner = new WaveSpawner(new[] { new SpawnGroup(1, 1.0, p => new FastEnemy(p)) });
        var engine = new GameEngine(map, spawner: spawner);

        engine.Start();
        engine.Update(10);   // l'ennemi apparaît, arrive à la base (19 PV restants)

        Assert.Equal(GameState.Won, engine.State);
    }

    [Fact]
    public void Game_is_not_won_while_an_enemy_is_alive()
    {
        var map = MapParser.Parse(new[] { "S#B", "..." });
        var spawner = new WaveSpawner(new[] { new SpawnGroup(1, 1.0, p => new FastEnemy(p)) });
        var engine = new GameEngine(map, spawner: spawner);

        engine.Start();
        engine.Update(0.016);   // spawn, mais l'ennemi est encore en route

        Assert.Equal(GameState.Playing, engine.State);
        Assert.Single(engine.Enemies);
    }

    [Fact]
    public void Loss_has_priority_over_victory()
    {
        var map = MapParser.Parse(new[] { "S#B", "..." });
        var spawner = new WaveSpawner(new[] { new SpawnGroup(1, 1.0, p => new FastEnemy(p)) });
        var engine = new GameEngine(map, baseHealth: 1, spawner: spawner);

        engine.Start();
        engine.Update(10);   // dernier ennemi, mais il tue la base

        Assert.Equal(GameState.Lost, engine.State);
    }

    [Fact]
    public void Engine_relays_tower_shots()
    {
        var engine = NewEngine(gold: 100);
        engine.Start();
        engine.BuildTower(new BasicTower(new GridPosition(1, 1)));
        engine.Spawn(new TankEnemy(engine.Path));   // 200 PV : survit au tir
        int shots = 0;
        engine.TowerFired += (_, _) => shots++;

        engine.Update(0.016);

        Assert.Equal(1, shots);
    }

    [Fact]
    public void Game_initially_waits_to_start()
    {
        var engine = NewEngine();

        Assert.Equal(GameState.Ready, engine.State);
    }

    [Fact]
    public void Start_changes_state_to_playing()
    {
        var engine = NewEngine();

        engine.Start();

        Assert.Equal(GameState.Playing, engine.State);
    }

    [Fact]
    public void Enemy_does_not_move_before_start()
    {
        var engine = NewEngine();
        var enemy = new FastEnemy(engine.Path);
        engine.Spawn(enemy);

        var position = enemy.Position;
        engine.Update(1.0);

        Assert.Equal(position, enemy.Position);
    }

    [Fact]
    public void Pause_freezes_enemies()
    {
        var engine = NewEngine();
        var enemy = new FastEnemy(engine.Path);
        engine.Spawn(enemy);

        engine.Start();
        engine.Pause();

        var position = enemy.Position;
        engine.Update(1.0);

        Assert.Equal(GameState.Paused, engine.State);
        Assert.Equal(position, enemy.Position);
    }

    [Fact]
    public void Resume_allows_enemies_to_move()
    {
        var engine = NewEngine();
        var enemy = new FastEnemy(engine.Path);
        engine.Spawn(enemy);

        engine.Start();
        engine.Pause();
        engine.Resume();

        var position = enemy.Position;
        engine.Update(0.1);

        Assert.Equal(GameState.Playing, engine.State);
        Assert.NotEqual(position, enemy.Position);
    }

    [Fact]
    public void Building_is_allowed_before_start()
    {
        var engine = NewEngine();

        Assert.True(engine.BuildTower(
            new BasicTower(new GridPosition(1, 1))));
    }

    [Fact]
    public void Building_is_refused_during_pause()
    {
        var engine = NewEngine();

        engine.Start();
        engine.Pause();

        Assert.False(engine.BuildTower(
            new BasicTower(new GridPosition(1, 1))));
    }

    [Fact]
    public void Upgrade_increases_level_and_stats()
    {
        var engine = NewEngine(gold: 100);
        var tower = new BasicTower(new GridPosition(1, 1));
        engine.BuildTower(tower);

        Assert.True(engine.UpgradeTower(tower));

        Assert.Equal(2, tower.Level);
        Assert.Equal(12.5, tower.Damage, 5);
        Assert.Equal(2.75, tower.Range, 5);
        Assert.Equal(25, engine.Gold);
    }

    [Fact]
    public void Upgrade_refused_without_enough_gold()
    {
        var engine = NewEngine(gold: 50);
        var tower = new BasicTower(new GridPosition(1, 1));
        engine.BuildTower(tower);

        Assert.False(engine.UpgradeTower(tower));
        Assert.Equal(1, tower.Level);
        Assert.Equal(0, engine.Gold);
    }

    [Fact]
    public void Tower_cannot_exceed_max_level()
    {
        var engine = NewEngine(gold: 500);
        var tower = new BasicTower(new GridPosition(1, 1));
        engine.BuildTower(tower);

        Assert.True(engine.UpgradeTower(tower));
        Assert.True(engine.UpgradeTower(tower));
        Assert.False(engine.UpgradeTower(tower));

        Assert.Equal(3, tower.Level);
        Assert.Equal(375, engine.Gold);
    }

    [Fact]
    public void Sell_refunds_gold_and_frees_tile()
    {
        var engine = NewEngine(gold: 100);
        var tower = new BasicTower(new GridPosition(1, 1));
        engine.BuildTower(tower);

        Assert.True(engine.SellTower(tower));

        Assert.Equal(75, engine.Gold);
        Assert.Empty(engine.Towers);
        Assert.Null(engine.Map[1, 1].Tower);
        Assert.True(engine.Map[1, 1].CanBuild);
    }

    [Fact]
    public void Sell_includes_upgrade_in_refund()
    {
        var engine = NewEngine(gold: 100);
        var tower = new BasicTower(new GridPosition(1, 1));

        engine.BuildTower(tower);
        engine.UpgradeTower(tower);
        engine.SellTower(tower);

        Assert.Equal(62, engine.Gold);
    }

    [Fact]
    public void Tower_cannot_be_sold_twice()
    {
        var engine = NewEngine(gold: 100);
        var tower = new BasicTower(new GridPosition(1, 1));
        engine.BuildTower(tower);

        Assert.True(engine.SellTower(tower));
        Assert.False(engine.SellTower(tower));

        Assert.Equal(75, engine.Gold);
    }

    [Fact]
    public void Score_is_calculated_correctly()
    {
        var engine = NewEngine(gold: 100, baseHealth: 20);

        Assert.Equal(2100, engine.Score);
    }

    [Fact]
    public void Default_game_speed_is_one()
    {
        var engine = NewEngine();

        Assert.Equal(1, engine.GameSpeed);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Game_speed_can_be_changed(int speed)
    {
        var engine = NewEngine();

        engine.SetGameSpeed(speed);

        Assert.Equal(speed, engine.GameSpeed);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(4)]
    public void Invalid_game_speed_is_rejected(int speed)
    {
        var engine = NewEngine();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => engine.SetGameSpeed(speed));
    }

    [Fact]
    public void Game_speed_accelerates_enemies()
    {
        var engine = NewEngine();
        var enemy = new FastEnemy(engine.Path);

        engine.Spawn(enemy);
        engine.SetGameSpeed(2);
        engine.Start();

        engine.Update(0.25);

        Assert.Equal(1.5, enemy.Position.X, 5);
    }
}