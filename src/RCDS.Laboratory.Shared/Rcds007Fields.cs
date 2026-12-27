namespace RCDS.Laboratory.Shared;

/// <summary>One input field of the RCDS-007 specimen.</summary>
/// <param name="Name">The field name in a submission.</param>
/// <param name="Label">The visible label.</param>
/// <param name="ErrorLabel">The label used in error messages.</param>
/// <param name="DefaultValue">The value shown before any submission.</param>
public sealed record Rcds007Field(string Name, string Label, string ErrorLabel, string DefaultValue);

/// <summary>One accepted value of the clock-particle field.</summary>
/// <param name="Value">The submitted value.</param>
/// <param name="Label">The visible label.</param>
public sealed record Rcds007ClockChoice(string Value, string Label);

/// <summary>The input fields of the RCDS-007 specimen, with their labels, defaults and choices.</summary>
public static class Rcds007Fields
{
    /// <summary>Gets the clock reading index.</summary>
    public static Rcds007Field Reading { get; } = new("reading", "Reading k (omega tau = k pi/2)", "Clock reading index", "1");

    /// <summary>Gets the zero-state shift index.</summary>
    public static Rcds007Field Zero { get; } = new("zero", "Zero shift z (omega delta = z pi/2)", "Zero-state shift index", "0");

    /// <summary>Gets the comparison reading index.</summary>
    public static Rcds007Field Compare { get; } = new("compare", "Comparison k-prime", "Comparison reading index", "5");

    /// <summary>Gets the clock particle.</summary>
    public static Rcds007Field Clock { get; } = new("clock", "Clock particle", "Clock particle", "1");

    /// <summary>Gets the field names in validation order, which is also the order of errors and of the recorded request.</summary>
    public static IReadOnlyList<string> Names { get; } = [Reading.Name, Zero.Name, Compare.Name, Clock.Name];

    /// <summary>Gets the accepted clock particles.</summary>
    public static IReadOnlyList<Rcds007ClockChoice> ClockChoices { get; } =
    [
        new("1", "particle 1 (rest observable J2x)"),
        new("2", "particle 2 (rest observable J1x)"),
    ];

    /// <summary>The help text of the clock-particle field.</summary>
    public const string ClockHint =
        "Swapping the clock also swaps the rest observable; the sign change depends on the declared state's relative phase i.";

    /// <summary>Gets the help text of the three index fields.</summary>
    public static string IndexHint { get; } =
        $"An integer from -{Rcds007Limits.MaxQuarterTurnIndex} to {Rcds007Limits.MaxQuarterTurnIndex}; each step is pi/2 in the dimensionless angle omega tau.";
}
