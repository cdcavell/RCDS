using System.Numerics;

namespace RCDS.Core.Rcds004;

/// <summary>An event of 1+1 dimensional Minkowski space <c>𝕃²</c> with exact rational coordinates <c>(t, x)</c>.</summary>
/// <param name="T">The time coordinate <c>t</c>.</param>
/// <param name="X">The space coordinate <c>x</c>.</param>
public readonly record struct MinkowskiEvent(ExactRational T, ExactRational X)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return $"({T}, {X})";
    }
}

/// <summary>The causal character of a pair of distinct events, independent of their temporal direction.</summary>
public enum MinkowskiSeparation
{
    /// <summary><c>|Δt| &gt; |Δx|</c>.</summary>
    Timelike,

    /// <summary><c>|Δt| = |Δx|</c>.</summary>
    Null,

    /// <summary><c>|Δt| &lt; |Δx|</c>.</summary>
    Spacelike,
}

/// <summary>A pair <c>(x, y)</c> on which an abstract order and the induced causal relation of its embedding disagree.</summary>
/// <param name="X">The first index.</param>
/// <param name="Y">The second index.</param>
/// <param name="AbstractHolds">Whether <c>x ≤ y</c> in the abstract order.</param>
/// <param name="CausalHolds">Whether <c>f(x) ∈ J⁻(f(y))</c> under the coordinate condition.</param>
public readonly record struct ConditionOneWitness(int X, int Y, bool AbstractHolds, bool CausalHolds);

/// <summary>
/// Finite checks for RCDS-004 obligation E6 in <c>𝕃²</c> with metric <c>−dt² + dx²</c> and time orientation <c>∂_t</c>
/// (record convention C-5). The causal relation is evaluated by the coordinate condition
/// <c>p ≤ q ⇔ t_q − t_p ≥ |x_q − x_p|</c>, whose justification is the record's lookup L1 (a draft derivation pending human
/// check). Everything here is therefore conditional on L1. A finite computation can refute a coordinate transcription or an
/// expected matrix; it does not prove E1–E5, and finite grids prove nothing about the rational points of <c>𝕃²</c>.
/// </summary>
public static class MinkowskiCausalOrder
{
    /// <summary>The largest number of grid points <see cref="CountGridPointsInAlexandroffSet"/> may examine.</summary>
    public const long MaxGridPoints = 1_000_000;

    /// <summary>Whether <c>p ≤ q</c> in <c>𝕃²</c>, that is, <c>p ∈ J⁻(q)</c>, by the coordinate condition of lookup L1.</summary>
    /// <param name="p">The earlier candidate event.</param>
    /// <param name="q">The later candidate event.</param>
    /// <returns>Whether <c>t_q − t_p ≥ |x_q − x_p|</c>.</returns>
    public static bool CausallyPrecedes(MinkowskiEvent p, MinkowskiEvent q)
    {
        return q.T - p.T >= (q.X - p.X).Abs;
    }

    /// <summary>Classifies the separation of two distinct events by the absolute coordinate differences of convention C-5.</summary>
    /// <param name="p">The first event.</param>
    /// <param name="q">The second event.</param>
    /// <returns><c>timelike</c>, <c>null</c> or <c>spacelike</c>.</returns>
    public static MinkowskiSeparation ClassifySeparation(MinkowskiEvent p, MinkowskiEvent q)
    {
        if (p == q)
        {
            throw new ArgumentException("Separation classification requires two distinct events.", nameof(q));
        }

        ExactRational absT = (q.T - p.T).Abs;
        ExactRational absX = (q.X - p.X).Abs;
        return absT > absX ? MinkowskiSeparation.Timelike : absT == absX ? MinkowskiSeparation.Null : MinkowskiSeparation.Spacelike;
    }

    /// <summary>
    /// The relation induced on a finite set of events: index <c>i</c> precedes index <c>j</c> when event <c>i</c> lies in
    /// <c>J⁻</c> of event <c>j</c>. The events must be pairwise distinct, because <c>F</c> is a set (record convention C-4).
    /// </summary>
    /// <param name="events">The events, in index order.</param>
    /// <returns>The induced relation.</returns>
    public static FiniteRelation InducedRelation(IReadOnlyList<MinkowskiEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return events.Distinct().Count() != events.Count
            ? throw new ArgumentException("The events must be pairwise distinct: F is a set.", nameof(events))
            : FiniteRelation.FromPredicate(events.Count, (i, j) => CausallyPrecedes(events[i], events[j]));
    }

