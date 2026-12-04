using Lab2.Infra;
using Lab2.Infra.DTO;

namespace OopAssignment.GameSystem;

public sealed class Logger
{
    private readonly Action<string> _output;

    public Logger(Action<string> output)
    {
        _output = output;
    }

    public Logger(IDisplayer displayer)
    {
        _output = message =>
            displayer.Display(new MessageDto(message));
    }

    public void Write(string message)
    {
        _output(message);
    }
}