namespace OopAssignment.GameSystem;

/// <summary>A resilient fighter whose special attack hits twice.</summary>
public sealed class Warrior(string name, Logger? logger = null) : Character(name, 100, 5, 16, logger)
{
    public override void UseAbility(Character target)
    {
        if (!IsAlive || !target.IsAlive) return;
        Log($"{Name} uses Double Strike!");
        target.TakeDamage(AttackPower);
        target.TakeDamage(AttackPower);
    }
}
