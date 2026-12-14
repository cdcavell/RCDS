using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Small contract checks on the RCDS-005 finite helpers (issue #72, optional software hardening): argument
/// validation, combination boundaries and counts, iterator output independence and witness copying.
/// </summary>
/// <remarks>
/// These check the C# helpers only. They are not evidence for any RCDS-005 obligation and prove no
/// infinite-dimensional claim.
/// </remarks>
public sealed class FiniteVectorsContractTests
{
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
