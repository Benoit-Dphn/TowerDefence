using System;
using Avalonia;

namespace TowerDefence.ViewModels;

public class ShotViewModel : ViewModelBase
{
    private readonly double _lifetime;
    private double _remaining;

    public Point Start { get; }
    public Point End { get; }

    public double Radius { get; }

    public bool IsArea => Radius > 0;
    public bool IsLine => !IsArea;

    public double Diameter => Radius * 2;

    public double AreaX => End.X - Radius;
    public double AreaY => End.Y - Radius;

    public double Opacity =>
        Math.Max(0, _remaining / _lifetime);

    public ShotViewModel(
        double startX, double startY,
        double endX, double endY,
        double radius = 0)
    {
        Start = new Point(startX, startY);
        End = new Point(endX, endY);

        Radius = radius;

        _lifetime = IsArea ? 0.30 : 0.12;
        _remaining = _lifetime;
    }

    public bool Tick(double dt)
    {
        _remaining -= dt;

        OnPropertyChanged(nameof(Opacity));

        return _remaining <= 0;
    }
}