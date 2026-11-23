using TowerDefence.Models.Enemies;

namespace TowerDefence.ViewModels;

public class EnemyViewModel : ViewModelBase
{
    public Enemy Model { get; }
    public double Size => DisplayConstants.EnemySize;

    public EnemyViewModel(Enemy model) => Model = model;

    public double ScreenX => Model.Position.X * DisplayConstants.TileSize - Size / 2;
    public double ScreenY => Model.Position.Y * DisplayConstants.TileSize - Size / 2;

    // Appelé après chaque Update du moteur : l'ennemi a bougé
    public void Refresh()
    {
        OnPropertyChanged(nameof(ScreenX));
        OnPropertyChanged(nameof(ScreenY));
    }
}