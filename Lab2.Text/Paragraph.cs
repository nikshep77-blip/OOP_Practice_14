namespace OopAssignment.TextSystem;

/// <summary>Represents a paragraph in an article.</summary>
public sealed class Paragraph(string content) : Leaf(content)
{
    public override string Render() => Content;
}