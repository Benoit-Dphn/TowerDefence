using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace TowerDefence.Models;

public static class LevelCatalog
{
    public static IReadOnlyList<LevelDefinition> Load(
        string directory)
    {
        return Directory
            .GetFiles(directory, "level*.json")
            .OrderBy(file => file)
            .Select(file => new LevelDefinition(Path.GetFileNameWithoutExtension(file), file))
            .ToList();
    }
}