using RCDS.Core.Rcds013;

namespace RCDS.Core.Rcds013Expansion;

/// <summary>
/// Every step of one rule from a declared list of starts. Recovery questions are answered by listing the steps that agree
/// with what a decoder is given; no criterion of the record is used.
/// </summary>
/// <remarks>
/// A census covers one list of starts only. Agreement on it illustrates or refutes a statement; it never proves the
/// statement for other carriers.
/// </remarks>
public sealed class RuleCensus
{
    private readonly ILookup<StrictOrder, OrderStep> _byStart;
    private readonly ILookup<StrictOrder, OrderStep> _byResult;

    /// <summary>Enumerates the steps.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="starts">The declared starts, without repetition.</param>
    public RuleCensus(OrderRule rule, IReadOnlyList<StrictOrder> starts)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(starts);
        Rule = rule;
        Starts = starts;
        Steps = [.. starts.SelectMany(rule.Steps)];
        _byStart = Steps.ToLookup(step => step.Start);
        _byResult = Steps.ToLookup(step => step.Result);
    }

    /// <summary>The rule.</summary>
    public OrderRule Rule { get; }

    /// <summary>The declared starts.</summary>
    public IReadOnlyList<StrictOrder> Starts { get; }

    /// <summary>All steps from the declared starts.</summary>
    public IReadOnlyList<OrderStep> Steps { get; }

    /// <summary>The steps from one start.</summary>
    public IEnumerable<OrderStep> From(StrictOrder start)
    {
        return _byStart[start];
    }

    /// <summary>The steps that end at one result.</summary>
    public IEnumerable<OrderStep> EndingAt(StrictOrder result)
    {
        return _byResult[result];
    }

    /// <summary>The orders reached from one order by any number of steps, itself included.</summary>
    public IReadOnlySet<StrictOrder> ReachableFrom(StrictOrder start)
    {
        return Closure(start, order => _byStart[order].Select(step => step.Result));
    }

    /// <summary>The orders from which one order is reached by any number of steps, itself included.</summary>
    public IReadOnlySet<StrictOrder> Reaching(StrictOrder result)
    {
        return Closure(result, order => _byResult[order].Select(step => step.Start));
    }

    private static HashSet<StrictOrder> Closure(StrictOrder origin, Func<StrictOrder, IEnumerable<StrictOrder>> next)
    {
        HashSet<StrictOrder> found = [origin];
        Stack<StrictOrder> open = new(found);
        while (open.TryPop(out StrictOrder? order))
        {
            foreach (StrictOrder neighbour in next(order).Where(found.Add))
            {
                open.Push(neighbour);
            }
        }

        return found;
    }
}
