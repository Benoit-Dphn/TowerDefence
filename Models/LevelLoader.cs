using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using TowerDefence.Models.Enemies;
using TowerDefence.Models.Waves;

namespace TowerDefence.Models;

public static class LevelLoader
{
    public static GameEngine Load(string filePath)
    {
        return Parse(File.ReadAllText(filePath));
    }

    public static GameEngine Parse(string json)
    {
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

        var groups = data.Waves.Select(CreateGroup);
        var spawner = new WaveSpawner(groups);

        return new GameEngine(
            map,
            startingGold: data.StartingGold,
            baseHealth: data.BaseHealth,
            spawner: spawner);
    }

    private static SpawnGroup CreateGroup(WaveData wave)
    {
        return wave.Type switch
        {
            "fast" => new SpawnGroup(
                wave.Count, wave.Interval,
                p => new FastEnemy(p)),

            "tank" => new SpawnGroup(
                wave.Count, wave.Interval,
                p => new TankEnemy(p)),

            "flying" => new SpawnGroup(
                wave.Count, wave.Interval,
                p => new FlyingEnemy(p)),

            _ => throw new FormatException(
                $"Ennemi inconnu : {wave.Type}")
        };
    }
}