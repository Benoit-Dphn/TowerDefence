using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using Avalonia.Threading;
using Avalonia.Media;
using TowerDefence.Models;
using TowerDefence.Models.Towers;
using CommunityToolkit.Mvvm.Input;
using TowerDefence.Models.Score;

namespace TowerDefence.ViewModels;

public class GameViewModel : ViewModelBase
{
    private GameEngine _engine;
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();
    private TimeSpan _lastTick;
    public RelayCommand StartCommand { get; }
    public RelayCommand PauseCommand { get; }
    public RelayCommand ResumeCommand { get; }
    public RelayCommand RestartCommand { get; }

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

    public TowerViewModel? SelectedTower { get; private set; }
    public bool HasSelectedTower => SelectedTower != null;
    public RelayCommand UpgradeCommand { get; }
    public RelayCommand SellCommand { get; }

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
        && _engine.Gold >= _selectedOption.Cost
        && (State == GameState.Ready || State == GameState.Playing);

    public string Message
    {
        get => _message;
        private set => SetProperty(ref _message, value);
    }

    public double BoardWidth => _engine.Map.Width * DisplayConstants.TileSize;
    public double BoardHeight => _engine.Map.Height * DisplayConstants.TileSize;
    private IScoreRepository _scoreRepository;
    private readonly Func<LevelDefinition, IScoreRepository> _createScoreRepository;
    private bool _scoreSaved;
    public ObservableCollection<ScoreEntry> Scores { get; } = new();
    public int Score => _engine.Score;
    public int[] SpeedOptions { get; } = { 1, 2, 3 };
    private string _playerName = "Player";
    public string PlayerName
    {
        get => _playerName;
        set => SetProperty(ref _playerName, value);
    }
    public int GameSpeed
    {
        get => _engine.GameSpeed;

        set
        {
            if (value < 1 || value > 3) return;

            _engine.SetGameSpeed(value);
            OnPropertyChanged(nameof(GameSpeed));
        }
    }
    public GameViewModel(IEnumerable<LevelDefinition> levels, IEnumerable<TowerDefinition> towerDefinitions, Func<LevelDefinition, IScoreRepository> createScoreRepository)
    {
        Levels = levels.ToList();

        if (Levels.Count == 0)
            throw new ArgumentException("No level available.");

        _selectedLevel = Levels[0];

        _createScoreRepository = createScoreRepository;
        _scoreRepository = createScoreRepository(_selectedLevel);

        _engine = LevelLoader.Load(_selectedLevel.FilePath);

        var engine = _engine;

        for (int y = 0; y < engine.Map.Height; y++)
            for (int x = 0; x < engine.Map.Width; x++)
                Tiles.Add(new TileViewModel(engine.Map[x, y], x, y));

        foreach (var definition in towerDefinitions)
            TowerOptions.Add(new TowerOptionViewModel(definition, SelectOption));

        _engine.TowerFired += OnTowerFired;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) => OnTick();

        StartCommand = new RelayCommand(Start, () => State == GameState.Ready);
        PauseCommand = new RelayCommand(Pause, () => State == GameState.Playing);
        ResumeCommand = new RelayCommand(Resume, () => State == GameState.Paused);
        RestartCommand = new RelayCommand(Restart);

        UpgradeCommand = new RelayCommand(UpgradeSelectedTower, () => SelectedTower != null && _engine.CanUpgradeTower(SelectedTower.Model));
        SellCommand = new RelayCommand(SellSelectedTower, () => SelectedTower != null && _engine.CanSellTower(SelectedTower.Model));

