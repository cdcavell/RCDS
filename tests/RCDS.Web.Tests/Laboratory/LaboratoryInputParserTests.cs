using Microsoft.Extensions.Primitives;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>Input validation for the issue #93 laboratory: strict parsing, bounds and actionable errors.</summary>
public sealed class LaboratoryInputParserTests
{
    [Theory]
    [InlineData("3,4,0,12", new long[] { 3, 4, 0, 12 })]
    [InlineData(" (3, 4, 0, 12) ", new long[] { 3, 4, 0, 12 })]
    [InlineData("-7, +11", new long[] { -7, 11 })]
    [InlineData("-1000,1000,-1000,1000,-1000,1000,-1000,1000", new long[] { -1000, 1000, -1000, 1000, -1000, 1000, -1000, 1000 })]
    [InlineData("", new long[0])]
    [InlineData("   ", new long[0])]
    [InlineData("()", new long[0])]
    public void TryParseVector_AcceptsWellFormedInput(string text, long[] expected)
    {
        Assert.True(LaboratoryInputParser.TryParseVector(text, "x", out long[] vector, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, vector);
    }

    [Theory]
    [InlineData("1,2,3", "odd length 3")]
    [InlineData("1", "odd length 1")]
    [InlineData("1,2,3,4,5,6,7,8,9,10", "at most 8")]
    [InlineData("1,1001", "outside the supported range")]
    [InlineData("-1001,0", "outside the supported range")]
    [InlineData("99999999999999999999,0", "outside the supported range")]
    [InlineData("1.5,2", "not an integer")]
    [InlineData("1e3,2", "not an integer")]
    [InlineData("abc,2", "not an integer")]
    [InlineData("0x10,2", "not an integer")]
    [InlineData("١,2", "not an integer")]
    [InlineData("1,,2,3", "empty")]
    [InlineData("1,2,3,", "empty")]
    [InlineData("((1,2))", "parentheses")]
    [InlineData("(1,2", "parentheses")]
    [InlineData("--1,2", "not an integer")]
    public void TryParseVector_RejectsWithActionableMessage(string text, string expectedFragment)
    {
        Assert.False(LaboratoryInputParser.TryParseVector(text, "x", out long[] vector, out string? error));
        Assert.Empty(vector);
        Assert.NotNull(error);
        Assert.Contains(expectedFragment, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseVector_OddLength_ExplainsTheD8Convention()
    {
        Assert.False(LaboratoryInputParser.TryParseVector("1,2,3", "x", out _, out string? error));
        Assert.Contains("even length", error, StringComparison.Ordinal);
        Assert.Contains("D8 also defines an odd-length truncation", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseVector_ReportsTheOffendingEntryAndIndex()
    {
        Assert.False(LaboratoryInputParser.TryParseVector("1,2,x,4", "y", out _, out string? error));
        Assert.StartsWith("y, entry 3 (index 2):", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("-100", -100)]
    [InlineData(" 100 ", 100)]
    public void TryParseScalar_AcceptsBoundedIntegers(string text, long expected)
    {
        Assert.True(LaboratoryInputParser.TryParseScalar(text, "a", out long scalar, out _));
        Assert.Equal(expected, scalar);
    }

    [Theory]
    [InlineData("101")]
    [InlineData("-101")]
    [InlineData("2.5")]
    [InlineData("")]
    [InlineData("1,2")]
    public void TryParseScalar_RejectsOutOfRangeOrMalformed(string text)
    {
        Assert.False(LaboratoryInputParser.TryParseScalar(text, "a", out _, out string? error));
        Assert.StartsWith("a:", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("0", 4, 0)]
    [InlineData("4", 4, 4)]
    [InlineData("0", 0, 0)]
    public void TryParsePrefixLength_AcceptsZeroThroughLength(string text, int length, int expected)
    {
        Assert.True(LaboratoryInputParser.TryParsePrefixLength(text, "n", length, out int prefix, out _));
        Assert.Equal(expected, prefix);
    }

    [Theory]
    [InlineData("5", 4)]
    [InlineData("-1", 4)]
    [InlineData("1", 0)]
    [InlineData("two", 4)]
    public void TryParsePrefixLength_RejectsOutsideZeroThroughLength(string text, int length)
    {
        Assert.False(LaboratoryInputParser.TryParsePrefixLength(text, "n", length, out _, out string? error));
        Assert.NotNull(error);
    }

    [Theory]
    [InlineData(" -16 ", -16)]
    [InlineData("+16", 16)]
    [InlineData("000000001", 1)]
    public void TryParseInteger_AcceptsSignedClockBoundsAndNineDigits(string text, long expected)
    {
        Assert.True(LaboratoryInputParser.TryParseInteger(text, Rcds007Limits.MaxQuarterTurnIndex, out long value, out string? reason));
        Assert.Equal(expected, value);
        Assert.Null(reason);
    }

    [Fact]
    public void TryParseInteger_RejectsTenDigitsEvenWhenTheValueWouldFit()
    {
        Assert.False(LaboratoryInputParser.TryParseInteger("0000000001", Rcds007Limits.MaxQuarterTurnIndex, out _, out string? reason));
        Assert.Contains("outside the supported range", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_EmptyValueIsPresentAndFailsIntegerParsing()
    {
        Assert.True(LaboratoryInputParser.TryReadSingle(new StringValues(""), "reading", out string? value, out string? error));
        Assert.NotNull(value);
        Assert.Empty(value);
        Assert.Null(error);
        Assert.False(LaboratoryInputParser.TryParseInteger(value, Rcds007Limits.MaxQuarterTurnIndex, out _, out string? reason));
        Assert.Contains("entry is empty", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_RejectsRepeatedKeys()
    {
        Assert.False(LaboratoryInputParser.TryReadSingle(new StringValues(["1,2", "3,4"]), "x", out _, out string? error));
        Assert.Contains("more than once", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_RejectsOverlongValuesBeforeParsing()
    {
        string overlong = new('1', LaboratoryLimits.MaxFieldCharacters + 1);

        Assert.False(LaboratoryInputParser.TryReadSingle(new StringValues(overlong), "x", out string? value, out string? error));
        Assert.Null(value);
        Assert.Contains("longer than", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_AbsentKey_IsNotAnError()
    {
        Assert.True(LaboratoryInputParser.TryReadSingle(StringValues.Empty, "x", out string? value, out string? error));
        Assert.Null(value);
        Assert.Null(error);
    }
}
