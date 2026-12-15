using System.Numerics;
using RCDS.Core.Unfolding;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Property checks for the equal-factor finite RCDS-005 unfolding using exact <see cref="BigInteger"/> arithmetic.
/// Finite-truncation checks only; not a proof of the infinite-dimensional result.
/// </summary>
public sealed class EvenOddUnfoldingPropertyTests
{
    private const int _randomSeed = 740005;
    private const int _randomIterations = 1_000;

    [Fact]
    public void BigInteger_RandomCases_CheckBothInversesNormOrderAndLinearityExactly()
    {
        var random = new Random(_randomSeed);

        for (int iteration = 0; iteration < _randomIterations; iteration++)
        {
            int factorLength = random.Next(0, 33);
            BigInteger[] x = RandomVector(random, factorLength * 2);
            BigInteger[] y = RandomVector(random, factorLength * 2);
            BigInteger[] even = RandomVector(random, factorLength);
            BigInteger[] odd = RandomVector(random, factorLength);
            BigInteger alpha = random.Next(-4, 5);
            BigInteger beta = random.Next(-4, 5);

            (BigInteger[] splitEven, BigInteger[] splitOdd) = EvenOddUnfolding.Split(x);

            Assert.Equal(x, EvenOddUnfolding.Interleave(splitEven, splitOdd));

            (BigInteger[] roundTripEven, BigInteger[] roundTripOdd) =
                EvenOddUnfolding.Split(EvenOddUnfolding.Interleave(even, odd));
            Assert.Equal(even, roundTripEven);
            Assert.Equal(odd, roundTripOdd);

            Assert.Equal(
                EvenOddUnfolding.SquaredNorm(x),
                EvenOddUnfolding.SquaredNorm(splitEven)
                    + EvenOddUnfolding.SquaredNorm(splitOdd));

            BigInteger[] nonnegativeDelta = RandomNonnegativeVector(random, x.Length);
            BigInteger[] orderedRight = Add(x, nonnegativeDelta);
            (BigInteger[] orderedEven, BigInteger[] orderedOdd) = EvenOddUnfolding.Split(orderedRight);
            Assert.True(EvenOddUnfolding.LessOrEqual(x, orderedRight));
            Assert.True(EvenOddUnfolding.LessOrEqual(splitEven, orderedEven));
            Assert.True(EvenOddUnfolding.LessOrEqual(splitOdd, orderedOdd));

            // Reflection with a true premise: build the ordered pair in the product, then interleave.
            BigInteger[] evenUpper = Add(even, RandomNonnegativeVector(random, factorLength));
            BigInteger[] oddUpper = Add(odd, RandomNonnegativeVector(random, factorLength));
            Assert.True(EvenOddUnfolding.LessOrEqual(even, evenUpper));
            Assert.True(EvenOddUnfolding.LessOrEqual(odd, oddUpper));
            Assert.True(EvenOddUnfolding.LessOrEqual(
                EvenOddUnfolding.Interleave(even, odd),
                EvenOddUnfolding.Interleave(evenUpper, oddUpper)));

            // Near-ordered pair: one coordinate of an ordered pair is lowered below x, so the order
            // fails in exactly one place in the source and must also fail in the product.
            if (x.Length > 0)
            {
                BigInteger[] broken = [.. orderedRight];
                int brokenIndex = random.Next(x.Length);
                broken[brokenIndex] = x[brokenIndex] - 1 - random.Next(0, 1_000_001);
                (BigInteger[] brokenEven, BigInteger[] brokenOdd) = EvenOddUnfolding.Split(broken);
                Assert.False(EvenOddUnfolding.LessOrEqual(x, broken));
                Assert.False(
                    EvenOddUnfolding.LessOrEqual(splitEven, brokenEven)
                        && EvenOddUnfolding.LessOrEqual(splitOdd, brokenOdd));
            }

            (BigInteger[] yEven, BigInteger[] yOdd) = EvenOddUnfolding.Split(y);
            bool sourceOrder = EvenOddUnfolding.LessOrEqual(x, y);
            bool productOrder = EvenOddUnfolding.LessOrEqual(splitEven, yEven)
                && EvenOddUnfolding.LessOrEqual(splitOdd, yOdd);
            Assert.Equal(sourceOrder, productOrder);

            BigInteger[] linearCombination = LinearCombination(alpha, x, beta, y);
            (BigInteger[] combinationEven, BigInteger[] combinationOdd) =
                EvenOddUnfolding.Split(linearCombination);
            Assert.Equal(LinearCombination(alpha, splitEven, beta, yEven), combinationEven);
            Assert.Equal(LinearCombination(alpha, splitOdd, beta, yOdd), combinationOdd);
        }
    }

