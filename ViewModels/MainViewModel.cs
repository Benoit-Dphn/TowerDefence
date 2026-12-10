using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.ViewModels;

public class MainViewModel : ViewModelBase
{
    public GameViewModel Game { get; }

    private static GameEngine CreateEngine()
    {
        var spawner = new WaveSpawner(new[]
        {
            new SpawnGroup(5, 2.0, p => new FastEnemy(p)),
            new SpawnGroup(2, 3.0, p => new TankEnemy(p)),
            new SpawnGroup(3, 2.5, p => new FlyingEnemy(p)),
        });

        return new GameEngine(
            MapParser.Parse(Levels.Level1),
            spawner: spawner);
    }

    public MainViewModel()
    {
        var towers = new[]
        {
            new TowerDefinition("Basique", BasicTower.Price,
                pos => new BasicTower(pos)),

            new TowerDefinition("Zone", AreaTower.Price,
                pos => new AreaTower(pos)),

            new TowerDefinition("Gel", SlowTower.Price,
                pos => new SlowTower(pos)),
        };

        Game = new GameViewModel(CreateEngine, towers);
    }
}