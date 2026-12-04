namespace OopAssignment.TextSystem.Models;

public class TextElementModel
{
    public string? Id { get; set; }
    public string Type { get; set; } = "";
    public string Content { get; set; } = "";
    public int Level { get; set; }
    public string Url { get; set; } = "";
    public string Path { get; set; } = "";

    public List<TextElementModel> Children { get; set; } = new();
}