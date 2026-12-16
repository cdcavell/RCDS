using System.Numerics;
using RCDS.Core.Rcds003;

namespace RCDS.Core.Tests.Rcds003;

/// <summary>
/// Finite checks for RCDS-003 P4 and validation case 1: a finite set of size n admits a bijection to P(X) exactly when
/// n is 0 or 1. The census enumerates every function for n at most 4 and so does not rely on lemmas F1 and F2; it
/// does not prove P4 for larger n.
/// </summary>
public sealed class FixedPointTests
{
    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 1, 1)]
    [InlineData(2, 16, 0)]
    [InlineData(3, 729, 0)]
    [InlineData(4, 65_536, 0)]
    public void P4_Census_FindsBijectionsOnlyForSizesZeroAndOne(int size, int functions, int bijections)
    {
        FixedPointCensus census = FiniteFixedPoints.Census(size);

        Assert.Equal(new BigInteger(functions), census.FunctionCount);
        Assert.Equal(new BigInteger(bijections), census.BijectionCount);
        Assert.Equal(bijections > 0, census.HasFixedPoint);
        Assert.Equal(bijections > 0, census.FirstBijection is not null);
    }

    [Fact]
    public void P4_SingletonBijection_IsTheDiagonal()
    {
        FiniteFunction? delta = FiniteFixedPoints.Census(1).FirstBijection;

        Assert.Equal(new FiniteFunction(1, 1, [0]), delta);
    }

    [Fact]
    public void ValidationCase1_TwoElementCandidate_MissesTwoPairs()
    {
        // delta(x) = (x, y), delta(y) = (y, x): values are pairs 1 and 2; (0,0) and (1,1) are missed.
        CandidateCheck check = FiniteFixedPoints.CheckCandidate(new FiniteFunction(2, 4, [1, 2]));

        Assert.True(check.IsInjective);
        Assert.False(check.IsSurjective);
        Assert.Equal([new OrderedPair(0, 0), new OrderedPair(1, 1)], check.MissedPairs);
    }

    [Fact]
    public void CheckCandidate_ReportsCollisionsWithTheirInputs()
    {
        CandidateCheck check = FiniteFixedPoints.CheckCandidate(new FiniteFunction(3, 9, [4, 4, 0]));

        Assert.False(check.IsInjective);
        KeyValuePair<OrderedPair, IReadOnlyList<int>> collision = Assert.Single(check.CollidingPairs);
        Assert.Equal(new OrderedPair(1, 1), collision.Key);
        Assert.Equal([0, 1], collision.Value);
        Assert.Equal(7, check.MissedPairs.Count);
    }

    [Fact]
    public void CheckCandidate_AcceptsTheEmptyBijection()
    {
        CandidateCheck check = FiniteFixedPoints.CheckCandidate(FiniteFunction.Identity(0));

        Assert.True(check.IsBijection);
    }

    [Fact]
    public void CheckCandidate_RejectsUntypedCandidates_AndCensusRefusesOversizedSets()
    {
        Assert.Throws<ArgumentException>(() => FiniteFixedPoints.CheckCandidate(new FiniteFunction(2, 2, [0, 1])));
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteFixedPoints.Census(5));
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteFixedPoints.Census(-1));
    }
}
