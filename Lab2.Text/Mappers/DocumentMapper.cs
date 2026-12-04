using OopAssignment.TextSystem.Models;

namespace OopAssignment.TextSystem;

public static class DocumentMapper
{
    public static DocumentModel ToModel(Text document)
    {
        return new DocumentModel
        {
            Id = document.Id,
            Name = "Document",
            Elements = document.Children
                .Select(ToElementModel).ToList()
        };
    }

    private static TextElementModel ToElementModel(IText element)
    {
        var model = new TextElementModel
        {
            Id = element.Id
        };

        switch (element)
        {
            case Heading heading:
                model.Type = "heading";
                model.Content = heading.Title;
                model.Level = heading.Level;
                model.Children = heading.Children
                    .Select(ToElementModel).ToList();
                break;

            case Paragraph paragraph:
                model.Type = "paragraph";
                model.Content = paragraph.Content;
                break;

            case Link link:
                model.Type = "link";
                model.Content = link.Label;
                model.Url = link.Url;
                break;

            case Image image:
                model.Type = "image";
                model.Content = image.AltText;
                model.Path = image.Path;
                break;

            default:
                throw new NotSupportedException(
                    "Unknown text element.");
        }

        return model;
    }

    public static Text FromModel(DocumentModel model)
    {
        var document = new Text
        {
            Id = model.Id
        };

        foreach (var element in model.Elements)
        {
            document.Add(FromElementModel(element));
        }

        return document;
    }

    private static IText FromElementModel(TextElementModel model)
    {
        TextElement element = model.Type switch
        {
            "heading" => new Heading(
                model.Content, model.Level),

            "paragraph" => new Paragraph(model.Content),

            "link" => new Link(
                model.Content, model.Url),

            "image" => new Image(
                model.Content, model.Path),

            _ => throw new NotSupportedException(
                "Unknown text element.")
        };

        element.Id = model.Id;

        if (element is Container container)
        {
            foreach (var child in model.Children)
            {
                container.Add(FromElementModel(child));
            }
        }

        return element;
    }
}