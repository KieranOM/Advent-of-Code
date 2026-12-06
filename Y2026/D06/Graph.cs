namespace AoC.Y2026.D06;

internal class Graph
{
    public readonly Dictionary<int, List<int>> Connections = new();

    private void Connect(int left, int right)
    {
        Add(left).Add(right);
        Add(right).Add(left);
    }

    private List<int> Add(int id)
    {
        if (Connections.TryGetValue(id, out var connections) == false)
        {
            return Connections[id] = new List<int>(4);
        }

        return connections;
    }

    public static Graph Parse(string[] lines)
    {
        var graph = new Graph();

        foreach (var line in lines)
        {
            AddConnections(line, graph);
        }

        return graph;

        static void AddConnections(in ReadOnlySpan<char> line, Graph graph)
        {
            var separator = line.IndexOf('-');
            var connections = line[(separator + 1)..];

            var node = int.Parse(line[..separator]);

            foreach (var range in connections.Split(','))
            {
                var connection = int.Parse(connections[range]);
                graph.Connect(node, connection);
            }
        }
    }
}