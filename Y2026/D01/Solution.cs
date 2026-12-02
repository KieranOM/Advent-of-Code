namespace AoC.Y2026.D01;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var ordered = ReadInputAsLines()
            .Select(int.Parse)
            .CountBy(x => x)
            .OrderBy(kvp => kvp.Value)
            .Select(kvp => kvp.Key)
            .ToArray()
            .AsSpan();

        var mostCommon = ordered[^3..];
        Log(Product(mostCommon));

        var leastCommon = ordered[..3];
        Log(Product(leastCommon));
    }

    private static int Product(Span<int> values)
    {
        var product = values[0];
        for (var i = 1; i < values.Length; ++i)
        {
            product *= values[i];
        }

        return product;
    }
}