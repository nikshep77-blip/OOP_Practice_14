namespace OopAssignment.CLI;

// Command: об'єкт інкапсулює виконання зареєстрованої команди.
internal interface ICommand
{
    void Execute(ParsedCommand command);
}
internal sealed class DelegateCommand(Action<ParsedCommand> action) : ICommand
{
    public void Execute(ParsedCommand command) => action(command);
}
