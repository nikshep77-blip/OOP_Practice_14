using System.Text.Json;

namespace Lab2.Data;

public class JsonStorage<T>
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public void Save(string filePath, Repository<T> repository)
    {
        string json = JsonSerializer.Serialize(repository, _options);
        File.WriteAllText(filePath, json);
    }

    public Repository<T> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new Repository<T>();
        }

        string json = File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<Repository<T>>(json)
            ?? new Repository<T>();
    }
}