using Xunit;
using OopAssignment.TextSystem;

namespace Lab2.Tests;

public class CreationalPatternsTests
{
    [Fact]
    public void Builder_CreatesDocument()
    {
        var builder = new DocumentBuilder();

        var document = builder
            .AddHeading("Title", 1)
            .AddParagraph("Body")
            .Build();

        Assert.Equal(2, document.Children.Count);
        Assert.Contains("# Title", document.Render());
        Assert.Contains("Body", document.Render());
    }

    [Fact]
    public void Builder_CreatesNestedSections()
    {
        var builder = new DocumentBuilder();

        var document = builder
            .AddSection("Main", 1, section => section
                .AddSection("Sub", 2, sub => sub
                    .AddParagraph("Content")))
            .Build();

        var main = Assert.IsAssignableFrom<Container>(
            Assert.Single(document.Children));

        var sub = Assert.IsAssignableFrom<Container>(
            Assert.Single(main.Children));

        Assert.Single(sub.Children);
        Assert.Contains("## Sub", document.Render());
    }

    [Fact]
    public void Builder_ResetsAfterBuild()
    {
        var builder = new DocumentBuilder();

        var first = builder.AddParagraph("First").Build();
        var second = builder.AddParagraph("Second").Build();

        Assert.NotSame(first, second);
        Assert.Equal("First", first.Render());
        Assert.Equal("Second", second.Render());
    }

    [Fact]
    public void MarkdownFactory_CreatesElements()
    {
        IDocumentFactory factory = new MarkdownDocumentFactory();

        Assert.IsType<Text>(factory.CreateDocument());
        Assert.IsType<Heading>(factory.CreateHeading("Title", 1));
        Assert.IsType<Paragraph>(factory.CreateParagraph("Body"));
        Assert.IsType<Link>(factory.CreateLink("Site", "https://example.com"));
        Assert.IsType<Image>(factory.CreateImage("Photo", "photo.png"));
    }

    [Fact]
    public void HtmlFactory_CreatesElements()
    {
        IDocumentFactory factory = new HtmlDocumentFactory();

        Assert.IsType<HtmlDocument>(factory.CreateDocument());
        Assert.IsType<HtmlHeading>(factory.CreateHeading("Title", 1));
        Assert.Equal("<p>Body</p>",
            factory.CreateParagraph("Body").Render());
        Assert.Contains("<a href=",
            factory.CreateLink("Site", "https://example.com").Render());
        Assert.Contains("<img src=",
            factory.CreateImage("Photo", "photo.png").Render());
    }

    [Fact]
    public void Builder_WithHtmlFactory_RendersNestedDocument()
    {
        var builder = new DocumentBuilder(new HtmlDocumentFactory());

        var document = builder
            .AddSection("Title", 1, section => section
                .AddParagraph("A & B"))
            .Build();

        string result = document.Render();

        Assert.Contains("<article>", result);
        Assert.Contains("<h1>Title</h1>", result);
        Assert.Contains("<p>A &amp; B</p>", result);
        Assert.Contains("</article>", result);
    }
}
