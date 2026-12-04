namespace OopAssignment.TextSystem;

/// <summary>Represents the root text container.</summary>
public sealed class Text : Container
{
   
    public void Move(int fromIndex, int toIndex)
    {
        if (toIndex < 0 || toIndex >= _elements.Count)
            throw new ArgumentOutOfRangeException(nameof(toIndex));

        IText element = _elements[fromIndex];
        _elements.RemoveAt(fromIndex);
        _elements.Insert(toIndex, element);
    }

    public string TableOfContents()
    {
        var lines = GetHeadings(_elements)
            .Select(heading =>
                $"{new string(' ', (heading.Level - 1) * 2)}- {heading.Title}");

        return string.Join(Environment.NewLine, lines);
    }

    private static IEnumerable<Heading> GetHeadings(IEnumerable<IText> elements)
    {
        foreach (var element in elements)
        {
            if (element is Heading heading)
            {
                yield return heading;

                foreach (var child in GetHeadings(heading.Children))
                    yield return child;
            }
        }
    }

    public override string Render()
    {
        return string.Join(
            Environment.NewLine + Environment.NewLine,
            _elements.Select(element => element.Render()));
    }

    public override string ToString() => Render();
}