namespace TowerDefence.Models;

public interface IDamageable
{
    bool IsAlive { get; }
    void TakeDamage(double amount);
}