namespace OopAssignment.GameSystem.Models;

public sealed class TurnModel
{
    public int Number { get; set; }

    public string CharacterId { get; set; } = "";

    public string CharacterName { get; set; } = "";

    public string Action { get; set; } = "";

    public bool IsCompleted { get; set; }
}
