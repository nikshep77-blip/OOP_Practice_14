using System.Text.Json;

namespace Lab2.Data;

public sealed class StateStorage<T> where T : class
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public void Save(string filePath, T state)
    {
        ArgumentNullException.ThrowIfNull(state);

        string json = JsonSerializer.Serialize(
            state, _options);

        File.WriteAllText(filePath, json);
    }

    public T? Load(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<T>(
            json, _options);
    }
}
