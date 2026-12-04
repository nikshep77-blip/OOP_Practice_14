using Xunit;
using Lab2.Data;
using OopAssignment.CLI;
using Lab2.Infra.DTO;

namespace Lab2.Tests;

public class DataAndCliTests
{
    [Fact]
    public void Repository_AddAndReplace()
    {
        // Arrange
        var repository = new Repository<string>();
        // Act
        repository.Add("1", "Old");
        repository.Add("1", "New");
        // Assert
        Assert.Equal("New", repository.Get("1"));
        Assert.Single(repository.GetAll());
    }

    [Fact]
    public void Repository_RemoveAndMissing()
    {
        // Arrange
        var repository = new Repository<string>();
        repository.Add("1", "Value");
        // Act
        var removed = repository.Remove("1");
        var removedAgain = repository.Remove("1");
        // Assert
        Assert.True(removed);
        Assert.False(removedAgain);
        Assert.Null(repository.Get("1"));
    }

    [Fact]
    public void JsonStorage_RoundTrip()
    {
        // Arrange
        var repository = new Repository<string>();
        repository.Add("1", "Текст");
        var storage = new JsonStorage<string>();
        var path = Path.GetTempFileName();
        try
        {
            // Act
            storage.Save(path, repository);
            var restored = storage.Load(path);
            // Assert
            Assert.Equal("Текст", restored.Get("1"));
            Assert.Single(restored.GetAll());
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void JsonStorage_MissingFile_ReturnsEmpty()
    {
        // Arrange
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        var storage = new JsonStorage<string>();
        // Act
        var result = storage.Load(path);
        // Assert
        Assert.Empty(result.GetAll());
    }

    [Fact]
    public void Parser_HandlesQuotesAndOptions()
    {
        // Arrange
        var parser = new CommandParser();
        // Act
        var command = parser.Parse("ADD \"Two words\" --level 2 --flag");
        // Assert
        Assert.Equal("add", command.Name);
        Assert.Equal("Two words", Assert.Single(command.Arguments));
        Assert.Equal("2", command.Options["level"]);
        Assert.Equal("true", command.Options["flag"]);
    }

    [Fact]
    public void Parser_EmptyInput()
    {
        // Arrange
        var parser = new CommandParser();
        // Act
        var command = parser.Parse("   ");
        // Assert
        Assert.Empty(command.Name);
        Assert.Empty(command.Arguments);
        Assert.Empty(command.Options);
    }

    [Fact]
    public void Registry_ExecutesKnownCommandOnly()
    {
        // Arrange
        var registry = new CommandRegistry();
        int calls = 0;
        registry.Register("test", _ => calls++);
        // Act
        var known = registry.Execute(new ParsedCommand { Name = "TEST" });
        var unknown = registry.Execute(new ParsedCommand { Name = "missing" });
        // Assert
        Assert.True(known);
        Assert.False(unknown);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void MessageDto_ReturnsOriginalText()
    {
        // Arrange
        var message = new MessageDto("Hello");
        // Act
        var result = message.GetDisplayText();
        // Assert
        Assert.Equal("Hello", result);
    }
}
