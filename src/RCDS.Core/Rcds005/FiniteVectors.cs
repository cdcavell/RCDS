namespace RCDS.Core.Rcds005;

/// <summary>
/// Finite counterparts of the RCDS-005 maps and orders (definitions D4, D5 and D8 in
/// docs/investigations/RCDS-005.md) on integer vectors. Every operation uses exact integer arithmetic.
/// </summary>
/// <remarks>
/// These are finite truncations only. Nothing here proves or verifies an infinite-dimensional statement.
/// </remarks>
public static class FiniteVectors
{
    /// <summary>The fixed finite input alphabet, in enumeration order.</summary>
    public static IReadOnlyList<int> Alphabet { get; } = [-1, 0, 1];

    /// <summary>
    /// Enumerates every vector in <c>{-1, 0, 1}^dimension</c> in lexicographic order of the alphabet,
    /// last coordinate varying fastest. Dimension 0 yields the single empty vector.
    /// </summary>
    public static IEnumerable<int[]> Enumerate(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);

        int[] digits = new int[dimension];
        while (true)
        {
            int[] vector = new int[dimension];
            for (int index = 0; index < dimension; index++)
            {
                vector[index] = Alphabet[digits[index]];
            }

            yield return vector;

            int position = dimension - 1;
            while (position >= 0 && digits[position] == Alphabet.Count - 1)
            {
                digits[position] = 0;
                position--;
            }

            if (position < 0)
            {
                yield break;
            }

            digits[position]++;
        }
    }

    /// <summary>Finite D8 even/odd split <c>u_N</c>: coordinates 0, 2, 4, ... and 1, 3, 5, ....</summary>
    public static SplitVector Split(IReadOnlyList<int> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        int[] even = new int[(vector.Count + 1) / 2];
        int[] odd = new int[vector.Count / 2];
        for (int index = 0; index < vector.Count; index++)
        {
            if (index % 2 == 0)
            {
                even[index / 2] = vector[index];
            }
            else
            {
                odd[index / 2] = vector[index];
            }
        }

        return new SplitVector(even, odd);
    }

    /// <summary>
    /// Finite D8 interleaving <c>J_N</c> for matched component lengths: the even length must equal the odd
    /// length or exceed it by one.
    /// </summary>
    /// <exception cref="ArgumentException">The component lengths are not matched.</exception>
    public static int[] Interleave(IReadOnlyList<int> even, IReadOnlyList<int> odd)
    {
        ArgumentNullException.ThrowIfNull(even);
        ArgumentNullException.ThrowIfNull(odd);

        if (even.Count != odd.Count && even.Count != odd.Count + 1)
        {
            throw new ArgumentException("even length must equal odd length or exceed it by one", nameof(even));
        }

        int[] result = new int[even.Count + odd.Count];
        for (int index = 0; index < even.Count; index++)
        {
            result[2 * index] = even[index];
            if (index < odd.Count)
            {
                result[(2 * index) + 1] = odd[index];
            }
        }

        return result;
    }

    /// <summary>Euclidean squared norm, exact on integer vectors.</summary>
    public static int NormSquared(IReadOnlyList<int> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        int sum = 0;
        foreach (int value in vector)
        {
            sum = checked(sum + checked(value * value));
        }

        return sum;
    }

    /// <summary>D5 coordinatewise order on finite vectors. Vectors of different lengths are not comparable.</summary>
    public static bool CoordinatewiseLessOrEqual(IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Count != right.Count)
        {
            return false;
        }

        for (int index = 0; index < left.Count; index++)
        {
            if (left[index] > right[index])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>D5 product of the coordinatewise orders on the two split components.</summary>
    public static bool ProductCoordinatewiseLessOrEqual(SplitVector left, SplitVector right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return CoordinatewiseLessOrEqual(left.Even, right.Even) && CoordinatewiseLessOrEqual(left.Odd, right.Odd);
    }

    /// <summary>D5 lexicographic order on equal-length finite vectors.</summary>
    /// <exception cref="ArgumentException">The vectors have different lengths.</exception>
    public static bool LexicographicLessOrEqual(IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.Count != right.Count)
        {
            throw new ArgumentException("lexicographic comparison requires equal lengths", nameof(right));
        }

        for (int index = 0; index < left.Count; index++)
        {
            if (left[index] != right[index])
            {
                return left[index] < right[index];
            }
        }

        return true;
    }

    /// <summary>D5 first-factor-first lexicographic product order on split vectors.</summary>
    public static bool ProductLexicographicLessOrEqual(SplitVector left, SplitVector right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        return left.Even.SequenceEqual(right.Even)
            ? LexicographicLessOrEqual(left.Odd, right.Odd)
            : LexicographicLessOrEqual(left.Even, right.Even);
    }

    /// <summary>Finite coordinate observation: the coordinates at the given indices, in the given order.</summary>
    public static int[] Restrict(IReadOnlyList<int> vector, IReadOnlyList<int> indices)
    {
        ArgumentNullException.ThrowIfNull(vector);
        ArgumentNullException.ThrowIfNull(indices);

        int[] result = new int[indices.Count];
        for (int position = 0; position < indices.Count; position++)
        {
            result[position] = vector[indices[position]];
        }

        return result;
    }

    /// <summary>The finite counterpart of the unit vector <c>e_index</c> in <c>R^dimension</c>.</summary>
    public static int[] UnitVector(int dimension, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, dimension);

        int[] result = new int[dimension];
        result[index] = 1;
        return result;
    }

    /// <summary>
    /// Enumerates the <paramref name="size"/>-element subsets of <c>{0, ..., count - 1}</c> as increasing index
    /// arrays, in lexicographic order.
    /// </summary>
    public static IEnumerable<int[]> Combinations(int count, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfNegative(size);

        if (size > count)
        {
            yield break;
        }

        int[] indices = new int[size];
        for (int position = 0; position < size; position++)
        {
            indices[position] = position;
        }

        while (true)
        {
            yield return (int[])indices.Clone();

            int pivot = size - 1;
            while (pivot >= 0 && indices[pivot] == pivot + count - size)
            {
                pivot--;
            }

            if (pivot < 0)
            {
                yield break;
            }

            indices[pivot]++;
            for (int position = pivot + 1; position < size; position++)
            {
                indices[position] = indices[position - 1] + 1;
            }
        }
    }
}
