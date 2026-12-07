using Avalonia.Controls;
using Avalonia.Input;
using TowerDefence.ViewModels;

namespace TowerDefence.Views;

public partial class GameView : UserControl
{
    public GameView()
    {
        InitializeComponent();
    }

    private void OnBoardPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not GameViewModel vm || sender is not Control board) return;

        var point = e.GetCurrentPoint(board);

        if (point.Properties.IsRightButtonPressed)
        {
            vm.CancelSelection();   // clic droit : annuler
            return;
        }

        if (point.Properties.IsLeftButtonPressed)
            vm.OnBoardClicked(point.Position.X, point.Position.Y);
    }

    private void OnBoardMoved(object? sender, PointerEventArgs e)
    {
        if (DataContext is not GameViewModel vm || sender is not Control board) return;

        var position = e.GetPosition(board);
        vm.OnBoardHovered(position.X, position.Y);
    }

    private void OnBoardExited(object? sender, PointerEventArgs e)
    {
        if (DataContext is GameViewModel vm)
            vm.OnBoardLeft();
    }
}