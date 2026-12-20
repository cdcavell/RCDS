using RCDS.Core.Rcds004;

namespace RCDS.Core.Tests.Rcds004;

/// <summary>
/// RCDS-004 obligation E6: finite validation cases in exact rational arithmetic in 1+1 Minkowski space. The coordinates and
/// the expected relation matrices below are the ones listed in the record (Counterexamples and failed approaches, E6). They
/// were written by hand from the coordinates, before the tests were run, and are not produced by the implementation. The
/// causal relation is evaluated by the coordinate condition of lookup L1, so every case is conditional on L1. These tests
/// can refute a transcription or an expected matrix; they do not prove E1–E5.
/// </summary>
public sealed class MinkowskiCausalSetTests
{
    private static ExactRational Q(int numerator, int denominator = 1)
    {
        return new ExactRational(numerator, denominator);
    }

    private static MinkowskiEvent E(ExactRational t, ExactRational x)
    {
        return new MinkowskiEvent(t, x);
    }

    private static readonly Dictionary<string, (MinkowskiEvent[] Events, string[] Rows)> _caseTable = new()
    {
        // Chain: (0,0) ≤ (1,0) ≤ (2,1/2).
        ["chain"] = ([E(0, 0), E(1, 0), E(2, Q(1, 2))], ["111", "011", "001"]),

        // Antichain: pairwise spacelike.
        ["antichain"] = ([E(0, 0), E(0, 1), E(Q(1, 2), 3)], ["100", "010", "001"]),

        // Diamond a ≤ b, c ≤ d with b and c incomparable.
        ["diamond"] = ([E(0, 0), E(1, Q(-1, 2)), E(1, Q(1, 2)), E(2, 0)], ["1111", "0101", "0011", "0001"]),

        // Common null line: (0,0) ≤ (1,1) on the boundary t_q − t_p = |x_q − x_p|; (1, 1001/1000) is just outside.
        ["null-boundary"] = ([E(0, 0), E(1, 1), E(1, Q(1001, 1000))], ["110", "010", "001"]),

        // E5(iii): two-element chains with time separations 1 and 2.
        ["E5(iii) F"] = ([E(0, 0), E(1, 0)], ["11", "01"]),
        ["E5(iii) F'"] = ([E(0, 0), E(2, 0)], ["11", "01"]),
    };

    public static TheoryData<string> Cases => [.. _caseTable.Keys];

