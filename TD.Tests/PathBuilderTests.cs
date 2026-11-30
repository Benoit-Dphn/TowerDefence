using TowerDefence.Models;

namespace TD.Tests;

public class PathBuilderTests
{
    [Fact]
    public void Path_goes_from_spawn_to_base_in_cell_centers()
    {
        var map = MapParser.Parse(new[] { "S##B", "...." });

        var path = PathBuilder.Build(map);

        Assert.Equal(4, path.Count);
        Assert.Equal(new Vector2(0.5, 0.5), path[0]);
        Assert.Equal(new Vector2(3.5, 0.5), path[^1]);
    }

    [Fact]
    public void Path_follows_turns()
    {
        var map = MapParser.Parse(new[] { "S#.", ".#.", ".#B" });
        // chemin : (0,0) (1,0) (1,1) (1,2) (2,2)

        var path = PathBuilder.Build(map);

        Assert.Equal(5, path.Count);
        Assert.Equal(new Vector2(1.5, 2.5), path[3]);
    }

    [Fact]
    public void Missing_base_throws()
    {
        var map = MapParser.Parse(new[] { "S##" });

        Assert.Throws<InvalidOperationException>(() => PathBuilder.Build(map));
    }

    [Fact]
    public void Parser_rejects_uneven_lines()
    {
        Assert.Throws<FormatException>(() => MapParser.Parse(new[] { "S##", "..", "..B" }));
    }

    [Fact]
    public void Parser_rejects_unknown_character()
    {
        Assert.Throws<FormatException>(() => MapParser.Parse(new[] { "S?B" }));
    }

    [Fact]
    public void Level1_is_valid()
    {
        var map = MapParser.Parse(Levels.Level1);

        var path = PathBuilder.Build(map);

        Assert.Equal(11, map.Width);
        Assert.Equal(6, map.Height);
        Assert.Equal(new Vector2(0.5, 0.5), path[0]);
        Assert.Equal(new Vector2(10.5, 5.5), path[^1]);
    }
}