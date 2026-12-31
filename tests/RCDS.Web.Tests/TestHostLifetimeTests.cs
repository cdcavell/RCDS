using RCDS.Web.Tests.Extensions;
using RCDS.Web.Tests.Infrastructure;

namespace RCDS.Web.Tests;

// The Linux descriptor count belongs to this process, so sample without competing collections.
[CollectionDefinition(nameof(TestHostLifetimeTests), DisableParallelization = true)]
public sealed class TestHostLifetimeDefinition;

[Collection(nameof(TestHostLifetimeTests))]
public sealed class TestHostLifetimeTests
{
    [Fact]
    public async Task RepeatedRazorHosts_ReleaseWatchersAfterDisposal()
    {
        await RenderAsync();
        int baseline = Watchers();
        for (int i = 0; i < 8; i++)
        {
            await RenderAsync();
        }

        // Allow one background descriptor, but never one per disposed host.
        Assert.InRange(Watchers(), 0, baseline + 1);
    }

    private static int Watchers() => OperatingSystem.IsLinux()
        ? new DirectoryInfo("/proc/self/fd").EnumerateFiles().Count(file =>
            file.LinkTarget?.EndsWith("anon_inode:inotify", StringComparison.Ordinal) == true)
        : 0;

    private static async Task RenderAsync()
    {
        using ApplicationWebApplicationFactory factory = new(new Dictionary<string, string?>());
        using HttpClient client = factory.CreateHttpsClient();
        using HttpResponseMessage response = await client.GetAsync(
            "/Laboratory/Rcds007", TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
