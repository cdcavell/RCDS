using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Finite norm, inner-product and linearity checks for the D8 split (issue #72, P2 and the finite linear identities
/// used in the record).
/// </summary>
/// <remarks>
/// These are exact-integer finite computational checks only. They do not prove boundedness, continuity, Fréchet
/// differentiability or any other infinite-dimensional RCDS-005 claim, and they make no claim about the l1 or
/// l-infinity sequence norms. The product-norm witness compares the source Euclidean (Hilbert) norm with the max
/// and sum norms placed on the product of the two split components; it uses squared quantities so that no square
/// root or tolerance is needed. Dot products and alternative product norms are computed locally in the tests; that
/// local arithmetic is not production-code coverage.
/// </remarks>
public sealed class NormChoiceTests
{
    [Theory]
    [InlineData(new[] { 2, -3, 5, -7, 11 }, 208, 150, 58)]
    [InlineData(new[] { 1, -2, 3, -4 }, 30, 10, 20)]
    [InlineData(new[] { -1, 0, 1 }, 2, 2, 0)]
    [InlineData(new[] { 0, -5 }, 25, 0, 25)]
    public void P2_NormSquared_DecomposesExactlyOverTheSplit(int[] vector, int expectedTotal, int expectedEven, int expectedOdd)
    {
        SplitVector split = FiniteVectors.Split(vector);

        Assert.Equal(expectedTotal, FiniteVectors.NormSquared(vector));
        Assert.Equal(expectedEven, FiniteVectors.NormSquared(split.Even));
        Assert.Equal(expectedOdd, FiniteVectors.NormSquared(split.Odd));
        Assert.Equal(
            FiniteVectors.NormSquared(vector),
            FiniteVectors.NormSquared(split.Even) + FiniteVectors.NormSquared(split.Odd));
    }

    /// <summary>
    /// Finite truncation of the record's P2 witness x = (1, 1, 0, ...): the Hilbert direct-sum norm agrees with the
    /// source norm, while the max and sum product norms on the split do not.
    /// </summary>
    [Fact]
    public void P2_OneOneWitness_DistinguishesHilbertMaxAndSumProductNorms()
    {
        SplitVector split = FiniteVectors.Split([1, 1]);
        int evenNormSquared = FiniteVectors.NormSquared(split.Even);
        int oddNormSquared = FiniteVectors.NormSquared(split.Odd);

        // Both component norms are exactly 1, so the product norms computed below are exact integers.
        Assert.Equal(1, evenNormSquared);
        Assert.Equal(1, oddNormSquared);

        int sourceNormSquared = FiniteVectors.NormSquared([1, 1]);
        (int hilbertProductNormSquared, int maxProductNormSquared, int sumProductNormSquared) =
            ProductNormsSquared(split);

        Assert.Equal(2, sourceNormSquared);
        Assert.Equal(sourceNormSquared, hilbertProductNormSquared);
        Assert.Equal(1, maxProductNormSquared);
        Assert.Equal(4, sumProductNormSquared);
        Assert.NotEqual(sourceNormSquared, maxProductNormSquared);
        Assert.NotEqual(sourceNormSquared, sumProductNormSquared);
    }

    /// <summary>
    /// (1, 0) is not a distinguishing witness: one split component is zero, so all three product norms agree with the
    /// source norm. A distinguishing witness needs both components nonzero.
    /// </summary>
    [Fact]
    public void P2_OneZeroVector_IsNotADistinguishingWitness()
    {
        SplitVector split = FiniteVectors.Split([1, 0]);

        Assert.Equal(1, FiniteVectors.NormSquared(split.Even));
        Assert.Equal(0, FiniteVectors.NormSquared(split.Odd));

        int sourceNormSquared = FiniteVectors.NormSquared([1, 0]);
        (int hilbertProductNormSquared, int maxProductNormSquared, int sumProductNormSquared) =
            ProductNormsSquared(split);

        Assert.Equal(1, sourceNormSquared);
        Assert.Equal(sourceNormSquared, hilbertProductNormSquared);
        Assert.Equal(sourceNormSquared, maxProductNormSquared);
        Assert.Equal(sourceNormSquared, sumProductNormSquared);
    }

    [Theory]
    [InlineData(new[] { 2, -3, 5, -7, 11 }, new[] { -1, 4, 0, 6, -2 }, -78, -24, -54)]
    [InlineData(new[] { 1, -2, 3, -4 }, new[] { 5, 6, -7, 8 }, -60, -16, -44)]
    [InlineData(new[] { 1, 1, 1 }, new[] { 2, 0, 3 }, 5, 5, 0)]
    public void P2_InnerProduct_DecomposesOverTheSplit(
        int[] left,
        int[] right,
        int expectedTotal,
        int expectedEven,
        int expectedOdd)
    {
        SplitVector splitLeft = FiniteVectors.Split(left);
        SplitVector splitRight = FiniteVectors.Split(right);

        Assert.Equal(expectedTotal, Dot(left, right));
        Assert.Equal(expectedEven, Dot(splitLeft.Even, splitRight.Even));
        Assert.Equal(expectedOdd, Dot(splitLeft.Odd, splitRight.Odd));
    }

    [Fact]
    public void FiniteLinearity_SplitPreservesAddition_OddLength()
    {
        // x + y = [1, 1, 5, -1, 9], written out independently of Split.
        SplitVector sum = FiniteVectors.Split([1, 1, 5, -1, 9]);
        SplitVector x = FiniteVectors.Split([2, -3, 5, -7, 11]);
        SplitVector y = FiniteVectors.Split([-1, 4, 0, 6, -2]);

        Assert.Equal([1, 5, 9], sum.Even);
        Assert.Equal([1, -1], sum.Odd);
        Assert.Equal(Add(x.Even, y.Even), sum.Even);
        Assert.Equal(Add(x.Odd, y.Odd), sum.Odd);
    }

    [Fact]
    public void FiniteLinearity_SplitPreservesAddition_EvenLength()
    {
        // x + y = [6, 4, -4, 4], written out independently of Split.
        SplitVector sum = FiniteVectors.Split([6, 4, -4, 4]);
        SplitVector x = FiniteVectors.Split([1, -2, 3, -4]);
        SplitVector y = FiniteVectors.Split([5, 6, -7, 8]);

        Assert.Equal([6, -4], sum.Even);
        Assert.Equal([4, 4], sum.Odd);
        Assert.Equal(Add(x.Even, y.Even), sum.Even);
        Assert.Equal(Add(x.Odd, y.Odd), sum.Odd);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(2)]
    public void FiniteLinearity_SplitAndInterleaveCommuteWithScalarMultiplication(int scalar)
    {
        int[][] vectors = [[2, -3, 5, -7, 11], [1, -2, 3, -4]];
        foreach (int[] vector in vectors)
        {
            SplitVector split = FiniteVectors.Split(vector);
            SplitVector scaledSplit = FiniteVectors.Split(Scale(scalar, vector));

            Assert.Equal(Scale(scalar, split.Even), scaledSplit.Even);
            Assert.Equal(Scale(scalar, split.Odd), scaledSplit.Odd);
            Assert.Equal(
                Scale(scalar, FiniteVectors.Interleave(split.Even, split.Odd)),
                FiniteVectors.Interleave(Scale(scalar, split.Even), Scale(scalar, split.Odd)));
        }
    }

    [Theory]
    [InlineData(new[] { 2, 5, 11 }, new[] { -3, -7 }, new[] { -1, 0, -2 }, new[] { 4, 6 }, new[] { 1, 1, 5, -1, 9 })]
    [InlineData(new[] { 1, 3 }, new[] { -2, -4 }, new[] { 5, -7 }, new[] { 6, 8 }, new[] { 6, 4, -4, 4 })]
    public void FiniteLinearity_InterleavePreservesAddition(
        int[] even1,
        int[] odd1,
        int[] even2,
        int[] odd2,
        int[] expectedSum)
    {
        int[] interleavedSum = FiniteVectors.Interleave(Add(even1, even2), Add(odd1, odd2));

        Assert.Equal(expectedSum, interleavedSum);
        Assert.Equal(Add(FiniteVectors.Interleave(even1, odd1), FiniteVectors.Interleave(even2, odd2)), interleavedSum);
    }

    [Fact]
    public void P2_NormSquared_RepresentableBoundariesAreExact()
    {
        Assert.Equal(2147395600, FiniteVectors.NormSquared([46340]));
        Assert.Equal(2147395600, FiniteVectors.NormSquared([-46340]));
        Assert.Equal(2147418113, FiniteVectors.NormSquared([32768, 32767]));
    }

    [Theory]
    [InlineData(new[] { 46341 })]
    [InlineData(new[] { -46341 })]
    [InlineData(new[] { int.MinValue })]
    [InlineData(new[] { 32768, 32768 })]
    public void P2_NormSquared_ThrowsOnSquareOrAccumulationOverflow(int[] vector)
    {
        Assert.Throws<OverflowException>(() => FiniteVectors.NormSquared(vector));
    }

    /// <summary>
    /// Squared Hilbert, max and sum product norms of a split, computed from its component norms. Each component
    /// squared norm must be a perfect square so that the result stays an exact integer.
    /// </summary>
    private static (int Hilbert, int Max, int Sum) ProductNormsSquared(SplitVector split)
    {
        int evenNorm = ExactSquareRoot(FiniteVectors.NormSquared(split.Even));
        int oddNorm = ExactSquareRoot(FiniteVectors.NormSquared(split.Odd));
        int max = Math.Max(evenNorm, oddNorm);
        int sum = evenNorm + oddNorm;
        return ((evenNorm * evenNorm) + (oddNorm * oddNorm), max * max, sum * sum);
    }

    private static int ExactSquareRoot(int value)
    {
        int root = 0;
        while ((root + 1) * (root + 1) <= value)
        {
            root++;
        }

        Assert.Equal(value, root * root);
        return root;
    }

    private static int Dot(IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        Assert.Equal(left.Count, right.Count);
        int sum = 0;
        for (int index = 0; index < left.Count; index++)
        {
            sum += left[index] * right[index];
        }

        return sum;
    }

    private static int[] Add(IReadOnlyList<int> left, IReadOnlyList<int> right)
    {
        Assert.Equal(left.Count, right.Count);
        return [.. left.Zip(right, (a, b) => a + b)];
    }

    private static int[] Scale(int scalar, IReadOnlyList<int> vector)
    {
        return [.. vector.Select(value => scalar * value)];
    }
}
