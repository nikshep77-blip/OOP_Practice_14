using Lab2.Infra;

namespace OopAssignment.TextSystem.DTO;

public class DocumentDto : IDisplayable
{
    private readonly Text _document;

    public DocumentDto(Text document)
    {
        _document = document;
    }

    public string GetDisplayText()
    {
        return _document.Render();
    }
}