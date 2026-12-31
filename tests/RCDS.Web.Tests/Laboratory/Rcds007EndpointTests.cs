using System.Net;
using System.Text.RegularExpressions;
using RCDS.Tests.Fixtures;
using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>Integration checks for the bounded RCDS-007 laboratory specimen.</summary>
public sealed partial class Rcds007EndpointTests(Rcds007EndpointTests.ShippedApplication application)
    : IClassFixture<Rcds007EndpointTests.ShippedApplication>
{
    [Fact]
    public async Task Page_IsAnonymousAndCarriesItsOwnReviewBoundary()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007");

        Assert.Contains("Bounded relational-clock illustration; independent human review pending", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/issues/204", body, StringComparison.Ordinal);
        Assert.Contains("https://github.com/cdcavell/RCDS/pull/215#issuecomment-7891273485", body, StringComparison.Ordinal);
        foreach (string anchor in new[]
        {
            "#o1-instance-hypotheses-types-and-denominator",
            "#o2-exact-reproduction-of-eqs-25-29",
            "#o3-a2-and-the-status-of-order",
            "#o4-readings-resolution-and-recurrence",
            "#o5-negative-controls-and-draft-outcome",
        })
        {
            Assert.Contains(anchor, body, StringComparison.Ordinal);
        }

        Assert.Contains("does not derive a before/after relation or global time", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task TargetAndRecurrence_AreCalculatedExactly()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1");

        Assert.Contains("Conditioning probability D(tau)", body, StringComparison.Ordinal);
        Assert.Contains("1/2 (O1; nonzero)", body, StringComparison.Ordinal);
        Assert.Contains("E(J<sub>2</sub>x | tau) = 1/2", body, StringComparison.Ordinal);
        Assert.Contains("J<sub>2</sub>x(tau) = -Jy", body, StringComparison.Ordinal);
        Assert.Contains("same projector", body, StringComparison.Ordinal);
        Assert.Contains("opposite vector (same projector)", body, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=1", body, StringComparison.Ordinal);
        Assert.Contains("not proof, physical validation or a derivation of temporal order", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("reading=17&zero=0&compare=5&clock=1", "outside the supported range -16 to 16")]
    [InlineData("reading=1&zero=0&compare=5&clock=3", "Clock particle must be one of: 1, 2")]
    [InlineData("reading=1&zero=0&clock=1", "Comparison reading index is missing")]
    public async Task InvalidInput_IsRejectedBeforeCalculation(string query, string expected)
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?" + query);

        Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.Contains(expected, body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnrelatedQuery_LeavesDefaultsAndAllRecordedControlsAvailable()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?other=1");

        Assert.Contains("name=\"reading\" type=\"text\" value=\"1\"", body, StringComparison.Ordinal);
        Assert.Contains("name=\"zero\" type=\"text\" value=\"0\"", body, StringComparison.Ordinal);
        Assert.Contains("name=\"compare\" type=\"text\" value=\"5\"", body, StringComparison.Ordinal);
        Assert.Contains("<option value=\"1\" selected", body, StringComparison.Ordinal);
        Assert.DoesNotContain("role=\"alert\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"repro\"", body, StringComparison.Ordinal);
        foreach (string query in new[]
        {
            "reading=1&zero=0&compare=5&clock=1",
            "reading=1&zero=0&compare=3&clock=1",
            "reading=1&zero=1&compare=5&clock=1",
            "reading=1&zero=0&compare=5&clock=2",
        })
        {
            Assert.Contains($"href=\"/Laboratory/Rcds007?{query}\"", body, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task SwappedClock_PreservesSignedResultAndCanonicalRequest()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?clock=2&compare=5&zero=0&READING=%2B1&other=ignored");

        Assert.Contains("E(J<sub>1</sub>x | tau) = -1/2", body, StringComparison.Ordinal);
        Assert.Contains("Conditioning probability: 1/2; conditional expectation: -1/2; clock overlap squared: 1.", body, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds007?reading=%2B1&zero=0&compare=5&clock=2\nRCDS.Core version:",
            body.ReplaceLineEndings("\n"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task InvalidSubmission_OrdersAllErrorsByFieldAndKeepsRejectedReading()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?clock=3&compare=5&compare=6&reading=-17");

        string[] errors =
        [
            "#reading\">Clock reading index: -17 is outside the supported range -16 to 16.",
            "#zero\">Zero-state shift index is missing.",
            "#compare\">Comparison reading index was supplied more than once.",
            "#clock\">Clock particle must be one of: 1, 2.",
        ];
        int position = 0;
        foreach (string error in errors)
        {
            int found = body.IndexOf(error, position, StringComparison.Ordinal);
            Assert.True(found >= 0, $"Missing or out of order: {error}");
            position = found + error.Length;
        }

        Assert.Contains("name=\"reading\" type=\"text\" value=\"-17\"", body, StringComparison.Ordinal);
        Assert.Contains("aria-describedby=\"reading-hint reading-error\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"result-title\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"repro\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task BareRepeatedAndOverlongFields_AreDistinctAndRedisplayAsEmpty()
    {
        string body = await GetBodyAsync("/Laboratory/Rcds007?reading&zero=" + new string('1', 101) + "&compare=5&compare=6&clock=3");

        Assert.Contains("#reading\">Clock reading index: the entry is empty. Enter an integer.", body, StringComparison.Ordinal);
        Assert.Contains("#zero\">Zero-state shift index is longer than 100 characters. Shorten it.", body, StringComparison.Ordinal);
        Assert.Contains("#compare\">Comparison reading index was supplied more than once.", body, StringComparison.Ordinal);
        foreach (string field in new[] { "reading", "zero", "compare" })
        {
            Assert.Contains($"name=\"{field}\" type=\"text\" value=\"\"", body, StringComparison.Ordinal);
            Assert.Contains($"id=\"{field}-error\"", body, StringComparison.Ordinal);
        }

        Assert.Contains("#clock\">Clock particle must be one of: 1, 2.", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"clock-error\"", body, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"repro\"", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("-17")]
    public async Task PaddedClockChoice_StaysSelectedEvenWhenAnotherFieldFails(string reading)
    {
        string path = $"/Laboratory/Rcds007?reading={reading}&zero=0&compare=5&clock=%202%20";
        string body = await GetBodyAsync(path);

        Assert.Contains("<option value=\"2\" selected", body, StringComparison.Ordinal);
        Assert.DoesNotContain("<option value=\"1\" selected", body, StringComparison.Ordinal);
        if (reading == "1")
        {
            Assert.Contains("E(J<sub>1</sub>x | tau) = -1/2", body, StringComparison.Ordinal);
            Assert.Contains("Request: " + path, body, StringComparison.Ordinal);
        }
        else
        {
            Assert.Contains("role=\"alert\"", body, StringComparison.Ordinal);
            Assert.DoesNotContain("id=\"repro\"", body, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task ClockSelector_IsNotRestoredByTheBrowser()
    {
        // Without this, Back can show a clock that does not belong to the result on the page (issue #388).
        string body = await GetBodyAsync("/Laboratory/Rcds007?reading=1&zero=0&compare=5&clock=2");

        Assert.Contains("<select id=\"clock\" name=\"clock\" autocomplete=\"off\"", body, StringComparison.Ordinal);
    }

    /// <summary>Keep the original issue #388 cases as MVC regression checks.</summary>
    [Theory]
    [MemberData(nameof(Rcds007Cases.Ids), MemberType = typeof(Rcds007Cases))]
    public async Task ExpectedCase_IsShownCompletely(string id)
    {
        Rcds007Case expected = Rcds007Cases.Get(id);
        string body = await GetBodyAsync("/Laboratory/Rcds007" + expected.Query);

        // A browser drops line breaks from a single-line field and shows NUL as U+FFFD; the HTML still has them.
        Assert.Equal(
            expected.Inputs.Take(3),
            InputPattern().Matches(body).Select(match => match.Groups["value"].Value.ReplaceLineEndings(string.Empty).Replace('\0', '\uFFFD')));
        // Without a selected option, a browser shows the first one.
        Match selected = SelectedPattern().Match(body);
        Assert.Equal(expected.Inputs[3], selected.Success ? selected.Groups["value"].Value : "1");
        Assert.Equal(expected.Errors, SummaryPattern().Matches(body).Select(match =>
            match.Groups["field"].Value + ": " + match.Groups["message"].Value.Replace('\0', '\uFFFD')));
        Assert.Equal(expected.Descriptions, DescriptionPattern().Matches(body).Select(match =>
            match.Groups["term"].Value + ": " + match.Groups["value"].Value
                .Replace("<sub>", "_", StringComparison.Ordinal).Replace("</sub>", string.Empty, StringComparison.Ordinal)
                .Replace("<sup>", "^", StringComparison.Ordinal).Replace("</sup>", string.Empty, StringComparison.Ordinal)));
        Assert.Equal(expected.Record is null ? [] : [expected.Record], RecordPattern().Matches(body).Select(match =>
            match.Groups["record"].Value.ReplaceLineEndings("\n")));
    }

    [GeneratedRegex("<input id=\"[^\"]*\" name=\"[^\"]*\" type=\"text\" value=\"(?<value>.*?)\"\\s+inputmode=", RegexOptions.Singleline)]
    private static partial Regex InputPattern();

    [GeneratedRegex("<option value=\"(?<value>[^\"]*)\" selected")]
    private static partial Regex SelectedPattern();

    [GeneratedRegex("<li><a href=\"#(?<field>[a-z]+)\">(?<message>.*?)</a></li>", RegexOptions.Singleline)]
    private static partial Regex SummaryPattern();

    [GeneratedRegex("<dt>(?<term>[^<]*)</dt><dd>(?<value>.*?)</dd>", RegexOptions.Singleline)]
    private static partial Regex DescriptionPattern();

    [GeneratedRegex("<textarea id=\"repro\"[^>]*>\\r?\\n?(?<record>.*?)</textarea>", RegexOptions.Singleline)]
    internal static partial Regex RecordPattern();

    private async Task<string> GetBodyAsync(string path)
    {
        using HttpResponseMessage response = await application.Client.GetAsync(path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    public sealed class ShippedApplication : IDisposable
    {
        private readonly ApplicationWebApplicationFactory _factory = new(new Dictionary<string, string?>());
        public ShippedApplication()
        {
            Client = _factory.CreateHttpsClient();
        }

        public HttpClient Client { get; }
        public void Dispose()
        {
            Client.Dispose();
            _factory.Dispose();
        }
    }
}
