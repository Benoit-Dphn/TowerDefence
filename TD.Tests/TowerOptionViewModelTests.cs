using TowerDefence.Models.Towers;
using TowerDefence.ViewModels;

namespace TD.Tests;

public class TowerOptionViewModelTests
{
    [Fact]
    public void Option_is_disabled_when_gold_is_below_cost()
    {
        var definition = new TowerDefinition("Basique", 50, p => new BasicTower(p));
        TowerOptionViewModel? picked = null;
        var option = new TowerOptionViewModel(definition, o => picked = o);

        option.Refresh(gold: 49, isSelected: false);
        Assert.False(option.IsAffordable);
        Assert.False(option.SelectCommand.CanExecute(null));
        Assert.True(option.DisplayOpacity < 1.0);

        option.Refresh(gold: 50, isSelected: false);
        Assert.True(option.IsAffordable);
        Assert.Equal(1.0, option.DisplayOpacity);

        option.SelectCommand.Execute(null);
        Assert.Same(option, picked);
    }

    [Fact]
    public void Option_exposes_the_range_of_its_tower()
    {
        var definition = new TowerDefinition("Basique", 50, p => new BasicTower(p));

        var option = new TowerOptionViewModel(definition, _ => { });

        Assert.Equal(2.5, option.Range);
    }
}