using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Effects;

public interface IStatusEffect
{
    bool IsExpired { get; }

    void Apply(Enemy enemy);

    void Update(Enemy enemy, double dt);

    void Refresh(IStatusEffect effect);
}