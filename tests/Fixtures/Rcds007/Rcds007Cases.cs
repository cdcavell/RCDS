using System.Text.Json;
using RCDS.Laboratory.Shared;

namespace RCDS.Tests.Fixtures;

/// <summary>One expected RCDS-007 page (issue #388).</summary>
/// <param name="Id">The name of the case.</param>
/// <param name="Query">The query and fragment, exactly as sent.</param>
/// <param name="Inputs">The shown reading, zero, comparison and clock values.</param>
/// <param name="Errors">The errors in display order, as "field: message".</param>
/// <param name="Descriptions">The seven result descriptions, with subscripts and superscripts marked by _ and ^.</param>
/// <param name="Record">The complete record with line feeds, or <see langword="null"/> without a result.</param>
public sealed record Rcds007Case(
    string Id, string Query, IReadOnlyList<string> Inputs, IReadOnlyList<string> Errors, IReadOnlyList<string> Descriptions, string? Record);

/// <summary>
/// Reads cases.json, which the tests of both hosts and eng/laboratory/parity.py share. Each test project compiles this file.
/// </summary>
internal static class Rcds007Cases
{
    private static readonly Dictionary<string, Rcds007Case> _all = Load();

    /// <summary>Gets the names of all cases, as theory data.</summary>
    public static TheoryData<string> Ids => [.. _all.Keys];

    /// <summary>Gets one case.</summary>
    /// <param name="id">Its name.</param>
    /// <returns>The case.</returns>
    public static Rcds007Case Get(string id) => _all[id];

    private static Dictionary<string, Rcds007Case> Load()
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "rcds007-cases.json")));
        string[] header = Strings(document.RootElement, "recordHeader");
        return document.RootElement.GetProperty("cases").EnumerateArray().Select(item => new Rcds007Case(
            item.GetProperty("id").GetString()!,
            item.GetProperty("query").GetString()!,
            Strings(item, "inputs"),
            item.TryGetProperty("errors", out JsonElement errors) ? [.. errors.EnumerateObject().Select(error => $"{error.Name}: {error.Value.GetString()}")] : [],
            Strings(item, "descriptions"),
            item.TryGetProperty("record", out _)
                ? string.Join('\n', [.. header, .. Strings(item, "record"), "RCDS.Core version: " + LaboratoryCoreVersion.Value])
                : null)).ToDictionary(item => item.Id);
    }

    private static string[] Strings(JsonElement item, string name) =>
        item.TryGetProperty(name, out JsonElement values) ? [.. values.EnumerateArray().Select(value => value.GetString()!)] : [];
}
