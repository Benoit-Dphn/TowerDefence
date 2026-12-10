using System.Collections.Generic;

namespace TowerDefence.Models.Score;

public interface IScoreRepository
{
    IReadOnlyList<ScoreEntry> Load();
    void Save(ScoreEntry entry);
}