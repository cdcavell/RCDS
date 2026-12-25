using System.Numerics;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013Expansion.ExpansionSupport;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Phase E4 of the RCDS-013 expansion: rules that read only the order and rules that store part of their history, SH1 to
/// SH7. Local planning statements under C0. "Memory" means a stored item in the state, nothing more.
/// </summary>
public sealed class StoredHistoryTests
{
    private static readonly AugmentedRule _ld = AugmentedRule.LinkedDeletion;

    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, NamedCutoff)];

    /// <summary>
    /// SH1: the three tests, computed separately, agree for every rule and class of starts listed here. Both outcomes occur.
    /// </summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void SH1_three_tests_for_a_hidden_memory_agree(int size)
    {
        AugmentedRule[] rules =
        [
            AugmentedRule.Of(CD), AugmentedRule.Of(SD), AugmentedRule.Of(MD), _ld,
            .. Enumerable.Range(1, 4).Select(AugmentedRule.BudgetedDeletion),
        ];
        StrictOrder[][] classes =
        [
            [.. Orders(size)],
            [.. Orders(size).Where(IsTotal)],
            .. Orders(size).GroupBy(order => order.CoveringPairs().Count).Select(group => group.ToArray()),
            .. Types(size).Select(start => new[] { start }),
        ];
        HashSet<bool> outcomes = [];
        foreach (AugmentedRule rule in rules)
        {
            foreach (StrictOrder[] starts in classes)
            {
                bool memoryFree = IsMemoryFree(rule, starts);
                _ = outcomes.Add(memoryFree);

                // Test 2: equal sets of later token sequences. Test 3: no sequence excludes a past with the same current order.
                IGrouping<StrictOrder, OrderHistory>[] byOrder =
                    [.. starts.SelectMany(start => rule.Histories(start, size * size)).GroupBy(history => history.Result)];
                bool sameFutures = byOrder.All(pasts =>
                    pasts.Select(past => string.Join('|', Futures(rule, past).Order(StringComparer.Ordinal))).Distinct().Count() == 1);
                bool nothingExcluded = byOrder.All(pasts =>
                {
                    HashSet<string>[] futures = [.. pasts.Select(past => Futures(rule, past).ToHashSet())];
                    return futures.SelectMany(future => future).Distinct().All(seen => futures.All(future => future.Contains(seen)));
                });
                Assert.Equal((memoryFree, memoryFree), (sameFutures, nothingExcluded));
            }
        }

        Assert.Equal(size == 2 ? 1 : 2, outcomes.Count);
    }

    [Fact]
    public void SH1_a_named_class_of_starts_can_hide_a_counter()
    {
        AugmentedRule once = AugmentedRule.BudgetedDeletion(1);
        StrictOrder[] starts = [Covers(3, "ab ac"), Covers(3, "bc")];

        Assert.True(IsMemoryFree(once, starts));
        Assert.Equal(TypeOf(Covers(3, "ab")), TypeOf(Covers(3, "bc")));
        Assert.Empty(once.Allowed(Covers(3, "ab"), [T("ac")]));
        Assert.Equal([T("bc")], once.Allowed(Covers(3, "bc"), []));
    }

    /// <summary>SH2 from all orders and from starts with equally many covering pairs.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void SH2_a_budget_is_redundant_only_for_some_classes(int size)
    {
        int most = Orders(size).Max(order => order.CoveringPairs().Count);
        for (int budget = 1; budget <= most + 1; budget++)
        {
            AugmentedRule rule = AugmentedRule.BudgetedDeletion(budget);
            Assert.Equal(most <= budget, IsMemoryFree(rule, Orders(size)));
            Assert.All(Orders(size).GroupBy(order => order.CoveringPairs().Count),
                starts => Assert.True(IsMemoryFree(rule, [.. starts])));
        }
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 114)]
    [InlineData(5, 3550)]
    public void SH3_starts_from_which_linked_deletion_needs_its_stored_token(int size, int failing)
    {
        Assert.Equal(failing, Orders(size).Count(start => !IsMemoryFree(_ld, [start])));
        Assert.Equal(size <= 3, IsMemoryFree(_ld, Orders(size)));
    }

    [Fact]
    public void SH3_one_order_with_two_futures()
    {
        OrderHistory[] histories = [.. _ld.Histories(Chain(4), 6)];
        OrderHistory[] meeting = [.. histories.Where(history => history.Tokens.Count == 2 && history.Result.Equals(Covers(4, "cd")))];
        Assert.Equal(["(0,1) (1,2)", "(1,2) (0,1)"], meeting.Select(Schedule).Order());
        Assert.Equal([T("cd")], _ld.Allowed(meeting.Single(h => h.Tokens[0] == T("ab")).Result, [T("ab"), T("bc")]));
        Assert.Empty(_ld.Allowed(Covers(4, "cd"), [T("bc"), T("ab")]));

        OrderHistory[] complete = [.. histories.Where(history => history.Result.RelatedPairCount == 0)];
        Assert.Equal(["(0,1) (1,2) (2,3)", "(2,3) (1,2) (0,1)"], complete.Select(Schedule).Order());
        Assert.Equal(6, AugmentedRule.Of(CD).Histories(Chain(4), 6).Count(history => history.Result.RelatedPairCount == 0));

        static string Schedule(OrderHistory history) => string.Join(' ', history.Tokens);
    }

    /// <summary>SH4, parts 1 to 4, and the two cycle columns of the table of Phase E4.</summary>
    [Theory]
    [InlineData(1, 0, 0)]
    [InlineData(2, 0, 0)]
    [InlineData(3, 0, 0)]
    [InlineData(4, 18, 0)]
    [InlineData(5, 1150, 100)]
    public void SH4_deletion_that_keeps_components(int size, int oneCycle, int twoCycles)
    {
        foreach (StrictOrder start in Orders(size))
        {
            int cycles = CoverGraph.CycleCount(start);
            ulong covers = start.CoveringCode();
            int components = CoverGraph.ComponentCount(size, covers);
            OrderHistory[] histories = [.. AugmentedRule.Of(SD).Histories(start, size * size)];
            OrderHistory[] ended = [.. histories.Where(history => SD.Tokens(history.Result).Count == 0)];

            Assert.All(ended, history => Assert.Equal(cycles, history.Tokens.Count));
            HashSet<ulong> spanning =
            [
                .. Subsets(covers).Where(kept => CoverGraph.ComponentCount(size, kept) == components
                    && BitOperations.PopCount(kept) == size - components),
            ];
            Assert.True(spanning.SetEquals(ended.Select(history => history.Result.CoveringCode())));
            Assert.Equal(cycles >= 1, spanning.Count >= 2);
            Assert.Equal(cycles >= 2, histories.GroupBy(history => history.Result).Any(group => group.Count() > 1));
            if (covers != 0)
            {
                IReadOnlySet<StrictOrder> anyDeletion = Steps(CD, size).ReachableFrom(start);
                Assert.Contains(StrictOrder.WithoutRelations(size), anyDeletion);
                Assert.DoesNotContain(histories, history => history.Result.RelatedPairCount == 0);
                Assert.True(histories.Select(history => history.Result).ToHashSet().IsProperSubsetOf(anyDeletion));
            }
        }

        Assert.Equal(
            (oneCycle, twoCycles),
            (Orders(size).Count(order => CoverGraph.CycleCount(order) >= 1), Orders(size).Count(order => CoverGraph.CycleCount(order) >= 2)));
    }

    /// <summary>SH5, parts 1 to 3: which sets of covering pairs can go, in which orders, and when histories meet.</summary>
    [Theory]
    [InlineData(1, 1)]
    [InlineData(2, 3)]
    [InlineData(3, 13)]
    [InlineData(4, 61)]
    [InlineData(5, 321)]
    public void SH5_deletion_at_a_minimal_element(int size, int neverMeeting)
    {
        int count = 0;
        foreach (StrictOrder start in Orders(size))
        {
            ulong covers = start.CoveringCode();
            IReadOnlyList<ElementPair> pairs = start.CoveringPairs();
            Dictionary<ulong, HashSet<string>> found = [];
            foreach (OrderHistory history in AugmentedRule.Of(MD).Histories(start, size * size))
            {
                ulong deleted = BitsOf(size, history.Tokens);
                if (!found.TryGetValue(deleted, out HashSet<string>? schedules))
                {
                    found[deleted] = schedules = [];
                }

                Assert.True(schedules.Add(string.Join(' ', history.Tokens)));
            }

            HashSet<ulong> closed =
            [
                .. Subsets(covers).Where(deleted => StrictOrder.PairsOf(size, deleted).All(pair =>
                    pairs.All(lower => lower.Second != pair.First || (deleted & Bit(start, lower)) != 0))),
            ];
            Assert.True(closed.SetEquals(found.Keys));
            foreach ((ulong deleted, HashSet<string> schedules) in found)
            {
                Assert.True(schedules.SetEquals(LinearExtensions(StrictOrder.PairsOf(size, deleted), [])));
            }

            bool relatedFormChain = Enumerable.Range(0, size).Where(u => start.DownSet(u) != 1 << u || start.UpSet(u) != 1 << u).ToArray()
                is var related && related.All(u => related.All(v => start.PrecedesOrEquals(u, v) || start.PrecedesOrEquals(v, u)));
            bool meets = found.Values.Any(schedules => schedules.Count > 1);
            Assert.Equal(!relatedFormChain, meets);
            count += meets ? 0 : 1;
        }

        Assert.Equal(neverMeeting, count);

        // The orderings in which each (w, x) comes before (x, y).
        static IEnumerable<string> LinearExtensions(IReadOnlyList<ElementPair> left, ElementPair[] used)
        {
            return left.Count == 0
                ? [string.Join(' ', used)]
                : left.Where(next => left.All(other => other.Second != next.First))
                    .SelectMany(next => LinearExtensions([.. left.Where(other => other != next)], [.. used, next]));
        }
    }

    /// <summary>SH5, part 4, and the last column of the table of Phase E4.</summary>
    [Theory]
    [InlineData(1, 1, 0, 0)]
    [InlineData(2, 2, 0, 1)]
    [InlineData(3, 12, 0, 7)]
    [InlineData(4, 98, 48, 73)]
    [InlineData(5, 1440, 720, 2071)]
    public void SH5_the_last_event_under_MD(int size, int none, int one, int several)
    {
        int[] counts = new int[3];
        foreach (StrictOrder result in Orders(size))
        {
            OrderStep[] last = [.. Steps(MD, size).EndingAt(result)];
            Assert.True(last.Select(step => step.Token.Removed).ToHashSet().SetEquals(
                SuitablePairs(result).Where(pair => (result.MinimalElements() & (1 << pair.First)) != 0)));
            if (last.Length == 1)
            {
                Assert.Empty(Steps(MD, size).EndingAt(last[0].Start));
            }

            counts[Math.Min(last.Length, 2)]++;
        }

        Assert.Equal([none, one, several], counts);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void SH5_and_SH6_deletions_from_a_total_order(int size)
    {
        OrderHistory[] md = [.. AugmentedRule.Of(MD).Histories(Chain(size), size)];
        OrderHistory[] cd = [.. AugmentedRule.Of(CD).Histories(Chain(size), size)];
        Assert.Equal((size, 1 << (size - 1)), (Reached(md), Reached(cd)));

        // SH6: the type of the final order fixes the MD history, and its length is a count. One total order is enough,
        // because the rule commutes with renaming and a total order has no other symmetry.
        Assert.Equal(md.Length, md.Select(history => TypeOf(history.Result)).Distinct().Count());
        Assert.All(md, history => Assert.Equal(size - 1 - history.Result.CoveringPairs().Count, history.Tokens.Count));
        Assert.Equal(size >= 3, cd.Where(history => history.Tokens.Count == 1)
            .GroupBy(history => TypeOf(history.Result)).Any(group => group.Count() > 1));

        static int Reached(OrderHistory[] histories) => histories.Select(history => history.Result).Distinct().Count();
    }

    /// <summary>SH6: the number of labeled total orders that remain possible, from the labeled final order and from its type.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void SH6_names_are_lost(int size)
    {
        OrderHistory[] histories = [.. Orders(size).Where(IsTotal).SelectMany(start => AugmentedRule.Of(MD).Histories(start, size))];
        Assert.All(histories.GroupBy(history => history.Result), compatible =>
        {
            int k = Assert.Single(compatible.Select(history => history.Tokens.Count).Distinct());
            Assert.Equal(k <= size - 2 ? Factorial(k) : Factorial(size), compatible.Select(history => history.Start).Distinct().Count());
        });
        Assert.All(histories.GroupBy(history => TypeOf(history.Result)),
            compatible => Assert.Equal(Factorial(size), compatible.Select(history => history.Start).Distinct().Count()));
    }

    [Fact]
    public void The_same_final_order_means_different_things_under_two_rules()
    {
        StrictOrder first = Covers(4, "ab bc ad");
        StrictOrder second = Covers(4, "ac ad bc");
        Assert.Equal(T("dc"), Assert.Single(Steps(CD, 4).EndingAt(first)).Token);
        Assert.Empty(Steps(MD, 4).EndingAt(first));
        Assert.Equal(T("bd"), Assert.Single(Steps(CD, 4).EndingAt(second)).Token);
        Assert.Equal(T("bd"), Assert.Single(Steps(MD, 4).EndingAt(second)).Token);
    }

    [Fact]
    public void SH7_waiting_is_a_step_and_not_a_change()
    {
        AugmentedRule rule = AugmentedRule.Of(OrderRule.DeletionWithWaiting);
        OrderHistory[] histories = [.. rule.Histories(Covers(3, "ab ac"), 4)];

        Assert.Contains(histories, history => history.Tokens.Count == 4 && history.Result.Equals(history.Start));
        Assert.Equal([2, 3, 4], histories.Where(history => history.Result.RelatedPairCount == 0)
            .Select(history => history.Tokens.Count).Distinct().Order());
        Assert.True(IsMemoryFree(rule, Orders(3), maxSteps: 3));
    }

    /// <summary>The classification table: reversible steps, steps without change and dead ends, for rules on orders.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void The_classification_of_steps(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD, MD, SD, RW, OrderRule.DeletionWithWaiting, OrderRule.PairDeletionWithReclosure })
        {
            RuleCensus census = Steps(rule, size);
            Dictionary<StrictOrder, IReadOnlySet<StrictOrder>> reachable = Orders(size).ToDictionary(order => order, census.ReachableFrom);
            foreach (OrderStep step in census.Steps)
            {
                bool unchanged = step.Token.IsWait
                    || (rule == OrderRule.PairDeletionWithReclosure && (step.Start.CoveringCode() & Bit(step.Start, step.Token.Removed)) == 0);
                Assert.Equal(unchanged, step.Start.Equals(step.Result));
                Assert.Equal(rule == RW ? OrderRule.IsCoverPreserving(step) : unchanged, reachable[step.Result].Contains(step.Start));
            }

            Assert.All(Orders(size), order => Assert.Equal(
                rule != OrderRule.DeletionWithWaiting && (rule == SD ? CoverGraph.CycleCount(order) == 0 : order.RelatedPairCount == 0),
                !census.From(order).Any()));
        }
    }

    /// <summary>The classification table for the two rules with a stored item: when nothing more is allowed.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    public void The_dead_ends_of_BD_and_LD_depend_on_the_stored_item(int size)
    {
        foreach (StrictOrder start in Orders(size))
        {
            Assert.All(AugmentedRule.BudgetedDeletion(2).Histories(start, size * size), history => Assert.Equal(
                history.Result.RelatedPairCount == 0 || history.Tokens.Count == 2,
                AugmentedRule.BudgetedDeletion(2).Allowed(history.Result, history.Tokens).Count == 0));
            Assert.All(_ld.Histories(start, size * size), history =>
            {
                bool nothingMeets = history.Tokens.Count > 0 && history.Result.CoveringPairs().All(pair =>
                    !new[] { pair.First, pair.Second }.Intersect([history.Tokens[^1].Removed.First, history.Tokens[^1].Removed.Second]).Any());
                Assert.Equal(
                    history.Result.RelatedPairCount == 0 || nothingMeets, _ld.Allowed(history.Result, history.Tokens).Count == 0);
            });
        }
    }

    /// <summary>GD read through its order: from three elements on, one order allows different arcs.</summary>
    [Theory]
    [InlineData(2, true)]
    [InlineData(3, true)]
    [InlineData(3, false)]
    public void GD_stores_more_than_its_order(int size, bool onlyReduced)
    {
        ulong everyPair = StrictOrder.CodeOf(size, Realization.DistinctPairs(size));
        (ulong Arcs, StrictOrder Order)[] states =
        [
            .. Subsets(everyPair).Select(arcs => (arcs, GeneratorDeletion.OrderOf(size, arcs)))
                .Where(state => state.Item2 is not null)
                .Select(state => (state.arcs, state.Item2!))
                .Where(state => !onlyReduced || state.arcs == state.Item2!.CoveringCode()),
        ];
        bool orderFixesTokens = states.GroupBy(state => state.Order).All(group => group.Count() == 1);
        Assert.Equal(onlyReduced, orderFixesTokens);
    }

    /// <summary>Test 1 of SH1: histories with the same current order allow the same next tokens.</summary>
    private static bool IsMemoryFree(AugmentedRule rule, IReadOnlyList<StrictOrder> starts, int maxSteps = 64)
    {
        Dictionary<StrictOrder, ulong> allowed = [];
        foreach (OrderHistory history in starts.SelectMany(start => rule.Histories(start, maxSteps)))
        {
            ulong next = BitsOf(history.Result.Size, rule.Allowed(history.Result, history.Tokens));
            if (!allowed.TryAdd(history.Result, next) && allowed[history.Result] != next)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Every sequence of tokens that can follow a history, the empty one included.</summary>
    private static List<string> Futures(AugmentedRule rule, OrderHistory past)
    {
        List<string> found = [""];
        foreach (StepToken token in rule.Allowed(past.Result, past.Tokens))
        {
            OrderHistory longer = new(past.Start, [.. past.Tokens, token], CD.Apply(past.Result, token));
            found.AddRange(Futures(rule, longer).Select(rest => $"{token} {rest}"));
        }

        return found;
    }
}
