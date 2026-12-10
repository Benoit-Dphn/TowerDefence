using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TowerDefence.Models.Score;

public class JsonScoreRepository : IScoreRepository
{
    private readonly string _filePath;

    public JsonScoreRepository(string filePath)
    {
        _filePath = filePath;
    }

    public IReadOnlyList<ScoreEntry> Load()
    {
        if (!File.Exists(_filePath))
            return [];

        var json = File.ReadAllText(_filePath);

        var scores = JsonSerializer
            .Deserialize<List<ScoreEntry>>(json) ?? [];

        return scores
            .OrderByDescending(s => s.Score)
            .ToList();
    }

    public void Save(ScoreEntry entry)
    {
        var scores = Load().ToList();
        scores.Add(entry);

        var directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(
            scores,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(_filePath, json);
    }
}