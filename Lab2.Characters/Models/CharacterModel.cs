namespace OopAssignment.GameSystem.Models;

public class CharacterModel
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string ArtworkUrl { get; set; } = "";
    public string Type { get; set; } = "";

    public string Vision { get; set; } = "";
    public int Rarity { get; set; }
    public string Description { get; set; } = "";

    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Armor { get; set; }
    public int AttackPower { get; set; }
    public double Resistance { get; set; } = 0;
    public int Speed { get; set; } = 100;
    public bool IsDefending { get; set; }

    public List<Item> Equipment { get; set; } = new();
    public List<AbilityModel> Abilities { get; set; } = new();
}
