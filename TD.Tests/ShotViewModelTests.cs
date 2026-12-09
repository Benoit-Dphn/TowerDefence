using TowerDefence.ViewModels;

namespace TD.Tests;

public class ShotViewModelTests
{
    [Fact]
    public void Shot_fades_then_expires()
    {
        var shot = new ShotViewModel(0, 0, 10, 10);

        Assert.False(shot.Tick(0.05));
        Assert.InRange(shot.Opacity, 0.01, 0.99);   // en train de s'effacer
        Assert.True(shot.Tick(0.1));                // durée dépassée
        Assert.Equal(0, shot.Opacity);
    }
}