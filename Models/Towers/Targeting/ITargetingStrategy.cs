namespace TowerDefence.Models.Towers.Targeting;

using System.Collections.Generic;
using Enemies;

public interface ITargetingStrategy
{
    Enemy? SelectTarget(Tower tower, IEnumerable<Enemy> candidates);
}