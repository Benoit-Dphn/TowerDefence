namespace TowerDefence.ViewModels;

public class ShotViewModel : ViewModelBase
{
    private double _remaining = 0.12;               // durée de vie en secondes
    public double StartX, StartY, EndX, EndY;       // en pixels
    public double Opacity => _remaining / 0.12;     // s'efface

    public bool Tick(double dt)                     // true = à retirer
    {
        _remaining -= dt;
        OnPropertyChanged(nameof(Opacity));
        return _remaining <= 0;
    }
}