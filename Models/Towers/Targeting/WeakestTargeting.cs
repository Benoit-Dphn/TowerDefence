using System.Collections.Generic;
using System.Linq;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.Targeting;

public class WeakestTargeting : ITargetingStrategy
{
    public Enemy? SelectTarget(
        Tower tower, IEnumerable<Enemy> candidates)
    {
        return candidates
            .Where(e => e.IsAlive)
            .MinBy(e => e.Health);
    }
}