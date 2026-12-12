using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;
using System.Globalization;

namespace TowerDefence.Models;

public static class LevelCatalog
{
    public static IReadOnlyList<LevelDefinition> Load(
        string directory)
    {
        return Directory
            .GetFiles(directory, "level*.json")
            .OrderBy(file => file, StringComparer.Create(CultureInfo.InvariantCulture, CompareOptions.NumericOrdering))
            .Select(file => new LevelDefinition(Path.GetFileNameWithoutExtension(file), file))
            .ToList();
    }
}