using Lab2.Infra;
using OopAssignment.GameSystem;
using Xunit;

public class GenshinEquipmentTests
{
    [Fact]
    public void Equip_IncreasesCharacterAttackPower()
    {
        // Arrange
        var character = GenshinCharacterMapper.Map(
            new GenshinCharacterDto
            {
                Name = "Amber",
                Rarity = 4
            });

        var item = GenshinWeaponMapper.Map(
            new GenshinWeaponDto
            {
                Name = "Dull Blade",
                BaseAttack = 23
            });

        int initialAttack = character.AttackPower;

        // Act
        character.Equip(item);

        // Assert
        Assert.Single(character.Equipment);
        Assert.Contains(item, character.Equipment);
        Assert.Equal(
            initialAttack + 23,
            character.AttackPower);
            var result = GenshinCharacterFormatter.Format(character);

Assert.Contains("Equipment", result);
Assert.Contains("Dull Blade", result);
Assert.Contains("Attack bonus: +23", result);
    }
}