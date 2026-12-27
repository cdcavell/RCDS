namespace RCDS.Laboratory.Shared;

/// <summary>One recorded control of the RCDS-007 specimen.</summary>
/// <param name="Title">The visible title.</param>
/// <param name="Values">The field values in validation order. The host encodes them into its own address.</param>
public sealed record Rcds007Preset(string Title, IReadOnlyList<KeyValuePair<string, string>> Values);

/// <summary>The recorded controls of the RCDS-007 specimen.</summary>
public static class Rcds007Presets
{
    /// <summary>Gets the recorded controls, in display order.</summary>
    public static IReadOnlyList<Rcds007Preset> All { get; } =
    [
        Create("Target reading and one projector period later", "1", "0", "5", "1"),
        Create("Orthogonal clock projectors", "1", "0", "3", "1"),
        Create("Shift the clock zero by pi/2", "1", "1", "5", "1"),
        Create("Swap clock and rest subsystems", "1", "0", "5", "2"),
    ];

    private static Rcds007Preset Create(string title, string reading, string zero, string compare, string clock) => new(
        title,
        [
            new(Rcds007Fields.Reading.Name, reading),
            new(Rcds007Fields.Zero.Name, zero),
            new(Rcds007Fields.Compare.Name, compare),
            new(Rcds007Fields.Clock.Name, clock),
        ]);
}
