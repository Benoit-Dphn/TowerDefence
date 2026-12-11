using Avalonia.Media;
using TowerDefence.Models.Towers;
using TowerDefence.Models.Towers.Targeting;

namespace TowerDefence.ViewModels;

public class TowerViewModel : ViewModelBase
{
    public Tower Model { get; }
    public double Size => DisplayConstants.TowerSize;

    public TowerViewModel(Tower model) => Model = model;

    // Center est en cases : x TileSize pour les pixels, - Size/2 pour centrer la forme
    public double ScreenX => Model.Center.X * DisplayConstants.TileSize - Size / 2;
    public double ScreenY => Model.Center.Y * DisplayConstants.TileSize - Size / 2;

    public double RangeDiameter => Model.Range * 2 * DisplayConstants.TileSize;
    public double RangeX => Model.Center.X * DisplayConstants.TileSize - RangeDiameter / 2;
    public double RangeY => Model.Center.Y * DisplayConstants.TileSize - RangeDiameter / 2;

    public int Level => Model.Level;
    public double Damage => Model.Damage;
    public double Range => Model.Range;
    public int UpgradeCost => Model.UpgradeCost;
    public int SellValue => Model.SellValue;

    public void Refresh()
    {
        OnPropertyChanged(nameof(Level));
        OnPropertyChanged(nameof(Damage));
        OnPropertyChanged(nameof(Range));
        OnPropertyChanged(nameof(UpgradeCost));
        OnPropertyChanged(nameof(SellValue));

        OnPropertyChanged(nameof(RangeDiameter));
        OnPropertyChanged(nameof(RangeX));
        OnPropertyChanged(nameof(RangeY));
    }

    public string[] TargetingOptions { get; } =
    {
        "Le plus proche",
        "Le plus faible"
    };

    public int SelectedTargetingIndex
    {
        get => Model.Targeting is WeakestTargeting ? 1 : 0;

        set
        {
            switch (value)
            {
                case 0:
                    Model.Targeting = new NearestTargeting();
                    break;

                case 1:
                    Model.Targeting = new WeakestTargeting();
                    break;

                default:
                    return;
            }

            OnPropertyChanged(nameof(SelectedTargetingIndex));
        }
    }

    public IBrush Fill => Model switch
    {
        BasicTower => Brushes.SlateGray,
        AreaTower => Brushes.DarkOrange,
        SlowTower => Brushes.DeepSkyBlue,
        _ => Brushes.Gray
    };
}