using System.Collections.Concurrent;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013.Support;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Shared notation and enumerations for the tests of the RCDS-013 expansion (issue #325). The record is
/// docs/rcds-013-expansion-preliminary-definitions.md. The maintainer chose C0 for the expansion, so there is no selected
/// target, activation or proof obligation: these tests compare local planning statements with direct enumeration on small
/// carriers. They can refute a statement; they prove nothing for larger carriers.
/// </summary>
internal static class ExpansionSupport
{
    /// <summary>The largest carrier for tests that enumerate every named order.</summary>
    public const int NamedCutoff = 5;

    private static readonly ConcurrentDictionary<(string, int), Lazy<RuleCensus>> _censuses = new();
    private static readonly ConcurrentDictionary<int, Lazy<IReadOnlyList<StrictOrder>>> _types = new();
    private static readonly ConcurrentDictionary<StrictOrder, ulong> _typeCodes = new();
    private static readonly ConcurrentDictionary<(StrictOrder, int), (int, ulong, int)> _views = new();

    public static OrderRule CD => OrderRule.CoverDeletion;

    public static OrderRule RD => OrderRule.PairDeletion;

    public static OrderRule SD => OrderRule.StateDependentDeletion;

    public static OrderRule MD => OrderRule.MinimalDeletion;

    public static OrderRule RW => OrderRule.Rewiring;

    /// <summary>Every named order on one carrier.</summary>
    public static IReadOnlyList<StrictOrder> Orders(int size)
    {
        return Census(size).Orders;
    }

    /// <summary>One order of each isomorphism type.</summary>
    public static IReadOnlyList<StrictOrder> Types(int size)
    {
        return _types.GetOrAdd(size, n => new Lazy<IReadOnlyList<StrictOrder>>(() => OrderTypes.All(n))).Value;
    }

    /// <summary>Every step of a rule from every named order: the class of unrestricted starts.</summary>
    public static RuleCensus Steps(OrderRule rule, int size)
    {
        return _censuses.GetOrAdd((rule.Name, size), _ => new Lazy<RuleCensus>(() => new RuleCensus(rule, Orders(size)))).Value;
    }

    /// <summary>The order with exactly the listed covering pairs, the notation of Phases E3 to E5.</summary>
    public static StrictOrder Covers(int size, string pairs)
    {
        StrictOrder? order = StrictOrder.Generate(size, Ps(pairs));
        Assert.NotNull(order);
        Assert.Equal(Code(size, pairs), order.CoveringCode());
        return order;
    }

    /// <summary>The total order on a carrier with <c>a</c> lowest.</summary>
    public static StrictOrder Chain(int size)
    {
        return StrictOrder.FromRelatedPairs(size, [.. Realization.DistinctPairs(size).Where(pair => pair.First < pair.Second)]);
    }

    public static bool IsTotal(StrictOrder order)
    {
        return order.RelatedPairCount == order.Size * (order.Size - 1) / 2;
    }

    /// <summary>A deletion written <c>ab</c>, or a rewiring written <c>ab>cd</c>.</summary>
    public static StepToken T(string token)
    {
        return token.Length == 2 ? new StepToken(P(token)) : new StepToken(P(token[..2]), P(token[3..]));
    }

    public static StrictOrder Run(OrderRule rule, StrictOrder start, params string[] tokens)
    {
        return tokens.Aggregate(start, (order, token) => rule.Apply(order, T(token)));
    }

    public static ulong Bit(StrictOrder order, ElementPair pair)
    {
        return StrictOrder.Bit(order.Size, pair.First, pair.Second);
    }

    public static ulong BitsOf(int size, IEnumerable<StepToken> tokens)
    {
        return StrictOrder.CodeOf(size, tokens.Select(token => token.Removed));
    }

    /// <summary>The isomorphism type as a canonical code.</summary>
    public static ulong TypeOf(StrictOrder order)
    {
        return _typeCodes.GetOrAdd(order, static value => value.CanonicalCode());
    }

    /// <summary>The pointed reading <c>O_h</c> up to renaming.</summary>
    public static (int VisibleCount, ulong Relation, int Marks) View(StrictOrder order, int mark)
    {
        return _views.GetOrAdd((order, mark), static key => HorizonReading.ReadFrom(key.Item1, key.Item2).Unnamed());
    }

    /// <summary>The pairs of distinct elements that are not related in either direction, in both orientations.</summary>
    public static IEnumerable<ElementPair> IncomparablePairs(StrictOrder order)
    {
        return Realization.DistinctPairs(order.Size)
            .Where(pair => !order.Precedes(pair.First, pair.Second) && !order.Precedes(pair.Second, pair.First));
    }

    /// <summary>
    /// The criterion of TS3(2) as stated: incomparable <c>x, y</c> such that no covering pair <c>(a, b)</c> has
    /// <c>a ⪯ x</c> and <c>y ⪯ b</c>.
    /// </summary>
    public static bool IsSuitable(StrictOrder order, ElementPair pair)
    {
        return !order.PrecedesOrEquals(pair.First, pair.Second) && !order.PrecedesOrEquals(pair.Second, pair.First)
            && !order.CoveringPairs().Any(cover =>
                order.PrecedesOrEquals(cover.First, pair.First) && order.PrecedesOrEquals(pair.Second, cover.Second));
    }

    public static IReadOnlyList<ElementPair> SuitablePairs(StrictOrder order)
    {
        return [.. Realization.DistinctPairs(order.Size).Where(pair => IsSuitable(order, pair))];
    }

    /// <summary>The number of orbits of the symmetries of an order on a set of pairs that they preserve.</summary>
    public static int OrbitCount(StrictOrder order, IReadOnlyList<ElementPair> pairs)
    {
        IReadOnlyList<int[]> symmetries = order.Symmetries();
        return pairs
            .Select(pair => symmetries.Min(image => StrictOrder.Bit(order.Size, image[pair.First], image[pair.Second])))
            .Distinct()
            .Count();
    }

    /// <summary>The orderings of a set of distinct tokens that are admissible from a start, with their results.</summary>
    public static IReadOnlyList<(string Schedule, StrictOrder Result)> Schedules(OrderRule rule, StrictOrder start, params string[] tokens)
    {
        List<(string, StrictOrder)> found = [];
        Extend(start, "", tokens);
        return found;

        void Extend(StrictOrder order, string used, string[] left)
        {
            if (left.Length == 0)
            {
                found.Add((used, order));
            }

            foreach (string token in left.Where(token => rule.Tokens(order).Contains(T(token))))
            {
                Extend(rule.Apply(order, T(token)), used.Length == 0 ? token : $"{used} {token}", [.. left.Where(other => other != token)]);
            }
        }
    }

    public static long Factorial(int n)
    {
        return n <= 1 ? 1 : n * Factorial(n - 1);
    }

    /// <summary>Every subset of a bit set, the empty one included.</summary>
    public static IEnumerable<ulong> Subsets(ulong set)
    {
        ulong subset = set;
        while (true)
        {
            yield return subset;
            if (subset == 0)
            {
                yield break;
            }

            subset = (subset - 1) & set;
        }
    }
}
