namespace RCDS.WebAssembly.Tests;

internal static class SourceFiles
{
    public static string Read(string name) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Source", name));
}
