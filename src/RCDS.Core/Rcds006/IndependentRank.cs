using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// Rank certificates that do not use <see cref="ExactLinearAlgebra"/>: integer determinants by fraction-free
/// (Bareiss) elimination, and a search for a nonzero square minor. The RCDS-006 finite checks use them to re-check
/// kernel dimensions and rank-nullity without asking the row reduction that produced the kernels.
/// </summary>
/// <remarks>
/// A nonzero <c>r x r</c> minor shows that a matrix has rank at least <c>r</c>. Together with <c>n - r</c> linearly
/// independent vectors that the matrix sends to zero by direct multiplication, it shows that the rank is exactly
/// <c>r</c> and that those vectors span the kernel. Every step uses integers only.
/// </remarks>
internal static class IndependentRank
{
    /// <summary>The determinant of a square integer matrix, by Bareiss fraction-free elimination.</summary>
    public static BigInteger Determinant(IReadOnlyList<IReadOnlyList<BigInteger>> matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        int size = matrix.Count;
        BigInteger[][] work = new BigInteger[size][];
        for (int row = 0; row < size; row++)
        {
            ArgumentNullException.ThrowIfNull(matrix[row], nameof(matrix));
            if (matrix[row].Count != size)
            {
                throw new ArgumentException("The matrix must be square.", nameof(matrix));
            }

            work[row] = [.. matrix[row]];
        }

        BigInteger sign = BigInteger.One;
        BigInteger previous = BigInteger.One;
        for (int pivot = 0; pivot < size; pivot++)
        {
            if (work[pivot][pivot].IsZero)
            {
                int swap = -1;
                for (int row = pivot + 1; row < size; row++)
                {
                    if (!work[row][pivot].IsZero)
                    {
                        swap = row;
                        break;
                    }
                }

                if (swap < 0)
                {
                    return BigInteger.Zero;
                }

                (work[pivot], work[swap]) = (work[swap], work[pivot]);
                sign = -sign;
            }

            for (int row = pivot + 1; row < size; row++)
            {
                for (int column = pivot + 1; column < size; column++)
                {
                    // Bareiss's identity requires exact division; never silently truncate a certificate.
                    BigInteger numerator = (work[row][column] * work[pivot][pivot]) - (work[row][pivot] * work[pivot][column]);
                    BigInteger quotient = BigInteger.DivRem(numerator, previous, out BigInteger remainder);
                    if (!remainder.IsZero)
                    {
                        throw new FiniteCheckFailedException("Rank certificate: non-exact Bareiss division.");
                    }

                    work[row][column] = quotient;
                }
            }

            previous = work[pivot][pivot];
        }

        return size == 0 ? BigInteger.One : sign * work[size - 1][size - 1];
    }

    /// <summary>
    /// Whether some <paramref name="size"/> x <paramref name="size"/> minor of the matrix with the given rows, each
    /// of length <paramref name="columns"/>, is nonzero. Size 0 is always true (the empty minor is 1).
    /// </summary>
    /// <remarks>Searches row and column subsets in lexicographic order; intended only for the small finite checks.</remarks>
    public static bool HasNonzeroMinor(IReadOnlyList<IReadOnlyList<BigInteger>> rows, int columns, int size)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentOutOfRangeException.ThrowIfNegative(columns);
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        foreach (IReadOnlyList<BigInteger> row in rows)
        {
            ArgumentNullException.ThrowIfNull(row, nameof(rows));
            if (row.Count != columns)
            {
                throw new ArgumentException("Every matrix row must have the stated number of columns.", nameof(rows));
            }
        }

        if (size > rows.Count || size > columns)
        {
            return false;
        }

        foreach (int[] rowSubset in Combinations(rows.Count, size))
        {
            foreach (int[] columnSubset in Combinations(columns, size))
            {
                IReadOnlyList<BigInteger>[] minor =
                    [.. rowSubset.Select(row => (IReadOnlyList<BigInteger>)[.. columnSubset.Select(column => rows[row][column])])];
                if (!Determinant(minor).IsZero)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static IEnumerable<int[]> Combinations(int count, int size)
    {
        int[] current = [.. Enumerable.Range(0, size)];
        while (true)
        {
            yield return [.. current];
            int position = size - 1;
            while (position >= 0 && current[position] == count - size + position)
            {
                position--;
            }

            if (position < 0)
            {
                yield break;
            }

            current[position]++;
            for (int next = position + 1; next < size; next++)
            {
                current[next] = current[next - 1] + 1;
            }
        }
    }
}
