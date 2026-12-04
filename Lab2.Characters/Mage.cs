namespace OopAssignment.GameSystem;

/// <summary>A spellcaster whose fireball ignores part of normal defense.</summary>
public sealed class Mage(string name, Logger? logger = null) : Character(name, 70, 2, 12, logger)
{
    public override void UseAbility(Character target)
    {
        if (!IsAlive || !target.IsAlive) return;
        Log($"{Name} casts Fireball!");
        target.TakeMagicDamage(AttackPower + 10);
    }
}

