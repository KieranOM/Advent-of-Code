namespace AoC.Toolkit.Collections;

public class BiDictionary<TKey, TValue>
    where TKey : notnull
    where TValue : notnull
{
    private readonly Dictionary<TKey, TValue> _forward;
    private readonly Dictionary<TValue, TKey> _reverse;

    public int Count => _forward.Count;

    public BiDictionary()
    {
        _forward = new Dictionary<TKey, TValue>();
        _reverse = new Dictionary<TValue, TKey>();
    }

    public BiDictionary(int capacity)
    {
        _forward = new Dictionary<TKey, TValue>(capacity);
        _reverse = new Dictionary<TValue, TKey>(capacity);
    }

    public void Set(TKey key, TValue value)
    {
        _forward[_reverse[value] = key] = value;
    }

    public void Add(TKey key, TValue value)
    {
        _forward.Add(key, value);
        _reverse.Add(value, key);
    }

    public bool TryAdd(TKey key, TValue value)
    {
        if (_forward.TryAdd(key, value))
        {
            _reverse.Add(value, key);
            return true;
        }

        return false;
    }

    public TValue GetByKey(TKey key) => _forward[key];

    public bool TryGetByKey(TKey key, out TValue value) => _forward.TryGetValue(key, out value!);

    public TKey GetByValue(TValue value) => _reverse[value];

    public bool TryGetByValue(TValue value, out TKey key) => _reverse.TryGetValue(value, out key!);

    public bool RemoveByKey(TKey key)
    {
        if (_forward.Remove(key, out var value))
        {
            _reverse.Remove(value);
            return true;
        }

        return false;
    }

    public bool RemoveByValue(TValue value)
    {
        if (_reverse.Remove(value, out var key))
        {
            _forward.Remove(key);
            return true;
        }

        return false;
    }

    public bool ContainsKey(TKey key) => _forward.ContainsKey(key);

    public bool ContainsValue(TValue value) => _reverse.ContainsKey(value);

    public void Clear()
    {
        _forward.Clear();
        _reverse.Clear();
    }
}