    [Theory]
    [MemberData(nameof(Cases))]
    public void E6_InducedRelation_MatchesTheExpectedMatrix(string name)
    {
        (MinkowskiEvent[] events, string[] expectedRows) = _caseTable[name];
        FiniteRelation expected = FiniteRelation.FromRows(expectedRows);

        FiniteRelation induced = MinkowskiCausalOrder.InducedRelation(events);

        Assert.True(expected.Equals(induced), $"{name}: expected {expected}, induced {induced}");
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void E6_InducedRelation_IsAReflexivePartialOrderWithFiniteAlexandroffSets(string name)
    {
        MinkowskiEvent[] events = _caseTable[name].Events;
        FiniteRelation induced = MinkowskiCausalOrder.InducedRelation(events);

        Assert.Null(induced.ReflexivityWitness());
        Assert.Null(induced.TransitivityWitness());
        Assert.Null(induced.NoncircularityWitness());
        Assert.True(induced.IsPartialOrder, name);
        for (int x = 0; x < induced.Size; x++)
        {
            for (int y = 0; y < induced.Size; y++)
            {
                Assert.InRange(induced.AlexandroffSet(x, y).Count, 0, induced.Size);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void E6_ConditionOne_HoldsForTheExpectedOrderAndTheGivenCoordinates(string name)
    {
        (MinkowskiEvent[] events, string[] expectedRows) = _caseTable[name];
        FiniteRelation expected = FiniteRelation.FromRows(expectedRows);

        Assert.True(expected.IsPartialOrder, name);
        Assert.Null(MinkowskiCausalOrder.ConditionOneFailure(expected, events));
    }

    [Fact]
    public void E6_Diamond_AlexandroffSets_AreTheExpectedOnes()
    {
        FiniteRelation diamond = MinkowskiCausalOrder.InducedRelation([E(0, 0), E(1, Q(-1, 2)), E(1, Q(1, 2)), E(2, 0)]);

        Assert.Equal([0, 1, 2, 3], diamond.AlexandroffSet(0, 3));
        Assert.Equal([0, 1], diamond.AlexandroffSet(0, 1));
        Assert.Empty(diamond.AlexandroffSet(1, 2));
        Assert.Equal([2], diamond.AlexandroffSet(2, 2));
    }

    [Fact]
    public void E6_ConditionOne_FailsWhenTheAbstractOrderClaimsAnExtraRelation()
    {
        // The diamond's coordinates with an abstract order that also claims b ≤ c. That order is a partial order, but b and c
        // are spacelike (Δt = 0, Δx = 1), so condition (1) must fail at (1, 2).
        FiniteRelation claimed = FiniteRelation.FromRows("1111", "0111", "0011", "0001");
        MinkowskiEvent[] diamond = [E(0, 0), E(1, Q(-1, 2)), E(1, Q(1, 2)), E(2, 0)];

        Assert.True(claimed.IsPartialOrder);
        Assert.Equal(new ConditionOneWitness(1, 2, true, false), MinkowskiCausalOrder.ConditionOneFailure(claimed, diamond));
    }

    [Fact]
    public void E6_E5iii_TheTwoChainsAreOrderIsomorphic()
    {
        FiniteRelation first = MinkowskiCausalOrder.InducedRelation([E(0, 0), E(1, 0)]);
        FiniteRelation second = MinkowskiCausalOrder.InducedRelation([E(0, 0), E(2, 0)]);

        int[]? isomorphism = first.FindIsomorphism(second);

        Assert.NotNull(isomorphism);
        Assert.Equal([0, 1], isomorphism);
    }

    [Fact]
    public void E6_IsomorphismSearch_RejectsNonIsomorphicOrders()
    {
        FiniteRelation chain = FiniteRelation.FromRows("111", "011", "001");
        FiniteRelation antichain = FiniteRelation.FromRows("100", "010", "001");
        FiniteRelation vee = FiniteRelation.FromRows("111", "010", "001");
        FiniteRelation wedge = FiniteRelation.FromRows("101", "011", "001");

        Assert.Null(chain.FindIsomorphism(antichain));
        Assert.Null(vee.FindIsomorphism(wedge));
        Assert.Null(chain.FindIsomorphism(FiniteRelation.FromRows("11", "01")));
        Assert.NotNull(vee.FindIsomorphism(FiniteRelation.FromRows("100", "010", "111")));
    }

    [Fact]
    public void E6_TorusControl_RelationFromE5i_IsReflexiveAndTransitiveButNotNoncircular()
    {
        // E5(i): on the flat torus every event precedes every event, so the induced relation on three events is total.
        FiniteRelation torus = FiniteRelation.FromPredicate(3, (_, _) => true);

        Assert.Null(torus.ReflexivityWitness());
        Assert.Null(torus.TransitivityWitness());
        Assert.Equal((0, 1), torus.NoncircularityWitness());
        Assert.False(torus.IsPartialOrder);
        Assert.Equal([0, 1, 2], torus.AlexandroffSet(1, 0));
    }

    [Theory]
    [InlineData(1, 5)]
    [InlineData(2, 13)]
    [InlineData(4, 41)]
    [InlineData(8, 145)]
    [InlineData(16, 545)]
    public void E6_E5ii_GridPointsInTheIntervalBetween00And20_GrowWithTheGrid(int denominator, long expected)
    {
        // Illustration only: on the grid (ℤ/n)² the interval A((0,0), (2,0)) has 2n² + 2n + 1 points (count written by hand:
        // the row t = k/n holds 2·min(k, 2n − k) + 1 points). The implementation tests each point of the bounding box.
        long count = MinkowskiCausalOrder.CountGridPointsInAlexandroffSet(E(0, 0), E(2, 0), denominator);

        Assert.Equal(expected, count);
        Assert.Equal((2L * denominator * denominator) + (2L * denominator) + 1, count);
    }

    [Fact]
    public void E6_GridCount_WithRationalEndpoints_UsesExactBounds()
    {
        // A((1/2, 1/2), (3/2, 1/2)) on the integer grid: only (1, 0) and (1, 1) lie in it (Δt = 1/2 from each end, |Δx| = 1/2).
        long count = MinkowskiCausalOrder.CountGridPointsInAlexandroffSet(E(Q(1, 2), Q(1, 2)), E(Q(3, 2), Q(1, 2)), 1);

        Assert.Equal(2, count);
    }

    [Fact]
    public void E6_CausalPrecedence_IsDirectedAndDecidedExactlyOnTheNullBoundary()
    {
        Assert.True(MinkowskiCausalOrder.CausallyPrecedes(E(0, 0), E(1, 1)));
        Assert.True(MinkowskiCausalOrder.CausallyPrecedes(E(0, 0), E(1, -1)));
        Assert.False(MinkowskiCausalOrder.CausallyPrecedes(E(1, 1), E(0, 0)));
        Assert.False(MinkowskiCausalOrder.CausallyPrecedes(E(0, 0), E(1, Q(1001, 1000))));
        Assert.True(MinkowskiCausalOrder.CausallyPrecedes(E(Q(1, 3), 0), E(Q(1, 3), 0)));
    }

    [Fact]
    public void LaboratorySupport_SeparationClassification_IsExactAndRejectsOneEventTwice()
    {
        Assert.Equal(MinkowskiSeparation.Timelike, MinkowskiCausalOrder.ClassifySeparation(E(0, 0), E(2, 1)));
        Assert.Equal(MinkowskiSeparation.Null, MinkowskiCausalOrder.ClassifySeparation(E(0, 0), E(-1, 1)));
        Assert.Equal(MinkowskiSeparation.Spacelike, MinkowskiCausalOrder.ClassifySeparation(E(0, 0), E(1, Q(1001, 1000))));
        Assert.Throws<ArgumentException>(() => MinkowskiCausalOrder.ClassifySeparation(E(0, 0), E(0, 0)));
    }

    [Fact]
    public void E6_InputValidation_RejectsRepeatedEventsAndMismatchedSizes()
    {
        Assert.Throws<ArgumentException>(() => MinkowskiCausalOrder.InducedRelation([E(0, 0), E(Q(2, 2), 0), E(1, 0)]));
        Assert.Throws<ArgumentException>(() => MinkowskiCausalOrder.ConditionOneFailure(FiniteRelation.FromRows("1"), [E(0, 0), E(1, 0)]));
        Assert.Throws<ArgumentException>(() => MinkowskiCausalOrder.CountGridPointsInAlexandroffSet(E(1, 0), E(0, 0), 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => MinkowskiCausalOrder.CountGridPointsInAlexandroffSet(E(0, 0), E(2, 0), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => MinkowskiCausalOrder.CountGridPointsInAlexandroffSet(E(0, 0), E(2, 0), 1000));
        Assert.Throws<ArgumentException>(() => FiniteRelation.FromRows("10", "1"));
        Assert.Throws<DivideByZeroException>(() => new ExactRational(1, 0));
    }

    [Fact]
    public void E6_ExactRational_NormalizesAndCompares()
    {
        Assert.Equal(Q(1, 2), Q(-2, -4));
        Assert.Equal("-1/2", Q(1, -2).ToString());
        Assert.Equal(Q(1, 2), Q(-1, 2).Abs);
        Assert.Equal(ExactRational.Zero, default);
        Assert.True(Q(1, 3) < Q(1, 2));
        Assert.Equal(Q(5, 6), Q(1, 2) + Q(1, 3));
    }
}
