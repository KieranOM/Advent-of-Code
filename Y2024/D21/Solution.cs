using AoC.Toolkit.Numerics;

namespace AoC.Y2024.D21;

public class Solution : SolutionBase
{
    private static readonly DirectionalKeypad directionalKeypad = new();
    private static readonly NumericalKeypad numericalKeypad = new();

    public override void Run()
    {
        var codes = ReadInputAsLines();

        var count = codes.Sum(code => Complexity(code, depth: 2));
        Log(count);

        count = codes.Sum(code => Complexity(code, depth: 25));
        Log(count);
    }

    private static long Complexity(in ReadOnlySpan<char> code, int depth)
    {
        var cost = 0L;
        var from = DirectionalKeypad.Submit;

        foreach (var to in code)
        {
            cost += NumericKeypadMoveCost(from, to, depth);

            from = to;
        }

        return cost * long.Parse(code[..^1]);
    }

    private static long NumericKeypadMoveCost(char from, char to, int depth)
    {
        return numericalKeypad.DirectionalSequences(from, to)
            .Min(sequence => DirectionalKeypadSequenceCost(sequence + DirectionalKeypad.Submit, depth));
    }

    private static long DirectionalKeypadSequenceCost(string sequence, int depth)
    {
        if (depth == 0) return sequence.Length;

        var cost = 0L;
        var from = DirectionalKeypad.Submit;

        foreach (var to in sequence)
        {
            cost += DirectionalKeypadMoveCost(from, to, depth);
            from = to;
        }

        return cost;
    }

    private static readonly Dictionary<(char from, char to, int depth), long> Memo = new();

    private static long DirectionalKeypadMoveCost(char from, char to, int depth)
    {
        var key = (from, to, depth);
        if (Memo.TryGetValue(key, out var cost))
        {
            return cost;
        }

        cost = directionalKeypad.DirectionalSequences(from, to)
            .Min(sequence => DirectionalKeypadSequenceCost(sequence + DirectionalKeypad.Submit, depth - 1));

        return Memo[key] = cost;
    }

    private class NumericalKeypad : Keypad
    {
        protected override Dictionary<char, Vector2I> Positions { get; } = new()
        {
            { '7', new(0, 3) }, { '8', new(1, 3) }, { '9', new(2, 3) },
            { '4', new(0, 2) }, { '5', new(1, 2) }, { '6', new(2, 2) },
            { '1', new(0, 1) }, { '2', new(1, 1) }, { '3', new(2, 1) },
            { '0', new(1, 0) }, { 'A', new(2, 0) }
        };
    }

    private class DirectionalKeypad : Keypad
    {
        public const char Up = '^', Down = 'v', Left = '<', Right = '>', Submit = 'A';

        protected override Dictionary<char, Vector2I> Positions { get; } = new()
        {
            { Up, new(1, 1) }, { Submit, new(2, 1) },
            { Left, new(0, 0) }, { Down, new(1, 0) }, { Right, new(2, 0) }
        };
    }

    private abstract class Keypad
    {
        protected abstract Dictionary<char, Vector2I> Positions { get; }

        public List<string> DirectionalSequences(char from, char to)
        {
            var start = Positions[from];
            var end = Positions[to];
            var sequences = new List<string>();

            var queue = new Queue<(string Path, Vector2I Position)>();
            queue.Enqueue(("", start));

            while (queue.TryDequeue(out var state))
            {
                var (path, position) = state;

                if (position == end)
                {
                    sequences.Add(path);
                    continue;
                }

                if (position.X < end.X) TryAddMove(Vector2I.Right, DirectionalKeypad.Right);
                if (position.X > end.X) TryAddMove(Vector2I.Left, DirectionalKeypad.Left);
                if (position.Y < end.Y) TryAddMove(Vector2I.Up, DirectionalKeypad.Up);
                if (position.Y > end.Y) TryAddMove(Vector2I.Down, DirectionalKeypad.Down);

                continue;

                void TryAddMove(Vector2I direction, char move)
                {
                    var next = position + direction;

                    if (Positions.ContainsValue(next))
                    {
                        queue.Enqueue((path + move, next));
                    }
                }
            }

            return sequences;
        }
    }
}