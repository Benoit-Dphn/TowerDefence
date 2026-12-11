using System.Collections.Generic;
using System.Linq;

namespace TowerDefence.Models.Enemies;

public class FlyingEnemy : Enemy
{
    public override string Color => "DarkGoldenrod";
    public FlyingEnemy(IEnumerable<Vector2> path)
        : base(DirectPath(path),
               maxHealth: 40,
               speed: 1.2,
               reward: 20,
               baseDamage: 2)
    {
    }

    private static IEnumerable<Vector2> DirectPath(
        IEnumerable<Vector2> path)
    {
        var points = path.ToList();

        if (points.Count < 2)
            throw new System.ArgumentException(
                "Le chemin doit avoir au moins 2 points.",
                nameof(path));

        return new[] { points[0], points[^1] };
    }
}