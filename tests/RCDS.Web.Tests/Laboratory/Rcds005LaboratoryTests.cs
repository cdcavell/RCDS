using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Presentation-boundary checks for the issue #93 RCDS-005 demonstrations: known outputs computed through RCDS.Core.
/// Finite examples only; they prove nothing about the infinite-dimensional statements.
/// </summary>
public sealed class Rcds005LaboratoryTests
{
    [Fact]
    public void Unfold_KnownExample_SplitsAndRecomposesExactly()
    {
        UnfoldResult result = Rcds005Laboratory.Unfold([3, 4, 0, 12]);

        Assert.Equal([3L, 0], result.Even);
        Assert.Equal([4L, 12], result.Odd);
        Assert.Equal([3L, 4, 0, 12], result.Recomposed);
        Assert.All(result.ComponentMatches, Assert.True);
        Assert.True(result.DomainRoundTripHolds);
        Assert.True(result.ProductRoundTripHolds);
    }

    [Fact]
    public void Unfold_NegativeValues_AreMovedUnchanged()
    {
        UnfoldResult result = Rcds005Laboratory.Unfold([-7, 11, -13, -17, 19, -23]);

        Assert.Equal([-7L, -13, 19], result.Even);
        Assert.Equal([11L, -17, -23], result.Odd);
        Assert.True(result.DomainRoundTripHolds);
    }

    [Fact]
    public void Unfold_EmptyVector_GivesEmptyFactors()
    {
        UnfoldResult result = Rcds005Laboratory.Unfold([]);

        Assert.Empty(result.Even);
        Assert.Empty(result.Odd);
        Assert.Empty(result.Recomposed);
        Assert.True(result.DomainRoundTripHolds);
        Assert.True(result.ProductRoundTripHolds);
    }

    [Fact]
    public void Unfold_OddLength_IsRejectedByTheCoreContract()
    {
        Assert.Throws<ArgumentException>(() => Rcds005Laboratory.Unfold([1, 2, 3]));
    }

    [Fact]
    public void Norm_RecordExample_Is169Equals9Plus160()
    {
        NormResult result = Rcds005Laboratory.Norm([3, 4, 0, 12]);

        Assert.Equal([9L, 16, 0, 144], result.Squares);
        Assert.Equal(169, result.SquaredNorm);
        Assert.Equal(9, result.EvenSquaredNorm);
        Assert.Equal(160, result.OddSquaredNorm);
        Assert.True(result.IdentityHolds);
        Assert.Equal(13.0, result.RoundedNorm);
    }

    [Fact]
    public void Norm_ZeroAndEmpty_AreExactlyZero()
    {
        Assert.Equal(0, Rcds005Laboratory.Norm([0, 0, 0, 0]).SquaredNorm);
        NormResult empty = Rcds005Laboratory.Norm([]);
        Assert.Equal(0, empty.SquaredNorm);
        Assert.True(empty.IdentityHolds);
    }

    [Fact]
    public void Norm_LargestAcceptedMagnitudes_StayExact()
    {
        NormResult result = Rcds005Laboratory.Norm([-1000, 1000, -1000, 1000, -1000, 1000, -1000, 1000]);

        Assert.Equal(8_000_000, result.SquaredNorm);
        Assert.Equal(4_000_000, result.EvenSquaredNorm);
        Assert.True(result.IdentityHolds);
    }

    [Fact]
    public void Linearity_KnownExample_ShowsBothSides()
    {
        LinearityResult result = Rcds005Laboratory.Linearity(2, [1, 2, 3, 4], -3, [0, 1, -1, 2]);

        Assert.Equal([2L, 1, 9, 2], result.Combination);
        Assert.Equal([2L, 9], result.LeftEven);
        Assert.Equal([1L, 2], result.LeftOdd);
        Assert.Equal(result.LeftEven, result.RightEven);
        Assert.Equal(result.LeftOdd, result.RightOdd);
        Assert.True(result.IdentityHolds);
    }

    [Fact]
    public void Linearity_LargestAcceptedMagnitudes_DoNotOverflow()
    {
        long max = LaboratoryLimits.MaxComponentMagnitude;
        long scalar = LaboratoryLimits.MaxScalarMagnitude;
        long[] x = [max, -max, max, -max, max, -max, max, -max];
        long[] y = [max, max, max, max, max, max, max, max];

        LinearityResult result = Rcds005Laboratory.Linearity(scalar, x, scalar, y);

        Assert.Equal(200_000, result.Combination[0]);
        Assert.Equal(0, result.Combination[1]);
        Assert.True(result.IdentityHolds);
    }

