namespace OopAssignment.GameSystem;

// Mediator: координує пошук та взаємодію персонажів для команд гри.
public sealed class CharacterMediator
{
    public Character? Find(IEnumerable<Character> characters, string id) =>
        characters.FirstOrDefault(c => string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase)
            || string.Equals(c.Name, id, StringComparison.OrdinalIgnoreCase));
    public void Attack(Character actor, Character target) => actor.Attack(target);
    public void Heal(Character target) => target.Heal(15);
    public void UseAbility(Ability ability, Character actor, Character target) => ability.Execute(actor, target);
}
