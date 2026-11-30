using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;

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
        engine.Spawn(new FastEnemy(engine.Path));      // dégâts : 1

        engine.Update(10);                             // largement assez pour arriver

        Assert.Equal(19, engine.BaseHealth);
        Assert.Empty(engine.Enemies);
    }

    [Fact]
    public void Dead_enemy_gives_gold_and_is_removed()
    {
        var engine = NewEngine(gold: 0);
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
        engine.Spawn(new FastEnemy(engine.Path));

        engine.Update(10);

        Assert.Equal(GameState.Lost, engine.State);
        Assert.Equal(0, engine.BaseHealth);
    }
}