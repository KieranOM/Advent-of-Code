namespace AoC.Y2026.D05;

public readonly record struct Instruction(Opcode Opcode, int OperandA = 0, int OperandB = 0)
{
    public int Evaluate(int value)
    {
        return Opcode switch
        {
            Opcode.Append => value * 10 + OperandA,
            Opcode.Multiply => value * OperandA,
            Opcode.Divide => value / OperandA,
            Opcode.Replace => Replace(value, OperandA, OperandB),
            Opcode.Octal => ToOctal(value),
            Opcode.Backspace => value / 10,
            _ => 0
        };
    }

    private static int Replace(int value, int search, int replace)
    {
        var result = 0;
        var denaryOffset = 1;

        do
        {
            var digit = value % 10;
            result += (digit == search ? replace : digit) * denaryOffset;

            denaryOffset *= 10;
            value /= 10;
        } while (value > 0);

        return result;
    }

    private static int ToOctal(int value)
    {
        var result = 0;
        var denaryOffset = 1;

        while (value > 0)
        {
            result += value % 8 * denaryOffset;

            denaryOffset *= 10;
            value /= 8;
        }

        return result;
    }

    public static Instruction Parse(in ReadOnlySpan<char> input)
    {
        switch (input[0])
        {
            case '*':
                return new(Opcode.Multiply, int.Parse(input[1..]));
            case '/':
                return new(Opcode.Divide, int.Parse(input[1..]));
            case 'o':
                return new(Opcode.Octal);
            case 'b':
                return new(Opcode.Backspace);
        }

        var replaceIndex = input.IndexOf('-');
        if (replaceIndex == -1)
        {
            return new(Opcode.Append, int.Parse(input));
        }

        var search = input[..replaceIndex];
        var replace = input[(replaceIndex + 2)..];
        return new(Opcode.Replace, int.Parse(search), int.Parse(replace));
    }
}

public enum Opcode
{
    Append,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace,
}