    [Fact]
    public void EmptySequence_SatisfiesBothInverseAndNormIdentities()
    {
        (BigInteger[] even, BigInteger[] odd) = EvenOddUnfolding.Split<BigInteger>([]);

        Assert.Empty(even);
        Assert.Empty(odd);
        Assert.Empty(EvenOddUnfolding.Interleave(even, odd));
        Assert.Equal(BigInteger.Zero, EvenOddUnfolding.SquaredNorm<BigInteger>([]));
    }

    [Fact]
    public void LengthTwo_IsTheSmallestNontrivialTruncation()
    {
        (BigInteger[] even, BigInteger[] odd) = EvenOddUnfolding.Split<BigInteger>([3, -5]);

        Assert.Equal([new BigInteger(3)], even);
        Assert.Equal([new BigInteger(-5)], odd);
        Assert.Equal([new BigInteger(3), new BigInteger(-5)], EvenOddUnfolding.Interleave(even, odd));
    }

    [Fact]
    public void AllZeros_PreserveExactZeroNormAndOrder()
    {
        var zeros = new BigInteger[8];
        (BigInteger[] even, BigInteger[] odd) = EvenOddUnfolding.Split(zeros);

        Assert.Equal(BigInteger.Zero, EvenOddUnfolding.SquaredNorm(zeros));
        Assert.All(even, value => Assert.Equal(BigInteger.Zero, value));
        Assert.All(odd, value => Assert.Equal(BigInteger.Zero, value));
        Assert.True(EvenOddUnfolding.LessOrEqual(zeros, zeros));
    }

    [Fact]
    public void NegativeAndMixedSigns_AreMovedWithoutModification()
    {
        BigInteger[] vector = [-7, 11, -13, -17, 19, -23];
        (BigInteger[] even, BigInteger[] odd) = EvenOddUnfolding.Split(vector);

        Assert.Equal([new BigInteger(-7), new BigInteger(-13), new BigInteger(19)], even);
        Assert.Equal([new BigInteger(11), new BigInteger(-17), new BigInteger(-23)], odd);
        Assert.Equal(vector, EvenOddUnfolding.Interleave(even, odd));
    }

    [Fact]
    public void MagnitudesBeyondLongMaxValue_RemainExact()
    {
        BigInteger large = (BigInteger.One << 96) + 12345;
        BigInteger[] vector = [large, -large, large + 1, -(large + 2)];
        (BigInteger[] even, BigInteger[] odd) = EvenOddUnfolding.Split(vector);

        Assert.Equal(vector, EvenOddUnfolding.Interleave(even, odd));
        Assert.Equal((4 * large * large) + (6 * large) + 5, EvenOddUnfolding.SquaredNorm(vector));
        Assert.Equal(
            EvenOddUnfolding.SquaredNorm(vector),
            EvenOddUnfolding.SquaredNorm(even) + EvenOddUnfolding.SquaredNorm(odd));
    }

    [Fact]
    public void OddLength_SplitThrowsBecauseEqualFactorsAreImpossible()
    {
        Assert.Throws<ArgumentException>(() => EvenOddUnfolding.Split<BigInteger>([1, 2, 3]));
    }

    [Fact]
    public void MismatchedLengths_InterleaveAndLessOrEqualThrow()
    {
        Assert.Throws<ArgumentException>(() => EvenOddUnfolding.Interleave<BigInteger>([1, 2], [3]));
        Assert.Throws<ArgumentException>(() => EvenOddUnfolding.LessOrEqual<BigInteger>([1, 2], [3]));
    }

    [Fact]
    public void IncomparablePair_RemainsIncomparableAfterSplit()
    {
        BigInteger[] left = [0, 1, 0, 1];
        BigInteger[] right = [1, 0, 1, 0];
        (BigInteger[] leftEven, BigInteger[] leftOdd) = EvenOddUnfolding.Split(left);
        (BigInteger[] rightEven, BigInteger[] rightOdd) = EvenOddUnfolding.Split(right);

        Assert.False(EvenOddUnfolding.LessOrEqual(left, right));
        Assert.False(EvenOddUnfolding.LessOrEqual(right, left));
        Assert.False(ProductLessOrEqual(leftEven, leftOdd, rightEven, rightOdd));
        Assert.False(ProductLessOrEqual(rightEven, rightOdd, leftEven, leftOdd));
    }

    private static bool ProductLessOrEqual(
        BigInteger[] leftEven,
        BigInteger[] leftOdd,
        BigInteger[] rightEven,
        BigInteger[] rightOdd)
    {
        return EvenOddUnfolding.LessOrEqual(leftEven, rightEven)
            && EvenOddUnfolding.LessOrEqual(leftOdd, rightOdd);
    }

