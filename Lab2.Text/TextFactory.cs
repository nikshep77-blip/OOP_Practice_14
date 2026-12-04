namespace OopAssignment.TextSystem;

public class TextFactory
{
    public Text CreateText()
    {
        return new Text();
    }

    public Paragraph CreateParagraph(string content)
    {
        return new Paragraph(content);
    }

    public Heading CreateHeading(string title, int level)
    {
        return new Heading(title, level);
    }

    public Link CreateLink(string label, string url)
    {
        return new Link(label, url);
    }

    public Image CreateImage(string altText, string path)
    {
        return new Image(altText, path);
    }
}