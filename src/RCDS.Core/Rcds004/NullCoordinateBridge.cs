namespace RCDS.Core.Rcds004;

/// <summary>
/// The first two coordinates <c>(y₀, y₁)</c> of a sequence in RCDS-005's <c>ℓ²</c> whose coordinates from index 2 onward are
/// zero (the subspace <c>E₂</c> of the RCDS-004 record's bounded bridge, issue #185). The zero tail is implicit.
/// </summary>
/// <param name="Y0">Coordinate 0.</param>
/// <param name="Y1">Coordinate 1.</param>
public readonly record struct TwoCoordinateSequence(ExactRational Y0, ExactRational Y1)
{
    /// <inheritdoc />
    public override string ToString()
    {
        return $"({Y0}, {Y1}, 0, 0, …)";
    }
}

/// <summary>
/// Finite illustrations of the RCDS-004 bounded bridge to RCDS-005 (issue #185). The map
/// <c>ψ(t, x) = (t − x, t + x, 0, 0, …)</c> sends <c>𝕃²</c> into RCDS-005's <c>ℓ²</c>; the record argues (bridge claim B-1) that
/// <c>p ≤ q</c> in <c>𝕃²</c> exactly when <c>ψ(p) ≤ ψ(q)</c> in RCDS-005's coordinatewise order (definition D5). The causal
/// relation is evaluated by the coordinate condition of lookup L1, and the coordinatewise and lexicographic orders are written
/// here from D5 for two-coordinate sequences with a zero tail; RCDS-005's own code is not used and the RCDS-005 record is not
/// changed. A finite computation can refute a transcription or an expected matrix; it proves none of the bridge claims.
/// </summary>
public static class NullCoordinateBridge
{
    private static readonly ExactRational _half = new(1, 2);

    /// <summary>The map <c>ψ(t, x) = (t − x, t + x, 0, 0, …)</c>.</summary>
    /// <param name="p">An event of <c>𝕃²</c>.</param>
    /// <returns>Its image in <c>E₂ ⊂ ℓ²</c>.</returns>
    public static TwoCoordinateSequence Psi(MinkowskiEvent p)
    {
        return new TwoCoordinateSequence(p.T - p.X, p.T + p.X);
    }

    /// <summary>The inverse of <see cref="Psi"/> on <c>E₂</c>: <c>(y₀, y₁, 0, …) ↦ ((y₀ + y₁)/2, (y₁ − y₀)/2)</c>.</summary>
    /// <param name="y">A sequence of <c>E₂</c>.</param>
    /// <returns>The event whose image is <paramref name="y"/>.</returns>
    public static MinkowskiEvent PsiInverse(TwoCoordinateSequence y)
    {
        return new MinkowskiEvent((y.Y0 + y.Y1) * _half, (y.Y1 - y.Y0) * _half);
    }

    /// <summary>RCDS-005 D5 coordinatewise order restricted to <c>E₂</c>: every coordinate of <paramref name="y"/> is at most the corresponding coordinate of <paramref name="z"/> (the zero tails compare as <c>0 ≤ 0</c>).</summary>
    /// <param name="y">The lower candidate.</param>
    /// <param name="z">The upper candidate.</param>
    /// <returns>Whether <c>y ≤ z</c> coordinatewise.</returns>
    public static bool CoordinatewiseLessOrEqual(TwoCoordinateSequence y, TwoCoordinateSequence z)
    {
        return y.Y0 <= z.Y0 && y.Y1 <= z.Y1;
    }

    /// <summary>RCDS-005 D5 lexicographic order restricted to <c>E₂</c>: <c>y = z</c>, or <c>y</c> is smaller at the least index where they differ.</summary>
    /// <param name="y">The lower candidate.</param>
    /// <param name="z">The upper candidate.</param>
    /// <returns>Whether <c>y ≤_lex z</c>.</returns>
    public static bool LexicographicLessOrEqual(TwoCoordinateSequence y, TwoCoordinateSequence z)
    {
        return y.Y0 != z.Y0 ? y.Y0 < z.Y0 : y.Y1 <= z.Y1;
    }

    /// <summary>The relation that the coordinatewise order induces on the images of the given events.</summary>
    /// <param name="events">The events, in index order, pairwise distinct.</param>
    /// <returns>Index <c>i</c> precedes <c>j</c> when <c>ψ(event i) ≤ ψ(event j)</c> coordinatewise.</returns>
    public static FiniteRelation CoordinatewiseRelationOfImages(IReadOnlyList<MinkowskiEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return events.Distinct().Count() != events.Count
            ? throw new ArgumentException("The events must be pairwise distinct: F is a set.", nameof(events))
            : FiniteRelation.FromPredicate(events.Count, (i, j) => CoordinatewiseLessOrEqual(Psi(events[i]), Psi(events[j])));
    }

    /// <summary>The RCDS-005 D2 squared norm of the difference <c>z − y</c> of two sequences of <c>E₂</c>.</summary>
    /// <param name="y">The first sequence.</param>
    /// <param name="z">The second sequence.</param>
    /// <returns><c>(z₀ − y₀)² + (z₁ − y₁)²</c>.</returns>
    public static ExactRational SquaredDistance(TwoCoordinateSequence y, TwoCoordinateSequence z)
    {
        ExactRational d0 = z.Y0 - y.Y0;
        ExactRational d1 = z.Y1 - y.Y1;
        return (d0 * d0) + (d1 * d1);
    }

    /// <summary>The squared interval of the metric <c>−dt² + dx²</c> (record convention C-5) between two events.</summary>
    /// <param name="p">The first event.</param>
    /// <param name="q">The second event.</param>
    /// <returns><c>−(t_q − t_p)² + (x_q − x_p)²</c>.</returns>
    public static ExactRational SquaredInterval(MinkowskiEvent p, MinkowskiEvent q)
    {
        ExactRational dt = q.T - p.T;
        ExactRational dx = q.X - p.X;
        return (dx * dx) - (dt * dt);
    }
}
