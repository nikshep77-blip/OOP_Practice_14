namespace OopAssignment.GameSystem;

// Strategy: окремі взаємозамінні алгоритми здібностей.
internal interface IAbilityStrategy
{
    void Execute(Character actor, Character target);
}
internal sealed class HealAbilityStrategy : IAbilityStrategy
{
    public void Execute(Character actor, Character target) => target.Heal(25);
}
internal sealed class SpecialAbilityStrategy : IAbilityStrategy
{
    public void Execute(Character actor, Character target) => actor.UseAbility(target);
}
internal sealed class DelegateAbilityStrategy(Action<Character, Character> effect) : IAbilityStrategy
{
    public void Execute(Character actor, Character target) => effect(actor, target);
}
