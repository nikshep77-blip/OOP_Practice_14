namespace OopAssignment.TextSystem;

public interface IText
{
    string? Id { get; set; }

    string Render();
}