        RefreshOptions();
        RefreshScores();
    }

    private void StartTimer()
    {
        _clock.Restart();
        _lastTick = _clock.Elapsed;
        _timer.Start();
    }
    public void Start()
    {
        _engine.Start();
        StartTimer();
        RefreshView();
    }
    public void Pause()
    {
        _engine.Pause();
        Stop();
        RefreshView();
    }
    public void Resume()
    {
        _engine.Resume();
        StartTimer();
        RefreshView();
    }
    public void Restart()
    {
        SelectTower(null);
        Stop();

        _engine.TowerFired -= OnTowerFired;
        _engine = LevelLoader.Load(SelectedLevel.FilePath);
        _engine.TowerFired += OnTowerFired;
        _scoreSaved = false;

        Towers.Clear();
        Enemies.Clear();
        Shots.Clear();
        Tiles.Clear();

        for (int y = 0; y < _engine.Map.Height; y++)
            for (int x = 0; x < _engine.Map.Width; x++)
                Tiles.Add(new TileViewModel(_engine.Map[x, y], x, y));

        _selectedOption = null;
        _hoverCell = null;
        Message = "";

        OnPropertyChanged(nameof(BoardWidth));
        OnPropertyChanged(nameof(BoardHeight));
        OnPropertyChanged(nameof(GameSpeed));

        RefreshView();
    }
    public void Stop() => _timer.Stop();

    public void OnBoardClicked(double pixelX, double pixelY)
    {
        int x = (int)Math.Floor(pixelX / DisplayConstants.TileSize);
        int y = (int)Math.Floor(pixelY / DisplayConstants.TileSize);

        if (!_engine.Map.IsInside(x, y)) return;

        var existingTower = _engine.Map[x, y].Tower;

        if (existingTower != null)
        {
            CancelSelection();

            SelectTower(Towers.FirstOrDefault(vm => ReferenceEquals(vm.Model, existingTower)));

            return;
        }

        SelectTower(null);

        if (_selectedOption == null) return;

        var tower = _selectedOption.Definition.Create(new GridPosition(x, y));

        Message = _engine.BuildTower(tower) ? "" : "Cannot build here.";

        RefreshView();
    }

    public void CancelSelection()
    {
        SelectTower(null);
        _selectedOption = null;
        Message = "";
        RefreshOptions();
    }

    private void SelectOption(TowerOptionViewModel option)
    {
        SelectTower(null);
        _selectedOption = ReferenceEquals(_selectedOption, option) ? null : option;
        Message = _selectedOption == null ? "" : $"Click on a green tile : {_selectedOption.Name}";
        RefreshOptions();
    }

    private void RefreshOptions()
    {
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
            if (Shots[i].Tick(dt * GameSpeed))
                Shots.RemoveAt(i);

        _engine.Update(dt);

        if (State == GameState.Won)
            SaveScore();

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
        OnPropertyChanged(nameof(CanChangeLevel));
        OnPropertyChanged(nameof(Score));

        RefreshOptions();

        StartCommand.NotifyCanExecuteChanged();
        PauseCommand.NotifyCanExecuteChanged();
        ResumeCommand.NotifyCanExecuteChanged();

        NotifyGhost();

        UpgradeCommand.NotifyCanExecuteChanged();
        SellCommand.NotifyCanExecuteChanged();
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
        double tileSize = DisplayConstants.TileSize;

        double radius = tower.AttackRadius * tileSize;

        Shots.Add(new ShotViewModel(
            tower.Center.X * tileSize,
            tower.Center.Y * tileSize,
            target.X * tileSize,
            target.Y * tileSize,
            radius));
    }

    private void SelectTower(TowerViewModel? tower)
    {
        SelectedTower = tower;

        OnPropertyChanged(nameof(SelectedTower));
        OnPropertyChanged(nameof(HasSelectedTower));

        UpgradeCommand.NotifyCanExecuteChanged();
        SellCommand.NotifyCanExecuteChanged();
    }

    private void UpgradeSelectedTower()
    {
        if (SelectedTower == null) return;

        _engine.UpgradeTower(SelectedTower.Model);

        SelectedTower.Refresh();
        RefreshView();
    }

    private void SellSelectedTower()
    {
        if (SelectedTower == null) return;

        if (_engine.SellTower(SelectedTower.Model))
            SelectTower(null);

        RefreshView();
    }

    private void RefreshScores()
    {
        Scores.Clear();

        try
        {
            var scores = _scoreRepository.Load();

            foreach (var score in scores.Take(10))
                Scores.Add(score);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Message = "Cannot load scores.";
        }
    }

    private void SaveScore()
    {
        if (_scoreSaved || State != GameState.Won)
            return;

        string name = string.IsNullOrWhiteSpace(PlayerName) ? "Player" : PlayerName.Trim();

        try
        {
            _scoreRepository.Save(new ScoreEntry(name, Score, DateTime.Now));
            _scoreSaved = true;
            RefreshScores();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            Message = "Cannot save score.";
        }
    }

    public IReadOnlyList<LevelDefinition> Levels { get; }

    private LevelDefinition _selectedLevel;

    public bool CanChangeLevel =>
        State == GameState.Ready ||
        State == GameState.Won ||
        State == GameState.Lost;

    public LevelDefinition SelectedLevel
    {
        get => _selectedLevel;

        set
        {
            if (value == null || !CanChangeLevel || value == _selectedLevel)
                return;

            _selectedLevel = value;

            OnPropertyChanged(nameof(SelectedLevel));

            _scoreRepository = _createScoreRepository(value);

            Restart();
            RefreshScores();
        }
    }
}