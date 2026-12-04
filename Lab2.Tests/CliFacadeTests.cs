using Xunit;
using OopAssignment.CLI;
namespace Lab2.Tests;
public class CliFacadeTests
{
    private sealed class Strategy : ICommandStrategy
    {
        public string Value = "";
        public void Register(CommandRegistry registry) => registry.Register("echo", c => Value = c.Arguments[0]);
    }
    [Fact]
    public void FacadeDispatchesQuotedArgument()
    {
        var cli = new CLI(); var strategy = new Strategy(); cli.UseStrategy(strategy);
        Assert.True(cli.ExecCommand("echo \"two words\""));
        Assert.Equal("two words", strategy.Value);
        Assert.False(cli.ExecCommand("missing"));
    }
    [Fact]
    public void ListRendererNumbersEntries()
    {
        Assert.Contains("2 | Lisa", new CharacterListRenderer().Render(new[] { "Amber", "Lisa" }));
    }
}
