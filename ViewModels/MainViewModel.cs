using System;
using System.IO;
using TowerDefence.Models;
using TowerDefence.Models.Score;
using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels;

public class MainViewModel : ViewModelBase
{
    public GameViewModel Game { get; }

    private static GameEngine CreateEngine()
    {
        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Data",
            "level1.json");

        return LevelLoader.Load(path);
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

        var scorePath = Path.Combine(
        Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData),
        "TowerDefence",
        "scores.json");

        var repository = new JsonScoreRepository(scorePath);

        Game = new GameViewModel(
            CreateEngine, towers, repository);
    }
}