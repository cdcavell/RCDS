using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Boundary tests for the finite D8 split <c>u_N</c> and interleaving <c>J_N</c> (issue #72, P1 and P3).
/// </summary>
/// <remarks>
/// These are finite computational checks of the C# implementation only. They do not prove any infinite-dimensional
/// RCDS-005 claim: the differing component lengths for odd N are a finite boundary artifact, and finite arrays
/// cannot test membership of an infinite sequence in l2. Expected components are built independently of
/// <see cref="FiniteVectors.Split"/>, because round trips alone can hide mutually compensating indexing defects.
/// </remarks>
public sealed class SplitInterleaveBoundaryTests
{
    public static TheoryData<int> DimensionsZeroThroughSeven => [0, 1, 2, 3, 4, 5, 6, 7];

    [Fact]
    public void P1_EmptyVector_SplitsToTwoEmptyComponentsAndInterleavesBack()
    {
        SplitVector split = FiniteVectors.Split([]);

        Assert.Empty(split.Even);
        Assert.Empty(split.Odd);
        Assert.Empty(FiniteVectors.Interleave([], []));
    }

    [Theory]
    [MemberData(nameof(DimensionsZeroThroughSeven))]
    public void P1_ZeroVector_SplitsToZeroComponentsOfCeilingAndFloorLength(int dimension)
    {
        SplitVector split = FiniteVectors.Split(new int[dimension]);

        Assert.Equal(new int[(dimension + 1) / 2], split.Even);
        Assert.Equal(new int[dimension / 2], split.Odd);
    }

    [Theory]
    [MemberData(nameof(DimensionsZeroThroughSeven))]
    public void P1_SplitShape_IsMMForEvenAndMPlusOneMForOddLength(int dimension)
    {
        int m = dimension / 2;
        int expectedEvenLength = dimension % 2 == 0 ? m : m + 1;

        SplitVector split = FiniteVectors.Split(DistinctVector(dimension));

        Assert.Equal(expectedEvenLength, split.Even.Count);
        Assert.Equal(m, split.Odd.Count);
    }

    [Theory]
    [MemberData(nameof(DimensionsZeroThroughSeven))]
    public void P1_Split_MatchesIndependentRestrictionOracle(int dimension)
    {
        int[] vector = DistinctVector(dimension);
        int[] evenIndices = [.. Enumerable.Range(0, dimension).Where(index => index % 2 == 0)];
        int[] oddIndices = [.. Enumerable.Range(0, dimension).Where(index => index % 2 == 1)];

        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal(FiniteVectors.Restrict(vector, evenIndices), split.Even);
        Assert.Equal(FiniteVectors.Restrict(vector, oddIndices), split.Odd);
    }

    [Theory]
    [MemberData(nameof(DimensionsZeroThroughSeven))]
    public void P1_Split_MatchesLocallyComputedCoordinates(int dimension)
    {
        int[] vector = DistinctVector(dimension);
        List<int> expectedEven = [];
        List<int> expectedOdd = [];
        for (int index = 0; index < dimension; index++)
        {
            (index % 2 == 0 ? expectedEven : expectedOdd).Add(vector[index]);
        }

        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal(expectedEven, split.Even);
        Assert.Equal(expectedOdd, split.Odd);
    }

    [Theory]
    [MemberData(nameof(DimensionsZeroThroughSeven))]
    public void P3_Interleave_RestoresOriginalCoordinateOrder(int dimension)
    {
        int[] vector = DistinctVector(dimension);
        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal(vector, FiniteVectors.Interleave(split.Even, split.Odd));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void P1_FinalCoordinate_IsAssignedToTheComponentOfItsParity(int dimension)
    {
        int[] vector = DistinctVector(dimension);
        int last = vector[dimension - 1];

        SplitVector split = FiniteVectors.Split(vector);

        if ((dimension - 1) % 2 == 0)
        {
            Assert.Equal(last, split.Even[^1]);
            Assert.DoesNotContain(last, split.Odd);
        }
        else
        {
            Assert.Equal(last, split.Odd[^1]);
            Assert.DoesNotContain(last, split.Even);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void P1_SignedBasisVector_AppearsOnlyInTheComponentOfItsIndexParity(int sign)
    {
        for (int dimension = 1; dimension <= 7; dimension++)
        {
            for (int index = 0; index < dimension; index++)
            {
                int[] vector = new int[dimension];
                vector[index] = sign;

                int[] expectedEven = new int[(dimension + 1) / 2];
                int[] expectedOdd = new int[dimension / 2];
                if (index % 2 == 0)
                {
                    expectedEven[index / 2] = sign;
                }
                else
                {
                    expectedOdd[index / 2] = sign;
                }

                SplitVector split = FiniteVectors.Split(vector);

                Assert.Equal(expectedEven, split.Even);
                Assert.Equal(expectedOdd, split.Odd);
                Assert.Equal(vector, FiniteVectors.Interleave(split.Even, split.Odd));
            }
        }
    }

    [Fact]
    public void P1_MixedSignOddLengthVector_HasIndependentlySpecifiedComponents()
    {
        int[] vector = [2, -3, 5, -7, 11];

        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal([2, 5, 11], split.Even);
        Assert.Equal([-3, -7], split.Odd);
        Assert.Equal(vector, FiniteVectors.Interleave([2, 5, 11], [-3, -7]));
    }

    [Fact]
    public void P1_MixedSignEvenLengthVector_HasIndependentlySpecifiedComponents()
    {
        int[] vector = [2, -3, 5, -7, 11, -13];

        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal([2, 5, 11], split.Even);
        Assert.Equal([-3, -7, -13], split.Odd);
        Assert.Equal(vector, FiniteVectors.Interleave([2, 5, 11], [-3, -7, -13]));
    }

    [Theory]
    [InlineData(new[] { 4, -6 }, new[] { 8, -1 }, new[] { 4, 8, -6, -1 })]
    [InlineData(new[] { 4, -6, 9 }, new[] { 8, -1 }, new[] { 4, 8, -6, -1, 9 })]
    [InlineData(new[] { -1 }, new int[0], new[] { -1 })]
    public void P3_ValidComponentPair_RoundTripsThroughInterleaveAndSplit(int[] even, int[] odd, int[] expectedInterleaved)
    {
        int[] interleaved = FiniteVectors.Interleave(even, odd);
        SplitVector split = FiniteVectors.Split(interleaved);

        Assert.Equal(expectedInterleaved, interleaved);
        Assert.Equal(even, split.Even);
        Assert.Equal(odd, split.Odd);
    }

    [Fact]
    public void P3_InterleaveShapeGrid_AcceptsOnlyMatchedLengthsAndNeverPads()
    {
        for (int evenLength = 0; evenLength <= 4; evenLength++)
        {
            for (int oddLength = 0; oddLength <= 4; oddLength++)
            {
                int[] even = [.. Enumerable.Repeat(1, evenLength)];
                int[] odd = [.. Enumerable.Repeat(-1, oddLength)];
                bool matched = evenLength == oddLength || evenLength == oddLength + 1;

                if (matched)
                {
                    Assert.Equal(evenLength + oddLength, FiniteVectors.Interleave(even, odd).Length);
                }
                else
                {
                    Assert.Throws<ArgumentException>(() => FiniteVectors.Interleave(even, odd));
                }
            }
        }
    }

    [Fact]
    public void P3_SplitInterleaveAndRestrict_DoNotMutateTheirInputs()
    {
        int[] vector = [2, -3, 5, -7, 11];
        int[] even = [2, 5, 11];
        int[] odd = [-3, -7];
        int[] indices = [4, 0, 4];

        _ = FiniteVectors.Split(vector);
        _ = FiniteVectors.Interleave(even, odd);
        _ = FiniteVectors.Restrict(vector, indices);

        Assert.Equal([2, -3, 5, -7, 11], vector);
        Assert.Equal([2, 5, 11], even);
        Assert.Equal([-3, -7], odd);
        Assert.Equal([4, 0, 4], indices);
    }

    /// <summary>A vector with distinct nonzero coordinates 1, -2, 3, -4, ... so that misplacement is visible.</summary>
    private static int[] DistinctVector(int dimension)
    {
        return [.. Enumerable.Range(0, dimension).Select(index => index % 2 == 0 ? index + 1 : -(index + 1))];
    }
}
