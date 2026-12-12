using AoC.Toolkit.Numerics;

namespace AoC.Y2026.D09;

public record Trace(char Symbol, Vector2I First, Vector2I Second, int Cost);

public static class Traces
{
    private static readonly Trace[] All =
    [
        new('|', Vector2I.Up, Vector2I.Down, 2),
        new('-', Vector2I.Left, Vector2I.Right, 3),
        new('F', Vector2I.Up, Vector2I.Right, 5),
        new('7', Vector2I.Up, Vector2I.Left, 7),
        new('L', Vector2I.Down, Vector2I.Right, 11),
        new('J', Vector2I.Down, Vector2I.Left, 13)
    ];

    public static bool GetBySymbol(char symbol, out Trace found)
    {
        return TryGet(BySymbol, out found);

        bool BySymbol(Trace trace) => trace.Symbol == symbol;
    }

    public static bool GetByConnections(Vector2I position, HashSet<Vector2I> connections, out Trace found)
    {
        return TryGet(ByConnections, out found);

        bool ByConnections(Trace t) =>
            connections.Count == 2 &&
            connections.Contains(position + t.First) &&
            connections.Contains(position + t.Second);
    }

    private static bool TryGet(in Func<Trace, bool> predicate, out Trace found)
    {
        foreach (var trace in All)
        {
            if (predicate(trace))
            {
                found = trace;
                return true;
            }
        }

        found = null!;
        return false;
    }
}