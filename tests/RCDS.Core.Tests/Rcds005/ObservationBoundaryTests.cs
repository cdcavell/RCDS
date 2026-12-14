using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Finite observation and information-loss checks for coordinate restrictions (issue #72, P6).
/// </summary>
/// <remarks>
/// These are finite computational checks only. A finite restriction of a finite array is all they test: they do not
/// show that a finite observation recovers an arbitrary infinite sequence, and they do not prove any
/// infinite-dimensional RCDS-005 claim.
/// </remarks>
public sealed class ObservationBoundaryTests
{
    [Fact]
    public void P6_FullNaturalOrderRestriction_ReproducesTheVector()
    {
        int[] vector = [7, -2, 9, 4];

        Assert.Equal(vector, FiniteVectors.Restrict(vector, [0, 1, 2, 3]));
    }

    [Fact]
    public void P6_FullPermutedRestriction_IsRecoveredByTheInversePermutation()
    {
        int[] vector = [7, -2, 9, 4];
        int[] permutation = [2, 0, 3, 1];
        int[] inverse = new int[permutation.Length];
        for (int position = 0; position < permutation.Length; position++)
        {
            inverse[permutation[position]] = position;
        }

        int[] permuted = FiniteVectors.Restrict(vector, permutation);

        Assert.Equal([9, 7, 4, -2], permuted);
        Assert.Equal(vector, FiniteVectors.Restrict(permuted, inverse));
    }

    [Fact]
    public void P6_UnsortedRepeatedIndices_PreserveIndexOrder()
    {
        Assert.Equal([40, 10, 40], FiniteVectors.Restrict([10, 20, 30, 40], [3, 0, 3]));
    }

    [Fact]
    public void P6_RestrictionsCompose()
    {
        int[] vector = [10, 20, 30, 40];

        int[] inner = FiniteVectors.Restrict(vector, [3, 1, 0]);

        Assert.Equal([40, 20, 10], inner);
        Assert.Equal(FiniteVectors.Restrict(vector, [0, 3]), FiniteVectors.Restrict(inner, [2, 0]));
        Assert.Equal([10, 40], FiniteVectors.Restrict(inner, [2, 0]));
    }

    [Fact]
    public void P6_EmptyObservation_ReturnsTheEmptyVector()
    {
        Assert.Empty(FiniteVectors.Restrict([7, -2, 9, 4], []));
    }

    [Fact]
    public void P6_DistinctNonzeroVectors_CollideOnSelectedCoordinatesButFullObservationDistinguishesThem()
    {
        int[] left = [1, 2, 3, 4];
        int[] right = [1, 5, 3, 4];
        int[] selected = [0, 2, 3];
        int[] all = [0, 1, 2, 3];

        Assert.Equal(FiniteVectors.Restrict(left, selected), FiniteVectors.Restrict(right, selected));
        Assert.NotEqual(FiniteVectors.Restrict(left, all), FiniteVectors.Restrict(right, all));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void P6_OutOfRangeIndex_IsRejected(int index)
    {
        // Restrict documents no exception of its own. An int[] read through IReadOnlyList<int> rejects an
        // out-of-range index with ArgumentOutOfRangeException (not the IndexOutOfRangeException of direct array
        // indexing), and Restrict lets it propagate.
        int[] vector = [10, 20, 30, 40];

        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.Restrict(vector, [index]));
    }
}
