using System.Text.Json;

namespace RCDS.Web.Tests.Laboratory;

public sealed class LaboratoryDependencyTests
{
    [Fact]
    public void MvcApplication_UsesSharedWithoutBrowserDependencies()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Laboratory", "RCDS.Web.lock.json");
        using var document = JsonDocument.Parse(File.ReadAllText(path));
        string[] dependencies = [.. document.RootElement.GetProperty("dependencies").EnumerateObject()
            .SelectMany(framework => framework.Value.EnumerateObject())
            .Select(package => package.Name)];

        Assert.Contains("rcds.laboratory.shared", dependencies, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(dependencies, name =>
            name.Contains("WebAssembly", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("Microsoft.AspNetCore.Components", StringComparison.OrdinalIgnoreCase));
    }
}
