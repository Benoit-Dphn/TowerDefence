using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using TowerDefence.Models;
using TowerDefence.Models.Towers;

namespace TowerDefence.ViewModels;

public class TowerOptionViewModel : ViewModelBase
{
    private bool _isAffordable;
    private bool _isSelected;

    public TowerDefinition Definition { get; }
    public string Name => Definition.Name;
    public int Cost => Definition.Cost;
    public RelayCommand SelectCommand { get; }
    public double Range { get; }

    public bool IsAffordable
    {
        get => _isAffordable;
        private set
        {
            if (SetProperty(ref _isAffordable, value))
                OnPropertyChanged(nameof(DisplayOpacity));
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        private set
        {
            if (SetProperty(ref _isSelected, value))
                OnPropertyChanged(nameof(BorderBrush));
        }
    }

    public double DisplayOpacity => IsAffordable ? 1.0 : 0.35;
    public IBrush BorderBrush => IsSelected ? Brushes.Gold : Brushes.Transparent;

    public TowerOptionViewModel(TowerDefinition definition, Action<TowerOptionViewModel> onSelect)
    {
        Definition = definition;
        Range = definition.Create(new GridPosition(0, 0)).Range;   // tour jetable, juste pour lire la portée
        SelectCommand = new RelayCommand(() => onSelect(this), () => IsAffordable);
    }

    public void Refresh(int gold, bool isSelected)
    {
        IsAffordable = gold >= Cost;
        IsSelected = isSelected;
        SelectCommand.NotifyCanExecuteChanged();   // le bouton se (dés)active
    }
}