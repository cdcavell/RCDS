using System.Reflection;

namespace RCDS.Laboratory.Shared.Tests;

/// <summary>The shared library must stay usable without a web host (issue #384).</summary>
public sealed class DependencyBoundaryTests
{
    [Theory]
    [InlineData("RCDS.Laboratory.Shared")]
    [InlineData("RCDS.Core")]
    public void CompiledReferences_AreTheBaseLibraryAndCoreOnly(string assembly)
    {
        IEnumerable<string?> unexpected = Assembly.Load(assembly).GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Where(name => name is not ("RCDS.Core" or "System" or "netstandard")
                && name?.StartsWith("System.", StringComparison.Ordinal) != true);

        Assert.Empty(unexpected);
    }

    // This test project references the shared library and test tooling only, so a server framework, UI or host
    // reference added there would become loadable here.
    [Theory]
    [InlineData("RCDS.Web")]
    [InlineData("RCDS.Infrastructure")]
    [InlineData("Microsoft.AspNetCore.Http.Abstractions")]
    [InlineData("Microsoft.AspNetCore.Components")]
    [InlineData("Microsoft.JSInterop")]
    public void HostAssemblies_AreNotAvailable(string assembly) =>
        Assert.Throws<FileNotFoundException>(() => Assembly.Load(assembly));
}
