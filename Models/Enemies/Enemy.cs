namespace TowerDefence.Models.Enemies;

using System.Collections.Generic;
using System.Linq;
using System;

public abstract class Enemy : IDamageable
{
    private readonly List<Vector2> _path;   // copie privée, en cases (centres)
    private int _next = 1;                  // index du prochain point visé

    public Vector2 Position { get; private set; }
    public double Health { get; private set; }
    public double MaxHealth { get; }
    public double Speed { get; }            // cases par seconde
    public int Reward { get; }
    public int BaseDamage { get; }
    public double SpeedMultiplier { get; set; } = 1.0;
    public bool IsAlive => Health > 0;
    public bool HasReachedBase { get; private set; }
    public virtual string Color => "Gray";

    protected Enemy(IEnumerable<Vector2> path, double maxHealth,
                    double speed, int reward, int baseDamage)
    {
        _path = path.ToList();              // matérialise UNE fois
        if (_path.Count < 2)
            throw new ArgumentException("Le chemin doit avoir au moins 2 points.", nameof(path));

        Position = _path[0];
        Health = MaxHealth = maxHealth;
        Speed = speed;
        Reward = reward;
        BaseDamage = baseDamage;
    }

    public void TakeDamage(double amount) => Health -= amount;

    private double _slowRemaining;

    public void ApplySlow(double duration)
    {
        SpeedMultiplier = 0.5;
        _slowRemaining = Math.Max(_slowRemaining, duration);
    }

    public void Update(double dt)
    {
        if (!IsAlive || HasReachedBase) return;

        double remaining = Speed * SpeedMultiplier * dt;   // distance à parcourir

        while (remaining > 0 && _next < _path.Count)
        {
            var target = _path[_next];
            double dx = target.X - Position.X;
            double dy = target.Y - Position.Y;
            double distance = Math.Sqrt(dx * dx + dy * dy);

            if (distance <= remaining)
            {
                // on atteint le point, on garde le reste de distance pour le suivant
                Position = target;
                remaining -= distance;
                _next++;
            }
            else
            {
                // on avance seulement vers le point
                Position = new Vector2(Position.X + dx / distance * remaining,
                                       Position.Y + dy / distance * remaining);
                remaining = 0;
            }
        }

        if (_next >= _path.Count) HasReachedBase = true;

        _slowRemaining = Math.Max(0, _slowRemaining - dt);

        if (_slowRemaining == 0)
            SpeedMultiplier = 1.0;
    }
}