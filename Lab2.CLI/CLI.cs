namespace OopAssignment.CLI;

public interface ICommandStrategy
{
    void Register(CommandRegistry registry);
}

public interface IRenderer<in T>
{
    string Render(T value);
}

public sealed class CLI
{
    private readonly CommandParser _parser = new();
    private readonly CommandRegistry _registry = new();
    public void UseStrategy(ICommandStrategy strategy) => strategy.Register(_registry);
    public bool ExecCommand(string input) => _registry.Execute(_parser.Parse(input));
    public IEnumerable<string> Commands => _registry.GetCommandNames();
    public string Display<T>(IRenderer<T> renderer, T value) => renderer.Render(value);
    public void Run() => new CommandInterpreter(_parser, _registry).Run();
}
