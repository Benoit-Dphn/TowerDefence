using TowerDefence.Models;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Waves;

namespace TowerDefence.ViewModels;

public class MainViewModel : ViewModelBase
{
    public GameViewModel Game { get; }

    public MainViewModel()
    {
        var spawner = new WaveSpawner(new[]
        {
            new SpawnGroup(5, 2.0, p => new FastEnemy(p)),
            new SpawnGroup(2, 3.0, p => new TankEnemy(p)),
        });

        var engine = new GameEngine(MapParser.Parse(Levels.Level1), spawner: spawner);

        // Provisoire : deux tours posées par le code, le temps d'avoir le clic souris
        engine.BuildTower(new BasicTower(new GridPosition(3, 0)));
        engine.BuildTower(new BasicTower(new GridPosition(4, 2)));

        Game = new GameViewModel(engine);
        Game.Start();
    }
}