using RCDS.Core.Rcds004;

namespace RCDS.Core.Tests.Rcds004;

/// <summary>
/// RCDS-004 bounded bridge to RCDS-005 (issue #185): finite illustrations of the map <c>ψ(t, x) = (t − x, t + x, 0, 0, …)</c>.
/// The images and expected matrices below were written by hand from the coordinates before the tests were run (record section
/// "Bounded bridge to RCDS-005", cases BC-1 to BC-5). The causal relation is evaluated by the coordinate condition of lookup
/// L1, so every case is conditional on L1. These tests can refute a transcription; they prove none of the bridge claims.
/// </summary>
public sealed class NullCoordinateBridgeTests
{
    private static ExactRational Q(int numerator, int denominator = 1)
    {
        return new ExactRational(numerator, denominator);
    }

    private static MinkowskiEvent E(ExactRational t, ExactRational x)
    {
        return new MinkowskiEvent(t, x);
    }

    private static TwoCoordinateSequence Y(ExactRational y0, ExactRational y1)
    {
        return new TwoCoordinateSequence(y0, y1);
    }

    // BC-1: the E6 cases of issue #184, with hand-computed images ψ(t, x) = (t − x, t + x) and the E6 matrices.
    private static readonly Dictionary<string, (MinkowskiEvent[] Events, TwoCoordinateSequence[] Images, string[] Rows)> _caseTable = new()
    {
        ["chain"] = ([E(0, 0), E(1, 0), E(2, Q(1, 2))], [Y(0, 0), Y(1, 1), Y(Q(3, 2), Q(5, 2))], ["111", "011", "001"]),
        ["antichain"] = ([E(0, 0), E(0, 1), E(Q(1, 2), 3)], [Y(0, 0), Y(-1, 1), Y(Q(-5, 2), Q(7, 2))], ["100", "010", "001"]),
        ["diamond"] = (
            [E(0, 0), E(1, Q(-1, 2)), E(1, Q(1, 2)), E(2, 0)],
            [Y(0, 0), Y(Q(3, 2), Q(1, 2)), Y(Q(1, 2), Q(3, 2)), Y(2, 2)],
            ["1111", "0101", "0011", "0001"]),
        ["null-boundary"] = (
            [E(0, 0), E(1, 1), E(1, Q(1001, 1000))],
            [Y(0, 0), Y(0, 2), Y(Q(-1, 1000), Q(2001, 1000))],
            ["110", "010", "001"]),
        ["E5(iii) F"] = ([E(0, 0), E(1, 0)], [Y(0, 0), Y(1, 1)], ["11", "01"]),
        ["E5(iii) F'"] = ([E(0, 0), E(2, 0)], [Y(0, 0), Y(2, 2)], ["11", "01"]),
    };

    public static TheoryData<string> Cases => [.. _caseTable.Keys];

