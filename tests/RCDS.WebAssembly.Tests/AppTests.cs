using System.Net;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using RCDS.Laboratory.Shared;

namespace RCDS.WebAssembly.Tests;

/// <summary>The root component, rendered to HTML without a browser.</summary>
public sealed class AppTests
{
    [Fact]
    public async Task App_ShowsTheCoreVersionAndPendingReviewAndSaysItCalculatesNothing()
    {
        await using ServiceProvider services = new ServiceCollection().BuildServiceProvider();
        await using HtmlRenderer renderer = new(services, NullLoggerFactory.Instance);

        string html = WebUtility.HtmlDecode(await renderer.Dispatcher.InvokeAsync(
            async () => (await renderer.RenderComponentAsync<App>()).ToHtmlString()));

        Assert.NotEqual("unknown", LaboratoryCoreVersion.Value);
        Assert.Contains($"<code>{LaboratoryCoreVersion.Value}</code>", html, StringComparison.Ordinal);
        Assert.Contains($"Pending under <a href=\"{Rcds007Links.ReviewIssue}\">", html, StringComparison.Ordinal);
        Assert.Contains("nothing on this page is calculated", html, StringComparison.Ordinal);
    }
}
