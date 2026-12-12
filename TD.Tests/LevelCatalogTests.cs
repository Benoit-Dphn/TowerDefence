using TowerDefence.Models;


namespace TD.Tests;

public class LevelCatalogTests : IDisposable
{
    private readonly string _directory;

    public LevelCatalogTests()
    {
        _directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_directory);
    }

    private void CreateFile(string name)
    {
        File.WriteAllText(Path.Combine(_directory, name), "{}");
    }

    [Fact]
    public void Catalog_loads_all_levels()
    {
        CreateFile("level1.json");
        CreateFile("level2.json");
        CreateFile("level3.json");

        var levels = LevelCatalog.Load(_directory);

        Assert.Equal(3, levels.Count);
    }

    [Fact]
    public void Catalog_ignores_other_files()
    {
        CreateFile("level1.json");
        CreateFile("scores.json");
        CreateFile("readme.txt");

        var levels = LevelCatalog.Load(_directory);

        Assert.Single(levels);
    }

    [Fact]
    public void Catalog_returns_levels_in_order()
    {
        CreateFile("level3.json");
        CreateFile("level1.json");
        CreateFile("level2.json");

        var levels = LevelCatalog.Load(_directory);

        Assert.Equal("level1", levels[0].Name);
        Assert.Equal("level2", levels[1].Name);
        Assert.Equal("level3", levels[2].Name);
    }

    [Fact]
    public void Catalog_detects_new_level()
    {
        CreateFile("level1.json");

        Assert.Single(LevelCatalog.Load(_directory));

        CreateFile("level2.json");

        Assert.Equal(2, LevelCatalog.Load(_directory).Count);
    }

    [Fact]
    public void Empty_directory_returns_no_levels()
    {
        Assert.Empty(LevelCatalog.Load(_directory));
    }

    public void Dispose()
    {
        Directory.Delete(_directory, true);
    }

    [Fact]
    public void Catalog_sorts_levels_numerically()
    {
        CreateFile("level10.json");
        CreateFile("level2.json");
        CreateFile("level1.json");

        var levels = LevelCatalog.Load(_directory);

        Assert.Equal("level1", levels[0].Name);
        Assert.Equal("level2", levels[1].Name);
        Assert.Equal("level10", levels[2].Name);
    }
}