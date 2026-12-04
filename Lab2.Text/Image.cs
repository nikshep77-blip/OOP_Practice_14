namespace OopAssignment.TextSystem;

/// <summary>Represents an image reference with alternative text.</summary>
public sealed class Image(string altText, string path) : Leaf(altText)
{
    public string AltText => Content;
    public string Path { get; } = path;

    public override string Render() => $"![{AltText}]({Path})";
}