using Xunit;
using System.Text.Json;
using OopAssignment.GameSystem;
using OopAssignment.GameSystem.Models;

namespace Lab2.Tests;

public class GameStateTests
{
    private static Logger Silent() => new Logger(_ => { });

    private static Game CreateGame()
    {
        var config = new GameConfig();

        config.AddCharacter(new Warrior("Artem", Silent()));
        config.AddCharacter(new Mage("Luna", Silent()));

        var game = new Game(Silent());
        game.StartGame(config);

        return game;
    }

    [Fact]
    public void ExportState_ContainsParticipants()
    {
        var game = CreateGame();
        var state = game.ExportState();

        Assert.Equal(2, state.Characters.Count);
        Assert.Equal(1, state.Round);
        Assert.Equal(2, state.TurnQueue.Count);
    }

    [Fact]
    public void RestoreState_PreservesCurrentCharacter()
    {
        var game = CreateGame();
        game.PerformAction("pass");

        var restored = new Game(Silent());
        restored.RestoreState(game.ExportState());

        Assert.Equal(
            game.CurrentCharacter!.Id,
            restored.CurrentCharacter!.Id);

        Assert.Equal(game.Round, restored.Round);
    }

    [Fact]
    public void RestoreState_PreservesHistory()
    {
        var game = CreateGame();
        game.PerformAction("defend");
        game.PerformAction("pass");

        var restored = new Game(Silent());
        restored.RestoreState(game.ExportState());

        Assert.Equal(2, restored.History.Count);
        Assert.Equal("Defend", restored.History[0].Action);
        Assert.Equal("Pass", restored.History[1].Action);
        Assert.Equal(2, restored.Round);
    }

    [Fact]
    public void JsonRoundTrip_PreservesGameState()
    {
        var game = CreateGame();
        game.PerformAction("pass");

        var json = JsonSerializer.Serialize(game.ExportState());

        var state =
            JsonSerializer.Deserialize<GameStateModel>(json);

        Assert.NotNull(state);

        var restored = new Game(Silent());
        restored.RestoreState(state!);

        Assert.Equal(game.Round, restored.Round);
        Assert.Equal(game.CurrentCharacter!.Id,
                     restored.CurrentCharacter!.Id);

        Assert.Single(restored.History);
        Assert.Equal(2, restored.Participants.Count);
    }

    [Fact]
    public void RestoredGame_CanContinue()
    {
        var game = CreateGame();
        game.PerformAction("pass");

        var restored = new Game(Silent());
        restored.RestoreState(game.ExportState());

        Assert.True(restored.PerformAction("pass"));
        Assert.Equal(2, restored.Round);
        Assert.Equal(2, restored.History.Count);
    }

    [Fact]
    public void EmptyGame_IsFinished()
    {
        var game = new Game(Silent());
        game.StartGame(new GameConfig());

        Assert.True(game.IsFinished);
        Assert.Null(game.Winner);
        Assert.Null(game.CurrentCharacter);
    }
}
