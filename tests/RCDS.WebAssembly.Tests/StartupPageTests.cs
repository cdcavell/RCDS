using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace RCDS.WebAssembly.Tests;

/// <summary>The static page that the browser shows before, and instead of, the .NET runtime (issue #386).</summary>
public sealed partial class StartupPageTests
{
    private static readonly string _page = SourceFiles.Read("index.html");

    [Fact]
    public void BaseAddress_MatchesThePublishedPath()
    {
        string path = XDocument.Parse(SourceFiles.Read("RCDS.WebAssembly.csproj.xml")).Descendants("StaticWebAssetBasePath").Single().Value;

        Assert.Equal("RCDS/Laboratory/Rcds007", path);
        Assert.Contains($"<base href=\"/{path}/\" />", _page, StringComparison.Ordinal);
    }

    [Fact]
    public void ReferrerPolicy_PrecedesAssetRequests()
    {
        int policy = _page.IndexOf("<meta name=\"referrer\" content=\"no-referrer\" />", StringComparison.Ordinal);
        Assert.InRange(policy, 0, AssetPattern().Match(_page).Index - 1);
    }

    [Fact]
    public void Assets_AreRelativeToTheBaseAddress()
    {
        string[] assets = [.. AssetPattern().Matches(_page).Select(match => match.Groups["url"].Value)];

        Assert.Equal(["data:,", "css/app.css", "_framework/blazor.webassembly.js", "js/startup.js"], assets);
    }

    [Fact]
    public void ContentSecurityPolicy_AllowsSameOriginOnlyAndNoInlineCode()
    {
        string policy = PolicyPattern().Match(_page).Groups["policy"].Value;

        Assert.Equal(
            "default-src 'none'; script-src 'self' 'wasm-unsafe-eval'; style-src 'self'; connect-src 'self'; img-src data:; base-uri 'self'; form-action 'self'",
            policy);
        Assert.DoesNotMatch(InlineCodePattern(), _page);
    }

    [Theory]
    [InlineData("id=\"startup-status\" role=\"status\"")]
    [InlineData("id=\"blazor-error-ui\" role=\"alert\" hidden")]
    [InlineData("<button type=\"button\" id=\"startup-retry\">")]
    [InlineData("<noscript>")]
    [InlineData("<pre tabindex=\"0\" role=\"region\" aria-label=\"Commands\">")]
    [InlineData("dotnet run --project src/RCDS.Web --launch-profile http")]
    [InlineData("http://localhost:5195/Laboratory/Rcds007")]
    public void StaticFallback_ComesBeforeTheRuntime(string expected)
    {
        int position = _page.IndexOf(expected, StringComparison.Ordinal);

        Assert.InRange(position, 0, _page.IndexOf("<script", StringComparison.Ordinal));
    }

    /// <summary>
    /// A browser may keep these files after an update (issue #390). eng/laboratory/delivery.py checks the recovery in browsers.
    /// </summary>
    [Fact]
    public void Retry_FetchesEveryFileWithoutAHash()
    {
        string script = SourceFiles.Read("startup.js");
        string[] loader = ["_framework/dotnet.js", "_framework/dotnet.native.js", "_framework/dotnet.runtime.js"];
        string[] assets = [.. AssetPattern().Matches(_page).Select(match => match.Groups["url"].Value).Where(url => url != "data:,")];

        Assert.All([.. assets, .. loader], file => Assert.Contains($"'{file}'", script, StringComparison.Ordinal));
    }

    [GeneratedRegex("<(?:link|script|img)\\b[^>]*?\\b(?:href|src)=\"(?<url>[^\"]*)\"")]
    private static partial Regex AssetPattern();

    [GeneratedRegex("http-equiv=\"Content-Security-Policy\" content=\"(?<policy>[^\"]*)\"")]
    private static partial Regex PolicyPattern();

    [GeneratedRegex("<style\\b|\\sstyle=|\\son[a-z]+=|<script(?![^>]*\\ssrc=)")]
    private static partial Regex InlineCodePattern();
}
