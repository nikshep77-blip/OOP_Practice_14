namespace OopAssignment.TextSystem;

/// <summary>Represents a heading with nested text elements.</summary>
public sealed class Heading : Container
{
    public string Title { get; }
    public int Level { get; }

    public Heading(string title, int level)
    {
        if (level is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(level));

        Title = title;
        Level = level;
    }

    public override string Render()
    {
        string heading = $"{new string('#', Level)} {Title}";

        if (_elements.Count == 0)
            return heading;

        return heading + Environment.NewLine + Environment.NewLine +
            string.Join(Environment.NewLine + Environment.NewLine,
                _elements.Select(element => element.Render()));
    }
}