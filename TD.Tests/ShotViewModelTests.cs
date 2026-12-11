using TowerDefence.ViewModels;

namespace TD.Tests;

public class ShotViewModelTests
{
    [Fact]
    public void Normal_shot_is_a_line()
    {
        var shot = new ShotViewModel(0, 0, 100, 100);

        Assert.True(shot.IsLine);
        Assert.False(shot.IsArea);
    }

    [Fact]
    public void Area_shot_is_centered_on_target()
    {
        var shot = new ShotViewModel(
            0, 0, 100, 100, radius: 50);

        Assert.True(shot.IsArea);
        Assert.False(shot.IsLine);

        Assert.Equal(100, shot.Diameter);
        Assert.Equal(50, shot.AreaX);
        Assert.Equal(50, shot.AreaY);
    }

    [Fact]
    public void Area_shot_disappears_after_lifetime()
    {
        var shot = new ShotViewModel(
            0, 0, 100, 100, radius: 50);

        Assert.False(shot.Tick(0.1));
        Assert.True(shot.Tick(0.3));
        Assert.Equal(0, shot.Opacity);
    }
}