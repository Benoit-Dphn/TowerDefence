namespace TowerDefence.Models;

using System;
using System.Collections.Generic;
using System.Linq;

public static class PathBuilder
{
    // Renvoie les centres de cases (en cases, +0.5), du spawn jusqu'à la base.
    public static List<Vector2> Build(Map map)
    {
        var start = Find(map, TileType.Spawn);
        var path = new List<Vector2> { Center(start) };
        var visited = new HashSet<GridPosition> { start };
        var current = start;

        while (map[current.X, current.Y].Type != TileType.Base)
        {
            var next = Neighbors(current)
                .Where(p => map.IsInside(p.X, p.Y))
                .Where(p => !visited.Contains(p))
                .Where(p => map[p.X, p.Y].Type is TileType.Path or TileType.Base)
                .ToList();

            if (next.Count == 0)
                throw new InvalidOperationException($"Le chemin s'arrête en ({current.X}, {current.Y}) sans atteindre la base.");
            if (next.Count > 1)
                throw new InvalidOperationException($"Embranchement en ({current.X}, {current.Y}) : un seul chemin est géré.");

            current = next[0];
            visited.Add(current);
            path.Add(Center(current));
        }

        return path;
    }

    private static GridPosition Find(Map map, TileType type)
    {
        GridPosition? found = null;

        for (int x = 0; x < map.Width; x++)
            for (int y = 0; y < map.Height; y++)
                if (map[x, y].Type == type)
                {
                    if (found != null)
                        throw new InvalidOperationException($"Plusieurs cases {type} dans la carte.");
                    found = new GridPosition(x, y);
                }

        return found ?? throw new InvalidOperationException($"Aucune case {type} dans la carte.");
    }

    private static IEnumerable<GridPosition> Neighbors(GridPosition p)
    {
        yield return new GridPosition(p.X + 1, p.Y);
        yield return new GridPosition(p.X - 1, p.Y);
        yield return new GridPosition(p.X, p.Y + 1);
        yield return new GridPosition(p.X, p.Y - 1);
    }

    private static Vector2 Center(GridPosition p) => new(p.X + 0.5, p.Y + 0.5);
}