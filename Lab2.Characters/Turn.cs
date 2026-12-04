namespace OopAssignment.GameSystem;

public sealed class Turn
{
    public int Number { get; }
    public string CharacterId { get; }
    public string CharacterName { get; }
    public string Action { get; private set; } = "";
    public bool IsCompleted { get; private set; }

    public Turn(int number, Character character)
    {
        Number = number;
        CharacterId = character.Id;
        CharacterName = character.Name;
    }

    public void Complete(string action)
    {
        if (IsCompleted)
            throw new InvalidOperationException(
                "Turn is already completed.");

        Action = action;
        IsCompleted = true;
    }

    public override string ToString()
    {
        return $"Turn {Number}: {CharacterName} - {Action}";
    }
}
