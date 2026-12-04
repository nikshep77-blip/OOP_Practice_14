
using System;
using System.Collections.Generic;

namespace OopAssignment.CLI;

public class CommandRegistry
{
    private readonly Dictionary<string, ICommand> _commands
        = new(StringComparer.OrdinalIgnoreCase);

    public void Register(string name, Action<ParsedCommand> action)
    {
        _commands[name] = new DelegateCommand(action);
    }

    public bool Execute(ParsedCommand command)
    {
        if (_commands.TryGetValue(command.Name, out var action))
        {
            action.Execute(command);
            return true;
        }

        return false;
    }

    public IEnumerable<string> GetCommandNames()
    {
        return _commands.Keys;
    }
}
