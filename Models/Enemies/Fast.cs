using System.Collections.Generic;

namespace TowerDefence.Models.Enemies;

public class FastEnemy : Enemy
{
    public override string Color => "HotPink";
    public FastEnemy(IEnumerable<Vector2> path) :
           base(path,
           maxHealth: 50,
           speed: 2.0,
           reward: 10,
           baseDamage: 1)
    { }
}