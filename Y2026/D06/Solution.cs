using AoC.Toolkit.Collections;
using AoC.Toolkit.Numerics;

namespace AoC.Y2026.D06;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var input = ReadInputAsLines();
        var graph = Graph.Parse(input);
        var nodes = Unfold(graph);

        var midpoint = FindMidpointNode(nodes);
        Log(midpoint);

        var transform = AlignGrid(nodes,
            new AlignmentNode(1, new Vector2I(47, 30)),
            new AlignmentNode(2, new Vector2I(29, 59)),
            new AlignmentNode(3, new Vector2I(56, 35))
        );
        var position = nodes.GetByKey(2026);
        position = transform.ApplyTo(position);

        Log(position);
    }

    private static BiDictionary<int, Vector2I> Unfold(Graph graph)
    {
        var coordinates = new BiDictionary<int, Vector2I>(graph.Connections.Count);
        var corner = graph.Connections.First(kvp => kvp.Value.Count == 2).Key;

        ExploreFromOrigin(corner, graph, coordinates);

        return coordinates;
    }

    private static void ExploreFromOrigin(int node, Graph graph, BiDictionary<int, Vector2I> nodes)
    {
        var size = (int)Math.Sqrt(graph.Connections.Count);

        nodes.Set(node, Vector2I.Zero);

        var edges = graph.Connections[node];
        WalkExternalAxis(edges[0], size, Vector2I.Up, nodes, graph);
        WalkExternalAxis(edges[1], size, Vector2I.Right, nodes, graph);

        FillInternal(size, graph, nodes);
    }

    private static void WalkExternalAxis(int origin, int size, Vector2I direction,
        BiDictionary<int, Vector2I> nodes, Graph graph)
    {
        var coordinate = direction;
        var node = origin;

        for (var i = 1; i < size; ++i)
        {
            nodes.Set(node, coordinate);

            coordinate += direction;
            node = graph.Connections[node]
                .FirstOrDefault(IsNewExternal, -1);
        }

        return;

        bool IsNewExternal(int query)
        {
            return nodes.ContainsKey(query) == false &&
                   graph.Connections[query].Count <= 3;
        }
    }

    private static void FillInternal(int size, Graph graph, BiDictionary<int, Vector2I> nodes)
    {
        for (var x = 1; x < size; ++x)
        for (var y = 1; y < size; ++y)
        {
            var position = new Vector2I(x, y);

            var left = nodes.GetByValue(position + Vector2I.Left);
            var below = nodes.GetByValue(position + Vector2I.Down);

            var node = graph.Connections[left]
                .Intersect(graph.Connections[below])
                .First(HasUnknownPosition);

            nodes.Set(node, position);
        }

        return;

        bool HasUnknownPosition(int node)
        {
            return nodes.ContainsKey(node) == false;
        }
    }

    private static int FindMidpointNode(BiDictionary<int, Vector2I> nodeToCoordinate)
    {
        var size = (int)Math.Sqrt(nodeToCoordinate.Count);
        var midpoint = Vector2I.One * (size / 2);
        return nodeToCoordinate.GetByValue(midpoint);
    }

    private static Transformation AlignGrid(BiDictionary<int, Vector2I> nodes,
        AlignmentNode knownA,
        AlignmentNode knownB,
        AlignmentNode knownC)
    {
        var a = nodes.GetByKey(knownA.Id);
        var b = nodes.GetByKey(knownB.Id);
        var c = nodes.GetByKey(knownC.Id);

        for (var reflection = 0; reflection <= 1; ++reflection)
        {
            for (var skews = 0; skews <= 3; ++skews)
            {
                var transformation = new Transformation(reflection == 1, skews, Vector2I.Zero);
                var translation = transformation.ApplyTo(a).To(knownA.Coordinate);

                transformation = transformation with { Translation = translation };

                if (transformation.ApplyTo(b) == knownB.Coordinate &&
                    transformation.ApplyTo(c) == knownC.Coordinate)
                {
                    return transformation;
                }
            }
        }

        throw new InvalidOperationException("Triangulation failed");
    }

    private readonly record struct AlignmentNode(int Id, Vector2I Coordinate);

    private readonly record struct Transformation(bool Reflected, int Skews, Vector2I Translation)
    {
        public Vector2I ApplyTo(Vector2I position)
        {
            if (Reflected)
            {
                position = position with { X = -position.X };
            }

            for (var i = 0; i < Skews; ++i)
            {
                position = position.Skew();
            }

            return position + Translation;
        }
    }
}