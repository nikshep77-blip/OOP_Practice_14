namespace OopAssignment.GameSystem;

public sealed class GameConfig
{
    public List<Character> Characters { get; } = new();

    public void AddCharacter(Character character)
    {
        ArgumentNullException.ThrowIfNull(character);

        if (Characters.Any(c => c.Id == character.Id))
            return;

        Characters.Add(character);
    }

    public IReadOnlyList<Character> GetTurnOrder()
    {
        return Characters
            .Where(c => c.IsAlive)
            .OrderByDescending(c => c.Speed)
            .ToList();
    }
}
