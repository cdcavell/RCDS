namespace RCDS.Core.Rcds013;

/// <summary>
/// A finite sequence of realizations (D9 and D12), each tested on the structure that the previous one produced. The
/// position in the sequence is an input. It carries no duration, date or physical reading.
/// </summary>
/// <param name="Tokens">The tokens in order of composition.</param>
/// <param name="Stages">The stages <c>S_0, …, S_n</c>, one more than there are tokens.</param>
public sealed record RealizationHistory(IReadOnlyList<ElementPair> Tokens, IReadOnlyList<StrictOrder> Stages)
{
    /// <summary>The starting structure.</summary>
    public StrictOrder Start => Stages[0];

    /// <summary>The structure after the last step, equal to the start for the empty history.</summary>
    public StrictOrder Result => Stages[^1];

    /// <summary>The number of steps.</summary>
    public int Length => Tokens.Count;

    /// <summary>Whether every step changes the structure (D9). The empty history is genuine.</summary>
    public bool IsGenuine => Enumerable.Range(0, Length).All(i => !Stages[i].Equals(Stages[i + 1]));

    /// <summary>Composes the steps, or returns <c>null</c> if some token is not admissible at its own stage.</summary>
    public static RealizationHistory? Compose(StrictOrder start, params ElementPair[] tokens)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(tokens);
        List<StrictOrder> stages = [start];
        foreach (ElementPair token in tokens)
        {
            if (!Realization.IsAdmissible(stages[^1], token))
            {
                return null;
            }

            stages.Add(Realization.Realize(stages[^1], token));
        }

        return new RealizationHistory([.. tokens], stages);
    }

    /// <summary>
    /// Lists every genuine history from a start, the empty one first, by depth-first search over all tokens that change
    /// the current stage. The search ends because each genuine step enlarges a finite relation.
    /// </summary>
    public static IEnumerable<RealizationHistory> AllGenuine(StrictOrder start)
    {
        ArgumentNullException.ThrowIfNull(start);
        return Extend(new RealizationHistory([], [start]));
    }

    private static IEnumerable<RealizationHistory> Extend(RealizationHistory history)
    {
        yield return history;
        foreach (ElementPair token in Realization.DistinctPairs(history.Start.Size))
        {
            if (!Realization.IsAdmissible(history.Result, token))
            {
                continue;
            }

            StrictOrder next = Realization.Realize(history.Result, token);
            if (next.Equals(history.Result))
            {
                continue;
            }

            foreach (RealizationHistory longer in Extend(new RealizationHistory(
                [.. history.Tokens, token], [.. history.Stages, next])))
            {
                yield return longer;
            }
        }
    }
}
