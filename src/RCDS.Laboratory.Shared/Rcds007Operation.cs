using System.Globalization;
using RCDS.Core.Rcds007;

namespace RCDS.Laboratory.Shared;

/// <summary>The state of an RCDS-007 submission.</summary>
public enum Rcds007State
{
    /// <summary>No field was supplied, so nothing was validated or calculated.</summary>
    Untouched,

    /// <summary>At least one field was not accepted, so nothing was calculated.</summary>
    Rejected,

    /// <summary>Every field was accepted and the result was calculated.</summary>
    Evaluated,
}

/// <summary>An evaluated result with everything a host presents about it.</summary>
/// <param name="Result">The exact result.</param>
/// <param name="Descriptions">The seven descriptions of the result, in display order.</param>
/// <param name="Record">The plain-text reproducibility record.</param>
public sealed record Rcds007Evaluation(Rcds007ClockResult Result, IReadOnlyList<Rcds007Description> Descriptions, string Record);

/// <summary>The outcome of one RCDS-007 submission. Only an evaluated outcome has a result and a record.</summary>
public sealed class Rcds007Outcome
{
    private Rcds007Outcome(Rcds007State state, Rcds007Evaluation? evaluation)
    {
        State = state;
        Evaluation = evaluation;
    }

    /// <summary>Gets the state of the submission.</summary>
    public Rcds007State State { get; }

    /// <summary>Gets the evaluation, or <see langword="null"/> unless the state is <see cref="Rcds007State.Evaluated"/>.</summary>
    public Rcds007Evaluation? Evaluation { get; }

    internal static Rcds007Outcome Untouched { get; } = new(Rcds007State.Untouched, null);

    internal static Rcds007Outcome Rejected { get; } = new(Rcds007State.Rejected, null);

    internal static Rcds007Outcome Evaluated(Rcds007Evaluation evaluation) => new(Rcds007State.Evaluated, evaluation);
}

/// <summary>Validates one RCDS-007 submission and evaluates it only when every field is accepted.</summary>
public static class Rcds007Operation
{
    /// <summary>Runs the operation once for a submission.</summary>
    /// <param name="submission">
    /// A fresh submission that declares <see cref="Rcds007Fields.Names"/>. It collects the errors and keeps the accepted
    /// raw values for redisplay.
    /// </param>
    /// <param name="request">
    /// Builds the host's request text for the record from the kept values. It is called only after every field is accepted.
    /// </param>
    /// <returns>The outcome.</returns>
    public static Rcds007Outcome Run(LaboratorySubmission submission, Func<string> request)
    {
        ArgumentNullException.ThrowIfNull(submission);
        ArgumentNullException.ThrowIfNull(request);

        if (!submission.Submitted)
        {
            return Rcds007Outcome.Untouched;
        }

        // Every field is read even after a rejection, so that all errors are reported together in field order.
        _ = TryIndex(submission, Rcds007Fields.Reading, out int reading);
        _ = TryIndex(submission, Rcds007Fields.Zero, out int zero);
        _ = TryIndex(submission, Rcds007Fields.Compare, out int compare);
        _ = submission.TryChoice(
            Rcds007Fields.Clock.Name,
            Rcds007Fields.Clock.ErrorLabel,
            [.. Rcds007Fields.ClockChoices.Select(choice => choice.Value)],
            out string clock);
        if (!submission.IsValid)
        {
            return Rcds007Outcome.Rejected;
        }

        Rcds007ClockResult result = Rcds007RelationalClock.Evaluate(reading, zero, compare, int.Parse(clock, CultureInfo.InvariantCulture));
        return Rcds007Outcome.Evaluated(new Rcds007Evaluation(
            result,
            Rcds007Descriptions.For(result),
            Rcds007Reproducibility.For(request(), result)));
    }

    private static bool TryIndex(LaboratorySubmission submission, Rcds007Field field, out int index)
    {
        bool accepted = submission.TryInteger(field.Name, field.ErrorLabel, Rcds007Limits.MaxQuarterTurnIndex, out long value);
        index = (int)value;
        return accepted;
    }
}
