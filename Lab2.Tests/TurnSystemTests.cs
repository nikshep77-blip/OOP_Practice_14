using Xunit;
using OopAssignment.GameSystem;

namespace Lab2.Tests;

public class TurnSystemTests
{
    private static Logger Silent() => new Logger(_ => { });

    [Fact]
    public void Game_StartsWithFastestCharacter()
    {
        var warrior = new Warrior("Artem", Silent());
        var mage = new Mage("Luna", Silent());

        warrior.ConfigureCombatStats(0, 100);
        mage.ConfigureCombatStats(0, 150);

        var config = new GameConfig();
        config.AddCharacter(warrior);
        config.AddCharacter(mage);

        var game = new Game(Silent());
        game.StartGame(config);

        Assert.Equal(1, game.Round);
        Assert.Equal(mage.Id, game.CurrentCharacter!.Id);
    }

    [Fact]
    public void Game_MovesToNextCharacter()
    {
        var warrior = new Warrior("Artem", Silent());
        var mage = new Mage("Luna", Silent());

        var config = new GameConfig();
        config.AddCharacter(warrior);
        config.AddCharacter(mage);

        var game = new Game(Silent());
        game.StartGame(config);
        game.EndTurn();

        Assert.Equal(mage.Id, game.CurrentCharacter!.Id);
    }

    [Fact]
    public void Game_StartsNextRound()
    {
        var config = new GameConfig();
        config.AddCharacter(new Warrior("Artem", Silent()));
        config.AddCharacter(new Mage("Luna", Silent()));

        var game = new Game(Silent());
        game.StartGame(config);

        game.EndTurn();
        game.EndTurn();

        Assert.Equal(2, game.Round);
    }

    [Fact]
    public void Game_RecordsTurnHistory()
    {
        var character = new Warrior("Artem", Silent());

        var config = new GameConfig();
        config.AddCharacter(character);

        var game = new Game(Silent());
        game.StartGame(config);
        game.EndTurn("Pass");

        var turn = Assert.Single(game.History);

        Assert.Equal(1, turn.Number);
        Assert.Equal("Artem", turn.CharacterName);
        Assert.Equal("Pass", turn.Action);
        Assert.True(turn.IsCompleted);
    }

    [Fact]
    public void GameConfig_PreventsDuplicates()
    {
        var character = new Mage("Luna", Silent());

        var config = new GameConfig();
        config.AddCharacter(character);
        config.AddCharacter(character);

        Assert.Single(config.Characters);
    }
}
