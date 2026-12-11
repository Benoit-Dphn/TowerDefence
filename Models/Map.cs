namespace TowerDefence.Models;

using System;

public class Map
{
    private readonly Tile[,] _tiles;
    public int Width { get; }
    public int Height { get; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "La carte doit avoir une taille positive.");

        Width = width;
        Height = height;
        _tiles = new Tile[width, height];

        // Par défaut : cases constructibles. Plus aucune case n'est null.
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                _tiles[x, y] = new Tile(TileType.Buildable);
    }

    public Tile this[int x, int y] => _tiles[x, y];

    public bool IsInside(int x, int y)
        => x >= 0 && x < Width && y >= 0 && y < Height;

    public void SetTile(int x, int y, Tile tile)
    {
        if (!IsInside(x, y))
            throw new ArgumentOutOfRangeException(nameof(x), $"Tile ({x}, {y}) outside the tile.");

        _tiles[x, y] = tile;
    }
}