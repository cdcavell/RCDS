using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>The MVC adapter from a real query string to the shared submission (issue #384).</summary>
public sealed class LaboratoryFormTests
{
    [Theory]
    [InlineData("", "Reading is missing. Enter a value.", "")]
    [InlineData("?reading", "Reading: the entry is empty. Enter an integer.", "")]
    [InlineData("?reading=", "Reading: the entry is empty. Enter an integer.", "")]
    [InlineData("?reading=1&reading=1", "Reading was supplied more than once. Supply it once.", "")]
    [InlineData("?reading=1&READING=1", "Reading was supplied more than once. Supply it once.", "")]
    [InlineData("?reading=1,2", "Reading: \"1,2\" is not an integer.", "1,2")]
    [InlineData("?reading=17", "Reading: 17 is outside the supported range -16 to 16.", "17")]
    public void RejectedQueries_StayDistinct(string query, string message, string redisplayed)
    {
        LaboratoryForm form = Form(query, "reading");

        Assert.Equal(query.Length > 0, form.Submitted);
        Assert.False(form.TryInteger("reading", "Reading", 16, out _));
        Assert.StartsWith(message, Assert.Single(form.Errors).Message, StringComparison.Ordinal);
        Assert.Equal(redisplayed, form.ValueOf("reading"));
    }

    [Theory]
    [InlineData("?reading=-16", -16)]
    [InlineData("?Reading=%2B16", 16)]
    [InlineData("?other=x&reading=0", 0)]
    public void BoundaryQueries_AreAccepted(string query, long expected)
    {
        LaboratoryForm form = Form(query, "reading");

        Assert.True(form.TryInteger("reading", "Reading", 16, out long value));
        Assert.Equal(expected, value);
        Assert.Equal(["reading"], form.Values.Keys);
    }

    [Theory]
    [InlineData(100, "outside the supported range")]
    [InlineData(101, "longer than 100 characters")]
    public void LengthBound_IsCheckedBeforeParsing(int length, string fragment)
    {
        LaboratoryForm form = Form("?reading=" + new string('1', length), "reading");

        Assert.False(form.TryInteger("reading", "Reading", 16, out _));
        Assert.Contains(fragment, Assert.Single(form.Errors).Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("?v=1,2")]
    [InlineData("?v=1,2&w=")]
    [InlineData("?v=1,2&w=%20")]
    public void BlankOptionalState_IsAcceptedAndNotKept(string query)
    {
        LaboratoryForm form = Form(query, "v", "w");

        Assert.True(form.TryState("v", "v", 2, out _));
        Assert.True(form.TryOptionalState("w", "w", 2, out long[]? w));
        Assert.Null(w);
        Assert.Equal(["v"], form.Values.Keys);
    }

    private static LaboratoryForm Form(string query, params string[] fields) =>
        new(new QueryCollection(QueryHelpers.ParseQuery(query)), fields);
}
