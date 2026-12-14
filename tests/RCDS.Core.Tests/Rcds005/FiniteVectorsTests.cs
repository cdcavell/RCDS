using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>Unit tests for the finite RCDS-005 maps and orders (D4, D5, D8). Finite checks, not proofs.</summary>
public sealed class FiniteVectorsTests
{
    [Fact]
    public void Enumerate_DimensionZero_YieldsOnlyTheEmptyVector()
    {
        List<int[]> vectors = [.. FiniteVectors.Enumerate(0)];

        int[] only = Assert.Single(vectors);
        Assert.Empty(only);
    }

    [Fact]
    public void Enumerate_FollowsItertoolsProductOrder_LastCoordinateFastest()
    {
        List<int[]> vectors = [.. FiniteVectors.Enumerate(2)];

        int[][] expected =
        [
            [-1, -1], [-1, 0], [-1, 1],
            [0, -1], [0, 0], [0, 1],
            [1, -1], [1, 0], [1, 1],
        ];
        Assert.Equal(expected, vectors);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 3)]
    [InlineData(3, 27)]
    [InlineData(6, 729)]
    public void Enumerate_YieldsThreeToTheDimensionVectors(int dimension, int expectedCount)
    {
        Assert.Equal(expectedCount, FiniteVectors.Enumerate(dimension).Count());
    }

    [Fact]
    public void P1_Split_HasCeilingAndFloorComponentLengths()
    {
        SplitVector split = FiniteVectors.Split([10, 11, 12, 13, 14]);

        Assert.Equal([10, 12, 14], split.Even);
        Assert.Equal([11, 13], split.Odd);
    }

    [Fact]
    public void P3_Interleave_InvertsSplit()
    {
        int[] vector = [1, -1, 0, 1, -1];
        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal(vector, FiniteVectors.Interleave(split.Even, split.Odd));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(3, 1)]
    public void Interleave_UnmatchedLengths_Throws(int evenLength, int oddLength)
    {
        Assert.Throws<ArgumentException>(() => FiniteVectors.Interleave(new int[evenLength], new int[oddLength]));
    }

    [Fact]
    public void P2_NormSquared_IsExactSumOfSquares()
    {
        Assert.Equal(0, FiniteVectors.NormSquared([]));
        Assert.Equal(3, FiniteVectors.NormSquared([-1, 0, 1, 1]));
    }

    [Fact]
    public void P5_LexicographicPair_IsNotPreservedBySplit()
    {
        // Refutes preservation from source lexicographic <= to the first-factor-first product-lexicographic <=
        // on the splits. Both vectors are valid equal-length finite inputs over the enumeration alphabet.
        int[] left = [-1, -1, 0];
        int[] right = [-1, 0, -1];

        Assert.True(FiniteVectors.LexicographicLessOrEqual(left, right));
        Assert.False(FiniteVectors.ProductLexicographicLessOrEqual(FiniteVectors.Split(left), FiniteVectors.Split(right)));
    }

    [Fact]
    public void LexicographicLessOrEqual_UnequalLengths_Throws()
    {
        Assert.Throws<ArgumentException>(() => FiniteVectors.LexicographicLessOrEqual([0], [0, 0]));
    }

    [Fact]
    public void CoordinatewiseLessOrEqual_UnequalLengths_IsFalse()
    {
        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual([0], [0, 0]));
    }

    [Fact]
    public void P6_RestrictAndUnitVector_GiveCollisionOnOmittedCoordinate()
    {
        int[] zero = new int[4];
        int[] unit = FiniteVectors.UnitVector(4, 2);
        int[] indices = [0, 1, 3];

        Assert.Equal([0, 0, 1, 0], unit);
        Assert.Equal(FiniteVectors.Restrict(zero, indices), FiniteVectors.Restrict(unit, indices));
    }

    [Fact]
    public void Combinations_FollowsItertoolsOrder()
    {
        List<int[]> subsets = [.. FiniteVectors.Combinations(4, 2)];

        int[][] expected = [[0, 1], [0, 2], [0, 3], [1, 2], [1, 3], [2, 3]];
        Assert.Equal(expected, subsets);
    }

    [Fact]
    public void Combinations_SizeZero_YieldsTheEmptySubset()
    {
        int[] only = Assert.Single(FiniteVectors.Combinations(3, 0));
        Assert.Empty(only);
    }
}
