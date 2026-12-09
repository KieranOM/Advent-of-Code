using AoC.Toolkit.Numerics;

namespace AoC.Toolkit.Algorithms;

public static class GaussianElimination
{
    public static void Run(Matrix matrix, out List<int> dependents, out List<int> independents)
    {
        dependents = [];
        independents = [];

        var variables = matrix.Columns - 1;

        var row = 0;
        for (var column = 0; column < variables; column++)
        {
            if (TryFindPivotForColumn(matrix, column, row, out var rowToSwap) == false) continue;

            SwapRows(matrix, row, rowToSwap);
            NormaliseRowByColumn(matrix, row, column);
            EliminateColumnInOtherRows(matrix, column, row);

            dependents.Add(column);

            if (++row >= matrix.Rows) break;
        }

        for (var i = 0; i < variables; i++)
        {
            if (dependents.Contains(i)) continue;

            independents.Add(i);
        }
    }

    private static bool TryFindPivotForColumn(Matrix matrix, int column, int startRow, out int pivot)
    {
        for (var r = startRow; r < matrix.Rows; r++)
        {
            if (matrix[r, column].IsZero()) continue;

            pivot = r;
            return true;
        }

        pivot = -1;
        return false;
    }

    private static void SwapRows(Matrix matrix, int row1, int row2)
    {
        matrix.SwapRows(row1, row2);
    }

    private static void NormaliseRowByColumn(Matrix matrix, int row, int column)
    {
        var factor = matrix[row, column];

        matrix[row, column] = Fraction.One;

        for (var c = column + 1; c < matrix.Columns; c++)
        {
            matrix[row, c] /= factor;
        }
    }

    private static void EliminateColumnInOtherRows(Matrix matrix, int column, int row)
    {
        for (var r = 0; r < matrix.Rows; r++)
        {
            if (r == row) continue;

            var factor = matrix[r, column];
            if (factor.IsZero()) continue;

            matrix[r, column] = Fraction.Zero;

            for (var c = column + 1; c < matrix.Columns; c++)
            {
                matrix[r, c] -= factor * matrix[row, c];
            }
        }
    }
}