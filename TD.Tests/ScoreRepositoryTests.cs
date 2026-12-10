using System;
using System.IO;
using TowerDefence.Models.Score;

namespace TD.Tests;

public class ScoreRepositoryTests : IDisposable
{
    private readonly string _path = Path.Combine(
        Path.GetTempPath(),
        Guid.NewGuid().ToString() + ".json");

    [Fact]
    public void Load_returns_empty_when_file_is_missing()
    {
        var repository = new JsonScoreRepository(_path);

        Assert.Empty(repository.Load());
    }

    [Fact]
    public void Score_is_persisted()
    {
        var repository = new JsonScoreRepository(_path);
        var entry = new ScoreEntry(
            "Joueur", 1500, DateTime.Now);

        repository.Save(entry);

        var reopened = new JsonScoreRepository(_path);

        Assert.Equal(entry, Assert.Single(reopened.Load()));
    }

    [Fact]
    public void Scores_are_sorted_descending()
    {
        var repository = new JsonScoreRepository(_path);

        repository.Save(new ScoreEntry(
            "A", 500, DateTime.Now));

        repository.Save(new ScoreEntry(
            "B", 2000, DateTime.Now));

        var scores = repository.Load();

        Assert.Equal(2, scores.Count);
        Assert.Equal(2000, scores[0].Score);
        Assert.Equal(500, scores[1].Score);
    }

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }
}