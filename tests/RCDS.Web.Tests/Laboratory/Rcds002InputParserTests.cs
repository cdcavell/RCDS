using RCDS.Core.Rcds002;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Input validation for the issue #140 RCDS-002 explorer: sector and arrow sequences, copy-tagged elements of G(X)1 and
/// rational points are parsed strictly before any calculation. Nothing is coerced.
/// </summary>
public sealed class Rcds002InputParserTests
{
    [Fact]
    public void TryParseSectors_ReadsAPrefixAndARepeatingGroup()
    {
        Assert.True(Rcds002InputParser.TryParseSectors("[0,1/2] [1/2,1], [1/2,1] 1/2 (id)", "Complex", out Rcds002Sequence<Sector>? sequence, out string? error));
        Assert.Null(error);
        Assert.Equal([Sector.Lower, Sector.Upper, Sector.Upper, Sector.PointHalf], sequence!.Prefix);
        Assert.Equal([Sector.Id], sequence.Cycle);
        Assert.Equal(Sector.Id, sequence.At(9));
    }

    [Fact]
    public void TryParseSectors_AcceptsAPurelyPeriodicSequenceAndSpacesInsideBrackets()
    {
        Assert.True(Rcds002InputParser.TryParseSectors("( [1/2, 1]  [0, 1/2] )", "Complex", out Rcds002Sequence<Sector>? sequence, out _));
        Assert.Empty(sequence!.Prefix);
        Assert.Equal([Sector.Upper, Sector.Lower, Sector.Upper], sequence.Take(3));
    }

    [Theory]
    [InlineData("1/2 id", "end the sequence with a nonempty repeating group")]
    [InlineData("1/2 ()", "close the repeating group with a nonempty parenthesis")]
    [InlineData("1/2 (id", "close the repeating group with a nonempty parenthesis")]
    [InlineData("(id) 1/2", "must come last")]
    [InlineData("((id))", "only one repeating group")]
    [InlineData("1/2 id)", "no matching opening parenthesis")]
    [InlineData("0.5 (id)", "\"0.5\" is not one of the sector names")]
    [InlineData("[0,1] (id)", "\"[0,1]\" is not one of the sector names")]
    [InlineData("", "end the sequence with a nonempty repeating group")]
    [InlineData("id id id id id id id id id id id id (id)", "at most 12 entries")]
    public void TryParseSectors_RejectsMalformedSequences(string text, string expected)
    {
        Assert.False(Rcds002InputParser.TryParseSectors(text, "Complex", out Rcds002Sequence<Sector>? sequence, out string? error));
        Assert.Null(sequence);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseArrows_ReadsNamesAndSymbols()
    {
        Assert.True(Rcds002InputParser.TryParseArrows("σ TAU id1 (id0)", "Arrows", out Rcds002Sequence<IntervalArrow>? sequence, out _));
        Assert.Equal([IntervalArrow.Sigma, IntervalArrow.Tau, IntervalArrow.Identity1], sequence!.Prefix);
        Assert.Equal([IntervalArrow.Identity0], sequence.Cycle);
    }

    [Fact]
    public void TryParseCopyElements_MapsCopiesThroughTheGluing()
    {
        GluedObject glued = GluingAndTensor.Glue(new IntervalDiagram(1, 3, [0], [2]));

        Assert.True(Rcds002InputParser.TryParseCopyElements("L0, r0, R2", "ξ1", 3, glued, out int[] values, out _));

        // R0 and L2 are the same glued element.
        Assert.Equal([glued.Left[0], glued.Left[2], glued.Right[2]], values);
    }

    [Theory]
    [InlineData("L0, L1", "needs exactly 3 comma-separated entries")]
    [InlineData("L0, X1, R2", "entry for x = 1")]
    [InlineData("L0, L3, R2", "entry for x = 1")]
    [InlineData("L0, L, R2", "entry for x = 1")]
    [InlineData("L0, L-1, R2", "entry for x = 1")]
    public void TryParseCopyElements_RejectsMalformedEntries(string text, string expected)
    {
        GluedObject glued = GluingAndTensor.Glue(new IntervalDiagram(1, 3, [0], [2]));

        Assert.False(Rcds002InputParser.TryParseCopyElements(text, "ξ1", 3, glued, out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("0", 0, 1)]
    [InlineData("1", 1, 1)]
    [InlineData(" 2/4 ", 1, 2)]
    [InlineData("7/16", 7, 16)]
    [InlineData("999/1000", 999, 1000)]
    public void TryParseUnitRational_AcceptsPointsOfTheUnitInterval(string text, int numerator, int denominator)
    {
        Assert.True(Rcds002InputParser.TryParseUnitRational(text, "t", out Fraction value, out string? error));
        Assert.Null(error);
        Assert.Equal(new Fraction(numerator, denominator), value);
    }

    [Theory]
    [InlineData("3/2", "greater than 1")]
    [InlineData("-1/2", "fraction p/q from 0 to 1")]
    [InlineData("1/0", "fraction p/q from 0 to 1")]
    [InlineData("1/1001", "fraction p/q from 0 to 1")]
    [InlineData("0.5", "fraction p/q from 0 to 1")]
    [InlineData("1/2/3", "fraction p/q from 0 to 1")]
    public void TryParseUnitRational_RejectsOtherInput(string text, string expected)
    {
        Assert.False(Rcds002InputParser.TryParseUnitRational(text, "t", out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }
}
