namespace Lab2.Infra;

public class ConsoleDisplayer : IDisplayer
{
    public void Display(IDisplayable item)
    {
        Console.WriteLine(item.GetDisplayText());
    }
}