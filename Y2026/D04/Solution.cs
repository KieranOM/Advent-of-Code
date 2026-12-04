namespace AoC.Y2026.D04;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var barcodes = ReadInputAsLines();
        var total = CalculateTotalMinimumInstructions(barcodes);
        Log(total);

        var barcode = string.Join("", barcodes);
        var instructions = CalculateMinimumInstructions(barcode);
        Log(instructions);
    }

    private static int CalculateTotalMinimumInstructions(string[] barcodes)
    {
        var total = 0;
        foreach (var barcode in barcodes)
        {
            total += CalculateMinimumInstructions(barcode);
        }

        return total;
    }

    private static int CalculateMinimumInstructions(in ReadOnlySpan<char> barcode)
    {
        var instructions = new char[barcode.Length].AsSpan();

        for (var i = 1; i < barcode.Length; i++)
        {
            if (IsSolvableWithInstructionSpace(barcode, instructions[..i]))
            {
                return i;
            }
        }

        return barcode.Length;
    }

    private static bool IsSolvableWithInstructionSpace(in ReadOnlySpan<char> barcode, in Span<char> instructions)
    {
        const char wildcard = '?';

        for (var i = 0; i < barcode.Length; ++i)
        {
            var barcodeColour = barcode[i];
            if (barcodeColour == wildcard)
            {
                continue;
            }

            ref var instructionColour = ref instructions[i % instructions.Length];
            if (instructionColour == 0)
            {
                instructionColour = barcodeColour;
            }
            else if (instructionColour != barcodeColour)
            {
                instructions.Clear();
                return false;
            }
        }

        instructions.Clear();
        return true;
    }
}