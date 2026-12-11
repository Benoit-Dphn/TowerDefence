using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models;

public static class LevelLoader
{
    public static GameEngine Load(string filePath, EnemyRegistry? registry = null)
    {
        return Parse(File.ReadAllText(filePath), registry);
    }

    public static GameEngine Parse(string json, EnemyRegistry? registry = null)
    {
        registry ??= EnemyRegistry.CreateDefault();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var data = JsonSerializer.Deserialize<LevelData>(
            json, options)
            ?? throw new FormatException("Niveau invalide.");

        if (data.StartingGold < 0 || data.BaseHealth <= 0)
            throw new FormatException("Statistiques invalides.");

        if (data.Map == null || data.Map.Length == 0)
            throw new FormatException("Carte manquante.");

        if (data.Waves == null || data.Waves.Length == 0)
            throw new FormatException("Vagues manquantes.");

        var map = MapParser.Parse(data.Map);

        var groups = data.Waves.Select(waves => new SpawnGroup(waves.Count, waves.Interval, registry.GetFactory(waves.Type)));
        var spawner = new WaveSpawner(groups);

        return new GameEngine(
            map,
            startingGold: data.StartingGold,
            baseHealth: data.BaseHealth,
            spawner: spawner);
    }
}