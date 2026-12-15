using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>Helpers for integer vectors in <c>R^n</c>.</summary>
public static class FiniteSpace
{
    /// <summary>The zero vector of <c>R^n</c>.</summary>
    public static BigInteger[] ZeroVector(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        var vector = new BigInteger[dimension];
        Array.Fill(vector, BigInteger.Zero);
        return vector;
    }

    /// <summary>The unit vector <c>e_index</c> of <c>R^n</c>, with coordinates indexed from 0.</summary>
    public static BigInteger[] UnitVector(int dimension, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, dimension);
        BigInteger[] vector = ZeroVector(dimension);
        vector[index] = BigInteger.One;
        return vector;
    }

    /// <summary>Whether every coordinate is zero.</summary>
    public static bool IsZero(IReadOnlyList<BigInteger> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        return vector.All(value => value.IsZero);
    }

    /// <summary>The coordinatewise difference <c>left - right</c>.</summary>
    public static BigInteger[] Subtract(IReadOnlyList<BigInteger> left, IReadOnlyList<BigInteger> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left.Count != right.Count
            ? throw new ArgumentException("Both vectors must have the same number of coordinates.", nameof(right))
            : [.. left.Zip(right, (a, b) => a - b)];
    }

    /// <summary>
    /// Enumerates every vector in <c>{-1, 0, 1}^dimension</c>, last coordinate varying fastest. Dimension 0 yields
    /// the single empty vector.
    /// </summary>
    public static IEnumerable<BigInteger[]> EnumerateSigned(int dimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(dimension);
        int total = 1;
        for (int index = 0; index < dimension; index++)
        {
            total = checked(total * 3);
        }

        for (int code = 0; code < total; code++)
        {
            var vector = new BigInteger[dimension];
            int remainder = code;
            for (int index = dimension - 1; index >= 0; index--)
            {
                vector[index] = (remainder % 3) - 1;
                remainder /= 3;
            }

            yield return vector;
        }
    }
}
