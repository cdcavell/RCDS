using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Core.Tests.Rcds006;

/// <summary>
/// Tests of the rank certificates that the RCDS-006 finite checks use to re-check kernels without the row reduction
/// that computed them, and of the edge cases named in the maintainer's review list of 2026-12-16.
/// </summary>
/// <remarks>Finite computational checks on integer matrices; they do not prove P1 to P3.</remarks>
public sealed class IndependentRankTests
{
    [Fact]
    public void Determinant_MatchesHandComputedValues()
    {
        Assert.Equal(BigInteger.One, IndependentRank.Determinant([]));
        Assert.Equal(new BigInteger(-7), IndependentRank.Determinant([Vector(-7)]));
        Assert.Equal(BigInteger.Zero, IndependentRank.Determinant([Vector(2, 4), Vector(3, 6)]));

        // A zero leading entry forces a row swap, which flips the sign.
        Assert.Equal(BigInteger.MinusOne, IndependentRank.Determinant([Vector(0, 1), Vector(1, 0)]));

        // 2(1*0 - 4*6) - 3(0*0 - 4*5) + 1(0*6 - 1*5) = -48 + 60 - 5 = 7.
        Assert.Equal(new BigInteger(7), IndependentRank.Determinant([Vector(2, 3, 1), Vector(0, 1, 4), Vector(5, 6, 0)]));
    }

    [Fact]
    public void Determinant_SwapsAtLaterPivotWithNegativePreviousPivot()
    {
        // Expansion on the first row: (-2) * (0*5 - 3*4) = 24.
        Assert.Equal(new BigInteger(24), IndependentRank.Determinant([Vector(-2, 0, 0), Vector(0, 0, 3), Vector(0, 4, 5)]));
    }

    [Fact]
    public void HasNonzeroMinor_SearchesBeyondFirstRowsAndColumns()
    {
        IReadOnlyList<BigInteger>[] rows = [Vector(0, 0, 0), Vector(0, 1, 0), Vector(0, 0, 2)];

        Assert.True(IndependentRank.HasNonzeroMinor(rows, 3, 2));
        Assert.False(IndependentRank.HasNonzeroMinor(rows, 3, 3));
    }

    [Fact]
    public void HasNonzeroMinor_RejectsMalformedShapesEvenForEmptyMinor()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => IndependentRank.HasNonzeroMinor([], -1, 0));
        Assert.Throws<ArgumentException>(() => IndependentRank.HasNonzeroMinor([Vector(1)], 2, 0));
        Assert.Throws<ArgumentException>(() => IndependentRank.HasNonzeroMinor([Vector(1, 2), Vector(3)], 2, 2));
    }

    [Fact]
    public void NullRows_AreRejectedExplicitly()
    {
        IReadOnlyList<BigInteger>[] withNull = [Vector(1, 0), null!];

        Assert.Throws<ArgumentNullException>(() => IndependentRank.Determinant(withNull));
        Assert.Throws<ArgumentNullException>(() => IndependentRank.HasNonzeroMinor(withNull, 2, 1));
    }

    [Fact]
    public void HasNonzeroMinor_DetectsRankFromBothSides()
    {
        IReadOnlyList<BigInteger>[] rankTwo = [Vector(2, 4, 6), Vector(3, 6, 9), Vector(1, 0, 1)];

        Assert.True(IndependentRank.HasNonzeroMinor(rankTwo, 3, 0));
        Assert.True(IndependentRank.HasNonzeroMinor(rankTwo, 3, 2));
        Assert.False(IndependentRank.HasNonzeroMinor(rankTwo, 3, 3));
        Assert.False(IndependentRank.HasNonzeroMinor([], 3, 1));
    }

    [Theory]
    [InlineData(new[] { 3, 2, 0 })]
    [InlineData(new[] { 2, 3, 5, 4, 1, 7 })]
    [InlineData(new[] { 6, 10, 15, 0, 0, 0 })]
    public void KernelBasis_ScaledWitnesses_AreNonzeroIntegerVectorsInTheKernel(int[] entries)
    {
        // Rational kernel vectors are scaled to coprime integers by clearing denominators; each scaled vector must
        // stay nonzero and map to zero by direct multiplication, and the basis must certify rank-nullity.
        const int n = 3;
        int[][] rows = [.. entries.Chunk(n)];
        LinearObservation map = new(n, rows);
        Subspace kernel = map.Kernel;

        foreach (IReadOnlyList<BigInteger> vector in kernel.Basis)
        {
            Assert.False(FiniteSpace.IsZero(vector));
            Assert.True(FiniteSpace.IsZero(map.Apply(vector)));
            Assert.Equal(BigInteger.One, vector.Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor));
        }

        Assert.True(IndependentRank.HasNonzeroMinor(kernel.Basis, n, kernel.Dimension));
        Assert.True(IndependentRank.HasNonzeroMinor(map.Rows, n, n - kernel.Dimension));
        Assert.False(IndependentRank.HasNonzeroMinor(map.Rows, n, n - kernel.Dimension + 1));
    }

    [Fact]
    public void ZeroRowComponents_DoNotChangeKernelBoundOrSelection()
    {
        LinearObservation[] base_ = [LinearObservation.Row(1, 1, 0), LinearObservation.Row(1, 1, 0), LinearObservation.Row(0, 1, 1)];
        ObservationFamily without = new(3, base_);
        ObservationFamily with = new(3, [.. base_, LinearObservation.Zero(3, 0), LinearObservation.Zero(3, 0)]);

        Assert.True(with.CommonKernel().IsSameSubspaceAs(without.CommonKernel()));
        Assert.Equal(without.SubfamilyBound, with.SubfamilyBound);
        Assert.Equal(without.ReduceToFiniteSubfamily().SelectedIndices, with.ReduceToFiniteSubfamily().SelectedIndices);
        Assert.True(with.CommonKernel([3, 4]).IsSameSubspaceAs(Subspace.Whole(3)));
    }

    [Fact]
    public void AlreadyEqualAtTheEmptySubfamily_SelectsNothingEvenForANonemptyFamily()
    {
        ObservationFamily family = new(2, [LinearObservation.Zero(2, 1), LinearObservation.Zero(2, 0), LinearObservation.Zero(2, 3)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Empty(reduction.SelectedIndices);
        Assert.Equal([2], reduction.KernelDimensions);
        Assert.Equal(0, family.SubfamilyBound);
    }

    [Fact]
    public void OneInjectiveMember_AmongOthers_StillReachesKIByTheConstruction()
    {
        // The injective member is not first, so the construction does not stop at it; the result is checked as
        // K_J = K_I, not assumed from injectivity of one member.
        ObservationFamily family = new(3, [LinearObservation.Row(1, 0, 0), LinearObservation.Identity(3), LinearObservation.Row(0, 0, 1)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal([0, 1], reduction.SelectedIndices);
        Assert.True(reduction.Kernel.IsZero);
        Assert.True(reduction.SelectedIndices.Count <= family.SubfamilyBound);
    }

    [Fact]
    public void RepeatedMaps_KeepTheirOriginalIndices()
    {
        // The first two maps are equal by value; the selection reports original indices, never positions in a
        // deduplicated list.
        ObservationFamily family = new(2, [LinearObservation.Row(0, 1), LinearObservation.Row(0, 1), LinearObservation.Row(0, 1), LinearObservation.Row(1, 0)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal([3, 0], reduction.SelectedIndices);
    }

    private static BigInteger[] Vector(params int[] values)
    {
        return [.. values.Select(value => (BigInteger)value)];
    }
}
