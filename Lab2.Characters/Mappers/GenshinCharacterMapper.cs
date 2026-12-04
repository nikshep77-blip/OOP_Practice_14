using Lab2.Infra;

namespace OopAssignment.GameSystem;

public static class GenshinCharacterMapper
{
    public static Character Map(GenshinCharacterDto dto)
    {
        Character character = new Warrior(dto.Name);

        var model = character.ToModel();

        model.Vision = dto.Vision;
        model.Rarity = dto.Rarity;
        model.Description = dto.Description;

        int rarity = Math.Clamp(dto.Rarity, 1, 5);

        model.MaxHealth = Random.Shared.Next(
            rarity * 20, rarity * 30 + 1);

        model.Health = model.MaxHealth;

        model.Armor = Random.Shared.Next(
            rarity, rarity * 2 + 1);

        model.AttackPower = Random.Shared.Next(
            rarity * 3, rarity * 5 + 1);

        character.RestoreState(model);

        foreach (var skill in dto.Skills)
        {
            character.AddAbility(new Ability(
                Guid.NewGuid().ToString("N"),
                skill.Name,
                skill.Description));
        }

        return character;
    }
}