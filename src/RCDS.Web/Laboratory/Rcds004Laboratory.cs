using RCDS.Core.Rcds004;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Calculations for the RCDS-004 laboratory pages (issue #186). Every mathematical decision is made by
/// <c>RCDS.Core.Rcds004</c> (<see cref="MinkowskiCausalOrder"/>, <see cref="FiniteRelation"/> and
/// <see cref="NullCoordinateBridge"/>); this class only arranges inputs and outputs for display. The causal relation is the
/// coordinate condition of lookup L1, so every result is conditional on L1 and illustrates a finite case only.
/// </summary>
public static class Rcds004Laboratory
{
    /// <summary>Computes the induced causal set of a finite event set, its axiom checks, Alexandroff sets, condition (1) and bridge images.</summary>
    /// <param name="events">The events, pairwise distinct, at most <see cref="Rcds004Limits.MaxEvents"/>.</param>
    /// <param name="claimed">An optional claimed abstract order on the indices, of the same size.</param>
    /// <returns>The result.</returns>
    public static Rcds004CausalSetResult CausalSet(IReadOnlyList<MinkowskiEvent> events, FiniteRelation? claimed)
    {
        ArgumentNullException.ThrowIfNull(events);

        FiniteRelation induced = MinkowskiCausalOrder.InducedRelation(events);
        int n = induced.Size;

        List<Rcds004AlexandroffRow> alexandroff = [];
        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < n; y++)
            {
                if (x != y && induced.Holds(x, y))
                {
                    alexandroff.Add(new Rcds004AlexandroffRow(x, y, induced.AlexandroffSet(x, y)));
                }
            }
        }

        Rcds004ConditionOneCheck? conditionOne = claimed is null
            ? null
            : new Rcds004ConditionOneCheck(claimed, claimed.IsPartialOrder, MinkowskiCausalOrder.ConditionOneFailure(claimed, events));

        TwoCoordinateSequence[] images = [.. events.Select(NullCoordinateBridge.Psi)];
        FiniteRelation imageRelation = NullCoordinateBridge.CoordinatewiseRelationOfImages(events);

        List<Rcds004LexicographicMismatch> mismatches = [];
        List<Rcds004PairRow> pairs = [];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (i == j)
                {
                    continue;
                }

                bool lexicographic = NullCoordinateBridge.LexicographicLessOrEqual(images[i], images[j]);
                if (lexicographic != induced.Holds(i, j))
                {
                    mismatches.Add(new Rcds004LexicographicMismatch(i, j, induced.Holds(i, j), lexicographic));
                }

                if (i < j)
                {
                    ExactRational dt = events[j].T - events[i].T;
                    ExactRational dx = events[j].X - events[i].X;
                    pairs.Add(new Rcds004PairRow(
                        i,
                        j,
                        dt,
                        dx,
                        Classify(dt, dx),
                        induced.Holds(i, j),
                        induced.Holds(j, i),
                        NullCoordinateBridge.SquaredInterval(events[i], events[j]),
                        NullCoordinateBridge.SquaredDistance(images[i], images[j])));
                }
            }
        }

        return new Rcds004CausalSetResult(
            [.. events],
            induced,
            induced.ReflexivityWitness(),
            induced.TransitivityWitness(),
            induced.NoncircularityWitness(),
            alexandroff,
            conditionOne,
            images,
            imageRelation,
            mismatches,
            pairs);
    }

    /// <summary>Searches for an order isomorphism between the causal sets of two finite event sets (E5(iii)).</summary>
    /// <param name="first">The first set <c>F</c>.</param>
    /// <param name="second">The second set <c>F′</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds004IsomorphismResult Isomorphism(IReadOnlyList<MinkowskiEvent> first, IReadOnlyList<MinkowskiEvent> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);

        Rcds004EventSetSummary a = Summarize(first);
        Rcds004EventSetSummary b = Summarize(second);
        int[]? isomorphism = a.Events.Count == b.Events.Count ? a.Induced.FindIsomorphism(b.Induced) : null;
        return new Rcds004IsomorphismResult(a, b, isomorphism);
    }

    /// <summary>Formats a relation's rows for display, for example <c>111 011 001</c>.</summary>
    /// <param name="relation">The relation.</param>
    /// <returns>The rows.</returns>
    public static string Rows(FiniteRelation relation)
    {
        ArgumentNullException.ThrowIfNull(relation);
        return relation.Size == 0 ? "(empty)" : relation.ToString();
    }

    /// <summary>Formats an index set, for example <c>{0, 1, 3}</c>.</summary>
    /// <param name="indices">The indices.</param>
    /// <returns>The set.</returns>
    public static string Set(IEnumerable<int> indices) => "{" + string.Join(", ", indices) + "}";

    /// <summary>Formats an image <c>ψ(event)</c> with its zero tail.</summary>
    /// <param name="image">The image.</param>
    /// <returns>The sequence, for example <c>(1/2, 3/2, 0, 0, …)</c>.</returns>
    public static string Image(TwoCoordinateSequence image) => image.ToString();

    /// <summary>A short name for a separation.</summary>
    /// <param name="separation">The separation.</param>
    /// <returns><c>timelike</c>, <c>null</c> or <c>spacelike</c>.</returns>
    public static string Describe(Rcds004Separation separation) => separation switch
    {
        Rcds004Separation.Timelike => "timelike",
        Rcds004Separation.Null => "null",
        Rcds004Separation.Spacelike => "spacelike",
        _ => throw new ArgumentOutOfRangeException(nameof(separation), separation, "Unknown separation."),
    };

    private static Rcds004Separation Classify(ExactRational dt, ExactRational dx)
    {
        ExactRational absT = dt.Abs;
        ExactRational absX = dx.Abs;
        return absT > absX ? Rcds004Separation.Timelike : absT == absX ? Rcds004Separation.Null : Rcds004Separation.Spacelike;
    }

    private static Rcds004EventSetSummary Summarize(IReadOnlyList<MinkowskiEvent> events)
    {
        FiniteRelation induced = MinkowskiCausalOrder.InducedRelation(events);
        List<ExactRational> intervals = [];
        for (int i = 0; i < events.Count; i++)
        {
            for (int j = i + 1; j < events.Count; j++)
            {
                intervals.Add(NullCoordinateBridge.SquaredInterval(events[i], events[j]));
            }
        }

        intervals.Sort();
        return new Rcds004EventSetSummary([.. events], induced, intervals);
    }
}
