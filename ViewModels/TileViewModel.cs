using Avalonia.Media;
using TowerDefence.Models;

namespace TowerDefence.ViewModels;

public class TileViewModel : ViewModelBase
{
    public double ScreenX { get; }
    public double ScreenY { get; }
    public double Size => DisplayConstants.TileSize;
    public IBrush Fill { get; }

    public TileViewModel(Tile tile, int x, int y)
    {
        ScreenX = x * DisplayConstants.TileSize;
        ScreenY = y * DisplayConstants.TileSize;

        Fill = tile.Type switch
        {
            TileType.Path => Brushes.Tan,
            TileType.Spawn => Brushes.Orange,
            TileType.Base => Brushes.Purple,
            _ => Brushes.ForestGreen   // Buildable
        };
    }
}