    private static BigInteger[] RandomVector(Random random, int length)
    {
        return [.. Enumerable.Range(0, length).Select(_ => new BigInteger(random.NextInt64(-1_000_000_000, 1_000_000_001)))];
    }

    private static BigInteger[] RandomNonnegativeVector(Random random, int length)
    {
        return [.. Enumerable.Range(0, length).Select(_ => new BigInteger(random.NextInt64(0, 1_000_001)))];
    }

    private static BigInteger[] Add(BigInteger[] left, BigInteger[] right)
    {
        return [.. left.Zip(right, (a, b) => a + b)];
    }

    private static BigInteger[] LinearCombination(
        BigInteger alpha,
        BigInteger[] x,
        BigInteger beta,
        BigInteger[] y)
    {
        return [.. x.Zip(y, (left, right) => (alpha * left) + (beta * right))];
    }
}

/// <summary>
/// Property checks for the finite RCDS-005 unfolding using non-integer <see cref="double"/> inputs.
/// Finite-truncation checks only; not a proof of the infinite-dimensional result.
/// </summary>
/// <remarks>
/// Inputs are non-integer so that squaring and summation actually round. With integer inputs of
/// magnitude at most 10^6 and at most 64 coordinates, every square and partial sum is an integer
/// below 2^53, so the norm arithmetic would be exact and the tolerance would never be exercised.
/// </remarks>
public sealed class EvenOddUnfoldingDoubleTests
{
    private const int _randomSeed = 740005;
    private const int _randomIterations = 1_000;
    private const double _normRelativeTolerance = 1e-12;

    [Fact]
    public void Double_RandomCases_MoveValuesExactlyAndUseToleranceOnlyForNormArithmetic()
    {
        var random = new Random(_randomSeed);
        int inexactNormCases = 0;

        for (int iteration = 0; iteration < _randomIterations; iteration++)
        {
            int factorLength = random.Next(0, 33);
            double[] x = RandomVector(random, factorLength * 2);
            double[] y = RandomVector(random, factorLength * 2);
            double alpha = random.Next(-4, 5);
            double beta = random.Next(-4, 5);
            (double[] even, double[] odd) = EvenOddUnfolding.Split(x);

            Assert.Equal(x, EvenOddUnfolding.Interleave(even, odd));

            (double[] rightEven, double[] rightOdd) =
                EvenOddUnfolding.Split(EvenOddUnfolding.Interleave(even, odd));
            Assert.Equal(even, rightEven);
            Assert.Equal(odd, rightOdd);

            double[] orderedRight = [.. x.Select(value => value + random.Next(0, 1_000_001))];
            (double[] orderedEven, double[] orderedOdd) = EvenOddUnfolding.Split(orderedRight);
            Assert.True(EvenOddUnfolding.LessOrEqual(x, orderedRight));
            Assert.True(EvenOddUnfolding.LessOrEqual(even, orderedEven));
            Assert.True(EvenOddUnfolding.LessOrEqual(odd, orderedOdd));

            (double[] yEven, double[] yOdd) = EvenOddUnfolding.Split(y);
            Assert.Equal(
                EvenOddUnfolding.LessOrEqual(x, y),
                EvenOddUnfolding.LessOrEqual(even, yEven)
                    && EvenOddUnfolding.LessOrEqual(odd, yOdd));

            double[] combination = LinearCombination(alpha, x, beta, y);
            (double[] combinationEven, double[] combinationOdd) = EvenOddUnfolding.Split(combination);
            Assert.Equal(LinearCombination(alpha, even, beta, yEven), combinationEven);
            Assert.Equal(LinearCombination(alpha, odd, beta, yOdd), combinationOdd);

            double sourceNorm = EvenOddUnfolding.SquaredNorm(x);
            double splitNorm = EvenOddUnfolding.SquaredNorm(even) + EvenOddUnfolding.SquaredNorm(odd);
            if (sourceNorm != splitNorm)
            {
                inexactNormCases++;
            }

            double scale = Math.Max(1d, Math.Abs(sourceNorm));
            Assert.True(
                Math.Abs(sourceNorm - splitNorm) <= _normRelativeTolerance * scale,
                $"Squared norms differ by {Math.Abs(sourceNorm - splitNorm):R} at iteration {iteration}.");
        }

        // The contrast is only meaningful if rounding actually occurred in some generated case.
        Assert.True(inexactNormCases > 0, "No generated case exercised the norm tolerance.");
    }

    private static double[] RandomVector(Random random, int length)
    {
        return [.. Enumerable.Range(0, length).Select(_ => (random.NextDouble() * 2_000_000d) - 1_000_000d)];
    }

    private static double[] LinearCombination(double alpha, double[] x, double beta, double[] y)
    {
        return [.. x.Zip(y, (left, right) => (alpha * left) + (beta * right))];
    }
}
