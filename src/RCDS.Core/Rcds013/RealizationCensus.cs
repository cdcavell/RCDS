namespace RCDS.Core.Rcds013;

/// <summary>One admissible realization: the original, the token and the result of D4.</summary>
/// <param name="Original">The structure before the step, <c>S</c>.</param>
/// <param name="Token">The realized token, <c>r</c>.</param>
/// <param name="Result">The structure after the step, <c>R = T(S, r)</c>.</param>
public sealed record RealizationStep(StrictOrder Original, ElementPair Token, StrictOrder Result)
{
    /// <summary>Whether the result differs from the original as a named structure.</summary>
    public bool ChangesStructure => !Original.Equals(Result);
}

/// <summary>
/// Every strict order on <c>{0, …, n−1}</c> and every admissible realization on them, found by complete enumeration.
/// Recovery questions are answered by listing the realizations that agree with what a decoder is given (D7); no criterion
/// of the packet is used.
/// </summary>
/// <remarks>
/// A census covers one carrier size only. Agreement on it illustrates or refutes a statement; it never proves the
/// statement for other sizes.
/// </remarks>
public sealed class RealizationCensus
{
    /// <summary>The largest carrier that is enumerated.</summary>
    public const int MaxSize = 5;

    private readonly ILookup<StrictOrder, RealizationStep> _byResult;

    private RealizationCensus(int size)
    {
        Size = size;
        Orders = EnumerateOrders(size);
        IReadOnlyList<ElementPair> pairs = Realization.DistinctPairs(size);
        Steps =
        [
            .. from original in Orders
               from token in pairs
               where Realization.IsAdmissible(original, token)
               select new RealizationStep(original, token, Realization.Realize(original, token)),
        ];
        _byResult = Steps.ToLookup(step => step.Result);
    }

    /// <summary>The number of elements of the carrier.</summary>
    public int Size { get; }

    /// <summary>All strict orders on the named carrier.</summary>
    public IReadOnlyList<StrictOrder> Orders { get; }

    /// <summary>All admissible realizations, including those that change nothing.</summary>
    public IReadOnlyList<RealizationStep> Steps { get; }

    /// <summary>Enumerates the census for one carrier size.</summary>
    /// <param name="size">The carrier size, from 1 to <see cref="MaxSize"/>.</param>
    public static RealizationCensus Create(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaxSize);
        return new RealizationCensus(size);
    }

    /// <summary>The fibre of D4 over a result: every realization that produces it (M1).</summary>
    /// <param name="result">The named result, access A2.</param>
    /// <param name="changeKnown">Whether the decoder is also told that the structure changed.</param>
    public IReadOnlyList<RealizationStep> Fibre(StrictOrder result, bool changeKnown)
    {
        return [.. _byResult[result].Where(step => !changeKnown || step.ChangesStructure)];
    }

    /// <summary>
    /// Lists every relation with at most one direction for each pair of elements and keeps the transitive ones. All
    /// <c>3^(n(n−1)/2)</c> candidates are visited.
    /// </summary>
    private static List<StrictOrder> EnumerateOrders(int size)
    {
        List<StrictOrder> orders = [];
        Extend(0, 1, 0);
        return orders;

        void Extend(int u, int v, ulong code)
        {
            if (u >= size - 1)
            {
                if (StrictOrder.FromCode(size, code) is { } order)
                {
                    orders.Add(order);
                }

                return;
            }

            (int nextU, int nextV) = v + 1 < size ? (u, v + 1) : (u + 1, u + 2);
            Extend(nextU, nextV, code);
            Extend(nextU, nextV, code | StrictOrder.Bit(size, u, v));
            Extend(nextU, nextV, code | StrictOrder.Bit(size, v, u));
        }
    }
}
