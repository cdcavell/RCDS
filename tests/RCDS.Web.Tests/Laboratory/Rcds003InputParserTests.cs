using RCDS.Core.Rcds003;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Input validation for the issue #105 RCDS-003 explorer: carrier sizes, function tables, pair lists and natural
/// numbers are parsed strictly and typed before any calculation. Nothing is coerced.
/// </summary>
public sealed class Rcds003InputParserTests
{
    [Theory]
    [InlineData("0", 0)]
    [InlineData(" 4 ", 4)]
    [InlineData("+2", 2)]
    public void TryParseSize_AcceptsTheSupportedRange(string text, int expected)
    {
        Assert.True(Rcds003InputParser.TryParseSize(text, "|X|", out int size, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, size);
    }

    [Theory]
    [InlineData("5", "from 0 to 4; 5 was entered")]
    [InlineData("-1", "from 0 to 4; -1 was entered")]
    [InlineData("99999999999999999999", "99999999999999999999 was entered")]
    [InlineData("1.0", "not an integer")]
    [InlineData("", "empty")]
    public void TryParseSize_RejectsUnsupportedValues(string text, string expected)
    {
        Assert.False(Rcds003InputParser.TryParseSize(text, "|X|", out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseFunction_ReadsValuesInInputOrder()
    {
        Assert.True(Rcds003InputParser.TryParseFunction(" 2, 0 ,1", "f", 3, 3, out FiniteFunction? function, out string? error));
        Assert.Null(error);
        Assert.Equal(new FiniteFunction(3, 3, [2, 0, 1]), function);
    }

    [Fact]
    public void TryParseFunction_BlankIsTheEmptyFunction_OnlyForAnEmptySource()
    {
        Assert.True(Rcds003InputParser.TryParseFunction("  ", "f", 0, 2, out FiniteFunction? empty, out _));
        Assert.Equal(new FiniteFunction(0, 2, []), empty);

        Assert.False(Rcds003InputParser.TryParseFunction("", "f", 1, 2, out _, out string? error));
        Assert.Contains("needs exactly 1", error, StringComparison.Ordinal);

        Assert.False(Rcds003InputParser.TryParseFunction("0", "f", 0, 2, out _, out error));
        Assert.Contains("Leave the field blank", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("0,3", "value at input 1: 3 is not an element of the set {0, …, 2}")]
    [InlineData("0,-1", "-1 is not an element")]
    [InlineData("0,,1", "needs exactly 2")]
    [InlineData("0,x", "not an integer")]
    public void TryParseFunction_RejectsMistypedTables(string text, string expected)
    {
        Assert.False(Rcds003InputParser.TryParseFunction(text, "f", 2, 3, out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseFunction_RejectsAnyValueIntoTheEmptySet()
    {
        Assert.False(Rcds003InputParser.TryParseFunction("0", "f", 1, 0, out _, out string? error));
        Assert.Contains("the target is the empty set", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("(0, 1), (1, 1)")]
    [InlineData("  (0, 1) ; (1, 1)  ")]
    [InlineData("(0,1);(1,1)")]
    [InlineData(" (0,1) (1,1) ")]
    public void TryParsePairFunction_AcceptsSeparators(string text)
    {
        Assert.True(Rcds003InputParser.TryParsePairFunction(text, "b", 2, 2, out FiniteFunction? function, out string? error));
        Assert.Null(error);
        // (0, 1) is pair 1 and (1, 1) is pair 3 of P({0, 1}).
        Assert.Equal(new FiniteFunction(2, 4, [1, 3]), function);
    }

    [Theory]
    [InlineData("(0, 1)", "needs exactly 2 pair(s)")]
    [InlineData("(0, 1), (1, 1), (0, 0)", "needs exactly 2 pair(s)")]
    [InlineData("0, 1, 1, 1", "expected \"(\"")]
    [InlineData("(0, 1), (1, 1", "is not closed")]
    [InlineData("(0, (1, 1))", "is not closed")]
    [InlineData("(0), (1, 1)", "exactly two components")]
    [InlineData("(0, 2), (1, 1)", "2 is not an element")]
    [InlineData("(0, 1), (1, a)", "not an integer")]
    [InlineData(",(0,1),(1,1)", "expected \"(\"")]
    [InlineData(";(0,1),(1,1)", "expected \"(\"")]
    [InlineData("(0,1),,(1,1)", "expected \"(\"")]
    [InlineData("(0,1);;(1,1)", "expected \"(\"")]
    [InlineData("(0,1),(1,1),", "expected \"(\" after the separator")]
    [InlineData("(0,1);(1,1);  ", "expected \"(\" after the separator")]
    [InlineData("(0,1)(1,1)", "expected a separator")]
    public void TryParsePairFunction_RejectsMalformedPairs(string text, string expected)
    {
        Assert.False(Rcds003InputParser.TryParsePairFunction(text, "b", 2, 2, out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(",")]
    [InlineData(";")]
    [InlineData(" , ; ")]
    public void TryParsePairFunction_RejectsSeparatorOnlyInputForEmptySource(string text)
    {
        Assert.False(Rcds003InputParser.TryParsePairFunction(text, "b", 0, 0, out _, out string? error));
        Assert.Contains("expected \"(\"", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParsePairFunction_BlankIsTheEmptyList()
    {
        Assert.True(Rcds003InputParser.TryParsePairFunction("", "b", 0, 0, out FiniteFunction? function, out _));
        Assert.Equal(new FiniteFunction(0, 0, []), function);
        Assert.False(Rcds003InputParser.TryParsePairFunction("(0, 0)", "b", 0, 0, out _, out string? error));
        Assert.Contains("no pairs are needed", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("1000000000000", 1_000_000_000_000)]
    public void TryParseBoundedNatural_AcceptsTheRange(string text, long expected)
    {
        Assert.True(Rcds003InputParser.TryParseBoundedNatural(text, "N", Rcds003Limits.MaxPairingNumber, out long value, out _));
        Assert.Equal(expected, value);
    }

    [Theory]
    [InlineData("1000000000001")]
    [InlineData("-1")]
    [InlineData("9223372036854775808")]
    public void TryParseBoundedNatural_RejectsOutOfRangeValues(string text)
    {
        Assert.False(Rcds003InputParser.TryParseBoundedNatural(text, "N", Rcds003Limits.MaxPairingNumber, out _, out string? error));
        Assert.Contains("N must be a whole number from 0 to 1,000,000,000,000; " + text + " was entered", error, StringComparison.Ordinal);
    }
}
