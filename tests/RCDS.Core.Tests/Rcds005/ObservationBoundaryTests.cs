using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Finite observation and information-loss checks for coordinate restrictions (issue #72, P6), plus small contract
/// checks on the supporting helpers.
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

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void UnitVector_IndexOutsideDimension_Throws(int index)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.UnitVector(3, index));
    }

    [Fact]
    public void UnitVector_DimensionZero_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.UnitVector(0, 0));
    }

    [Fact]
    public void Combinations_Boundaries()
    {
        int[] empty = Assert.Single(FiniteVectors.Combinations(0, 0));
        Assert.Empty(empty);

        int[] full = Assert.Single(FiniteVectors.Combinations(4, 4));
        Assert.Equal([0, 1, 2, 3], full);

        Assert.Empty(FiniteVectors.Combinations(4, 5));
    }

    [Fact]
    public void Combinations_CountsMatchBinomialCoefficientsAndArraysAreStrictlyIncreasing()
    {
        for (int count = 0; count <= 7; count++)
        {
            for (int size = 0; size <= count + 1; size++)
            {
                List<int[]> subsets = [.. FiniteVectors.Combinations(count, size)];

                Assert.Equal(Binomial(count, size), subsets.Count);
                foreach (int[] subset in subsets)
                {
                    Assert.Equal(size, subset.Length);
                    for (int position = 1; position < subset.Length; position++)
                    {
                        Assert.True(subset[position - 1] < subset[position]);
                    }
                }
            }
        }
    }

    [Fact]
    public void IteratorArguments_AreValidatedWhenEnumerated()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.Enumerate(-1).ToList());
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.Combinations(-1, 0).ToList());
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteVectors.Combinations(0, -1).ToList());
    }

    [Fact]
    public void IteratorOutputs_AreIndependentArrays()
    {
        using IEnumerator<int[]> vectors = FiniteVectors.Enumerate(2).GetEnumerator();
        Assert.True(vectors.MoveNext());
        int[] first = vectors.Current;
        first[0] = 99;
        Assert.True(vectors.MoveNext());
        Assert.Equal([-1, 0], vectors.Current);
        Assert.NotSame(first, vectors.Current);
        Assert.Equal([99, -1], first);

        using IEnumerator<int[]> subsets = FiniteVectors.Combinations(3, 2).GetEnumerator();
        Assert.True(subsets.MoveNext());
        int[] firstSubset = subsets.Current;
        firstSubset[1] = 99;
        Assert.True(subsets.MoveNext());
        Assert.Equal([0, 2], subsets.Current);
        Assert.NotSame(firstSubset, subsets.Current);
        Assert.Equal([0, 99], firstSubset);
    }

    [Fact]
    public void OrderWitness_Create_CopiesItsInputs()
    {
        int[] left = [-1, -1, 0];
        int[] right = [-1, 0, -1];

        var witness = OrderWitness.Create(left, right);
        left[0] = 99;
        right[2] = 99;

        // SplitVector and OrderWitness hold IReadOnlyList<int>; compare sequences, not records.
        Assert.Equal([-1, -1, 0], witness.Left);
        Assert.Equal([-1, 0, -1], witness.Right);
        Assert.Equal([-1, 0], witness.SplitLeft.Even);
        Assert.Equal([-1], witness.SplitLeft.Odd);
        Assert.Equal([-1, -1], witness.SplitRight.Even);
        Assert.Equal([0], witness.SplitRight.Odd);
    }

    private static int Binomial(int count, int size)
    {
        if (size > count)
        {
            return 0;
        }

        int result = 1;
        for (int step = 1; step <= size; step++)
        {
            result = result * (count - size + step) / step;
        }

        return result;
    }
}
