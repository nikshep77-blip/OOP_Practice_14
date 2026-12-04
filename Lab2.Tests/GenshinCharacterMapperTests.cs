using Lab2.Infra;
using OopAssignment.GameSystem;
using Xunit;

public class GenshinCharacterMapperTests
{
    [Fact]
    public void Map_CreatesCharacterFromDto()
    {
        // Arrange
        var dto = new GenshinCharacterDto
        {
            Name = "Amber",
            Vision = "Pyro",
            Rarity = 4,
            Description = "An energetic character",
            Skills = new[]
            {
                new GenshinSkillDto
                {
                    Name = "Sharpshooter",
                    Description = "Normal Attack"
                }
            }
        };

        // Act
        var character = GenshinCharacterMapper.Map(dto);

        // Assert
        Assert.Equal("Amber", character.Name);
        Assert.True(character.Health > 0);
        Assert.True(character.AttackPower > 0);
        Assert.Single(character.Abilities);
        Assert.Equal("Sharpshooter",
            character.Abilities[0].Name);

        Assert.Equal("Pyro", character.Vision);
        Assert.Equal(4, character.Rarity);
        Assert.Equal("An energetic character",
            character.Description);

        Assert.InRange(character.MaxHealth, 80, 120);
        Assert.InRange(character.Armor, 4, 8);
        Assert.InRange(character.AttackPower, 12, 20);
    }
}