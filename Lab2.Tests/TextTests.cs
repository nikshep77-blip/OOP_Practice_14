using Xunit;
using OopAssignment.TextSystem;

namespace Lab2.Tests;

public class TextTests
{
    [Fact]
    public void Move_ChangesOrder()
    {
        // Arrange
        var text = new Text();
        text.Add(new Heading("Title", 1));
        text.Add(new Paragraph("Body"));
        // Act
        text.Move(1, 0);
        // Assert
        Assert.Equal("Body" + Environment.NewLine + Environment.NewLine + "# Title", text.Render());
    }

    [Fact]
    public void Remove_DeletesElement()
    {
        // Arrange
        var text = new Text();
        text.Add(new Paragraph("Body"));
        text.Add(new Heading("Title", 1));
        // Act
        text.RemoveAt(0);
        // Assert
        Assert.Equal("# Title", text.Render());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Heading_InvalidLevel_Throws(int level)
    {
        // Arrange
        var factory = new TextFactory();
        // Act
        var error = Record.Exception(() => factory.CreateHeading("Title", level));
        // Assert
        Assert.IsType<ArgumentOutOfRangeException>(error);
    }

    [Fact]
    public void NestedDocument_RendersAndBuildsContents()
    {
        // Arrange
        var factory = new TextFactory();
        var text = factory.CreateText();
        var main = factory.CreateHeading("Main", 1);
        var sub = factory.CreateHeading("Sub", 2);
        sub.Add(factory.CreateParagraph("Body"));
        main.Add(sub);
        text.Add(main);
        // Act
        var rendered = text.Render();
        var contents = text.TableOfContents();
        // Assert
        var gap = Environment.NewLine + Environment.NewLine;
        Assert.Equal("# Main" + gap + "## Sub" + gap + "Body", rendered);
        Assert.Equal("- Main" + Environment.NewLine + "  - Sub", contents);
    }

    [Fact]
    public void Factory_RendersLeafElements()
    {
        // Arrange
        var factory = new TextFactory();
        // Act
        var paragraph = factory.CreateParagraph("Body").Render();
        var link = factory.CreateLink("Site", "https://example.com").Render();
        var image = factory.CreateImage("Picture", "image.png").Render();
        // Assert
        Assert.Equal("Body", paragraph);
        Assert.Equal("[Site](https://example.com)", link);
        Assert.Equal("![Picture](image.png)", image);
    }

    
[Fact]
public void Mapper_PreservesNestedDocument()
{
    // Arrange
    var text = new Text { Id = "doc-1" };
    var heading = new Heading("Title", 1);
    var paragraph = new Paragraph("Body")
    {
        Id = "paragraph-1"
    };

    heading.Add(paragraph);
    text.Add(heading);
    text.Add(new Link("Site", "https://example.com"));
    text.Add(new Image("Picture", "image.png"));

    // Act
    var restored = DocumentMapper.FromModel(
        DocumentMapper.ToModel(text));

    // Assert
    Assert.Equal(text.Render(), restored.Render());
    Assert.Equal(text.Id, restored.Id);
    Assert.IsType<Paragraph>(
        restored.FindById("paragraph-1"));
}

}
