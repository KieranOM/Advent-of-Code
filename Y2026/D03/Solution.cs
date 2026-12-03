using AoC.Toolkit.Numerics;

namespace AoC.Y2026.D03;

public class Solution : SolutionBase
{
    public override void Run()
    {
        var grid = ParseGrid(ReadInputAsLines());

        var total = 0;
        foreach (var point in grid.Points)
        {
            total += CountSquaresFrom(point, grid);
        }

        Log(total);

        foreach (var point in grid.Points)
        {
            total += CountRotatedSquaresFrom(point, grid);
        }

        Log(total);
    }

    private static int CountSquaresFrom(Vector2I topLeft, Grid grid)
    {
        var count = 0;

        foreach (var topRight in grid.SparseRows[topLeft.Y])
        {
            if (topRight.X <= topLeft.X) continue;

            var size = topRight.X - topLeft.X;
            var bottomLeft = topLeft with { Y = topLeft.Y + size };
            var bottomRight = new Vector2I(topLeft.X + size, topLeft.Y + size);

            if (grid.Exists(bottomLeft) && grid.Exists(bottomRight))
            {
                count++;
            }
        }

        return count;
    }

    private static int CountRotatedSquaresFrom(Vector2I topLeft, Grid grid)
    {
        var count = 0;
        for (var y = topLeft.Y + 1; y < grid.SparseRows.Count; ++y)
        {
            foreach (var topRight in grid.SparseRows[y])
            {
                if (topRight.X <= topLeft.X) continue;

                var rotatedHorizontalDelta = topLeft.To(topRight);
                var rotatedVerticalDelta = rotatedHorizontalDelta.Skew(clockwise: false);

                var bottomLeft = topLeft + rotatedVerticalDelta;
                var bottomRight = topRight + rotatedVerticalDelta;

                if (grid.Exists(bottomLeft) && grid.Exists(bottomRight))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static Grid ParseGrid(string[] inputs)
    {
        const char tree = '#';

        var rows = inputs.Length;
        var columns = inputs[0].Length;

        var grid = new Grid(rows, columns);

        for (var y = 0; y < inputs.Length; ++y)
        for (var x = 0; x < inputs[y].Length; ++x)
        {
            if (inputs[y][x] == tree)
            {
                grid.Add(new Vector2I(x, y));
            }
        }

        return grid;
    }

    private class Grid
    {
        public readonly List<Vector2I> Points;
        public readonly List<List<Vector2I>> SparseRows;

        public Grid(int rows, int columns)
        {
            Points = new List<Vector2I>(rows * columns);

            SparseRows = new List<List<Vector2I>>(rows);
            for (var x = 0; x < rows; ++x)
            {
                SparseRows.Add(new List<Vector2I>(columns));
            }
        }

        public void Add(in Vector2I point)
        {
            Points.Add(point);
            SparseRows[point.Y].Add(point);
        }

        public bool Exists(in Vector2I point)
        {
            return point is { X: >= 0, Y: >= 0 } &&
                   point.Y < SparseRows.Count &&
                   SparseRows[point.Y].Contains(point);
        }
    }
}