using System.Globalization;
using RCDS.Core.Rcds007;

namespace RCDS.Laboratory.Shared;

/// <summary>One labelled line of an RCDS-007 result.</summary>
/// <param name="Term">The label.</param>
/// <param name="Value">The value, as unencoded runs of text.</param>
public sealed record Rcds007Description(string Term, IReadOnlyList<LaboratoryTextRun> Value);

/// <summary>Describes an RCDS-007 result in words and exact values. Describing never changes a value.</summary>
public static class Rcds007Descriptions
{
    /// <summary>Builds the seven descriptions of a result, in display order.</summary>
    /// <param name="result">The calculation result.</param>
    /// <returns>The descriptions.</returns>
    public static IReadOnlyList<Rcds007Description> For(Rcds007ClockResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        LaboratoryTextRun restParticle = new(result.RestParticle.ToString(CultureInfo.InvariantCulture), LaboratoryTextPosition.Subscript);
        return
        [
            new("Conditioning probability D(tau)", [new($"{result.ConditioningProbability} (O1; nonzero)")]),
            new("Conditional expectation", [new("E(J"), restParticle, new($"x | tau) = {result.ConditionalExpectation} (O2/O5)")]),
            new("Clock-projector overlap",
                [new("|<tau|tau-prime>|"), new("2", LaboratoryTextPosition.Superscript), new($" = {result.ClockOverlapSquared} (O4)")]),
            new("Projector relation",
                [new(result.SameProjector ? "same projector" : result.OrthogonalProjectors ? "orthogonal" : "distinct and nonorthogonal")]),
            new("Spinor relation",
                [new(result.SameClockVector ? "same vector" : result.OppositeClockVector ? "opposite vector (same projector)" : "neither equal nor opposite")]),
            new("Clock projector", [new($"P = 1/2 [[1, {result.ProjectorOffDiagonal}], [conjugate, 1]]")]),
            new("Rest observable", [new("J"), restParticle, new($"x(tau) = {RestObservable(result)}")]),
        ];
    }

    private static string RestObservable(Rcds007ClockResult result) => (result.RestJxCoefficient, result.RestJyCoefficient) switch
    {
        (1, 0) => "Jx",
        (0, -1) => "-Jy",
        (-1, 0) => "-Jx",
        (0, 1) => "Jy",
        _ => string.Create(CultureInfo.InvariantCulture, $"{result.RestJxCoefficient} Jx + {result.RestJyCoefficient} Jy"),
    };
}
