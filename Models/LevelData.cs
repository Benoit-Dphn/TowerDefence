namespace TowerDefence.Models;

public class LevelData
{
    public int StartingGold { get; set; }
    public int BaseHealth { get; set; }

    public string[] Map { get; set; } = [];
    public WaveData[] Waves { get; set; } = [];
}