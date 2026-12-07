namespace AoC.Toolkit.Numerics;

public class Matrix
{
    public int Rows { get; }
    public int Columns { get; }

    private readonly Fraction[][] _matrix;

    public Matrix(int rows, int columns)
    {
        Rows = rows;
        Columns = columns;
        _matrix = new Fraction[rows][];

        for (var r = 0; r < rows; r++)
        {
            var row = new Fraction[columns];
            Array.Fill(row, Fraction.Zero);
            _matrix[r] = row;
        }
    }

    public void SwapRows(int row1, int row2)
    {
        (_matrix[row1], _matrix[row2]) = (_matrix[row2], _matrix[row1]);
    }

    public Fraction this[int r, int c]
    {
        get => _matrix[r][c];
        set => _matrix[r][c] = value;
    }
}