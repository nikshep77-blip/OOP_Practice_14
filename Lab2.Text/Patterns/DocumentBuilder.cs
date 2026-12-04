namespace OopAssignment.TextSystem;

// Builder works with any document factory.
public class DocumentBuilder
{
    private Container _document;
    private readonly IDocumentFactory _factory;

    public DocumentBuilder(IDocumentFactory? factory = null)
    {
        _factory = factory ?? new MarkdownDocumentFactory();
        _document = _factory.CreateDocument();
    }

    public DocumentBuilder AddParagraph(string content)
    {
        _document.Add(_factory.CreateParagraph(content));
        return this;
    }

    public DocumentBuilder AddHeading(string title, int level)
    {
        _document.Add(_factory.CreateHeading(title, level));
        return this;
    }

    public DocumentBuilder AddLink(string label, string url)
    {
        _document.Add(_factory.CreateLink(label, url));
        return this;
    }

    public DocumentBuilder AddImage(string altText, string path)
    {
        _document.Add(_factory.CreateImage(altText, path));
        return this;
    }

    public DocumentBuilder AddSection(
        string title,
        int level,
        Action<DocumentBuilder> configure)
    {
        var section = _factory.CreateHeading(title, level);
        var builder = new DocumentBuilder(_factory);
        configure(builder);

        foreach (var element in builder.Build().Children)
            section.Add(element);

        _document.Add(section);
        return this;
    }

    public Container Build()
    {
        var result = _document;
        _document = _factory.CreateDocument();
        return result;
    }
}
