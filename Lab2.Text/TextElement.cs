namespace OopAssignment.TextSystem;

public abstract class TextElement : IText
{
    public string? Id { get; set; }

    public abstract string Render();
}
