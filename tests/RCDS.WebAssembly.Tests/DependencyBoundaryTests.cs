using System.Text.Json;
using System.Xml.Linq;

namespace RCDS.WebAssembly.Tests;

/// <summary>The browser client and the MVC application must not depend on each other (issue #386).</summary>
public sealed class DependencyBoundaryTests
{
    /// <summary>Keep the browser runtime and build packs on the same servicing patch (#404).</summary>
    [Fact]
    public void BrowserRuntime_MatchesLockedBuildPacks()
    {
        XDocument project = XDocument.Parse(SourceFiles.Read("RCDS.WebAssembly.csproj.xml"));
        string patch = project.Descendants("BrowserPackVersion").Single().Value;
        Assert.Equal("$(BrowserPackVersion)", project.Descendants("RuntimeFrameworkVersion").Single().Value);

        using JsonDocument document = JsonDocument.Parse(SourceFiles.Read("RCDS.WebAssembly.lock.json"));
        JsonElement packages = document.RootElement.GetProperty("dependencies").GetProperty("net10.0");
        string[] packs = ["Microsoft.AspNetCore.App.Internal.Assets", "Microsoft.NET.ILLink.Tasks", "Microsoft.NET.Sdk.WebAssembly.Pack"];
        Assert.All(packs, pack => Assert.Equal(patch, packages.GetProperty(pack).GetProperty("resolved").GetString()));
    }

    [Fact]
    public void BrowserClient_ReferencesNoServerProjectOrServerPackage()
    {
        string[] dependencies = Dependencies("RCDS.WebAssembly.lock.json");

        Assert.Contains("rcds.core", dependencies);
        Assert.Contains("rcds.laboratory.shared", dependencies);
        Assert.Equal(2, dependencies.Count(name => name.StartsWith("rcds.", StringComparison.OrdinalIgnoreCase)));
        Assert.DoesNotContain(dependencies, name =>
            name.Contains("EntityFrameworkCore", StringComparison.OrdinalIgnoreCase)
            || name.Contains("SQLite", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Authentication", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Mvc", StringComparison.OrdinalIgnoreCase)
            || name.Contains("OpenTelemetry", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Serilog", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void MvcApplication_ReferencesNoBrowserClientOrBrowserPackage() =>
        Assert.DoesNotContain(Dependencies("RCDS.Web.lock.json"), name =>
            name.Contains("WebAssembly", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("Microsoft.AspNetCore.Components", StringComparison.OrdinalIgnoreCase));

    private static string[] Dependencies(string lockFile)
    {
        using JsonDocument document = JsonDocument.Parse(SourceFiles.Read(lockFile));
        return [.. document.RootElement.GetProperty("dependencies").EnumerateObject()
            .SelectMany(framework => framework.Value.EnumerateObject())
            .Select(package => package.Name)];
    }
}
