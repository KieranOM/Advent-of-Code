namespace AoC.Toolkit.Collections;

public class DisjointSet<T> where T : IEquatable<T>
{
    private readonly Dictionary<T, HashSet<T>> _partitions;

    public DisjointSet()
    {
        _partitions = new Dictionary<T, HashSet<T>>();
    }

    public DisjointSet(int capacity)
    {
        _partitions = new Dictionary<T, HashSet<T>>(capacity);
    }

    public DisjointSet(IEnumerable<T> items) : this()
    {
        foreach (var item in items)
        {
            MakeSet(item);
        }
    }

    public DisjointSet(ICollection<T> collection) : this(collection.Count)
    {
        foreach (var item in collection)
        {
            MakeSet(item);
        }
    }

    public int ElementCount => _partitions.Count;
    public int PartitionCount { get; private set; }

    public IEnumerable<HashSet<T>> Partitions => _partitions.Values.Distinct();

    public void MakeSet(T item)
    {
        _partitions[item] = [item];
        PartitionCount++;
    }

    public HashSet<T> Find(T item)
    {
        return _partitions[item];
    }

    public bool Union(T a, T b)
    {
        var setA = _partitions[a];
        var setB = _partitions[b];

        if (setA == setB)
            return false;

        if (setB.Count > setA.Count)
            (setA, setB) = (setB, setA);

        foreach (var item in setB)
            _partitions[item] = setA;

        setA.UnionWith(setB);
        PartitionCount--;
        return true;
    }

    public void Clear()
    {
        _partitions.Clear();
        PartitionCount = 0;
    }
}