    private static IEnumerable<MinkowskiEvent> HalfGrid()
    {
        // BC-2: t, x ∈ {−1, −1/2, 0, 1/2, 1}, 25 events and 625 ordered pairs.
        for (int t = -2; t <= 2; t++)
        {
            for (int x = -2; x <= 2; x++)
            {
                yield return E(Q(t, 2), Q(x, 2));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void BC1_Images_AreTheHandComputedOnes_AndInvertBack(string name)
    {
        (MinkowskiEvent[] events, TwoCoordinateSequence[] images, _) = _caseTable[name];

        for (int i = 0; i < events.Length; i++)
        {
            Assert.Equal(images[i], NullCoordinateBridge.Psi(events[i]));
            Assert.Equal(events[i], NullCoordinateBridge.PsiInverse(images[i]));
        }
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void BC1_CoordinatewiseOrderOfImages_EqualsTheE6Matrix_AndTheInducedCausalRelation(string name)
    {
        (MinkowskiEvent[] events, _, string[] rows) = _caseTable[name];
        FiniteRelation expected = FiniteRelation.FromRows(rows);

        FiniteRelation images = NullCoordinateBridge.CoordinatewiseRelationOfImages(events);

        Assert.True(expected.Equals(images), $"{name}: expected {expected}, images {images}");
        Assert.True(MinkowskiCausalOrder.InducedRelation(events).Equals(images), name);
    }

    [Fact]
    public void BC2_OnAHalfIntegerGrid_CausalPrecedenceAndCoordinatewiseOrderOfImagesAgree()
    {
        MinkowskiEvent[] grid = [.. HalfGrid()];
        int pairs = 0;
        foreach (MinkowskiEvent p in grid)
        {
            foreach (MinkowskiEvent q in grid)
            {
                bool causal = MinkowskiCausalOrder.CausallyPrecedes(p, q);
                bool coordinatewise = NullCoordinateBridge.CoordinatewiseLessOrEqual(NullCoordinateBridge.Psi(p), NullCoordinateBridge.Psi(q));
                Assert.True(causal == coordinatewise, $"{p} vs {q}: causal {causal}, coordinatewise {coordinatewise}");
                Assert.Equal(p, NullCoordinateBridge.PsiInverse(NullCoordinateBridge.Psi(p)));
                pairs++;
            }
        }

        Assert.Equal(625, pairs);
    }

    [Fact]
    public void BC3_NullRelatedPairs_AreEqualInExactlyOneImageCoordinate_TimelikePairsInNeither()
    {
        // (0,0) ≤ (1,1) and (0,0) ≤ (1,−1) are null; (0,0) ≤ (2,1) is timelike.
        Assert.Equal(Y(0, 2), NullCoordinateBridge.Psi(E(1, 1)));
        Assert.Equal(Y(2, 0), NullCoordinateBridge.Psi(E(1, -1)));
        Assert.Equal(Y(1, 3), NullCoordinateBridge.Psi(E(2, 1)));
        Assert.True(NullCoordinateBridge.CoordinatewiseLessOrEqual(Y(0, 0), Y(0, 2)));
        Assert.True(NullCoordinateBridge.CoordinatewiseLessOrEqual(Y(0, 0), Y(2, 0)));
    }

    [Fact]
    public void BC4_TheD2NormOfImageDifferences_IsNotDeterminedByTheLorentzianInterval()
    {
        // (0,0)→(1,0) and (0,0)→(5/4,3/4) have the same squared interval −1, but image squared distances 2 and 17/4.
        MinkowskiEvent origin = E(0, 0);
        MinkowskiEvent q1 = E(1, 0);
        MinkowskiEvent q2 = E(Q(5, 4), Q(3, 4));

        Assert.Equal(Q(-1), NullCoordinateBridge.SquaredInterval(origin, q1));
        Assert.Equal(Q(-1), NullCoordinateBridge.SquaredInterval(origin, q2));
        Assert.Equal(Q(2), NullCoordinateBridge.SquaredDistance(NullCoordinateBridge.Psi(origin), NullCoordinateBridge.Psi(q1)));
        Assert.Equal(Q(17, 4), NullCoordinateBridge.SquaredDistance(NullCoordinateBridge.Psi(origin), NullCoordinateBridge.Psi(q2)));
    }

    [Fact]
    public void BC4_TheIntervalPreservingMapL_ActsOnImagesAsTheScaling_HalfAndDouble()
    {
        // L(t, x) = (5t/4 + 3x/4, 3t/4 + 5x/4) preserves the squared interval and causal precedence on the grid; on images it
        // is (y₀, y₁) ↦ (y₀/2, 2y₁), which preserves the coordinatewise order but not the D2 distance.
        static MinkowskiEvent L(MinkowskiEvent p)
        {
            return new MinkowskiEvent((Q(5, 4) * p.T) + (Q(3, 4) * p.X), (Q(3, 4) * p.T) + (Q(5, 4) * p.X));
        }

        MinkowskiEvent[] grid = [.. HalfGrid()];
        foreach (MinkowskiEvent p in grid)
        {
            TwoCoordinateSequence image = NullCoordinateBridge.Psi(p);
            Assert.Equal(Y(image.Y0 * Q(1, 2), image.Y1 * Q(2)), NullCoordinateBridge.Psi(L(p)));
            foreach (MinkowskiEvent q in grid)
            {
                Assert.Equal(NullCoordinateBridge.SquaredInterval(p, q), NullCoordinateBridge.SquaredInterval(L(p), L(q)));
                Assert.Equal(MinkowskiCausalOrder.CausallyPrecedes(p, q), MinkowskiCausalOrder.CausallyPrecedes(L(p), L(q)));
            }
        }

        Assert.Equal(Q(2), NullCoordinateBridge.SquaredDistance(Y(0, 0), NullCoordinateBridge.Psi(E(1, 0))));
        Assert.Equal(Q(17, 4), NullCoordinateBridge.SquaredDistance(Y(0, 0), NullCoordinateBridge.Psi(L(E(1, 0)))));
    }

    [Fact]
    public void BC5_LexicographicOrderOfImages_PreservesButDoesNotReflectCausalPrecedence()
    {
        // Reflection fails: (0,0) and (0,1) are causally incomparable, but ψ(0,1) = (−1, 1) <_lex (0, 0) = ψ(0,0).
        MinkowskiEvent p = E(0, 0);
        MinkowskiEvent q = E(0, 1);
        Assert.Equal(Y(-1, 1), NullCoordinateBridge.Psi(q));
        Assert.False(MinkowskiCausalOrder.CausallyPrecedes(p, q));
        Assert.False(MinkowskiCausalOrder.CausallyPrecedes(q, p));
        Assert.True(NullCoordinateBridge.LexicographicLessOrEqual(NullCoordinateBridge.Psi(q), NullCoordinateBridge.Psi(p)));

        // Preservation holds on the grid: causal precedence implies lexicographic order of the images.
        MinkowskiEvent[] grid = [.. HalfGrid()];
        foreach (MinkowskiEvent a in grid)
        {
            foreach (MinkowskiEvent b in grid)
            {
                if (MinkowskiCausalOrder.CausallyPrecedes(a, b))
                {
                    Assert.True(NullCoordinateBridge.LexicographicLessOrEqual(NullCoordinateBridge.Psi(a), NullCoordinateBridge.Psi(b)), $"{a} vs {b}");
                }
            }
        }
    }

    [Fact]
    public void BC_InputValidation_RejectsRepeatedEvents()
    {
        Assert.Throws<ArgumentException>(() => NullCoordinateBridge.CoordinatewiseRelationOfImages([E(0, 0), E(Q(2, 2), 0), E(1, 0)]));
        Assert.Throws<ArgumentNullException>(() => NullCoordinateBridge.CoordinatewiseRelationOfImages(null!));
    }
}
