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
    private readonly HashSet<StrictOrder> _declared;
    private readonly Lazy<ILookup<StrictOrder, StrictOrder>> _predecessors;

    /// <summary>Enumerates the steps.</summary>
    /// <param name="rule">The rule.</param>
    /// <param name="starts">The declared starts, without repetition.</param>
    public RuleCensus(OrderRule rule, IReadOnlyList<StrictOrder> starts)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(starts);
        Rule = rule;
        Starts = [.. starts];
        Steps = [.. Starts.SelectMany(rule.Steps)];
        _byStart = Steps.ToLookup(step => step.Start);
        _byResult = Steps.ToLookup(step => step.Result);
        _declared = [.. Starts];
        _predecessors = new Lazy<ILookup<StrictOrder, StrictOrder>>(() => Closure(Starts, Successors)
            .SelectMany(order => Successors(order).Select(next => (Start: order, Result: next)))
            .ToLookup(step => step.Result, step => step.Start));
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

    /// <summary>The single steps from the declared starts that end at one result.</summary>
    public IEnumerable<OrderStep> EndingAt(StrictOrder result)
    {
        return _byResult[result];
    }

    /// <summary>
    /// The orders reached from one order by any number of steps of the rule, itself included. Orders on the way need not be
    /// declared starts.
    /// </summary>
    public IReadOnlySet<StrictOrder> ReachableFrom(StrictOrder start)
    {
        ArgumentNullException.ThrowIfNull(start);
        return Closure([start], Successors);
    }

    /// <summary>
    /// The declared starts from which one order is reached by any number of steps of the rule. Orders on the way need not be
    /// declared starts. The order itself is included exactly when it is a declared start, by the empty history.
    /// </summary>
    public IReadOnlySet<StrictOrder> Reaching(StrictOrder result)
    {
        ArgumentNullException.ThrowIfNull(result);
        HashSet<StrictOrder> found = Closure([result], order => _predecessors.Value[order]);
        found.IntersectWith(_declared);
        return found;
    }

    private IEnumerable<StrictOrder> Successors(StrictOrder order)
    {
        return (_declared.Contains(order) ? _byStart[order] : Rule.Steps(order)).Select(step => step.Result);
    }

    private static HashSet<StrictOrder> Closure(IEnumerable<StrictOrder> origins, Func<StrictOrder, IEnumerable<StrictOrder>> next)
    {
        HashSet<StrictOrder> found = [.. origins];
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
