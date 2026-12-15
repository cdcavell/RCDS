using RCDS.Core.Rcds005;
using RCDS.Core.Unfolding;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Runs the RCDS-005 laboratory demonstrations (issue #93) through the existing RCDS.Core operations:
/// <see cref="EvenOddUnfolding"/> for the equal-factor split, interleaving and squared norm,
/// <see cref="FiniteLinearCombination"/> for <c>a x + b y</c>, and <see cref="FiniteVectors"/> for the D5 orders and
/// D7 coordinate observations. This class only arranges inputs and outputs; it holds no state and implements no
/// second engine.
/// </summary>
/// <remarks>
/// Finite-dimensional demonstrations only. They illustrate the RCDS-005 record; they do not prove, verify or review
/// any infinite-dimensional statement. Callers pass inputs already checked by <see cref="LaboratoryInputParser"/>.
/// </remarks>
public static class Rcds005Laboratory
{
    /// <summary>Splits x into E(x) and O(x), recomposes it with J and compares every component exactly.</summary>
    /// <param name="x">An even-length source vector.</param>
    /// <returns>The demonstration result.</returns>
    public static UnfoldResult Unfold(long[] x)
    {
        ArgumentNullException.ThrowIfNull(x);

        (long[] even, long[] odd) = EvenOddUnfolding.Split<long>(x);
        long[] recomposed = EvenOddUnfolding.Interleave<long>(even, odd);
        bool[] matches = [.. x.Select((value, index) => value == recomposed[index])];
        (long[] evenAgain, long[] oddAgain) = EvenOddUnfolding.Split<long>(recomposed);

        return new UnfoldResult(
            x,
            even,
            odd,
            recomposed,
            matches,
            recomposed.SequenceEqual(x),
            evenAgain.SequenceEqual(even) && oddAgain.SequenceEqual(odd));
    }

    /// <summary>Computes the exact squared norms of x, E(x) and O(x) and compares them.</summary>
    /// <param name="x">An even-length source vector.</param>
    /// <returns>The demonstration result.</returns>
    public static NormResult Norm(long[] x)
    {
        ArgumentNullException.ThrowIfNull(x);

        (long[] even, long[] odd) = EvenOddUnfolding.Split<long>(x);
        long[] squares = [.. x.Select(value => EvenOddUnfolding.SquaredNorm<long>([value]))];
        long squaredNorm = EvenOddUnfolding.SquaredNorm<long>(x);
        long evenSquaredNorm = EvenOddUnfolding.SquaredNorm<long>(even);
        long oddSquaredNorm = EvenOddUnfolding.SquaredNorm<long>(odd);

        return new NormResult(
            x,
            squares,
            even,
            odd,
            squaredNorm,
            evenSquaredNorm,
            oddSquaredNorm,
            squaredNorm == checked(evenSquaredNorm + oddSquaredNorm),
            Math.Sqrt(squaredNorm));
    }

    /// <summary>Compares u(a x + b y) with a u(x) + b u(y) componentwise and exactly.</summary>
    /// <param name="a">The scalar a.</param>
    /// <param name="x">An even-length vector x.</param>
    /// <param name="b">The scalar b.</param>
    /// <param name="y">A vector y with the length of x.</param>
    /// <returns>The demonstration result.</returns>
    public static LinearityResult Linearity(long a, long[] x, long b, long[] y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        long[] combination = FiniteLinearCombination.Combine<long>(a, x, b, y);
        (long[] leftEven, long[] leftOdd) = EvenOddUnfolding.Split<long>(combination);
        (long[] xEven, long[] xOdd) = EvenOddUnfolding.Split<long>(x);
        (long[] yEven, long[] yOdd) = EvenOddUnfolding.Split<long>(y);
        long[] rightEven = FiniteLinearCombination.Combine<long>(a, xEven, b, yEven);
        long[] rightOdd = FiniteLinearCombination.Combine<long>(a, xOdd, b, yOdd);

        return new LinearityResult(
            a,
            x,
            b,
            y,
            combination,
            leftEven,
            leftOdd,
            rightEven,
            rightOdd,
            leftEven.SequenceEqual(rightEven),
            leftOdd.SequenceEqual(rightOdd));
    }

    /// <summary>
    /// Compares x and y before and after splitting, under the coordinatewise/product orders and under the
    /// lexicographic/first-factor-first orders of D5.
    /// </summary>
    /// <param name="x">An even-length vector x.</param>
    /// <param name="y">A vector y with the length of x.</param>
    /// <returns>The demonstration result.</returns>
    public static OrderResult Order(long[] x, long[] y)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        if (x.Length != y.Length)
        {
            throw new ArgumentException("Order comparison requires equal lengths.", nameof(y));
        }

        int[] left = ToInt32(x);
        int[] right = ToInt32(y);
        SplitVector splitLeft = FiniteVectors.Split(left);
        SplitVector splitRight = FiniteVectors.Split(right);

        bool sameSource = left.SequenceEqual(right);
        bool sameProduct = splitLeft.Even.SequenceEqual(splitRight.Even) && splitLeft.Odd.SequenceEqual(splitRight.Odd);

        return new OrderResult(
            x,
            y,
            ToInt64(splitLeft.Even),
            ToInt64(splitLeft.Odd),
            ToInt64(splitRight.Even),
            ToInt64(splitRight.Odd),
            Classify(
                sameSource,
                FiniteVectors.CoordinatewiseLessOrEqual(left, right),
                FiniteVectors.CoordinatewiseLessOrEqual(right, left)),
            Classify(
                sameProduct,
                FiniteVectors.ProductCoordinatewiseLessOrEqual(splitLeft, splitRight),
                FiniteVectors.ProductCoordinatewiseLessOrEqual(splitRight, splitLeft)),
            Classify(
                sameSource,
                FiniteVectors.LexicographicLessOrEqual(left, right),
                FiniteVectors.LexicographicLessOrEqual(right, left)),
            Classify(
                sameProduct,
                FiniteVectors.ProductLexicographicLessOrEqual(splitLeft, splitRight),
                FiniteVectors.ProductLexicographicLessOrEqual(splitRight, splitLeft)));
    }

    /// <summary>
    /// Observes the first <paramref name="prefixLength"/> coordinates of x and y with the finite coordinate
    /// projection and records where the full finite vectors differ.
    /// </summary>
    /// <param name="x">An even-length vector x.</param>
    /// <param name="y">A vector y with the length of x.</param>
    /// <param name="prefixLength">The number n of leading coordinates observed, between 0 and the length.</param>
    /// <returns>The demonstration result.</returns>
    public static ObservationResult Observation(long[] x, long[] y, int prefixLength)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);

        if (x.Length != y.Length)
        {
            throw new ArgumentException("Observation comparison requires equal lengths.", nameof(y));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(prefixLength);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(prefixLength, x.Length);

        int[] left = ToInt32(x);
        int[] right = ToInt32(y);
        int[] prefix = [.. Enumerable.Range(0, prefixLength)];
        int[] all = [.. Enumerable.Range(0, left.Length)];
        int[] differing = [.. all.Where(index => left[index] != right[index])];

        return new ObservationResult(
            x,
            y,
            prefixLength,
            ToInt64(FiniteVectors.Restrict(left, prefix)),
            ToInt64(FiniteVectors.Restrict(right, prefix)),
            differing);
    }

    private static OrderRelation Classify(bool equal, bool leftBelowOrEqual, bool rightBelowOrEqual)
    {
        return equal ? OrderRelation.Equal : (leftBelowOrEqual, rightBelowOrEqual) switch
        {
            (true, false) => OrderRelation.LeftBelow,
            (false, true) => OrderRelation.RightBelow,
            (false, false) => OrderRelation.Incomparable,

            // Both directions hold for distinct elements only if the order were not antisymmetric.
            _ => throw new InvalidOperationException("Order relation is not antisymmetric for distinct elements."),
        };
    }

    private static int[] ToInt32(long[] vector) => [.. vector.Select(value => checked((int)value))];

    private static long[] ToInt64(IReadOnlyList<int> vector) => [.. vector.Select(value => (long)value)];
}
