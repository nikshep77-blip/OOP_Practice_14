using Lab2.Infra;

namespace OopAssignment.GameSystem.DTO;

public class CharacterDto : IDisplayable
{
    private readonly Character _character;

    public CharacterDto(Character character)
    {
        _character = character;
    }

    public string GetDisplayText()
    {
        return $"{_character.Name}: " +
               $"HP {_character.Health}/{_character.MaxHealth}, " +
               $"Armor: {_character.Armor}, " +
               $"Attack: {_character.AttackPower}";
    }
}