using System;
using TowerDefence.Models.Enemies;

namespace TowerDefence.Models.Effects;

public class SlowEffect : IStatusEffect
{
    private double _remaining;

    public bool IsExpired => _remaining <= 0;

    public SlowEffect(double duration)
    {
        if (duration <= 0)
            throw new ArgumentOutOfRangeException(nameof(duration));

        _remaining = duration;
    }

    public void Apply(Enemy enemy)
    {
        enemy.SpeedMultiplier = 0.5;
    }

    public void Update(Enemy enemy, double dt)
    {
        _remaining = Math.Max(0, _remaining - dt);

        if (IsExpired)
            enemy.SpeedMultiplier = 1.0;
    }

    public void Refresh(IStatusEffect effect)
    {
        if (effect is SlowEffect slow)
        {
            _remaining = Math.Max(_remaining, slow._remaining);
        }
    }
}