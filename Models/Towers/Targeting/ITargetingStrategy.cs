namespace TowerDefence.Models.Towers.Targeting;

public interface ITargetingStrategy
{
    Enemy? SelectTarget(Tower tower, IEnumerable<Enemy> candidates);
}