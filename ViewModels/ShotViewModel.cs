using System;
using Avalonia;

namespace TowerDefence.ViewModels;

public class ShotViewModel : ViewModelBase
{
    private const double Lifetime = 0.12;   // secondes
    private double _remaining = Lifetime;

    public Point Start { get; }
    public Point End { get; }
    public double Opacity => Math.Max(0, _remaining / Lifetime);   // 1 → 0

    public ShotViewModel(double startX, double startY, double endX, double endY)
    {
        Start = new Point(startX, startY);
        End = new Point(endX, endY);
    }

    // Renvoie true quand le tir est fini et doit être retiré.
    public bool Tick(double dt)
    {
        _remaining -= dt;
        OnPropertyChanged(nameof(Opacity));
        return _remaining <= 0;
    }
}