namespace OopAssignment.TextSystem;

/// <summary>Represents a labeled hyperlink in Markdown format.</summary>
public sealed class Link(string label, string url) : Leaf(label)
{
    public string Label => Content;
    public string Url { get; } = url;

    public override string Render() => $"[{Label}]({Url})";
}