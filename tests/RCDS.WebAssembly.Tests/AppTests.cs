using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.HtmlRendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using RCDS.Laboratory.Shared;
using RCDS.Tests.Fixtures;

namespace RCDS.WebAssembly.Tests;

/// <summary>
/// The RCDS-007 page (issue #387), rendered to HTML for different addresses without a browser. Focus, clicks and typing need a
/// browser and are not covered here.
/// </summary>
public sealed partial class AppTests : IAsyncDisposable
{
    private const string _base = "https://host.example/RCDS/Laboratory/Rcds007/";
    private const string _target = "?reading=1&zero=0&compare=5&clock=1";

    private readonly TestNavigation _navigation = new();
    private readonly ServiceProvider _services;
    private readonly HtmlRenderer _renderer;

    public AppTests()
    {
        _services = new ServiceCollection()
            .AddSingleton<NavigationManager>(_navigation)
            .AddSingleton<INavigationInterception, NoInterception>()
            .BuildServiceProvider();
        _renderer = new HtmlRenderer(_services, NullLoggerFactory.Instance);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?other=1")]
    [InlineData("#reading")]
    public async Task WithoutSubmission_ShowsDefaultsScopeAndLinksButNoResult(string query)
    {
        string html = await RenderAsync(query);

        AssertInputs(html, "1", "0", "5", "1");
        AssertNoResult(html);
        Assert.DoesNotContain("The input was not accepted", html, StringComparison.Ordinal);
        Assert.Contains(Rcds007Scope.Introduction, html, StringComparison.Ordinal);
        Assert.All(Rcds007Scope.Limitations, limitation => Assert.Contains(limitation, html, StringComparison.Ordinal));
        Assert.Contains("independent human review pending", html, StringComparison.Ordinal);
        Assert.Contains($"<code>{LaboratoryCoreVersion.Value}</code>", html, StringComparison.Ordinal);
        Assert.All(
            new[]
            {
                Rcds007Links.O1, Rcds007Links.O2, Rcds007Links.O3, Rcds007Links.O4, Rcds007Links.O5,
                Rcds007Links.Record, Rcds007Links.ReviewIssue, Rcds007Links.LaboratoryAuthorization,
            },
            link => Assert.Contains($"href=\"{link}\"", html, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ResetAndPresets_AreLinksWithinThePage()
    {
        string html = await RenderAsync(string.Empty);

        Assert.Contains($"href=\"{_base}\">Reset</a>", html, StringComparison.Ordinal);
        Assert.Equal(4, Rcds007Presets.All.Count);
        Assert.All(Rcds007Presets.All, preset =>
            Assert.Contains($"href=\"{_base}?{string.Join('&', preset.Values.Select(pair => pair.Key + "=" + pair.Value))}\">{preset.Title}</a>", html, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ValidAddress_ShowsTheSevenDescriptionsAndTheCompleteRecord()
    {
        string html = await RenderAsync("?clock=2&compare=5&zero=0&READING=%2B1&other=ignored");

        Assert.Equal(
            [
                "Conditioning probability D(tau): 1/2 (O1; nonzero)",
                "Conditional expectation: E(J1x | tau) = -1/2 (O2/O5)",
                "Clock-projector overlap: |<tau|tau-prime>|2 = 1 (O4)",
                "Projector relation: same projector",
                "Spinor relation: opposite vector (same projector)",
                "Clock projector: P = 1/2 [[1, -i], [conjugate, 1]]",
                "Rest observable: J1x(tau) = -Jy",
            ],
            DescriptionPattern().Matches(html).Select(match => match.Groups["term"].Value + ": " + Displayed(match.Groups["value"].Value)));
        Assert.Contains("J<sub>1</sub>x", html, StringComparison.Ordinal);
        Assert.Contains("|<sup>2</sup>", html, StringComparison.Ordinal);
        Assert.Contains("<span class=\"spoken\">minus one half</span>", html, StringComparison.Ordinal);
        Assert.Contains(Rcds007Scope.InterpretationBoundary, html, StringComparison.Ordinal);

        LaboratorySubmission submission = new(Rcds007Address.Values("?reading=%2B1&zero=0&compare=5&clock=2"), Rcds007Fields.Names);
        string record = Rcds007Operation.Run(submission, () => "/Laboratory/Rcds007?reading=%2B1&zero=0&compare=5&clock=2").Evaluation!.Record;
        Assert.Equal(record.ReplaceLineEndings("\n"), RecordOf(html));
        AssertInputs(html, "+1", "0", "5", "2");
    }

    [Fact]
    public async Task RejectedAddress_ShowsOrderedLinkedErrorsAndNoResult()
    {
        string html = await RenderAsync("?clock=3&compare=5&compare=6&reading=-17");

        AssertNoResult(html);
        Assert.Equal(
            [
                "reading: Clock reading index: -17 is outside the supported range -16 to 16.",
                "zero: Zero-state shift index is missing. Enter a value.",
                "compare: Comparison reading index was supplied more than once. Supply it once.",
                "clock: Clock particle must be one of: 1, 2.",
            ],
            SummaryPattern().Matches(html).Select(match => match.Groups["field"].Value + ": " + Displayed(match.Groups["message"].Value)));
        AssertInputs(html, "-17", string.Empty, string.Empty, "1");
        Assert.All(Rcds007Fields.Names, field =>
            Assert.Contains($"aria-describedby=\"{field}-hint {field}-error\" aria-invalid=\"true\"", html, StringComparison.Ordinal));
        Assert.Contains("<span class=\"spoken\">minus 17</span>", html, StringComparison.Ordinal);
        Assert.Contains("<span class=\"spoken\">minus sixteen to plus sixteen.</span>", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task BareAndOverlongFields_AreRejectedAsOnTheMvcPage()
    {
        string html = await RenderAsync("?reading&zero=" + new string('1', 101) + "&compare=1.5&clock=1");

        Assert.Contains("Clock reading index: the entry is empty.", html, StringComparison.Ordinal);
        Assert.Contains("Zero-state shift index is longer than 100 characters.", html, StringComparison.Ordinal);
        Assert.Contains("Comparison reading index: \"1.5\" is not an integer.", html, StringComparison.Ordinal);
        AssertInputs(html, string.Empty, string.Empty, "1.5", "1");
        AssertNoResult(html);
    }

    [Fact]
    public async Task NewAddress_ReplacesResultErrorsAndInputs()
    {
        HtmlRootComponent page = await StartAsync(_target);

        string rejected = await GoAsync(page, "?reading=17&zero=0&compare=5&clock=2");
        AssertNoResult(rejected);
        AssertInputs(rejected, "17", "0", "5", "2");

        string corrected = await GoAsync(page, "?reading=-1&zero=0&compare=5&clock=2");
        Assert.DoesNotContain("The input was not accepted", corrected, StringComparison.Ordinal);
        Assert.DoesNotContain("-error\"", corrected, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds007?reading=-1&zero=0&compare=5&clock=2\n", RecordOf(corrected), StringComparison.Ordinal);

        string reset = await GoAsync(page, string.Empty);
        AssertNoResult(reset);
        AssertInputs(reset, "1", "0", "5", "1");
    }

    [Fact]
    public async Task IndexRange_IsGivenInWordsOnEntryAndAfterAnError()
    {
        Assert.Equal(16, Rcds007Limits.MaxQuarterTurnIndex);
        Assert.All(
            new[] { await RenderAsync(string.Empty), await RenderAsync("?reading=17") },
            html =>
            {
                Assert.Equal(3, html.Split("An integer from minus sixteen to plus sixteen.").Length - 1);
                Assert.DoesNotContain(Rcds007Fields.IndexHint, html, StringComparison.Ordinal);
            });
    }

    [Theory]
    [InlineData("1%0A2", "12")]
    [InlineData("1%0D2", "12")]
    [InlineData("1%0D%0A2", "12")]
    [InlineData("1%002", "1\uFFFD2")]
    public async Task InvalidDeepLink_ValidatesOriginalAndRedisplaysSingleLineText(string encoded, string displayed)
    {
        string html = await RenderAsync($"?reading={encoded}&zero=0&compare=5&clock=1");

        AssertNoResult(html);
        Assert.Contains("The input was not accepted", html, StringComparison.Ordinal);
        AssertInputs(html, displayed, "0", "5", "1");
        Assert.DoesNotContain('\0', html);
    }

    [Fact]
    public async Task AcceptedDeepLink_KeepsOriginalRequestDespiteSingleLineRedisplay()
    {
        string html = await RenderAsync("?reading=1&zero=%0D0&compare=5%0A&clock=%202%20");

        AssertInputs(html, "1", "0", "5", "2");
        Assert.Contains("Request: /Laboratory/Rcds007?reading=1&zero=%0D0&compare=5%0A&clock=%202%20\n",
            RecordOf(html), StringComparison.Ordinal);
    }

    /// <summary>The cases of issue #388. eng/laboratory/parity.py opens the same ones in real browsers.</summary>
    [Theory]
    [MemberData(nameof(Rcds007Cases.Ids), MemberType = typeof(Rcds007Cases))]
    public async Task ExpectedCase_IsShownCompletely(string id)
    {
        Rcds007Case expected = Rcds007Cases.Get(id);
        string html = await RenderAsync(expected.Query);

        AssertInputs(html, expected.Inputs[0], expected.Inputs[1], expected.Inputs[2], expected.Inputs[3]);
        Assert.Equal(expected.Errors, SummaryPattern().Matches(html).Select(match => match.Groups["field"].Value + ": " + Displayed(match.Groups["message"].Value)));
        Assert.Equal(
            expected.Descriptions.Select(description => description.Replace("J_", "J", StringComparison.Ordinal).Replace("|^2", "|2", StringComparison.Ordinal)),
            DescriptionPattern().Matches(html).Select(match => match.Groups["term"].Value + ": " + Displayed(match.Groups["value"].Value)));
        if (expected.Record is null)
        {
            AssertNoResult(html);
        }
        else
        {
            Assert.Equal(expected.Record, RecordOf(html));
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _renderer.DisposeAsync();
        await _services.DisposeAsync();
    }

    private static void AssertNoResult(string html)
    {
        Assert.DoesNotContain("id=\"result-title\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("id=\"repro\"", html, StringComparison.Ordinal);
    }

    private static void AssertInputs(string html, string reading, string zero, string compare, string clock)
    {
        Assert.Equal(
            [reading, zero, compare],
            InputPattern().Matches(html).Select(match => match.Groups["value"].Value));
        Assert.Equal(clock, SelectedPattern().Match(html).Groups["value"].Value);
    }

    // The text as displayed: without the words for screen readers and without markup.
    private static string Displayed(string html) =>
        TagPattern().Replace(SpokenPattern().Replace(html, string.Empty), string.Empty);

    private static string RecordOf(string html) =>
        RecordPattern().Match(html).Groups["record"].Value.ReplaceLineEndings("\n");

    private async Task<string> RenderAsync(string query) => await HtmlAsync(await StartAsync(query));

    private Task<HtmlRootComponent> StartAsync(string query)
    {
        _navigation.Open(_base + query);
        return _renderer.Dispatcher.InvokeAsync(_renderer.RenderComponentAsync<App>);
    }

    private async Task<string> GoAsync(HtmlRootComponent page, string query)
    {
        await _renderer.Dispatcher.InvokeAsync(() => _navigation.NavigateTo(_base + query));
        return await HtmlAsync(page);
    }

    private async Task<string> HtmlAsync(HtmlRootComponent page) =>
        WebUtility.HtmlDecode(await _renderer.Dispatcher.InvokeAsync(page.ToHtmlString));

    [GeneratedRegex("<dt>(?<term>.*?)</dt>\\s*<dd>(?<value>.*?)</dd>", RegexOptions.Singleline)]
    private static partial Regex DescriptionPattern();

    [GeneratedRegex("<li><a href=\"[^\"]*#(?<field>[a-z]+)\"[^>]*>(?<message>.*?)</a></li>", RegexOptions.Singleline)]
    private static partial Regex SummaryPattern();

    [GeneratedRegex("<input [^>]*\\bvalue=\"(?<value>.*?)\"\\s*/>")]
    private static partial Regex InputPattern();

    [GeneratedRegex("<option value=\"(?<value>[^\"]*)\" selected")]
    private static partial Regex SelectedPattern();

    [GeneratedRegex("<textarea id=\"repro\"[^>]*>\\n?(?<record>.*?)</textarea>", RegexOptions.Singleline)]
    private static partial Regex RecordPattern();

    [GeneratedRegex("<span class=\"spoken\">.*?</span>")]
    private static partial Regex SpokenPattern();

    [GeneratedRegex("</?(?:span|sub|sup)\\b[^>]*>")]
    private static partial Regex TagPattern();

    private sealed class NoInterception : INavigationInterception
    {
        public Task EnableNavigationInterceptionAsync() => Task.CompletedTask;
    }

    private sealed class TestNavigation : NavigationManager
    {
        private bool _initialized;

        public void Open(string address)
        {
            if (_initialized)
            {
                Uri = address;
                return;
            }

            _initialized = true;
            Initialize(_base, address);
        }

        protected override void NavigateToCore(string uri, NavigationOptions options)
        {
            Uri = uri;
            NotifyLocationChanged(isInterceptedLink: false);
        }
    }
}
