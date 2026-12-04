namespace OopAssignment.TextSystem;

public abstract class Leaf : TextElement
{
    public string Content { get; }

    protected Leaf(string content)
    {
        Content = content;
    }
}