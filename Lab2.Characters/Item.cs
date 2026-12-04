namespace OopAssignment.GameSystem;

/// <summary>Equipment that increases a character's combat statistics.</summary>
public sealed record Item(
    string Name,
    int HealthBonus,
    int ArmorBonus,
    int AttackBonus)
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
}