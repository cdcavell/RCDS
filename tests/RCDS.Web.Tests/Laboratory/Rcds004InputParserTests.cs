using RCDS.Core.Rcds004;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Input validation for the issue #186 RCDS-004 explorer: event sets and claimed orders are parsed strictly before any
/// calculation. Nothing is rounded, reordered or coerced.
/// </summary>
public sealed class Rcds004InputParserTests
{
    [Fact]
    public void TryParseEvents_ReadsExactRationalsInEntryOrder()
    {
        Assert.True(Rcds004InputParser.TryParseEvents(" 0, 0; 1,-1/2\n1, +1/2 ;2,0 ", "Events F", out MinkowskiEvent[]? events, out string? error));
        Assert.Null(error);
        Assert.Equal(
            [
                new MinkowskiEvent(0, 0),
                new MinkowskiEvent(1, new ExactRational(-1, 2)),
                new MinkowskiEvent(1, new ExactRational(1, 2)),
                new MinkowskiEvent(2, 0),
            ],
            events!);
    }

    [Fact]
    public void TryParseEvents_AcceptsWindowsLineEndingsAndTheBoundaryValues()
    {
        Assert.True(Rcds004InputParser.TryParseEvents("-10000/1000, 10000\r\n1, 1001/1000", "Events F", out MinkowskiEvent[]? events, out _));
        Assert.Equal(ExactRational.FromInteger(-10), events![0].T);
        Assert.Equal(new ExactRational(1001, 1000), events[1].X);
    }

    [Theory]
    [InlineData("", "must contain at least one event")]
    [InlineData("   ", "must contain at least one event")]
    [InlineData("0, 0;", "event 1 must be two coordinates")]
    [InlineData("0, 0;; 1, 0", "event 1 must be two coordinates")]
    [InlineData("0 0", "event 0 must be two coordinates")]
    [InlineData("0, 0, 0", "event 0 must be two coordinates")]
    [InlineData("0.5, 0", "event 0, t must be an integer p or a fraction p/q")]
    [InlineData("1/0, 0", "the denominator in \"1/0\" is 0")]
    [InlineData("1/-2, 0", "event 0, t must be an integer p or a fraction p/q")]
    [InlineData("10001, 0", "event 0, t must be an integer p or a fraction p/q")]
    [InlineData("0, 1/1001", "event 0, x must be an integer p or a fraction p/q")]
    [InlineData("0, 1/2/3", "event 0, x must be an integer p or a fraction p/q")]
    [InlineData("0, --1", "event 0, x must be an integer p or a fraction p/q")]
    [InlineData("0, 0; 1, 0; 2/2, 0", "events 1 and 2 are both (1, 0)")]
    [InlineData("0,0;1,0;2,0;3,0;4,0;5,0;6,0;7,0;8,0", "has 9 events; at most 8 are accepted")]
    public void TryParseEvents_RejectsMalformedRepeatedAndOverLimitInput(string text, string expected)
    {
        Assert.False(Rcds004InputParser.TryParseEvents(text, "Events F", out MinkowskiEvent[]? events, out string? error));
        Assert.Null(events);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseRelation_ReadsRowsSeparatedBySpacesCommasOrSemicolons()
    {
        Assert.True(Rcds004InputParser.TryParseRelation("1111, 0101; 0011  0001", "Claimed order", 4, out FiniteRelation? relation, out string? error));
        Assert.Null(error);
        Assert.Equal(FiniteRelation.FromRows("1111", "0101", "0011", "0001"), relation);
    }

    [Theory]
    [InlineData("11 01", 3, "must be 3 rows of 3 digits 0 or 1")]
    [InlineData("111 011 01", 3, "row 2 is \"01\"")]
    [InlineData("111 021 001", 3, "row 1 is \"021\"")]
    [InlineData("", 2, "0 rows were entered")]
    public void TryParseRelation_RejectsWrongShapesAndDigits(string text, int size, string expected)
    {
        Assert.False(Rcds004InputParser.TryParseRelation(text, "Claimed order", size, out FiniteRelation? relation, out string? error));
        Assert.Null(relation);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }
}
