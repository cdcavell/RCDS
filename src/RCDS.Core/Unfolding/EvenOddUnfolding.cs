using System.Numerics;

namespace RCDS.Core.Unfolding;

/// <summary>
/// Implements the RCDS-005 even/odd unfolding on equal-factor finite truncations.
/// </summary>
/// <remarks>
/// Finite-truncation operations only; this type does not prove or model the infinite-dimensional result.
/// The split domain has length <c>2N</c>, so both returned factors have length <c>N</c>.
/// </remarks>
public static class EvenOddUnfolding
{
    /// <summary>
    /// Applies the RCDS-005 even/odd split to a finite truncation of length <c>2N</c>.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// <paramref name="x"/> has odd length and therefore cannot map to two equal-length factors.
    /// </exception>
    public static (T[] Even, T[] Odd) Split<T>(ReadOnlySpan<T> x)
        where T : INumber<T>
    {
        if (x.Length % 2 != 0)
        {
            throw new ArgumentException("RCDS-005 equal-factor truncations require an even input length.", nameof(x));
        }

        int factorLength = x.Length / 2;
        var even = new T[factorLength];
        var odd = new T[factorLength];
        for (int index = 0; index < factorLength; index++)
        {
            even[index] = x[2 * index];
            odd[index] = x[(2 * index) + 1];
        }

        return (even, odd);
    }

    /// <summary>
    /// Interleaves two equal-length finite RCDS-005 factors into a truncation of length <c>2N</c>.
    /// </summary>
    /// <exception cref="ArgumentException">The two factors have different lengths.</exception>
    public static T[] Interleave<T>(ReadOnlySpan<T> even, ReadOnlySpan<T> odd)
        where T : INumber<T>
    {
        if (even.Length != odd.Length)
        {
            throw new ArgumentException("RCDS-005 finite factors must have equal lengths.", nameof(odd));
        }

        var result = new T[even.Length * 2];
        for (int index = 0; index < even.Length; index++)
        {
            result[2 * index] = even[index];
            result[(2 * index) + 1] = odd[index];
        }

        return result;
    }

    /// <summary>Computes the squared Euclidean norm of a finite RCDS-005 truncation without a square root.</summary>
    public static T SquaredNorm<T>(ReadOnlySpan<T> x)
        where T : INumber<T>
    {
        T sum = T.Zero;
        foreach (T value in x)
        {
            sum = checked(sum + checked(value * value));
        }

        return sum;
    }

    /// <summary>Tests the RCDS-005 coordinatewise order on equal-length finite truncations.</summary>
    /// <exception cref="ArgumentException">The two truncations have different lengths.</exception>
    public static bool LessOrEqual<T>(ReadOnlySpan<T> left, ReadOnlySpan<T> right)
        where T : INumber<T>
    {
        if (left.Length != right.Length)
        {
            throw new ArgumentException("Coordinatewise comparison requires equal lengths.", nameof(right));
        }

        for (int index = 0; index < left.Length; index++)
        {
            if (!(left[index] <= right[index]))
            {
                return false;
            }
        }

        return true;
    }
}
