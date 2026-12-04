using Xunit;
using Lab2.Data;
using OopAssignment.GameSystem;
using OopAssignment.GameSystem.Models;

namespace Lab2.Tests;

public class StateStorageTests
{
    [Fact]
    public void SaveAndLoad_PreservesGameSession()
    {
        var logger = new Logger(_ => { });
        var config = new GameConfig();

        config.AddCharacter(new Warrior("Artem", logger));
        config.AddCharacter(new Mage("Luna", logger));

        var game = new Game(logger);
        game.StartGame(config);
        game.PerformAction("pass");

        var storage = new StateStorage<GameStateModel>();
        string path = Path.GetTempFileName();

        try
        {
            storage.Save(path, game.ExportState());

            var state = storage.Load(path);
            Assert.NotNull(state);

            var restored = new Game(logger);
            restored.RestoreState(state!);

            Assert.Equal(game.Round, restored.Round);
            Assert.Equal(game.CurrentCharacter!.Id,
                         restored.CurrentCharacter!.Id);

            Assert.Single(restored.History);
            Assert.Equal(2, restored.Participants.Count);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MissingFile_ReturnsNull()
    {
        var storage = new StateStorage<GameStateModel>();

        string path = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString() + ".json");

        Assert.Null(storage.Load(path));
    }

    [Fact]
    public void Load_InvalidJson_ThrowsException()
    {
        var storage = new StateStorage<GameStateModel>();
        string path = Path.GetTempFileName();

        try
        {
            File.WriteAllText(path, "Invalid JSON");

            Assert.Throws<System.Text.Json.JsonException>(
                () => storage.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
