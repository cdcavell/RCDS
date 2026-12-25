using RCDS.Core.Rcds013;

namespace RCDS.Core.Rcds013Expansion;

/// <summary>
/// A rule whose allowed tokens may depend on the tokens already used (Phase E4). The state is the current order together
/// with that list, and every history starts with an empty list. What a rule reads is stated on each member.
/// </summary>
public sealed class AugmentedRule
{
    private readonly OrderRule _effect;
    private readonly Func<StrictOrder, IReadOnlyList<StepToken>, StepToken, bool> _isAllowed;

    private AugmentedRule(string name, OrderRule effect, Func<StrictOrder, IReadOnlyList<StepToken>, StepToken, bool> isAllowed)
    {
        Name = name;
        _effect = effect;
        _isAllowed = isAllowed;
    }

    /// <summary>LD: after the first step, only covering pairs that share an element with the last deleted pair. Reads the last token.</summary>
    public static AugmentedRule LinkedDeletion { get; } = new(
        "LD", OrderRule.CoverDeletion, static (_, past, token) => past.Count == 0 || SharesElement(past[^1].Removed, token.Removed));

    /// <summary>The label used in the record.</summary>
    public string Name { get; }

    /// <summary>BD: every covering pair while fewer than <paramref name="budget"/> steps have occurred. Reads the number of steps.</summary>
    public static AugmentedRule BudgetedDeletion(int budget)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(budget, 1);
        return new AugmentedRule($"BD({budget})", OrderRule.CoverDeletion, (_, past, _) => past.Count < budget);
    }

    /// <summary>A rule that ignores the list and reads the current order only.</summary>
    public static AugmentedRule Of(OrderRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return new AugmentedRule(rule.Name, rule, static (_, _, _) => true);
    }

    /// <summary>The tokens allowed next, given the current order and the tokens already used.</summary>
    public IReadOnlyList<StepToken> Allowed(StrictOrder current, IReadOnlyList<StepToken> past)
    {
        ArgumentNullException.ThrowIfNull(past);
        return [.. _effect.Tokens(current).Where(token => _isAllowed(current, past, token))];
    }

    /// <summary>
    /// Every history from a start, the empty one included, in depth-first order. Rules without a bound on the number of steps
    /// need <paramref name="maxSteps"/>; the list is then complete only up to that length.
    /// </summary>
    public IEnumerable<OrderHistory> Histories(StrictOrder start, int maxSteps)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentOutOfRangeException.ThrowIfNegative(maxSteps);
        return Extend(new OrderHistory(start, [], start), maxSteps);
    }

    private IEnumerable<OrderHistory> Extend(OrderHistory history, int remaining)
    {
        yield return history;
        if (remaining == 0)
        {
            yield break;
        }

        foreach (StepToken token in Allowed(history.Result, history.Tokens))
        {
            OrderHistory longer = new(history.Start, [.. history.Tokens, token], _effect.Apply(history.Result, token));
            foreach (OrderHistory extended in Extend(longer, remaining - 1))
            {
                yield return extended;
            }
        }
    }

    private static bool SharesElement(ElementPair first, ElementPair second)
    {
        return first.First == second.First || first.First == second.Second
            || first.Second == second.First || first.Second == second.Second;
    }
}
