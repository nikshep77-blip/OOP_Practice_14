namespace OopAssignment.GameSystem.Models;

public class GameStateModel
{
    public List<CharacterModel> Characters { get; set; } = new();

    public List<Item> Items { get; set; } = new();

    public List<AbilityModel> Abilities { get; set; } = new();

    public int Round { get; set; }

    public List<string> TurnQueue { get; set; } = new();

    public List<TurnModel> History { get; set; } = new();

    public bool IsFinished { get; set; }

    public string? WinnerId { get; set; }
}
