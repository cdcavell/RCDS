using System.Text;

namespace RCDS.Web.Laboratory;

/// <summary>Builds the plain-text reproducibility record shown under each RCDS-013 calculation.</summary>
public static class Rcds013Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-013 planning explorer (finite strict orders, insertion rule D4, named elements). "
        + "Planning only: Revise/defer, no target selected, not activated, not independently reviewed. "
        + "Finite illustration, not proof; no claim about time, memory, observers, physical causation or spacetime.";

    /// <summary>Builds the record for the single-step explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds013StepResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Build(
            request,
            "One realized outcome, its result and what each access leaves open",
            [
                $"elements: {result.Step.Original.Size}",
                "original: " + Rcds013Laboratory.Relations(result.Step.Original),
                "outcome: " + Rcds013Laboratory.Pair(result.Step.Token),
                "result: " + Rcds013Laboratory.Relations(result.Step.Result),
                "created pairs: " + Rcds013Laboratory.Pairs(result.Created),
                "structure changed: " + YesNo(result.Step.ChangesStructure),
                $"reading from {Rcds013Laboratory.Element(result.Mark)} before: " + Rcds013Laboratory.Reading(result.Before),
                $"reading from {Rcds013Laboratory.Element(result.Mark)} after: " + Rcds013Laboratory.Reading(result.After),
                .. result.Access.Select(row => row.Steps is null
                    ? $"{row.Access}: not applicable, the step changed nothing"
                    : $"{row.Access}: {row.Steps.Count} agreeing steps, {row.Originals} originals, {row.Outcomes.Count} outcomes; change open: {YesNo(row.ChangeIsOpen)}"),
            ]);
    }

    /// <summary>Builds the record for the history explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds013HistoryResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines =
        [
            $"elements: {result.History.Start.Size}",
            "outcomes in order: " + Rcds013Laboratory.Pairs([.. result.History.Tokens]),
            .. result.History.Stages.Select((stage, i) => $"stage {i}: {Rcds013Laboratory.Relations(stage)}"),
            "every step changes the structure: " + YesNo(result.History.IsGenuine),
        ];
        if (result.Access is null)
        {
            lines.Add("access comparison: not applicable, it covers nonempty genuine histories only");
        }
        else
        {
            lines.AddRange(result.Access.Select(row =>
                $"{row.Access}: {row.Histories} agreeing histories, {row.Starts} starts, lengths {string.Join(", ", row.Lengths)}, {row.TokenSets} sets of outcomes, {row.Sequences} sequences"));
            lines.Add("certain precedences, start and set of outcomes known: " + (result.CertainPrecedences.Count == 0
                ? "none"
                : string.Join("; ", result.CertainPrecedences.Select(pair => $"{Rcds013Laboratory.Pair(pair.Earlier)} before {Rcds013Laboratory.Pair(pair.Later)}"))));
        }

        return Build(request, "A sequence of outcomes and what each access leaves open about it", lines);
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
