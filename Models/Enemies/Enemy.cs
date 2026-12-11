namespace TowerDefence.Models.Enemies;

using System.Collections.Generic;
using System.Linq;
using System;
using TowerDefence.Models.Effects;

public abstract class Enemy : IDamageable
{
    private readonly List<Vector2> _path;
    private int _next = 1;
    public Vector2 Position { get; private set; }
    public double Health { get; private set; }
    public double MaxHealth { get; }
    public double Speed { get; }
    public int Reward { get; }
    public int BaseDamage { get; }
    public double SpeedMultiplier { get; set; } = 1.0;
    public bool IsAlive => Health > 0;
    public bool HasReachedBase { get; private set; }
    public virtual string Color => "Gray";

    protected Enemy(IEnumerable<Vector2> path, double maxHealth,
                    double speed, int reward, int baseDamage)
    {
        _path = path.ToList();
        if (_path.Count < 2)
            throw new ArgumentException("Le chemin doit avoir au moins 2 points.", nameof(path));

        Position = _path[0];
        Health = MaxHealth = maxHealth;
        Speed = speed;
        Reward = reward;
        BaseDamage = baseDamage;
    }

    public void TakeDamage(double amount) => Health -= amount;

    private readonly List<IStatusEffect> _effects = new();

    public void ApplyEffect(IStatusEffect effect)
    {
        var existing = _effects.FirstOrDefault(
            e => e.GetType() == effect.GetType());

        if (existing != null)
        {
            existing.Refresh(effect);
            return;
        }

        _effects.Add(effect);
        effect.Apply(this);
    }

    public void Update(double dt)
    {
        if (!IsAlive || HasReachedBase) return;

        double remaining = Speed * SpeedMultiplier * dt;

        while (remaining > 0 && _next < _path.Count)
        {
            var target = _path[_next];
            double dx = target.X - Position.X;
            double dy = target.Y - Position.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance <= remaining)
            {
                Position = target;
                remaining -= distance;
                _next++;
            }
            else
            {
                Position = new Vector2(Position.X + dx / distance * remaining,
                                       Position.Y + dy / distance * remaining);
                remaining = 0;
            }
        }

        if (_next >= _path.Count) HasReachedBase = true;

        foreach (var effect in _effects)
        {
            effect.Update(this, dt);
        }

        _effects.RemoveAll(effect => effect.IsExpired);
    }
}