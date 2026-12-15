using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Input validation for the issue #94 RCDS-006 explorer: strict family syntax, shape checks, bounds and actionable
/// errors. Nothing is coerced.
/// </summary>
public sealed class Rcds006InputParserTests
{
    [Theory]
    [InlineData("0", 0)]
    [InlineData(" 6 ", 6)]
    [InlineData("+2", 2)]
    [InlineData("000000000002", 2)]
    public void TryParseDimension_AcceptsTheSupportedRange(string text, int expected)
    {
        Assert.True(Rcds006InputParser.TryParseDimension(text, "n", out int dimension, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, dimension);
    }

    [Theory]
    [InlineData("7", "between 0 and 6; 7 was entered")]
    [InlineData("-1", "between 0 and 6; -1 was entered")]
    [InlineData("101", "between 0 and 6; 101 was entered")]
    [InlineData("-101", "between 0 and 6; -101 was entered")]
    [InlineData("2147483648", "between 0 and 6; 2147483648 was entered")]
    [InlineData("-999999999999999999999", "between 0 and 6; -999999999999999999999 was entered")]
    [InlineData("2.0", "not an integer")]
    [InlineData("", "empty")]
    public void TryParseDimension_RejectsUnsupportedValues(string text, string expected)
    {
        Assert.False(Rcds006InputParser.TryParseDimension(text, "n", out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("3,5", 2, new long[] { 3, 5 })]
    [InlineData("(3, -5)", 2, new long[] { 3, -5 })]
    [InlineData("", 0, new long[0])]
    [InlineData("()", 0, new long[0])]
    [InlineData("1000,-1000,0,0,0,1", 6, new long[] { 1000, -1000, 0, 0, 0, 1 })]
    public void TryParseState_AcceptsExactlyNCoordinates(string text, int dimension, long[] expected)
    {
        Assert.True(Rcds006InputParser.TryParseState(text, "v", dimension, out long[] vector, out string? error));
        Assert.Null(error);
        Assert.Equal(expected, vector);
    }

    [Theory]
    [InlineData("3", 2, "has 1 coordinate but the domain dimension is n = 2")]
    [InlineData("3,5,7", 2, "has 3 coordinates but the domain dimension is n = 2")]
    [InlineData("", 2, "has 0 coordinates")]
    [InlineData("1", 0, "leave the field blank")]
    [InlineData("3,1001", 2, "outside the supported range -1000 to 1000")]
    [InlineData("3,(5)", 2, "parentheses")]
    [InlineData("3,x", 2, "not an integer")]
    public void TryParseState_RejectsMismatchedOrInvalidVectors(string text, int dimension, string expected)
    {
        Assert.False(Rcds006InputParser.TryParseState(text, "v", dimension, out _, out string? error));
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void TryParseFamily_BlankIsTheEmptyFamily()
    {
        Assert.True(Rcds006InputParser.TryParseFamily("  ", "Family", 2, out var family, out string? error));
        Assert.Null(error);
        Assert.Empty(family);
    }

    [Fact]
    public void TryParseFamily_KeepsOriginalOrder_AndAcceptsBothSeparators()
    {
        Assert.True(Rcds006InputParser.TryParseFamily("1,0; [0,1 | 1,1]\r\n(2, -3)\n[]", "Family", 2, out var family, out _));

        Assert.Equal(4, family.Count);
        Assert.Equal([[1, 0]], family[0]);
        Assert.Equal([[0, 1], [1, 1]], family[1]);
        Assert.Equal([[2, -3]], family[2]);
        Assert.Empty(family[3]);
    }

    [Fact]
    public void TryParseFamily_ZeroDimensionalDomain_UsesEmptyRows()
    {
        Assert.True(Rcds006InputParser.TryParseFamily("[]; [()]; [() | ()]", "Family", 0, out var family, out _));

        Assert.Empty(family[0]);
        Assert.Equal([[]], family[1]);
        Assert.Equal(2, family[2].Count);
        Assert.All(family[2], Assert.Empty);
    }

    [Theory]
    [InlineData("1,0;;0,1", 2, "observation T₁ (index 1) is blank")]
    [InlineData("1,0;", 2, "observation T₁ (index 1) is blank")]
    [InlineData("1,0\n", 2, "observation T₁ (index 1) is blank")]
    [InlineData("1,0\r\n\r\n", 2, "observation T₁ (index 1) is blank")]
    [InlineData("\n1,0", 2, "observation T₀ (index 0) is blank")]
    [InlineData("1,0\n\n0,1", 2, "observation T₁ (index 1) is blank")]
    [InlineData("1,0,0", 2, "row 1 has 3 entries but the domain dimension is n = 2")]
    [InlineData("1,0|1", 2, "row 2 has 1 entry but the domain dimension is n = 2")]
    [InlineData("()", 2, "has 0 entries")]
    [InlineData("1", 0, "write the row as ()")]
    [InlineData("1,0||0,1", 2, "row 2 is blank")]
    [InlineData("[1,0", 2, "unmatched square bracket")]
    [InlineData("[[1,0]]", 2, "nested square brackets")]
    [InlineData("1,101", 2, "outside the supported range -100 to 100")]
    [InlineData("1,0.5", 2, "not an integer")]
    [InlineData("1;1;1;1;1;1;1;1;1", 1, "9 observations; at most 8")]
    [InlineData("1|1|1|1|1|1|1", 1, "7 rows; at most 6")]
    [InlineData("1|1|1|1|1|1;1|1|1|1|1|1;1|1|1|1|1", 1, "more than 16 matrix rows")]
    public void TryParseFamily_RejectsMalformedShapesAndOversizedFamilies(string text, int dimension, string expected)
    {
        Assert.False(Rcds006InputParser.TryParseFamily(text, "Family", dimension, out var family, out string? error));
        Assert.Empty(family);
        Assert.Contains(expected, error, StringComparison.Ordinal);
    }

    [Fact]
    public void Subscript_FormatsDigits()
    {
        Assert.Equal("₀", Rcds006InputParser.Subscript(0));
        Assert.Equal("₁₂", Rcds006InputParser.Subscript(12));
    }
}
