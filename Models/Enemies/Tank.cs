using System.Collections.Generic;

namespace TowerDefence.Models.Enemies;

public class TankEnemy : Enemy
{
    public override string Color => "DarkOrchid";
    public TankEnemy(IEnumerable<Vector2> path) :
           base(path,
           maxHealth: 200,
           speed: 0.6,
           reward: 25,
           baseDamage: 3)
    { }
}