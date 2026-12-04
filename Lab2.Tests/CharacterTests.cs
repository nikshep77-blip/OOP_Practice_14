using Xunit;
using OopAssignment.GameSystem;
using Lab2.Infra;

namespace Lab2.Tests;

public class CharacterTests
{
    private static Logger Silent() => new Logger(_ => { });

    [Fact]
    public void Game_FinalState()
    {
        // Arrange вЂ” РїС–РґРіРѕС‚РѕРІРєР° РјРѕРєР°
        var display = new DisplayMock();
        var game = new Game(new Logger(display));
        // Act
        game.Run();
        // Assert
        Assert.Equal("Final: Artem 76 HP; Luna 55 HP.", display.Messages.Last());
    }

    [Fact]
    public void Equip_UpdatesStats()
    {
        // Arrange
        var character = new Warrior("Test", Silent());
        var item = new Item("Item", 10, 3, 4);
        // Act
        character.Equip(item);
        // Assert
        Assert.Equal(110, character.Health);
        Assert.Equal(110, character.MaxHealth);
        Assert.Equal(8, character.Armor);
        Assert.Equal(20, character.AttackPower);
        Assert.Single(character.Equipment);
    }

    [Theory]
    [InlineData(10, 95)]
    [InlineData(1, 100)]
    [InlineData(200, 0)]
    public void Damage_RespectsArmorAndBounds(int damage, int expected)
    {
        // Arrange
        var character = new Warrior("Test", Silent());
        // Act
        character.TakeDamage(damage);
        // Assert
        Assert.Equal(expected, character.Health);
        Assert.Equal(expected > 0, character.IsAlive);
    }

    [Fact]
    public void Heal_DoesNotExceedMaximum()
    {
        // Arrange
        var character = new Mage("Test", Silent());
        character.TakeDamage(20);
        // Act
        character.Heal(100);
        // Assert
        Assert.Equal(70, character.Health);
    }

    [Fact]
    public void Ability_ModelRoundTrip()
    {
        // Arrange
        var ability = new Ability("a", "Healing", "Description", type: "heal");
        // Act
        var restored = Ability.FromModel(ability.ToModel());
        // Assert
        Assert.Equal(ability.Id, restored.Id);
        Assert.Equal(ability.Name, restored.Name);
        Assert.Equal(ability.Description, restored.Description);
        Assert.Equal(ability.Type, restored.Type);
    }

    [Fact]
    public void Character_ModelRoundTrip()
    {
        // Arrange
        var character = new Mage("Test", Silent());
        character.Equip(new Item("Item", 10, 3, 4));
        character.AddAbility(new Ability("a", "Healing", "Description", type: "heal"));
        // Act
        var restored = CharacterMapper.FromModel(character.ToModel(), Silent());
        // Assert
        Assert.IsType<Mage>(restored);
        Assert.Equal(character.Id, restored.Id);
        Assert.Equal(character.Health, restored.Health);
        Assert.Equal(character.AttackPower, restored.AttackPower);
        Assert.Single(restored.Equipment);
        Assert.Equal("a", Assert.Single(restored.Abilities).Id);
    }

    [Fact]
    public void Logger_DisplaysMessageOnce()
    {
        // Arrange
        var display = new DisplayMock();
        var logger = new Logger(display);
        // Act
        logger.Write("Hello");
        // Assert
        Assert.Equal("Hello", Assert.Single(display.Messages));
    }

    // Р СѓС‡РЅРёР№ РјРѕРє: Р·Р°РїРёСЃСѓС” РїРѕРІС–РґРѕРјР»РµРЅРЅСЏ С‚Р° РґРѕР·РІРѕР»СЏС” РїРµСЂРµРІС–СЂРёС‚Рё РєС–Р»СЊРєС–СЃС‚СЊ РІРёРєР»РёРєС–РІ.
    private sealed class DisplayMock : IDisplayer
    {
        public List<string> Messages { get; } = new();
        public void Display(IDisplayable item) => Messages.Add(item.GetDisplayText());
    }
}


