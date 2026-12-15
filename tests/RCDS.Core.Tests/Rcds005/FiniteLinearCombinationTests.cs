using System.Numerics;
using RCDS.Core.Unfolding;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Tests for <see cref="FiniteLinearCombination"/>, the operation used by the issue #93 laboratory to state the D8
/// finite linearity identity <c>u(a x + b y) = a u(x) + b u(y)</c>. Finite checks only; not a proof.
/// </summary>
public sealed class FiniteLinearCombinationTests
{
    private const int _randomSeed = 930005;
    private const int _randomIterations = 500;

    [Fact]
    public void Combine_KnownValues_AreExact()
    {
        long[] result = FiniteLinearCombination.Combine<long>(2, [1, 2, 3, 4], -3, [0, 1, -1, 2]);

        Assert.Equal([2L, 1, 9, 2], result);
    }

    [Fact]
    public void Combine_EmptyVectors_GiveEmptyVector()
    {
        Assert.Empty(FiniteLinearCombination.Combine<long>(5, [], -7, []));
    }

    [Fact]
    public void Combine_ZeroScalars_GiveZeroVector()
    {
        Assert.Equal([0L, 0], FiniteLinearCombination.Combine<long>(0, [5, 6], 0, [-7, 8]));
    }

    [Fact]
    public void Combine_UnequalLengths_Throws()
    {
        Assert.Throws<ArgumentException>(() => FiniteLinearCombination.Combine<long>(1, [1, 2], 1, [1, 2, 3, 4]));
    }

    [Fact]
    public void Combine_Overflow_ThrowsInsteadOfWrapping()
    {
        Assert.Throws<OverflowException>(() => FiniteLinearCombination.Combine<long>(2, [long.MaxValue], 0, [0]));
        Assert.Throws<OverflowException>(() => FiniteLinearCombination.Combine<long>(1, [long.MaxValue], 1, [1]));
    }

    [Fact]
    public void D8Linearity_FixedSeedBigIntegerCases_HoldExactlyForBothFactors()
    {
        var random = new Random(_randomSeed);

        for (int iteration = 0; iteration < _randomIterations; iteration++)
        {
            int length = 2 * random.Next(0, 17);
            BigInteger[] x = RandomVector(random, length);
            BigInteger[] y = RandomVector(random, length);
            BigInteger a = random.Next(-100, 101);
            BigInteger b = random.Next(-100, 101);

            (BigInteger[] leftEven, BigInteger[] leftOdd) =
                EvenOddUnfolding.Split<BigInteger>(FiniteLinearCombination.Combine<BigInteger>(a, x, b, y));
            (BigInteger[] xEven, BigInteger[] xOdd) = EvenOddUnfolding.Split<BigInteger>(x);
            (BigInteger[] yEven, BigInteger[] yOdd) = EvenOddUnfolding.Split<BigInteger>(y);

            Assert.Equal(FiniteLinearCombination.Combine<BigInteger>(a, xEven, b, yEven), leftEven);
            Assert.Equal(FiniteLinearCombination.Combine<BigInteger>(a, xOdd, b, yOdd), leftOdd);
        }
    }

    private static BigInteger[] RandomVector(Random random, int length)
    {
        var vector = new BigInteger[length];
        for (int index = 0; index < length; index++)
        {
            vector[index] = random.Next(-1_000_000, 1_000_001);
        }

        return vector;
    }
}
