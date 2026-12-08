namespace AoC.Y2026.D08;

public class Solution : SolutionBase
{
    public override void Run()
    {
        ParsePasswordParameters(ReadInputAsLines(), out var seed, out var start, out var length);

        var password = GetPassword(seed, start, length);
        Log(password);

        password = GetPassword(seed, start + 100000000000000, length);
        Log(password);
    }

    private static string GetPassword(string seed, long start, int length)
    {
        Span<char> password = stackalloc char[length];
        var p = 0;
        for (var i = 0; i < length; ++i)
        {
            password[p++] = GetCharacter(i + start - 1, seed);
        }

        return new string(password);
    }

    private static char GetCharacter(long position, string seed)
    {
        // S = seed length
        // p = position in the sequence (seed and generated beyond)
        // n = step number (also block number)
        // t = position relative to the generated blocks
        // j = offset within the current block
        // q = original source position

        // Each step appends n characters, so block boundaries follow the triangular number sequence:
        // Bn   = S + n(n - 1) / 2
        // Bn+1 = S + (n + 1)((n + 1) - 1) / 2
        //        S + n(n + 1) / 2

        // To find the block containing p:
        // Bn ≤ p < Bn+1

        // Substituting the block boundaries:
        // S + n(n - 1) / 2 ≤ p < S + n(n + 1) / 2

        // Let t be the position relative to the generated blocks:
        // t = p - S

        // Therefore:
        // n(n - 1) / 2 ≤ t < n(n + 1) / 2

        // Solve the RHS inequality to identify the block:
        // t < n(n + 1) / 2
        // 2t < n² + n
        // n² + n - 2t > 0

        // Use the positive quadratic root and floor down, then add 1 to obtain the first integer block number n that
        // satisfies the above inequality:
        // n² + n - 2t > 0
        // n = ⌊(-b + √((b * b) - (4 * a * c))) / (2 * a)⌋ + 1
        // Where a = 1, b = 1, c = -2t

        // The offset j is the distance from the start of block n to p:
        // j = p - Bn

        // Each block copies n characters starting at index n - 1. It copies n characters, so the inclusive indices of
        // the copy's source are:
        //   [n - 1, n - 1 + n - 1]
        // = [n - 1, 2n - 2]

        // Since the substring is reversed, its first appended character comes from the final source index (2n - 2).
        // The source position q is, therefore:
        // q = 2n - 2 - j
        // Where j is the index within the block as stated above.

        // Trace q backwards through the sequence until q < S

        var seedLength = seed.Length;
        var sourcePosition = position;

        while (sourcePosition >= seedLength)
        {
            // Position relative to the generated triangular number blocks
            var relativePosition = sourcePosition - seedLength;

            // Solve n² + n - 2t = 0
            var n = PositiveQuadratic(1, 1, -2 * relativePosition);
            var blockNumber = (long)Math.Floor(n) + 1;
            var blockStart = (blockNumber * (blockNumber - 1)) / 2;

            // Offset within the block
            var blockOffset = relativePosition - blockStart;

            // Reverse map to the source position
            var finalSourceIndex = 2 * blockNumber - 2;
            sourcePosition = finalSourceIndex - blockOffset;
        }

        return seed[(int)sourcePosition];
    }

    private static double PositiveQuadratic(long a, long b, long c)
    {
        return (-b + Math.Sqrt((b * b) - (4 * a * c))) / (2 * a);
    }

    private static void ParsePasswordParameters(string[] input, out string seed, out long start, out int length)
    {
        seed = AfterColon(input[0]).ToString();
        start = int.Parse(AfterColon(input[1]));
        length = int.Parse(AfterColon(input[2]));
        return;

        static ReadOnlySpan<char> AfterColon(in ReadOnlySpan<char> span)
        {
            return span[(span.IndexOf(':') + 1)..].Trim();
        }
    }
}