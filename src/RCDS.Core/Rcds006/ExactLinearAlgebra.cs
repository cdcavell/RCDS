using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// Exact row reduction over the rationals for integer matrices. Every result is exact; no floating-point value or
/// tolerance is used.
/// </summary>
internal static class ExactLinearAlgebra
{
    /// <summary>
    /// Returns the reduced row echelon form of <paramref name="rows"/>, each of length <paramref name="columns"/>,
    /// and the pivot column of each nonzero row in order. Zero rows are dropped.
    /// </summary>
    public static (Rational[][] Rows, int[] PivotColumns) ReducedRowEchelonForm(
        IEnumerable<IReadOnlyList<BigInteger>> rows,
        int columns)
    {
        List<Rational[]> matrix = [];
        foreach (IReadOnlyList<BigInteger> row in rows)
        {
            if (row.Count != columns)
            {
                throw new ArgumentException($"Every row must have {columns} entries.", nameof(rows));
            }

            matrix.Add([.. row.Select(Rational.FromInteger)]);
        }

        List<int> pivotColumns = [];
        int pivotRow = 0;
        for (int column = 0; column < columns && pivotRow < matrix.Count; column++)
        {
            int found = -1;
            for (int row = pivotRow; row < matrix.Count; row++)
            {
                if (!matrix[row][column].IsZero)
                {
                    found = row;
                    break;
                }
            }

            if (found < 0)
            {
                continue;
            }

            (matrix[pivotRow], matrix[found]) = (matrix[found], matrix[pivotRow]);
            Rational pivot = matrix[pivotRow][column];
            for (int entry = 0; entry < columns; entry++)
            {
                matrix[pivotRow][entry] /= pivot;
            }

            for (int row = 0; row < matrix.Count; row++)
            {
                if (row == pivotRow || matrix[row][column].IsZero)
                {
                    continue;
                }

                Rational factor = matrix[row][column];
                for (int entry = 0; entry < columns; entry++)
                {
                    matrix[row][entry] -= factor * matrix[pivotRow][entry];
                }
            }

            pivotColumns.Add(column);
            pivotRow++;
        }

        return ([.. matrix.Take(pivotRow)], [.. pivotColumns]);
    }

    /// <summary>Rank of the integer matrix whose rows are <paramref name="rows"/>.</summary>
    public static int Rank(IEnumerable<IReadOnlyList<BigInteger>> rows, int columns)
    {
        return ReducedRowEchelonForm(rows, columns).PivotColumns.Length;
    }

    /// <summary>
    /// A basis of the null space of the integer matrix whose rows are <paramref name="rows"/>: one vector per free
    /// column, scaled to coprime integers with a positive entry at its free column.
    /// </summary>
    public static List<BigInteger[]> NullSpaceBasis(IEnumerable<IReadOnlyList<BigInteger>> rows, int columns)
    {
        (Rational[][] reduced, int[] pivotColumns) = ReducedRowEchelonForm(rows, columns);
        HashSet<int> pivots = [.. pivotColumns];
        List<BigInteger[]> basis = [];
        for (int free = 0; free < columns; free++)
        {
            if (pivots.Contains(free))
            {
                continue;
            }

            var vector = new Rational[columns];
            Array.Fill(vector, Rational.Zero);
            vector[free] = Rational.FromInteger(BigInteger.One);
            for (int row = 0; row < pivotColumns.Length; row++)
            {
                vector[pivotColumns[row]] = Rational.Zero - reduced[row][free];
            }

            basis.Add(ToCoprimeIntegers(vector));
        }

        return basis;
    }

    private static BigInteger[] ToCoprimeIntegers(Rational[] vector)
    {
        BigInteger multiple = BigInteger.One;
        foreach (Rational value in vector)
        {
            multiple = multiple / BigInteger.GreatestCommonDivisor(multiple, value.Denominator) * value.Denominator;
        }

        BigInteger[] integers = [.. vector.Select(value => value.Numerator * (multiple / value.Denominator))];
        BigInteger divisor = BigInteger.Zero;
        foreach (BigInteger value in integers)
        {
            divisor = BigInteger.GreatestCommonDivisor(divisor, value);
        }

        if (divisor > BigInteger.One)
        {
            for (int index = 0; index < integers.Length; index++)
            {
                integers[index] /= divisor;
            }
        }

        return integers;
    }
}
