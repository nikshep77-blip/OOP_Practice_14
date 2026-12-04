namespace OopAssignment.TextSystem;

public abstract class Container : TextElement
{
    protected readonly List<IText> _elements = new();

    public IReadOnlyList<IText> Children => _elements.AsReadOnly();

    public void Add(IText element)
    {
        _elements.Add(element);
    }

    public void RemoveAt(int index)
    {
        _elements.RemoveAt(index);
    }

    public IText? FindById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        if (Id == id)
            return this;

        foreach (var element in _elements)
        {
            if (element.Id == id)
                return element;

            if (element is Container container)
            {
                var found = container.FindById(id);

                if (found != null)
                    return found;
            }
        }

        return null;
    }
}
