using System;
using System.IO;
using TowerDefence.Models;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Score;

namespace TowerDefence.ViewModels;

public class MainViewModel : ViewModelBase
{
    public GameViewModel Game { get; }

    public MainViewModel()
    {
        var towers = TowerRegistry.CreateDefault().Definitions;

        var dataPath = Path.Combine(
            AppContext.BaseDirectory,
            "Data");

        var levels = LevelCatalog.Load(dataPath);

        var scoreDirectory = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "TowerDefence");

        Game = new GameViewModel(
            levels,
            towers,
            level => new JsonScoreRepository(
                Path.Combine(
                    scoreDirectory,
                    level.Name == "level1"
                        ? "scores.json"
                        : $"scores-{level.Name}.json")));
    }
}