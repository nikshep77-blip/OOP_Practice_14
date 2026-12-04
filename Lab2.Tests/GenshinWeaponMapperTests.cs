using Lab2.Infra;
using OopAssignment.GameSystem;
using Xunit;

public class GenshinWeaponMapperTests
{
    [Fact]
    public void Map_CreatesItemFromDto()
    {
        // Arrange
        var dto = new GenshinWeaponDto
        {
            Name = "Dull Blade",
            Type = "Sword",
            Rarity = 1,
            BaseAttack = 23
        };

        // Act
        var item = GenshinWeaponMapper.Map(dto);

        // Assert
        Assert.Equal("Dull Blade", item.Name);
        Assert.Equal(0, item.HealthBonus);
        Assert.Equal(0, item.ArmorBonus);
        Assert.Equal(23, item.AttackBonus);
        Assert.False(string.IsNullOrWhiteSpace(item.Id));
    }
}