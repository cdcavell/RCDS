using System.Text;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-001 calculation: the request, the inputs, the
/// exact outputs and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds001Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-001 finite guarded-feedback demonstration (Set, streams over R, one feedback loop). "
        + "Independent human review pending (issue #122). Not a proof; finite prefixes and truncated chains do not establish "
        + "statements about streams, the infinite chain or every causal map.";

    /// <summary>Builds the record for the feedback explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds001FeedbackResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        Rcds001FeedbackCensus census = result.Census;
        List<string> lines =
        [
            $"x = {LaboratoryFormat.Vector(result.Input)}; r = {LaboratoryFormat.Number(result.InitialLetter)}; "
                + $"h(x, y) = {result.Feedback.Formula}; f_out(x, y) = {result.Output.Formula} (position-wise, exact integers)",
            .. result.Stages.Select(stage =>
                $"stage {stage.Stage}: x|{stage.Stage} = {LaboratoryFormat.Vector(stage.Prefix)}; s = {LaboratoryFormat.Vector(stage.Solution)}; "
                + $"Equation (1): {YesNo(stage.SatisfiesEquation)}; truncation: {YesNo(stage.TruncationHolds)}; Tr = {LaboratoryFormat.Vector(stage.Traced)}"),
            $"every stage satisfies Equation (1) and truncation: {YesNo(result.AllStagesHold)}",
            $"traced prefix from RCDS.Core equals the last stage: {YesNo(result.TracedCrossCheck)}",
            $"guarded solution also satisfies the unguarded equation y = h(x, y) at stage {result.Last.Stage}: {YesNo(result.SolutionSatisfiesUnguarded)}",
        ];
        if (result.Candidate is { } candidate)
        {
            lines.Add(
                $"candidate y = {LaboratoryFormat.Vector(candidate.Candidate)}: guarded equation: {YesNo(candidate.SatisfiesGuarded)}; "
                + $"unguarded equation: {YesNo(candidate.SatisfiesUnguarded)}; equals the guarded solution: {YesNo(candidate.EqualsSolution)}; "
                + $"differs at positions: {(candidate.DifferingPositions.Count == 0 ? "none" : string.Join(", ", candidate.DifferingPositions))}");
        }

        lines.Add(
            $"census on R = {{{string.Join(", ", Enumerable.Range(0, census.AlphabetSize))}}}, depth N = {census.Depth}, h taken mod {census.AlphabetSize}, r mod {census.AlphabetSize} = {census.InitialLetter}: "
            + $"chain maps {census.Guarded.ChainMapCount}; guarded solutions {census.Guarded.SolutionCount}; unguarded solutions {census.Unguarded.SolutionCount}");
        return Build(request, "Guarded feedback (Q3-Q6 and the failure checks)", lines);
    }

    /// <summary>Builds the record for the chain explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds001ChainsResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        var c = result.Correspondence;
        var s = result.Sections;
        List<string> lines =
        [
            $"R = {{{string.Join(", ", Enumerable.Range(0, result.AlphabetSize))}}}; depth N = {result.Depth}; padding letter {result.Letter}",
            $"stage families enumerated {c.StageFamilyCount}; chain maps {c.ChainMapCount}; functions R^N -> R^N enumerated {c.FunctionCount}; "
                + $"prefix-causal {c.CausalFunctionCount}; round trips hold: {YesNo(c.RoundTripsHold)}",
            $"families s_i : R^i -> R^N enumerated {s.FamilyCount}; natural {s.NaturalFamilyCount}; pointwise splittings {s.SplittingFamilyCount}; sections {s.SectionCount}",
            $"padding splitting e_i(u) = u . {result.Letter}^(N-i) is natural: {YesNo(result.PaddingIsNatural)}",
        ];
        if (result.Candidate is { } candidate)
        {
            lines.Add("candidate f: " + string.Join("; ", candidate.Function.Select(row => row.Input + " -> " + row.Output)));
            lines.Add($"prefix-causal: {YesNo(candidate.IsPrefixCausal)}");
            if (candidate.Witness is { } witness)
            {
                lines.Add($"witness: {witness.First} and {witness.Second} agree on the first {witness.Length} letter(s), "
                    + $"but f gives {witness.FirstValue} and {witness.SecondValue}");
            }

            lines.AddRange(candidate.Inverse.Select(stage =>
                $"X(f)_{stage.Stage}: " + string.Join("; ", stage.Rows.Select(row => row.Input + " -> " + row.Output))));
            lines.Add($"X(f) is a chain map: {YesNo(candidate.InverseIsChainMap)}; X(f)_N = f: {YesNo(candidate.LastStageMatchesFunction)}");
        }

        return Build(request, "Chain maps, causal functions and sections on the truncated chain (Q2)", lines);
    }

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
