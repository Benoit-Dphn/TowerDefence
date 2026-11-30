using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public class GameViewModel : ViewModelBase
{
    private readonly GameEngine _engine;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;

    public ObservableCollection<TileViewModel> Tiles { get; } = new();
    public ObservableCollection<TowerViewModel> Towers { get; } = new();
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();

    public int Gold => _engine.Gold;
    public int BaseHealth => _engine.BaseHealth;
    public GameState State => _engine.State;

    public double BoardWidth => _engine.Map.Width * DisplayConstants.TileSize;
    public double BoardHeight => _engine.Map.Height * DisplayConstants.TileSize;

    public GameViewModel(GameEngine engine)
    {
        _engine = engine;

        for (int y = 0; y < engine.Map.Height; y++)
            for (int x = 0; x < engine.Map.Width; x++)
                Tiles.Add(new TileViewModel(engine.Map[x, y], x, y));

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => OnTick();
    }

    public void Start()
    {
        _clock.Start();
        _lastTick = _clock.Elapsed;
        _timer.Start();
    }

    public void Stop() => _timer.Stop();

    private void OnTick()
    {
        var now = _clock.Elapsed;
        double dt = Math.Min((now - _lastTick).TotalSeconds, 0.1);   // plafond : pas de saut énorme
        _lastTick = now;

        _engine.Update(dt);

        Sync(_engine.Towers, Towers, t => new TowerViewModel(t), vm => vm.Model);
        Sync(_engine.Enemies, Enemies, e => new EnemyViewModel(e), vm => vm.Model);

        foreach (var enemy in Enemies)
            enemy.Refresh();

        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(State));

        if (_engine.State != GameState.Playing)
            Stop();
    }

    // Aligne la liste des VM sur celle du modèle : retire les disparus, ajoute les nouveaux.
    private static void Sync<TModel, TVm>(
        IEnumerable<TModel> models,
        ObservableCollection<TVm> viewModels,
        Func<TModel, TVm> create,
        Func<TVm, TModel> getModel) where TModel : class
    {
        var current = models.ToList();   // copie : la liste du moteur peut changer

        for (int i = viewModels.Count - 1; i >= 0; i--)
            if (!current.Contains(getModel(viewModels[i])))
                viewModels.RemoveAt(i);

        foreach (var model in current)
            if (!viewModels.Any(vm => ReferenceEquals(getModel(vm), model)))
                viewModels.Add(create(model));
    }
}