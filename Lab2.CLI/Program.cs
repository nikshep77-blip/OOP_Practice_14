using System;
using System.Linq;
using OopAssignment.CLI;

string mode;

if (args.Contains("--text") && args.Contains("--chars"))
{
    Console.WriteLine("Please select only one mode.");
    return;
}

if (args.Contains("--text"))
{
    mode = "text";
}
else if (args.Contains("--chars"))
{
    mode = "chars";
}
else
{
    Console.WriteLine("=== SELECT MODE ===");
    Console.WriteLine("1. Text system");
    Console.WriteLine("2. Character system");
    Console.Write("Select mode: ");

    string choice = Console.ReadLine() ?? "";

    mode = choice switch
    {
        "1" => "text",
        "2" => "chars",
        _ => ""
    };
}

var cli = new CLI();

switch (mode)
{
    case "text":
        Console.WriteLine("=== TEXT SYSTEM ===");

        var textCommands = new TextCommands();
        cli.UseStrategy(textCommands);
        break;

    case "chars":
        Console.WriteLine("=== CHARACTER SYSTEM ===");

        var characterCommands = new CharacterCommands();
        cli.UseStrategy(characterCommands);
        break;

    default:
        Console.WriteLine("Invalid mode.");
        return;
}

cli.Run();