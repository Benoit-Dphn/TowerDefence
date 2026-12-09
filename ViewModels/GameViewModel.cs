using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using Avalonia.Media;
using TowerDefence.Models;
using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels;

public class GameViewModel : ViewModelBase
{
    private readonly GameEngine _engine;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;

    private TowerOptionViewModel? _selectedOption;
    private string _message = "";
    private GridPosition? _hoverCell;

    public ObservableCollection<TileViewModel> Tiles { get; } = new();
    public ObservableCollection<TowerViewModel> Towers { get; } = new();
    public ObservableCollection<EnemyViewModel> Enemies { get; } = new();
    public ObservableCollection<TowerOptionViewModel> TowerOptions { get; } = new();
    public ObservableCollection<ShotViewModel> Shots { get; } = new();

    public int Gold => _engine.Gold;
    public int BaseHealth => _engine.BaseHealth;
    public GameState State => _engine.State;

    public bool IsGhostVisible => _selectedOption != null && _hoverCell != null;

    public double GhostX => (_hoverCell?.X ?? 0) * DisplayConstants.TileSize;
    public double GhostY => (_hoverCell?.Y ?? 0) * DisplayConstants.TileSize;
    public double GhostSize => DisplayConstants.TileSize;

    public double GhostRangeDiameter => (_selectedOption?.Range ?? 0) * 2 * DisplayConstants.TileSize;
    public double GhostRangeX => ((_hoverCell?.X ?? 0) + 0.5) * DisplayConstants.TileSize - GhostRangeDiameter / 2;
    public double GhostRangeY => ((_hoverCell?.Y ?? 0) + 0.5) * DisplayConstants.TileSize - GhostRangeDiameter / 2;

    public IBrush GhostBrush => CanPlaceGhost ? Brushes.LimeGreen : Brushes.Red;

    private bool CanPlaceGhost =>
        _selectedOption != null
        && _hoverCell is { } cell
        && _engine.Map.IsInside(cell.X, cell.Y)
        && _engine.Map[cell.X, cell.Y].CanBuild
        && _engine.Gold >= _selectedOption.Cost;

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public double BoardWidth => _engine.Map.Width * DisplayConstants.TileSize;
    public double BoardHeight => _engine.Map.Height * DisplayConstants.TileSize;

    public GameViewModel(GameEngine engine, IEnumerable<TowerDefinition> towerDefinitions)
    {
        _engine = engine;

        for (int y = 0; y < engine.Map.Height; y++)
            for (int x = 0; x < engine.Map.Width; x++)
                Tiles.Add(new TileViewModel(engine.Map[x, y], x, y));

        foreach (var definition in towerDefinitions)
            TowerOptions.Add(new TowerOptionViewModel(definition, SelectOption));

        _engine.TowerFired += OnTowerFired;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => OnTick();

        RefreshOptions();   // état correct dès le premier affichage
    }

    public void Start()
    {
        _clock.Start();
        _lastTick = _clock.Elapsed;
        _timer.Start();
    }

    public void Stop() => _timer.Stop();

    // Appelé par la View, en pixels relatifs à la carte.
    public void OnBoardClicked(double pixelX, double pixelY)
    {
        if (_selectedOption == null) return;

        int x = (int)Math.Floor(pixelX / DisplayConstants.TileSize);
        int y = (int)Math.Floor(pixelY / DisplayConstants.TileSize);

        var tower = _selectedOption.Definition.Create(new GridPosition(x, y));

        Message = _engine.BuildTower(tower) ? "" : "Impossible de construire ici.";
        RefreshView();
    }

    public void CancelSelection()
    {
        _selectedOption = null;
        Message = "";
        RefreshOptions();
    }

    private void SelectOption(TowerOptionViewModel option)
    {
        // un second clic sur la même tour annule la sélection
        _selectedOption = ReferenceEquals(_selectedOption, option) ? null : option;
        Message = _selectedOption == null ? "" : $"Cliquez sur une case verte : {_selectedOption.Name}";
        RefreshOptions();
    }

    private void RefreshOptions()
    {
        // plus assez d'or pour la tour choisie : on annule la sélection
        if (_selectedOption != null && _engine.Gold < _selectedOption.Cost)
            _selectedOption = null;

        foreach (var option in TowerOptions)
            option.Refresh(_engine.Gold, ReferenceEquals(option, _selectedOption));

        NotifyGhost();
    }

    private void OnTick()
    {
        var now = _clock.Elapsed;
        double dt = Math.Min((now - _lastTick).TotalSeconds, 0.1);
        _lastTick = now;

        for (int i = Shots.Count - 1; i >= 0; i--)
            if (Shots[i].Tick(dt))
                Shots.RemoveAt(i);

        _engine.Update(dt);

        Sync(_engine.Enemies, Enemies, e => new EnemyViewModel(e), vm => vm.Model);
        foreach (var enemy in Enemies)
            enemy.Refresh();

        RefreshView();

        if (_engine.State != GameState.Playing)
            Stop();
    }

    private void RefreshView()
    {
        Sync(_engine.Towers, Towers, t => new TowerViewModel(t), vm => vm.Model);

        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(State));

        RefreshOptions();

        NotifyGhost();
    }

    private static void Sync<TModel, TVm>(
        IEnumerable<TModel> models,
        ObservableCollection<TVm> viewModels,
        Func<TModel, TVm> create,
        Func<TVm, TModel> getModel) where TModel : class
    {
        var current = models.ToList();

        for (int i = viewModels.Count - 1; i >= 0; i--)
            if (!current.Contains(getModel(viewModels[i])))
                viewModels.RemoveAt(i);

        foreach (var model in current)
            if (!viewModels.Any(vm => ReferenceEquals(getModel(vm), model)))
                viewModels.Add(create(model));
    }

    private void NotifyGhost()
    {
        OnPropertyChanged(nameof(IsGhostVisible));
        OnPropertyChanged(nameof(GhostX));
        OnPropertyChanged(nameof(GhostY));
        OnPropertyChanged(nameof(GhostSize));
        OnPropertyChanged(nameof(GhostRangeDiameter));
        OnPropertyChanged(nameof(GhostRangeX));
        OnPropertyChanged(nameof(GhostRangeY));
        OnPropertyChanged(nameof(GhostBrush));
    }

    public void OnBoardHovered(double pixelX, double pixelY)
    {
        int x = (int)Math.Floor(pixelX / DisplayConstants.TileSize);
        int y = (int)Math.Floor(pixelY / DisplayConstants.TileSize);

        _hoverCell = _engine.Map.IsInside(x, y) ? new GridPosition(x, y) : null;
        NotifyGhost();
    }

    public void OnBoardLeft()
    {
        _hoverCell = null;
        NotifyGhost();
    }

    private void OnTowerFired(Tower tower, Vector2 target)
    {
        double size = DisplayConstants.TileSize;

        Shots.Add(new ShotViewModel(
            tower.Center.X * size, tower.Center.Y * size,   // cases → pixels
            target.X * size, target.Y * size));
    }
}