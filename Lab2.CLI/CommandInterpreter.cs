
using System;

namespace OopAssignment.CLI;

public class CommandInterpreter
{
    private readonly CommandParser _parser;
    private readonly CommandRegistry _registry;

    public CommandInterpreter(
        CommandParser parser,
        CommandRegistry registry)
    {
        _parser = parser;
        _registry = registry;
    }

    public void Run()
    {
        Console.WriteLine("Enter 'help' to see available commands.");
        Console.WriteLine("Enter 'exit' to quit.");

        while (true)
        {
            Console.Write("> ");

            string? input = Console.ReadLine();

            if (input == null)
                break;

            if (string.IsNullOrWhiteSpace(input))
                continue;

            try
            {
                var command = _parser.Parse(input);

                if (command.Name == "exit")
                    break;

                if (command.Name == "help")
                {
                    Console.WriteLine("Available commands:");

                    foreach (var name in _registry.GetCommandNames())
                    {
                        Console.WriteLine(name);
                    }

                    Console.WriteLine("help");
                    Console.WriteLine("exit");
                    continue;
                }

                if (!_registry.Execute(command))
                {
                    Console.WriteLine("Unknown command.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
