using AoC.Toolkit.Algorithms;
using AoC.Toolkit.Numerics;

namespace AoC.Y2026.D07;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var instructions = ParseInstructions(ReadInputAsLines());
        var locations = GetAllLocations(instructions);
        var indices = BuildLocationIndices(locations);

        var matrixX = CreateMatrixForInstructionsAndLocations(instructions, locations);
        var matrixY = CreateMatrixForInstructionsAndLocations(instructions, locations);

        AddLocationEquationsToMatrices(instructions, indices, matrixX, matrixY);

        var coordinates = SolveCoordinates(locations, indices, matrixX, matrixY);

        Log(coordinates["SHOVEL"]);
        Log(coordinates["X"]);
    }

    private static List<string> GetAllLocations(List<Instruction> instructions)
    {
        var locations = new HashSet<string>(instructions.Count);
        foreach (var instruction in instructions)
        {
            locations.Add(instruction.Location);
            switch (instruction)
            {
                case Instruction.Between between:
                    locations.Add(between.A);
                    locations.Add(between.B);
                    break;
                case Instruction.From from:
                    locations.Add(from.A);
                    break;
            }
        }

        return [.. locations];
    }

    private static Dictionary<string, int> BuildLocationIndices(List<string> locations)
    {
        var lookup = new Dictionary<string, int>(locations.Count);
        for (var i = 0; i < locations.Count; ++i)
        {
            lookup[locations[i]] = i;
        }

        return lookup;
    }

    private static Matrix CreateMatrixForInstructionsAndLocations(List<Instruction> instructions,
        List<string> locations)
    {
        return new Matrix(instructions.Count, locations.Count + 1);
    }

    private static void AddLocationEquationsToMatrices(List<Instruction> instructions, Dictionary<string, int> indices,
        Matrix matrixX, Matrix matrixY)
    {
        var result = indices.Count;

        for (var i = 0; i < instructions.Count; ++i)
        {
            var instruction = instructions[i];
            var l = indices[instruction.Location];

            switch (instruction)
            {
                case Instruction.Between between:
                {
                    // L = (A + B) / 2
                    // 1L - (1/2)A - (1/2)B = 0

                    var a = indices[between.A];
                    var b = indices[between.B];

                    var negativeHalf = new Fraction(-1, 2);

                    matrixX[i, l] = Fraction.One;
                    matrixX[i, a] = negativeHalf;
                    matrixX[i, b] = negativeHalf;

                    matrixY[i, l] = Fraction.One;
                    matrixY[i, a] = negativeHalf;
                    matrixY[i, b] = negativeHalf;
                    break;
                }
                case Instruction.From from:
                {
                    // L = A + O
                    // 1L - 1A = O

                    var a = indices[from.A];

                    matrixX[i, l] = Fraction.One;
                    matrixX[i, a] = -Fraction.One;
                    matrixX[i, result] = from.Offset.X;

                    matrixY[i, l] = Fraction.One;
                    matrixY[i, a] = -Fraction.One;
                    matrixY[i, result] = from.Offset.Y;
                    break;
                }
                case Instruction.At at:
                {
                    // L = P
                    // 1L = P

                    matrixX[i, l] = Fraction.One;
                    matrixX[i, result] = at.Position.X;

                    matrixY[i, l] = Fraction.One;
                    matrixY[i, result] = at.Position.Y;
                    break;
                }
            }
        }
    }

    private static Dictionary<string, Vector2I> SolveCoordinates(List<string> locations,
        Dictionary<string, int> indices, Matrix matrixX, Matrix matrixY)
    {
        var xCoordinates = Solve(matrixX);
        var yCoordinates = Solve(matrixY);

        var coordinates = new Dictionary<string, Vector2I>(locations.Count);

        foreach (var (location, index) in indices)
        {
            coordinates[location] = new Vector2I(
                xCoordinates[index].Simplified().Numerator,
                yCoordinates[index].Simplified().Numerator
            );
        }

        return coordinates;
    }

    private static Fraction[] Solve(Matrix matrix)
    {
        GaussianElimination.Run(matrix, out var dependents, out var independents);

        var variables = new Fraction[matrix.Columns - 1];

        foreach (var i in independents)
        {
            variables[i] = Fraction.Zero;
        }

        for (var row = 0; row < dependents.Count; row++)
        {
            var column = dependents[row];
            variables[column] = matrix[row, matrix.Columns - 1];
        }

        return variables;
    }

    private static List<Instruction> ParseInstructions(string[] input)
    {
        var instructions = new List<Instruction>(input.Length);

        foreach (var line in input)
        {
            var parts = line.Split(' ');

            var location = parts[0];
            if (parts.Contains("between"))
            {
                instructions.Add(new Instruction.Between(location, parts[3], parts[5]));
            }
            else if (parts.Contains("from"))
            {
                instructions.Add(new Instruction.From(location, Vector2I.Parse(parts[2]), parts[4]));
            }
            else
            {
                instructions.Add(new Instruction.At(location, Vector2I.Parse(parts[3])));
            }
        }

        return instructions;
    }

    private abstract record Instruction(string Location)
    {
        public record Between(string Location, string A, string B) : Instruction(Location);

        public record From(string Location, Vector2I Offset, string A) : Instruction(Location);

        public record At(string Location, Vector2I Position) : Instruction(Location);
    }
}