namespace AoC.Y2026.D05;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var input = ReadInputAsText();
        var buttons = ParseButtons(input);

        var sum = SumUniqueResults(buttons, limit: 3);
        Log(sum);

        sum = SumUniqueResults(buttons, limit: int.MaxValue);
        Log(sum);
    }

    private static int SumUniqueResults(List<Instruction> instructions, int limit)
    {
        const int start = 0;

        Span<bool> seen = stackalloc bool[10000];
        var total = 0;

        var queue = new Queue<(int result, int remaining)>();
        queue.Enqueue((start, limit));

        while (queue.TryDequeue(out var state))
        {
            if (state.remaining == 0) continue;

            foreach (var instruction in instructions)
            {
                var result = instruction.Evaluate(state.result);
                if (result <= 9999 && seen[result] == false)
                {
                    seen[result] = true;
                    total += result;

                    queue.Enqueue((result, state.remaining - 1));
                }
            }
        }

        return total;
    }

    private static List<Instruction> ParseButtons(in ReadOnlySpan<char> input)
    {
        var instructions = new List<Instruction>();

        foreach (var range in input.Split(' '))
        {
            var segment = input[range][1..^1];
            instructions.Add(Instruction.Parse(segment));
        }

        return instructions;
    }
}