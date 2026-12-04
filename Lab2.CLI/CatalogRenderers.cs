using OopAssignment.GameSystem;
namespace OopAssignment.CLI;

public sealed class CharacterRenderer : IRenderer<Character>
{
    public string Render(Character value) => GenshinCharacterFormatter.Format(value);
}
public sealed class CharacterListRenderer : IRenderer<IEnumerable<string>>
{
    public string Render(IEnumerable<string> values) => string.Join(Environment.NewLine,
        values.Select((value, index) => $"{index + 1,3} | {value}"));
}
