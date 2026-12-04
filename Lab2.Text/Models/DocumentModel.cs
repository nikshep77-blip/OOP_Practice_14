namespace OopAssignment.TextSystem.Models;

public class DocumentModel
{
    public string? Id { get; set; }
    public string Name { get; set; } = "";

    public List<TextElementModel> Elements { get; set; } = new();
}