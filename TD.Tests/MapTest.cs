using TowerDefence.Models;
using Xunit;

namespace TD.Tests;

public class MapTests
{
    [Fact]
    public void New_map_has_no_null_tile()
    {
        var map = new Map(5, 3);

        for (int x = 0; x < 5; x++)
            for (int y = 0; y < 3; y++)
                Assert.NotNull(map[x, y]);
    }

    [Fact]
    public void SetTile_replaces_the_tile_at_x_y()
    {
        var map = new Map(5, 3);

        map.SetTile(4, 2, new Tile(TileType.Base));

        Assert.Equal(TileType.Base, map[4, 2].Type);
    }

    [Fact]
    public void SetTile_outside_throws()
    {
        var map = new Map(5, 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => map.SetTile(5, 0, new Tile(TileType.Path)));
    }
}