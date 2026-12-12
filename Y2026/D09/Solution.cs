using AoC.Toolkit.Collections;
using AoC.Toolkit.Numerics;

namespace AoC.Y2026.D09;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var grid = new Mainboard(ReadInputAsLines());

        grid.Repair();
        Log(grid.Cost());

        grid.Repair(loop: true);
        Log(grid.Cost());
    }

    private class Mainboard
    {
        private readonly Dictionary<Vector2I, Node> _nodes;
        private readonly DisjointSet<Vector2I> _segments;

        private class Node
        {
            public readonly HashSet<Vector2I> Possibilities = new(4);
            public readonly HashSet<Vector2I> Connections = new(2);
        }

        public Mainboard(string[] input)
        {
            var height = input.Length;
            var width = input[0].Length;
            var area = width * height;

            _nodes = new Dictionary<Vector2I, Node>(area);
            _segments = new DisjointSet<Vector2I>(area);

            SetInitialState(input, width, height);
        }

        private void SetInitialState(string[] input, int width, int height)
        {
            const char obstruction = '#';

            for (var y = 0; y < height; ++y)
            for (var x = 0; x < width; ++x)
            {
                var position = new Vector2I(x, y);
                if (IsObstruction(position) == false)
                {
                    var node = _nodes[position] = new Node();
                    _segments.MakeSet(position);

                    foreach (var adjacent in position.Adjacent())
                    {
                        if (Contains(adjacent) && IsObstruction(adjacent) == false)
                        {
                            node.Possibilities.Add(adjacent);
                        }
                    }
                }
            }

            for (var y = 0; y < height; ++y)
            for (var x = 0; x < width; ++x)
            {
                var position = new Vector2I(x, y);
                if (TryGetTrace(position, out var trace))
                {
                    Connect(position, position + trace.First);
                    Connect(position, position + trace.Second);
                }
            }

            return;

            bool Contains(Vector2I position) =>
                position.X >= 0 && position.X < width &&
                position.Y >= 0 && position.Y < height;

            char At(in Vector2I position) => input[position.Y][position.X];
            bool IsObstruction(in Vector2I position) => At(position) == obstruction;
            bool TryGetTrace(in Vector2I position, out Trace trace) => Traces.GetBySymbol(At(position), out trace!);
        }

        private bool IsUnobstructed(Vector2I position)
        {
            return _nodes.ContainsKey(position);
        }

        private bool IsUndecided(Vector2I position)
        {
            return _nodes.TryGetValue(position, out var node) &&
                   node.Possibilities.Count > 0;
        }

        public void Repair(bool loop = false)
        {
            var queue = GetInitiallyResolvablePositions();
            do
            {
                while (queue.TryDequeue(out var position))
                {
                    if (TryFix(position))
                    {
                        EnqueueAffectedConnections(position, queue);
                    }
                }

                if (loop)
                {
                    PreventSelfLoopPossibilities(queue);
                }
            } while (queue.Count > 0);
        }

        private Queue<Vector2I> GetInitiallyResolvablePositions()
        {
            return new Queue<Vector2I>(
                _nodes
                    .Where(kvp => kvp.Value.Possibilities.Count is 1 or 2)
                    .OrderByDescending(kvp => kvp.Value.Possibilities.Count)
                    .Select(kvp => kvp.Key)
            );
        }

        private bool TryFix(in Vector2I position)
        {
            var connections = _nodes[position].Connections;
            var possibilities = _nodes[position].Possibilities;

            if (connections.Count == 1 && possibilities.Count == 1 ||
                connections.Count == 0 && possibilities.Count == 2)
            {
                foreach (var possibility in possibilities)
                {
                    Connect(position, possibility);
                }

                return true;
            }

            return false;
        }

        private void Connect(in Vector2I a, in Vector2I b)
        {
            _nodes[a].Connections.Add(b);
            _nodes[b].Connections.Add(a);

            _segments.Union(a, b);

            RemovePossibilities(a, b);
        }

        private void RemovePossibilities(in Vector2I a, in Vector2I b)
        {
            RemovePossibility(a, b);
            RemovePossibility(b, a);
        }

        private void RemovePossibility(in Vector2I target, in Vector2I possibility)
        {
            var node = _nodes[target];

            if (node.Connections.Count == 2)
            {
                node.Possibilities.Clear();

                foreach (var adjacent in target.Adjacent())
                {
                    if (IsUnobstructed(adjacent))
                    {
                        _nodes[adjacent].Possibilities.Remove(target);
                    }
                }
            }
            else
            {
                node.Possibilities.Remove(possibility);
            }
        }

        private void EnqueueAffectedConnections(in Vector2I position, Queue<Vector2I> queue)
        {
            foreach (var connection in _nodes[position].Connections)
            {
                foreach (var adjacent in connection.Adjacent())
                {
                    if (IsUndecided(adjacent))
                    {
                        queue.Enqueue(adjacent);
                    }
                }

                queue.Enqueue(connection);
            }
        }

        private void PreventSelfLoopPossibilities(Queue<Vector2I> queue)
        {
            if (_segments.PartitionCount == 1)
            {
                return;
            }

            foreach (var (position, node) in _nodes)
            {
                foreach (var possibility in node.Possibilities.ToList())
                {
                    if (AreInSameSegment(position, possibility))
                    {
                        RemovePossibilities(position, possibility);

                        queue.Enqueue(position);
                        queue.Enqueue(possibility);
                    }
                }
            }
        }

        private bool AreInSameSegment(in Vector2I a, in Vector2I b)
        {
            return _segments.Find(a) == _segments.Find(b);
        }

        public long Cost()
        {
            var total = 0L;

            foreach (var (position, node) in _nodes)
            {
                total += GetConnectionCost(position, node.Connections) * GetPositionFactor(position);
            }

            return total;
        }

        private static long GetConnectionCost(in Vector2I position, HashSet<Vector2I> connections)
        {
            return Traces.GetByConnections(position, connections, out var trace)
                ? trace.Cost
                : 0L;
        }

        private static long GetPositionFactor(in Vector2I position)
        {
            return 1 + position.Y + position.X * 1000;
        }
    }
}