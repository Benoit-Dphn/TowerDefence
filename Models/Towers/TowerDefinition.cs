using System;

namespace TowerDefence.Models.Towers;

public record TowerDefinition(string Name, int Cost, Func<GridPosition, Tower> Create);