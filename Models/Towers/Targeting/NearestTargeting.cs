using System.Collections.Generic;
using System.Linq;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Towers.Targeting;

public class NearestTargeting : ITargetingStrategy
{
    public Enemy? SelectTarget(Tower tower, IEnumerable<Enemy> candidates)
    {
        var origin = tower.Center;

        return candidates
            .Where(e => e.IsAlive)
            .MinBy(e => DistanceSquared(origin, e.Position));
    }

    private static double DistanceSquared(Vector2 a, Vector2 b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return dx * dx + dy * dy;
    }
}