    /// <summary>
    /// Checks the letter's condition (1) for the map <c>f : C → 𝕃²</c> that sends index <c>i</c> of an abstract order to
    /// <paramref name="events"/>[<c>i</c>]: <c>f(x) ∈ J⁻(f(y))</c> if and only if <c>x ≤ y</c>.
    /// </summary>
    /// <param name="abstractOrder">The abstract order on <c>C = {0, …, n−1}</c>.</param>
    /// <param name="events">The images <c>f(0), …, f(n−1)</c>, pairwise distinct.</param>
    /// <returns>The first pair on which condition (1) fails, or <c>null</c> if it holds for every pair.</returns>
    public static ConditionOneWitness? ConditionOneFailure(FiniteRelation abstractOrder, IReadOnlyList<MinkowskiEvent> events)
    {
        ArgumentNullException.ThrowIfNull(abstractOrder);
        ArgumentNullException.ThrowIfNull(events);
        if (abstractOrder.Size != events.Count)
        {
            throw new ArgumentException("The abstract order and the embedding must have the same number of elements.", nameof(events));
        }

        FiniteRelation causal = InducedRelation(events);
        for (int x = 0; x < causal.Size; x++)
        {
            for (int y = 0; y < causal.Size; y++)
            {
                if (abstractOrder.Holds(x, y) != causal.Holds(x, y))
                {
                    return new ConditionOneWitness(x, y, abstractOrder.Holds(x, y), causal.Holds(x, y));
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Counts the points of the grid <c>(ℤ/n)²</c> that lie in the Alexandroff set <c>A(p, q) = {z : p ≤ z ≤ q}</c>,
    /// examining every grid point of the bounding box <c>t_p ≤ t ≤ t_q</c>, <c>|x − x_p| ≤ t_q − t_p</c> with the
    /// coordinate condition. This illustrates control E5(ii) on refining grids; it proves nothing about the set of all
    /// rational points.
    /// </summary>
    /// <param name="p">The lower event.</param>
    /// <param name="q">The upper event, with <c>p ≤ q</c>.</param>
    /// <param name="denominator">The grid step is <c>1/denominator</c>; at least 1.</param>
    /// <returns>The number of grid points in <c>A(p, q)</c>.</returns>
    public static long CountGridPointsInAlexandroffSet(MinkowskiEvent p, MinkowskiEvent q, int denominator)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(denominator, 1);
        if (!CausallyPrecedes(p, q))
        {
            throw new ArgumentException("The upper event must lie in the causal future of the lower event.", nameof(q));
        }

        BigInteger n = denominator;
        ExactRational span = q.T - p.T;
        BigInteger tLow = Ceiling(p.T, n);
        BigInteger tHigh = Floor(q.T, n);
        BigInteger xLow = Ceiling(p.X - span, n);
        BigInteger xHigh = Floor(p.X + span, n);
        BigInteger boxSize = (tHigh - tLow + 1) * (xHigh - xLow + 1);
        if (boxSize > MaxGridPoints)
        {
            throw new ArgumentOutOfRangeException(nameof(denominator), $"The grid would have more than {MaxGridPoints} points.");
        }

        long count = 0;
        for (BigInteger t = tLow; t <= tHigh; t++)
        {
            for (BigInteger x = xLow; x <= xHigh; x++)
            {
                MinkowskiEvent z = new(new ExactRational(t, n), new ExactRational(x, n));
                if (CausallyPrecedes(p, z) && CausallyPrecedes(z, q))
                {
                    count++;
                }
            }
        }

        return count;
    }

    // Smallest integer k with k/n ≥ value.
    private static BigInteger Ceiling(ExactRational value, BigInteger n)
    {
        return -Floor(ExactRational.Zero - value, n);
    }

    // Largest integer k with k/n ≤ value.
    private static BigInteger Floor(ExactRational value, BigInteger n)
    {
        BigInteger scaled = value.Numerator * n;
        BigInteger quotient = BigInteger.DivRem(scaled, value.Denominator, out BigInteger remainder);
        return remainder.Sign < 0 ? quotient - 1 : quotient;
    }
}
