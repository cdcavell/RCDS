using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Input validation for the issue #121 RCDS-001 explorer: integer prefixes, alphabet sizes, census depths, letters and
/// word functions are parsed strictly before any calculation. Nothing is coerced.
/// </summary>
public sealed class Rcds001InputParserTests
{
    [Theory]
    [InlineData("", new long[0])]
    [InlineData("()", new long[0])]
    [InlineData("3, -1, 4", new long[] { 3, -1, 4 })]
    [InlineData("(1000, -1000)", new long[] { 1000, -1000 })]
    [InlineData("0,0,0,0,0,0,0,0,0,0,0,0", new long[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
    public void TryParsePrefix_AcceptsTheSupportedRange(string text, long[] expected)
    {
        Assert.True(Rcds001InputParser.TryParsePrefix(text, "Input x", out long[] prefix, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, prefix);
    }

    [Theory]
    [InlineData("0,0,0,0,0,0,0,0,0,0,0,0,0", "has 13 entries; at most 12 are supported")]
    [InlineData("1001", "outside the supported range -1000 to 1000")]
    [InlineData("1,,2", "entry 2 (position 1)")]
    [InlineData("1.5", "not an integer")]
    [InlineData("(1, (2))", "unbalanced or nested parentheses")]
    public void TryParsePrefix_RejectsUnsupportedValues(string text, string expected)
    {
        Assert.False(Rcds001InputParser.TryParsePrefix(text, "Input x", out long[] prefix, out string? error));
        Assert.Empty(prefix);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData(" 4 ", 4)]
    public void TryParseAlphabetSize_AcceptsOneToFour(string text, int expected)
    {
        Assert.True(Rcds001InputParser.TryParseAlphabetSize(text, "a", out int size, out _));
        Assert.Equal(expected, size);
    }

    [Theory]
    [InlineData("0", "inhabited alphabet")]
    [InlineData("5", "from 0 to 4; 5 was entered")]
    [InlineData("x", "not an integer")]
    public void TryParseAlphabetSize_RejectsEmptyAndLargeAlphabets(string text, string expected)
    {
        Assert.False(Rcds001InputParser.TryParseAlphabetSize(text, "a", out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1, 4)]
    [InlineData(2, 2)]
    [InlineData(3, 1)]
    [InlineData(4, 1)]
    public void TryParseDepth_BoundsTheDepthByTheAlphabet(int alphabetSize, int max)
    {
        string accepted = max.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string rejected = (max + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);

        Assert.True(Rcds001InputParser.TryParseDepth(accepted, "N", alphabetSize, out int depth, out _));
        Assert.Equal(max, depth);
        Assert.False(Rcds001InputParser.TryParseDepth(rejected, "N", alphabetSize, out _, out string? error));
        Assert.Contains($"census depth is at most {max}", error, StringComparison.Ordinal);
        Assert.Equal(max, Rcds001Limits.MaxDepthFor(alphabetSize));
    }

    [Fact]
    public void MaxDepthFor_RejectsAlphabetsOutsideTheRange()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => Rcds001Limits.MaxDepthFor(0));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => Rcds001Limits.MaxDepthFor(5));
    }

    [Fact]
    public void TryParseLetter_AcceptsOnlyLettersOfTheAlphabet()
    {
        Assert.True(Rcds001InputParser.TryParseLetter("2", "Padding letter", 3, out int letter, out _));
        Assert.Equal(2, letter);
        Assert.False(Rcds001InputParser.TryParseLetter("3", "Padding letter", 3, out _, out string? error));
        Assert.Contains("from 0 to 2", error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2, 2, "00, 00, 01, 01", new[] { 0, 0, 1, 1 })]
    [InlineData(2, 2, "00,10,01,11", new[] { 0, 2, 1, 3 })]
    [InlineData(3, 1, "1,2,0", new[] { 1, 2, 0 })]
    [InlineData(1, 4, "0000", new[] { 0 })]
    public void TryParseWordFunction_EncodesWordsFirstLetterMostSignificant(int alphabetSize, int depth, string text, int[] expected)
    {
        Assert.True(Rcds001InputParser.TryParseWordFunction(text, "f", alphabetSize, depth, out int[] function, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, function);
    }

    [Theory]
    [InlineData(2, 2, "00, 01, 10", "has 3 value(s) but R^2 has 4 word(s)")]
    [InlineData(2, 2, "00, 01, 1, 11", "\"1\" has length 1")]
    [InlineData(2, 2, "00, 01, 12, 11", "contains '2', which is not a letter of R = {0, 1}")]
    [InlineData(2, 2, "00, 01, -1, 11", "\"-1\" contains '-', which is not a letter")]
    [InlineData(2, 0, "", "at depth N = 0 there is only one function")]
    public void TryParseWordFunction_RejectsMistypedFunctions(int alphabetSize, int depth, string text, string expected)
    {
        Assert.False(Rcds001InputParser.TryParseWordFunction(text, "f", alphabetSize, depth, out int[] function, out string? error));
        Assert.Empty(function);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(2, 0, 0, "⟨⟩")]
    [InlineData(2, 2, 2, "10")]
    [InlineData(4, 1, 3, "3")]
    public void Word_WritesLettersFirstLetterFirst(int alphabetSize, int length, int code, string expected) =>
        Assert.Equal(expected, Rcds001InputParser.Word(alphabetSize, length, code));
}
