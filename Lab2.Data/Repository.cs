namespace Lab2.Data;

public class Repository<T>
{
    public Dictionary<string, T> Items { get; set; } = new();

    public void Add(string id, T item)
    {
        Items[id] = item;
    }

    public T? Get(string id)
    {
        return Items.TryGetValue(id, out var item)
            ? item
            : default;
    }

    public bool Remove(string id)
    {
        return Items.Remove(id);
    }

    public IEnumerable<T> GetAll()
    {
        return Items.Values;
    }
}