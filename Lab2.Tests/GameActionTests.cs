using Xunit;
using OopAssignment.GameSystem;

namespace Lab2.Tests;

public class GameActionTests
{
    private static Logger Silent() => new Logger(_ => { });

    [Fact]
    public void Pass_AdvancesTurn()
    {
        var first = new Warrior("Artem", Silent());
        var second = new Mage("Luna", Silent());

        var config = new GameConfig();
        config.AddCharacter(first);
        config.AddCharacter(second);

        var game = new Game(Silent());
        game.StartGame(config);

        Assert.True(game.PerformAction("pass"));
        Assert.Equal(second.Id, game.CurrentCharacter!.Id);
        Assert.Single(game.History);
    }

    [Fact]
    public void InvalidAction_DoesNotAdvanceTurn()
    {
        var character = new Mage("Luna", Silent());

        var config = new GameConfig();
        config.AddCharacter(character);

        var game = new Game(Silent());
        game.StartGame(config);

        Assert.False(game.PerformAction("unknown"));
        Assert.Equal(character.Id, game.CurrentCharacter!.Id);
        Assert.Empty(game.History);
    }

    [Fact]
    public void Heal_RecordsAction()
    {
        var character = new Warrior("Artem", Silent());

        var config = new GameConfig();
        config.AddCharacter(character);

        var game = new Game(Silent());
        game.StartGame(config);

        Assert.True(game.PerformAction("heal"));
        Assert.Equal("Heal", Assert.Single(game.History).Action);
    }

    [Fact]
    public void Defend_RecordsAction()
    {
        var character = new Mage("Luna", Silent());

        var config = new GameConfig();
        config.AddCharacter(character);

        var game = new Game(Silent());
        game.StartGame(config);

        Assert.True(game.PerformAction("defend"));
        Assert.Equal("Defend", Assert.Single(game.History).Action);
    }
}
