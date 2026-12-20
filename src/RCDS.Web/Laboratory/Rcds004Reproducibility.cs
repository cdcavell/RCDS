using System.Text;
using RCDS.Core.Rcds004;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-004 calculation: the request, the inputs, the exact
/// outputs and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds004Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-004 finite causal-set demonstration (1+1 Minkowski space, metric -dt^2 + dx^2, "
        + "time orientation d/dt; convention C-2: J-(q) contains q; causal relation by the coordinate condition of lookup L1). "
        + "Independent human review pending (issue #187). Finite illustration, not proof; finite checks do not establish E1-E4, "
        + "B-1 to B-3, any continuum, geometric or physical claim, or a faithful embedding.";

    /// <summary>Builds the record for the causal-set explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds004CausalSetResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines =
        [
            "F = " + Events(result.Events),
            "induced relation (row i, column j = 1 when i <= j): " + Rcds004Laboratory.Rows(result.Induced),
            "reflexive: " + YesNo(result.ReflexivityWitness is null)
                + "; transitive: " + YesNo(result.TransitivityWitness is null)
                + "; noncircular: " + YesNo(result.NoncircularityWitness is null)
                + "; partial order: " + YesNo(result.IsPartialOrder),
            "Alexandroff sets A(x, y), x <= y, x != y: " + (result.Alexandroff.Count == 0
                ? "none (no related pair of distinct events)"
                : string.Join("; ", result.Alexandroff.Select(row => $"A({row.Lower}, {row.Upper}) = {Rcds004Laboratory.Set(row.Members)}"))),
        ];
        if (result.ConditionOne is Rcds004ConditionOneCheck check)
        {
            lines.Add("claimed order: " + Rcds004Laboratory.Rows(check.Claimed) + "; partial order: " + YesNo(check.ClaimedIsPartialOrder));
            lines.Add(check.Failure is ConditionOneWitness failure
                ? $"condition (1) fails at ({failure.X}, {failure.Y}): claimed {YesNo(failure.AbstractHolds)}, causal {YesNo(failure.CausalHolds)}"
                : "condition (1) holds for every pair");
        }
        else
        {
            lines.Add("claimed order: none entered; condition (1) not checked");
        }

        lines.Add("psi images: " + string.Join("; ", result.Images.Select((image, i) => $"{i}: {Rcds004Laboratory.Image(image)}")));
        lines.Add("coordinatewise relation of images: " + Rcds004Laboratory.Rows(result.ImageRelation) + "; equals induced relation: " + YesNo(result.ImagesAgree));
        lines.Add("lexicographic mismatches: " + (result.LexicographicMismatches.Count == 0
            ? "none"
            : string.Join("; ", result.LexicographicMismatches.Select(m =>
                $"({m.First}, {m.Second}): causal {YesNo(m.Causal)}, lexicographic {YesNo(m.Lexicographic)}"))));
        lines.AddRange(result.Pairs.Select(pair =>
            $"pair ({pair.First}, {pair.Second}): dt = {pair.DeltaT}, dx = {pair.DeltaX}, {Rcds004Laboratory.Describe(pair.Separation)}; "
                + $"{pair.First} <= {pair.Second}: {YesNo(pair.FirstPrecedes)}; {pair.Second} <= {pair.First}: {YesNo(pair.SecondPrecedes)}; "
                + $"squared interval {pair.SquaredInterval}; l2 squared distance of images {pair.SquaredDistance}"));
        return Build(request, "Finite causal set, condition (1) and null-coordinate images (E1-E4, E6; B-1 to B-3, BC-4, BC-5)", lines);
    }

    /// <summary>Builds the record for the order-isomorphism explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds004IsomorphismResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Build(
            request,
            "Order isomorphism of two finite causal sets (E5(iii))",
            [
                "F = " + Events(result.First.Events) + "; induced relation: " + Rcds004Laboratory.Rows(result.First.Induced),
                "F' = " + Events(result.Second.Events) + "; induced relation: " + Rcds004Laboratory.Rows(result.Second.Induced),
                result.Isomorphism is int[] map
                    ? "order isomorphism F -> F': " + string.Join(", ", map.Select((image, i) => $"{i} -> {image}"))
                    : result.SameSize ? "order isomorphism F -> F': none" : "order isomorphism F -> F': none (different sizes)",
                "sorted squared intervals of F: " + Values(result.First.SquaredIntervals),
                "sorted squared intervals of F': " + Values(result.Second.SquaredIntervals),
                "equal squared-interval multisets: " + YesNo(result.SameSquaredIntervals),
            ]);
    }

    private static string Events(IReadOnlyList<MinkowskiEvent> events) =>
        string.Join("; ", events.Select((e, i) => $"{i}: {e}"));

    private static string Values(IReadOnlyList<ExactRational> values) =>
        values.Count == 0 ? "(none)" : "(" + string.Join(", ", values) + ")";

    private static string Build(string request, string demonstration, IEnumerable<string> lines)
    {
        var builder = new StringBuilder();
        builder.AppendLine(_header);
        builder.AppendLine("Demonstration: " + demonstration);
        foreach (string line in lines)
        {
            builder.AppendLine(line);
        }

        builder.AppendLine("Request: " + request);
        builder.Append("RCDS.Core version: " + LaboratoryFormat.CoreVersion);
        return builder.ToString();
    }

    private static string YesNo(bool value) => value ? "yes" : "no";
}
