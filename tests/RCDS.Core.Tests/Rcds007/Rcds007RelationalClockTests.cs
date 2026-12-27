using System.Globalization;
using RCDS.Core.Rcds007;

namespace RCDS.Core.Tests.Rcds007;

/// <summary>Exact finite checks tied to RCDS-007 obligations O1, O2, O4 and O5.</summary>
public sealed class Rcds007RelationalClockTests
{
    [Fact]
    public void O1O2_TargetReading_HasNonzeroDenominatorAndRecordedExpectation()
    {
        Rcds007ClockResult result = Rcds007RelationalClock.Evaluate(1, 0, 5, 1);

        Assert.Equal(new Rcds007Fraction(1, 2), result.ConditioningProbability);
        Assert.Equal(new Rcds007Fraction(1, 2), result.ConditionalExpectation);
        Assert.Equal(0, result.RestJxCoefficient);
        Assert.Equal(-1, result.RestJyCoefficient);
    }

    [Theory]
    [InlineData(1, 5, 1, 1, true, false, false, true)]
    [InlineData(1, 3, 0, 1, false, true, false, false)]
    [InlineData(1, 2, 1, 2, false, false, false, false)]
    [InlineData(1, 9, 1, 1, true, false, true, false)]
    public void O4_OverlapAndSpinorRecurrence_AreExact(
        int reading,
        int comparison,
        int overlapNumerator,
        int overlapDenominator,
        bool sameProjector,
        bool orthogonal,
        bool sameVector,
        bool oppositeVector)
    {
        Rcds007ClockResult result = Rcds007RelationalClock.Evaluate(reading, 0, comparison, 1);

        Assert.Equal(new Rcds007Fraction(overlapNumerator, overlapDenominator), result.ClockOverlapSquared);
        Assert.Equal(sameProjector, result.SameProjector);
        Assert.Equal(orthogonal, result.OrthogonalProjectors);
        Assert.Equal(sameVector, result.SameClockVector);
        Assert.Equal(oppositeVector, result.OppositeClockVector);
    }

    [Fact]
    public void O5_ZeroShiftAndClockSwap_ChangeTheSelectedExpectationExactly()
    {
        Assert.Equal(new Rcds007Fraction(0, 1), Rcds007RelationalClock.Evaluate(1, 1, 5, 1).ConditionalExpectation);
        Assert.Equal(new Rcds007Fraction(-1, 2), Rcds007RelationalClock.Evaluate(1, 0, 5, 2).ConditionalExpectation);
    }

    [Fact]
    public void InvalidClock_IsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Rcds007RelationalClock.Evaluate(1, 0, 5, 3));
    }

    [Fact]
    public void NegativeFraction_UsesTheInvariantSignInEveryCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NegativeSign = "\u2212";
        try
        {
            CultureInfo.CurrentCulture = culture;
            Assert.Equal("-1/2", new Rcds007Fraction(-1, 2).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
