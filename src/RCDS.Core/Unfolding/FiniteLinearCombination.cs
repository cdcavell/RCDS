using System.Numerics;

namespace RCDS.Core.Unfolding;

/// <summary>
/// The vector-space operation <c>a x + b y</c> on equal-length finite truncations, used to state the RCDS-005
/// finite linearity identity <c>u(a x + b y) = a u(x) + b u(y)</c> of definition D8 (docs/investigations/RCDS-005.md).
/// </summary>
/// <remarks>
/// Added under issue #93 so that the interactive laboratory compares both sides of the identity with one tested
/// operation instead of a second implementation. Arithmetic is checked: an overflow throws
/// <see cref="OverflowException"/> instead of wrapping. Finite truncations only; nothing here proves the
/// infinite-dimensional statement.
/// </remarks>
public static class FiniteLinearCombination
{
    /// <summary>Computes the coordinatewise linear combination <c>a x + b y</c>.</summary>
    /// <exception cref="ArgumentException">The two truncations have different lengths.</exception>
    /// <exception cref="OverflowException">A product or sum overflows <typeparamref name="T"/>.</exception>
    public static T[] Combine<T>(T a, ReadOnlySpan<T> x, T b, ReadOnlySpan<T> y)
        where T : INumber<T>
    {
        if (x.Length != y.Length)
        {
            throw new ArgumentException("A finite linear combination requires equal lengths.", nameof(y));
        }

        var result = new T[x.Length];
        for (int index = 0; index < x.Length; index++)
        {
            result[index] = checked(checked(a * x[index]) + checked(b * y[index]));
        }

        return result;
    }
}
