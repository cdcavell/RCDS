using System.Numerics;
using RCDS.Core.Rcds003;

namespace RCDS.Core.Tests.Rcds003;

/// <summary>
/// Finite checks for RCDS-003 P5 and the recorded failed approach: the first values of the inverse Cantor pairing
/// <c>c</c>, both inverse identities on bounded ranges, the identity and constant-zero coalgebra morphisms
/// <c>(ℕ, c) → (ℕ, c)</c> on a bounded range, and the diagonal fixed points.
/// </summary>
/// <remarks>
/// Every check covers finitely many natural numbers. Bijectivity and the morphism equations for all of ℕ are argued in
/// the record, not established here.
/// </remarks>
public sealed class CantorPairingTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(2, 0, 1)]
    [InlineData(3, 2, 0)]
    [InlineData(4, 1, 1)]
    [InlineData(5, 0, 2)]
    public void P5_FirstValuesMatchTheRecord(int number, int first, int second)
    {
        CantorDecoding decoding = CantorPairing.Unpair(number);

        Assert.Equal(new BigInteger(first), decoding.First);
        Assert.Equal(new BigInteger(second), decoding.Second);
        Assert.Equal(new BigInteger(number), CantorPairing.Pair(first, second));
    }

    [Fact]
    public void P5_PairingFormula_MatchesIndependentValues()
    {
        // q(m, n) = (m + n)(m + n + 1)/2 + n, evaluated by hand.
        Assert.Equal(new BigInteger(12), CantorPairing.Pair(2, 2));
        Assert.Equal(new BigInteger(17), CantorPairing.Pair(3, 2));
        Assert.Equal(new BigInteger(14), CantorPairing.Pair(0, 4));
    }

    [Fact]
    public void P5_BothInverseIdentitiesHoldOnABoundedRange()
    {
        for (int number = 0; number <= 5_000; number++)
        {
            CantorDecoding decoding = CantorPairing.Unpair(number);
            Assert.Equal(new BigInteger(number), CantorPairing.Pair(decoding.First, decoding.Second));
            Assert.True(decoding.DiagonalStart <= number && number < decoding.NextDiagonalStart);
            Assert.True(decoding.Remainder <= decoding.Diagonal);
        }

        for (int m = 0; m <= 60; m++)
        {
            for (int n = 0; n <= 60; n++)
            {
                CantorDecoding decoding = CantorPairing.Unpair(CantorPairing.Pair(m, n));
                Assert.Equal(new BigInteger(m), decoding.First);
                Assert.Equal(new BigInteger(n), decoding.Second);
            }
        }
    }

    [Fact]
    public void P5_LargeInputsAreExact()
    {
        BigInteger m = BigInteger.Pow(10, 30) + 7;
        BigInteger n = BigInteger.Pow(10, 29) + 3;

        BigInteger number = CantorPairing.Pair(m, n);
        CantorDecoding decoding = CantorPairing.Unpair(number);

        Assert.Equal(m, decoding.First);
        Assert.Equal(n, decoding.Second);
        Assert.Equal(m + n, decoding.Diagonal);
    }

    [Fact]
    public void P5_IdentityAndConstantZero_SatisfyTheCoalgebraEquationOnABoundedRange()
    {
        IReadOnlyList<CantorMorphismRow> identity = CantorPairing.CheckEndomorphism(number => number, 200);
        IReadOnlyList<CantorMorphismRow> zero = CantorPairing.CheckEndomorphism(_ => BigInteger.Zero, 200);

        Assert.Equal(201, identity.Count);
        Assert.All(identity, row => Assert.True(row.Holds));
        Assert.All(zero, row => Assert.True(row.Holds));
        Assert.All(zero, row => Assert.Equal((BigInteger.Zero, BigInteger.Zero), row.Left));

        // The two morphisms differ at N = 1, so (N, c) is not terminal (the record's witness pair).
        Assert.NotEqual(identity[1].Image, zero[1].Image);
    }

    [Fact]
    public void CheckEndomorphism_DetectsANonMorphism()
    {
        // h(N) = N + 1: c(h(0)) = c(1) = (1, 0) but P(h)(c(0)) = (h(0), h(0)) = (1, 1).
        CantorMorphismRow row = CantorPairing.CheckEndomorphism(number => number + 1, 0).Single();

        Assert.Equal((BigInteger.One, BigInteger.Zero), row.Left);
        Assert.Equal((BigInteger.One, BigInteger.One), row.Right);
        Assert.False(row.Holds);
    }

    [Fact]
    public void FailedApproach_OnlyZeroSatisfiesTheDiagonalEquation()
    {
        Assert.Equal([BigInteger.Zero], CantorPairing.DiagonalFixedPoints(1_000));
    }

    [Fact]
    public void IntegerSquareRoot_IsExactAroundPerfectSquares()
    {
        for (int k = 0; k <= 2_000; k++)
        {
            BigInteger square = new BigInteger(k) * k;
            Assert.Equal(new BigInteger(k), CantorPairing.IntegerSquareRoot(square));
            if (k > 0)
            {
                Assert.Equal(new BigInteger(k - 1), CantorPairing.IntegerSquareRoot(square - 1));
            }
        }
    }

    [Fact]
    public void NegativeInputsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CantorPairing.Unpair(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CantorPairing.Pair(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CantorPairing.Pair(0, -1));
    }
}
