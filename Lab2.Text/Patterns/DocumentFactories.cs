using System.Net;

namespace OopAssignment.TextSystem;

// Abstract Factory: creates related document elements.
public interface IDocumentFactory
{
    Container CreateDocument();
    Container CreateHeading(string title, int level);
    IText CreateParagraph(string content);
    IText CreateLink(string label, string url);
    IText CreateImage(string altText, string path);
}

public class MarkdownDocumentFactory : IDocumentFactory
{
    public Container CreateDocument() => new Text();

    public Container CreateHeading(string title, int level)
        => new Heading(title, level);

    public IText CreateParagraph(string content)
        => new Paragraph(content);

    public IText CreateLink(string label, string url)
        => new Link(label, url);

    public IText CreateImage(string altText, string path)
        => new Image(altText, path);
}

public class HtmlDocumentFactory : IDocumentFactory
{
    public Container CreateDocument() => new HtmlDocument();

    public Container CreateHeading(string title, int level)
        => new HtmlHeading(title, level);

    public IText CreateParagraph(string content)
        => new HtmlElement($"<p>{Encode(content)}</p>");

    public IText CreateLink(string label, string url)
        => new HtmlElement(
            $"<a href=\"{Encode(url)}\">{Encode(label)}</a>");

    public IText CreateImage(string altText, string path)
        => new HtmlElement(
            $"<img src=\"{Encode(path)}\" alt=\"{Encode(altText)}\">");

    private static string Encode(string value)
        => WebUtility.HtmlEncode(value);
}

public sealed class HtmlElement(string markup) : TextElement
{
    public override string Render() => markup;
}

public sealed class HtmlDocument : Container
{
    public override string Render()
        => "<article>" + Environment.NewLine
        + string.Join(Environment.NewLine,
            Children.Select(element => element.Render()))
        + Environment.NewLine + "</article>";
}

public sealed class HtmlHeading : Container
{
    private readonly string _title;
    private readonly int _level;

    public HtmlHeading(string title, int level)
    {
        if (level is < 1 or > 6)
            throw new ArgumentOutOfRangeException(nameof(level));

        _title = title;
        _level = level;
    }

    public override string Render()
    {
        string title = WebUtility.HtmlEncode(_title);

        return $"<section><h{_level}>{title}</h{_level}>"
            + string.Join(Environment.NewLine,
                Children.Select(element => element.Render()))
            + "</section>";
    }
}
