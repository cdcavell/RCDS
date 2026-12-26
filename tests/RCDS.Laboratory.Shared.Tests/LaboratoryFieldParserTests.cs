using System.Globalization;

namespace RCDS.Laboratory.Shared.Tests;

/// <summary>Single-value and integer checks shared by every laboratory host (moved from the MVC tests in issue #384).</summary>
public sealed class LaboratoryFieldParserTests
{
    [Theory]
    [InlineData(" -16 ", -16)]
    [InlineData("+16", 16)]
    [InlineData("000000001", 1)]
    public void TryParseInteger_AcceptsSignedClockBoundsAndNineDigits(string text, long expected)
    {
        Assert.True(LaboratoryFieldParser.TryParseInteger(text, 16, out long value, out string? reason));
        Assert.Equal(expected, value);
        Assert.Null(reason);
    }

    [Fact]
    public void TryParseInteger_RejectsTenDigitsEvenWhenTheValueWouldFit()
    {
        Assert.False(LaboratoryFieldParser.TryParseInteger("0000000001", 16, out _, out string? reason));
        Assert.Contains("outside the supported range", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_EmptyValueIsPresentAndFailsIntegerParsing()
    {
        Assert.True(LaboratoryFieldParser.TryReadSingle([""], "reading", out string? value, out string? error));
        Assert.NotNull(value);
        Assert.Empty(value);
        Assert.Null(error);
        Assert.False(LaboratoryFieldParser.TryParseInteger(value, 16, out _, out string? reason));
        Assert.Contains("entry is empty", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_RejectsRepeatedKeys()
    {
        Assert.False(LaboratoryFieldParser.TryReadSingle(["1,2", "3,4"], "x", out _, out string? error));
        Assert.Contains("more than once", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_RejectsOverlongValuesBeforeParsing()
    {
        string overlong = new('1', LaboratoryFieldLimits.MaxCharacters + 1);

        Assert.False(LaboratoryFieldParser.TryReadSingle([overlong], "x", out string? value, out string? error));
        Assert.Null(value);
        Assert.Contains("longer than", error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryReadSingle_AbsentKey_IsNotAnError()
    {
        Assert.True(LaboratoryFieldParser.TryReadSingle([], "x", out string? value, out string? error));
        Assert.Null(value);
        Assert.Null(error);
    }

    [Theory]
    [InlineData("17")]
    [InlineData("-17")]
    [InlineData("999999999")]
    public void TryParseInteger_RejectsValuesPastTheBound(string text)
    {
        Assert.False(LaboratoryFieldParser.TryParseInteger(text, 16, out long value, out string? reason));
        Assert.Equal(0, value);
        Assert.Equal($"{text} is outside the supported range -16 to 16.", reason);
    }

    [Theory]
    [InlineData("1.0")]
    [InlineData("1,000")]
    [InlineData("1e1")]
    [InlineData("+-1")]
    [InlineData("-")]
    [InlineData("\u22121")]
    [InlineData("\u0661")]
    public void TryParseInteger_RejectsOtherSyntax(string text)
    {
        Assert.False(LaboratoryFieldParser.TryParseInteger(text, 16, out _, out string? reason));
        Assert.StartsWith($"\"{text}\" is not an integer.", reason, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseInteger_IgnoresTheCurrentCulture()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.NumberFormat.NegativeSign = "~";
        culture.NumberFormat.PositiveSign = "#";
        try
        {
            CultureInfo.CurrentCulture = culture;

            Assert.True(LaboratoryFieldParser.TryParseInteger("-16", 16, out long value, out _));
            Assert.Equal(-16, value);
            Assert.False(LaboratoryFieldParser.TryParseInteger("~16", 16, out _, out _));
            Assert.False(LaboratoryFieldParser.TryParseInteger("-17", 16, out _, out string? reason));
            Assert.Equal("-17 is outside the supported range -16 to 16.", reason);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void TryReadSingle_AcceptsExactlyTheCharacterBound()
    {
        string longest = new('1', LaboratoryFieldLimits.MaxCharacters);

        Assert.True(LaboratoryFieldParser.TryReadSingle([longest], "x", out string? value, out _));
        Assert.Equal(longest, value);
    }
}
