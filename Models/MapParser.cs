namespace TowerDefence.Models;

using System;
using System.Collections.Generic;

public static class MapParser
{
    public static Map Parse(IReadOnlyList<string> lines)
    {
        if (lines.Count == 0)
            throw new ArgumentException("La carte est vide.", nameof(lines));

        int height = lines.Count;
        int width = lines[0].Length;

        var map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            if (lines[y].Length != width)
                throw new FormatException($"Ligne {y + 1} : {lines[y].Length} caractères, {width} attendus.");

            for (int x = 0; x < width; x++)
            {
                var type = lines[y][x] switch
                {
                    'S' => TileType.Spawn,
                    'B' => TileType.Base,
                    '#' => TileType.Path,
                    '.' => TileType.Buildable,
                    var c => throw new FormatException($"Caractère inconnu '{c}' en ({x}, {y}).")
                };

                map.SetTile(x, y, new Tile(type));
            }
        }

        return map;
    }
}