using System;
using System.Collections.Generic;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Waves;

public record SpawnGroup(int Count, double Interval, Func<IEnumerable<Vector2>, Enemy> Create);