    [Fact]
    public void Order_RecordedCounterexample_ReversesLexicographicOrder()
    {
        OrderResult result = Rcds005Laboratory.Order([0, 0, 1, 0], [0, 1, 0, 0]);

        Assert.Equal(OrderRelation.LeftBelow, result.LexicographicSource);
        Assert.Equal(OrderRelation.RightBelow, result.LexicographicProduct);
        Assert.False(result.LexicographicAgrees);
        Assert.Equal(OrderRelation.Incomparable, result.CoordinatewiseSource);
        Assert.Equal(OrderRelation.Incomparable, result.CoordinatewiseProduct);
        Assert.True(result.CoordinatewiseAgrees);
        Assert.Equal([0L, 1], result.XEven);
        Assert.Equal([0L, 0], result.YEven);
    }

    [Fact]
    public void Order_ComparablePair_AgreesUnderBothChoices()
    {
        OrderResult result = Rcds005Laboratory.Order([1, -2, 3, 0], [2, -1, 3, 5]);

        Assert.Equal(OrderRelation.LeftBelow, result.CoordinatewiseSource);
        Assert.Equal(OrderRelation.LeftBelow, result.CoordinatewiseProduct);
        Assert.Equal(OrderRelation.LeftBelow, result.LexicographicSource);
        Assert.True(result.LexicographicAgrees);
    }

    [Fact]
    public void Order_EqualVectors_AreEqualUnderEveryChoice()
    {
        OrderResult result = Rcds005Laboratory.Order([1, 2, 3, 4], [1, 2, 3, 4]);

        Assert.Equal(OrderRelation.Equal, result.CoordinatewiseSource);
        Assert.Equal(OrderRelation.Equal, result.CoordinatewiseProduct);
        Assert.Equal(OrderRelation.Equal, result.LexicographicSource);
        Assert.Equal(OrderRelation.Equal, result.LexicographicProduct);
    }

    [Fact]
    public void Order_EmptyVectors_AreEqual()
    {
        Assert.Equal(OrderRelation.Equal, Rcds005Laboratory.Order([], []).CoordinatewiseSource);
    }

    [Fact]
    public void Order_MismatchedLengths_Throw()
    {
        Assert.Throws<ArgumentException>(() => Rcds005Laboratory.Order([1, 2], [1, 2, 3, 4]));
    }

    [Fact]
    public void Observation_RecordedPrefixCollision_IsReported()
    {
        ObservationResult result = Rcds005Laboratory.Observation([1, 2, 3, 4], [1, 2, 9, 4], 2);

        Assert.Equal([1L, 2], result.ObservedX);
        Assert.Equal([1L, 2], result.ObservedY);
        Assert.True(result.ObservationsCoincide);
        Assert.False(result.VectorsEqual);
        Assert.True(result.IsCollision);
        Assert.Equal([2], result.DifferingIndices);
        Assert.Equal([2], result.OmittedDifferingIndices);
    }

    [Fact]
    public void Observation_FullPrefix_Distinguishes()
    {
        ObservationResult result = Rcds005Laboratory.Observation([1, 2, 3, 4], [1, 2, 9, 4], 4);

        Assert.False(result.ObservationsCoincide);
        Assert.False(result.IsCollision);
        Assert.Empty(result.OmittedDifferingIndices);
    }

    [Fact]
    public void Observation_EmptyPrefix_DistinguishesNothing()
    {
        ObservationResult result = Rcds005Laboratory.Observation([0, 0, 0, 0], [0, 0, 0, 1], 0);

        Assert.Empty(result.ObservedX);
        Assert.True(result.IsCollision);
        Assert.Equal([3], result.OmittedDifferingIndices);
    }

    [Fact]
    public void Observation_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentException>(() => Rcds005Laboratory.Observation([1, 2], [1, 2, 3, 4], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rcds005Laboratory.Observation([1, 2], [1, 2], 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rcds005Laboratory.Observation([1, 2], [1, 2], -1));
    }
}
