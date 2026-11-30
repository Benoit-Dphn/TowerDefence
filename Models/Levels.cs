using System.Collections.Generic;

namespace TowerDefence.Models;

public static class Levels
{
    // Provisoire. Plus tard : File.ReadAllLines("Data/level1.txt") donnera les mêmes lignes.
    public static readonly IReadOnlyList<string> Level1 = new[]
    {
        "S..........",
        "#########..",
        "........#..",
        "..#######..",
        "..#........",
        "..########B",
    };
}