using System.Globalization;
using RCDS.Core.Rcds013;

namespace RCDS.Core.Rcds013Expansion;

/// <summary>
/// A token of one of the rules in the RCDS-013 expansion record: a pair that is deleted and, for rewiring, a pair that is
/// inserted. The definitions are in docs/rcds-013-expansion-preliminary-definitions.md.
/// </summary>
/// <param name="Removed">The deleted pair, written <c>p</c> in the record.</param>
/// <param name="Inserted">The inserted pair, written <c>q</c>, or <c>null</c> for a deletion.</param>
public readonly record struct StepToken(ElementPair Removed, ElementPair? Inserted = null)
{
    /// <summary>The token <i>wait</i> of the control rule WD. It names no pair of distinct elements.</summary>
    public static StepToken Wait => default;

    /// <summary>Whether this is the token <see cref="Wait"/>.</summary>
    public bool IsWait => Removed.First == Removed.Second && Inserted is null;

    /// <inheritdoc />
    public override string ToString()
    {
        return IsWait
            ? "wait"
            : string.Create(CultureInfo.InvariantCulture, $"{Removed}{(Inserted is { } inserted ? $"->{inserted}" : "")}");
    }
}

/// <summary>One admissible step: the start, the token and the result.</summary>
/// <param name="Start">The order before the step.</param>
/// <param name="Token">The token, supplied by the caller.</param>
/// <param name="Result">The order after the step.</param>
public sealed record OrderStep(StrictOrder Start, StepToken Token, StrictOrder Result);

/// <summary>A finite sequence of tokens with its two endpoints (TD5). The empty history has equal endpoints.</summary>
/// <param name="Start">The order before the first token.</param>
/// <param name="Tokens">The tokens in the order in which they were applied.</param>
/// <param name="Result">The order after the last token.</param>
public sealed record OrderHistory(StrictOrder Start, IReadOnlyList<StepToken> Tokens, StrictOrder Result);
