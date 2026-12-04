using Lab2.Infra;
using OopAssignment.GameSystem;
using Xunit;

public class GenshinCharacterFormatterTests
{
    [Fact]
    public void Format_ReturnsStructuredCharacterText()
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

        var character = GenshinCharacterMapper.Map(dto);

        // Act
        var result = GenshinCharacterFormatter.Format(character);

        // Assert
        Assert.Contains("# Amber", result);
        Assert.Contains("Pyro", result);
        Assert.Contains("An energetic character", result);
        Assert.Contains("Sharpshooter", result);
        Assert.Contains("Normal Attack", result);
    }
}