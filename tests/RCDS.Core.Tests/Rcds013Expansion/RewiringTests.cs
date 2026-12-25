using System.Numerics;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013.Support;
using static RCDS.Core.Tests.Rcds013Expansion.ExpansionSupport;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Phase E3 of the RCDS-013 expansion: rewiring, competing histories and inferred precedence, RH1 to RH7. Local planning
/// statements under C0. Position in a schedule is an input; nothing here derives a time or a cause.
/// </summary>
public sealed class RewiringTests
{
    public static TheoryData<int> Sizes => [2, 3, 4, 5];

    [Theory]
    [MemberData(nameof(Sizes))]
    public void RH1_the_exchange_of_a_cover_with_its_reverse_is_always_admissible(int size)
    {
        Assert.All(Orders(size), order => Assert.All(order.CoveringPairs(), pair =>
            Assert.Contains(new StepToken(pair, new ElementPair(pair.Second, pair.First)), RW.Tokens(order))));
    }

    [Fact]
    public void RH1_each_check_is_needed()
    {
        Assert.DoesNotContain(T("ab>cb"), RW.Tokens(Covers(3, "ab bc")));
        Assert.Null(StrictOrder.Generate(3, Ps("bc cb")));

        StrictOrder implied = Covers(4, "ab ac bd");
        Assert.DoesNotContain(T("ac>ad"), RW.Tokens(implied));
        Assert.True(OrderRule.WithoutCover(implied, P("ac")).Precedes(0, 3));

        Assert.DoesNotContain(T("ab>ab"), RW.Tokens(Covers(3, "ab bc")));
        Assert.Equal(Order(4, "ab bc ac"), Run(RW, Covers(4, "ab cd"), "cd>bc"));
        Assert.False(StrictOrder.IsStrictOrder(4, Code(4, "ab bc")));

        // The checks refer to S_p: a ≺ c holds in S, but not once ab is deleted.
        Assert.Contains(T("ab>ac"), RW.Tokens(Covers(3, "ab bc")));
        Assert.True(Covers(3, "ab bc").Precedes(0, 2));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void RH2_the_reverse_token_restores_the_start_only_for_cover_preserving_steps(int size)
    {
        HashSet<(StrictOrder, StepToken)> seen = [];
        foreach (OrderStep step in Steps(RW, size).Steps)
        {
            StepToken reverse = new(step.Token.Inserted!.Value, step.Token.Removed);
            Assert.Equal(OrderRule.IsCoverPreserving(step), RW.Apply(step.Result, reverse).Equals(step.Start));
            if (OrderRule.IsCoverPreserving(step))
            {
                Assert.True(seen.Add((step.Result, step.Token)));
            }
        }
    }

    [Fact]
    public void RH2_a_result_and_its_token_list_can_leave_or_settle_the_start()
    {
        StrictOrder result = Covers(4, "ac cd");
        StrictOrder[] one = [.. Steps(RW, 4).EndingAt(result).Where(step => step.Token == T("ab>cd")).Select(step => step.Start)];
        Assert.Contains(Covers(4, "ab ac"), one);
        Assert.Contains(Covers(4, "ab ac ad"), one);

        OrderStep[] two =
        [
            .. Steps(RW, 4).EndingAt(result).Where(step => step.Token == T("ab>cd"))
                .SelectMany(step => Steps(RW, 4).EndingAt(step.Start)).Where(step => step.Token == T("db>ad")),
        ];
        Assert.Equal(Covers(4, "ab ac db"), Assert.Single(two).Start);
        Assert.Equal(Covers(4, "ab ac ad"), two[0].Result);
    }

    /// <summary>RH3, parts 1 and 2: any two admissible deletions under CD, RD and SD.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void RH3_deletions_commute_whenever_both_orders_are_admissible(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD, SD })
        {
            (int same, int different, int oneOrder, int neither) = Pairs(rule, size, out _);
            Assert.Equal((0, 0), (different, oneOrder));
            Assert.True(rule == SD || neither == 0);
            Assert.True(size < 3 || rule == SD || same > 0);
        }
    }

    [Fact]
    public void RH3_a_deletion_on_a_single_cycle_excludes_the_others()
    {
        StrictOrder cycle = Covers(4, "ac ad bc bd");
        Assert.Equal(4, SD.Tokens(cycle).Count);
        Assert.All(SD.Steps(cycle), step => Assert.Empty(SD.Tokens(step.Result)));
    }

    /// <summary>The table of Phase E3, and RH3, part 3.</summary>
    [Theory]
    [InlineData(2, 2, 0, 0, 0, 0, 0)]
    [InlineData(3, 102, 0, 60, 0, 0, 180)]
    [InlineData(4, 3876, 552, 12180, 984, 2256, 17808)]
    [InlineData(5, 179380, 50880, 1534740, 251160, 464640, 1548780)]
    public void RH3_pairs_of_rewirings(int size, int steps, int coverLosing, int same, int different, int oneOrder, int neither)
    {
        Assert.Equal(
            (steps, coverLosing),
            (Steps(RW, size).Steps.Count, Steps(RW, size).Steps.Count(step => !OrderRule.IsCoverPreserving(step))));
        Assert.Equal((same, different, oneOrder, neither), Pairs(RW, size, out int preservingButDifferent));
        Assert.Equal(0, preservingButDifferent);
    }

    [Fact]
    public void RH3_the_two_failures_from_one_start()
    {
        StrictOrder start = Covers(4, "ab ac ad");
        Assert.Equal(Covers(4, "ad bc bd"), Run(RW, start, "ab>bc", "ac>bd"));
        Assert.Equal(Covers(4, "bc bd"), Run(RW, start, "ac>bd", "ab>bc"));

        Assert.Contains(T("ac>bd"), RW.Tokens(start));
        Assert.DoesNotContain(T("ac>bd"), RW.Tokens(Run(RW, start, "ab>ba")));
        Assert.Equal(Covers(4, "ba bd"), Run(RW, start, "ac>bd", "ab>ba"));
    }

    /// <summary>
    /// RH4 on the whole state graph. The orders with two covering pairs are mutually reachable, every order with more
    /// reaches one of them, and none with at least two reaches fewer.
    /// </summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void RH4_histories_meet(int size)
    {
        RuleCensus census = Steps(RW, size);
        foreach (int count in new[] { 1, 2 })
        {
            HashSet<StrictOrder> level = [.. Orders(size).Where(order => order.CoveringPairs().Count == count)];
            StrictOrder origin = level.First();
            Assert.True(level.SetEquals(census.ReachableFrom(origin)));
            Assert.Equal(
                Orders(size).Where(order => count == 1 ? level.Contains(order) : order.CoveringPairs().Count >= 2).ToHashSet(),
                census.Reaching(origin));
        }
    }

    [Fact]
    public void RH4_different_paths_with_the_same_end()
    {
        StrictOrder start = Covers(3, "ab");
        Assert.Equal(Run(RW, start, "ab>ac"), Run(RW, start, "ab>bc", "bc>ac"));
    }

    /// <summary>
    /// RH5: a rewiring can end at R exactly when R admits a cover-preserving token. Such a token gives a round trip of two
    /// steps from R to itself, so every nonempty history to R can be lengthened.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void RH5_endpoints_never_fix_a_nonempty_history(int size)
    {
        foreach (StrictOrder result in Orders(size))
        {
            OrderStep? preserving = Steps(RW, size).From(result).FirstOrDefault(OrderRule.IsCoverPreserving);
            Assert.Equal(Steps(RW, size).EndingAt(result).Any(), preserving is not null);
            if (preserving is not null)
            {
                StepToken reverse = new(preserving.Token.Inserted!.Value, preserving.Token.Removed);
                Assert.Equal(result, RW.Apply(preserving.Result, reverse));
            }
        }
    }

    [Fact]
    public void RH5_no_rewiring_ends_at_the_diamond()
    {
        StrictOrder diamond = Covers(4, "ab ad bc dc");
        Assert.NotEmpty(RW.Tokens(diamond));
        Assert.Empty(Steps(RW, 4).EndingAt(diamond));

        // The conclusion depends on the rule: an insertion alone can end there.
        Assert.Equal(diamond, Realization.Realize(Covers(4, "ab bc ad"), P("dc")));
    }

    /// <summary>
    /// The fewest possible last tokens of a result that some rewiring reaches. One would answer the open question of RH5
    /// positively on that carrier. None is found on three to six elements. Steps are listed from one start of each type and
    /// carried to one result of each type by every renaming that fits, so all named last tokens of that result are found.
    /// </summary>
    [Theory]
    [InlineData(2, 1)]
    [InlineData(3, 5)]
    [InlineData(4, 11)]
    [InlineData(5, 9)]
    [InlineData(6, 8)]
    public void RH5_the_fewest_possible_last_tokens(int size, int fewest)
    {
        ILookup<string, StrictOrder> results = Types(size).ToLookup(OrderSummary.ProfileOf);
        Dictionary<StrictOrder, HashSet<StepToken>> last = [];
        foreach (OrderStep step in Types(size).SelectMany(RW.Steps))
        {
            foreach (StrictOrder result in results[OrderSummary.ProfileOf(step.Result)])
            {
                foreach (IReadOnlyList<int> image in OrderTypes.Isomorphisms(step.Result, result))
                {
                    if (!last.TryGetValue(result, out HashSet<StepToken>? tokens))
                    {
                        last[result] = tokens = [];
                    }

                    _ = tokens.Add(new StepToken(Move(step.Token.Removed), Move(step.Token.Inserted!.Value)));
                    ElementPair Move(ElementPair pair) => new(image[pair.First], image[pair.Second]);
                }
            }
        }

        Assert.Equal(fewest, last.Values.Min(tokens => tokens.Count));
        if (size <= NamedCutoff)
        {
            // The same sets from every named start.
            Assert.All(last, entry =>
                Assert.True(entry.Value.SetEquals(Steps(RW, size).EndingAt(entry.Key).Select(step => step.Token))));
        }
    }

    [Fact]
    public void RH6_precedence_from_a_supplied_start_and_token_set()
    {
        Assert.Equal(["bc ac"], Schedules(RD, Chain(3), "bc", "ac").Select(s => s.Schedule));
        Assert.Equal(["ab>ac ac>bc"], Schedules(RW, Covers(3, "ab"), "ab>ac", "ac>bc").Select(s => s.Schedule));

        // By result: both orders are admissible and the final order separates them.
        (string Schedule, StrictOrder Result)[] both = [.. Schedules(RW, Covers(4, "ab ac ad"), "ab>bc", "ac>bd")];
        Assert.Equal(2, both.Length);
        Assert.NotEqual(both[0].Result, both[1].Result);

        // Partial: the first token precedes the second and the third is free.
        string[] partial = [.. Schedules(RW, Covers(6, "ab de"), "ab>ac", "ac>bc", "de>df").Select(s => s.Schedule)];
        Assert.Equal(["ab>ac ac>bc de>df", "ab>ac de>df ac>bc", "de>df ab>ac ac>bc"], partial.Order());
    }

    [Fact]
    public void RH6_a_partial_order_can_lose_a_one_of_two_condition()
    {
        string[] tokens = ["ab", "bc", "ac"];
        string[] schedules = [.. Schedules(RD, Chain(3), tokens).Select(s => s.Schedule)];

        Assert.Equal(4, schedules.Length);
        Assert.DoesNotContain(schedules, schedule => schedule.StartsWith("ac", StringComparison.Ordinal));
        foreach (string first in tokens)
        {
            Assert.All(tokens.Where(other => other != first), second => Assert.Contains(
                schedules, s => s.IndexOf(first, StringComparison.Ordinal) > s.IndexOf(second, StringComparison.Ordinal)));
        }
    }

    [Fact]
    public void RH6_a_supplied_length_can_fix_a_two_element_history()
    {
        OrderHistory only = Assert.Single(AugmentedRule.Of(RW).Histories(Covers(2, "ab"), 2),
            history => history.Tokens.Count == 2 && history.Result.Equals(Covers(2, "ab")));
        Assert.Equal([T("ab>ba"), T("ba>ab")], only.Tokens);
    }

    /// <summary>RH7 for the fall in the number of covering pairs and for the number of steps, along histories of at most three steps.</summary>
    [Fact]
    public void RH7_one_total_is_path_independent_and_one_is_not()
    {
        StrictOrder start = Covers(4, "ab ac ad");
        IGrouping<StrictOrder, OrderHistory>[] ends =
            [.. AugmentedRule.Of(RW).Histories(start, 3).GroupBy(history => history.Result)];

        Assert.All(ends, end => Assert.Single(end.Select(CoverLoss).Distinct()));
        Assert.Contains(ends, end => end.Select(history => history.Tokens.Count).Distinct().Count() > 1);

        static int CoverLoss(OrderHistory history)
        {
            StrictOrder order = history.Start;
            int total = 0;
            foreach (StepToken token in history.Tokens)
            {
                StrictOrder next = RW.Apply(order, token);
                total += BitOperations.PopCount(order.CoveringCode()) - BitOperations.PopCount(next.CoveringCode());
                order = next;
            }

            return total;
        }
    }

    /// <summary>
    /// Counts unordered pairs of distinct tokens admissible at one start by whether each can follow the other. The last value
    /// counts pairs whose four steps are all cover-preserving and whose results still differ.
    /// </summary>
    private static (int Same, int Different, int OneOrder, int Neither) Pairs(OrderRule rule, int size, out int preservingButDifferent)
    {
        Dictionary<StrictOrder, Dictionary<StepToken, (StrictOrder Result, bool Preserving)>> next = Orders(size).ToDictionary(
            order => order,
            order => Steps(rule, size).From(order).ToDictionary(
                step => step.Token, step => (step.Result, rule != RW || OrderRule.IsCoverPreserving(step))));
        (int same, int different, int oneOrder, int neither) = (0, 0, 0, 0);
        preservingButDifferent = 0;
        foreach (Dictionary<StepToken, (StrictOrder Result, bool Preserving)> tokens in next.Values)
        {
            KeyValuePair<StepToken, (StrictOrder Result, bool Preserving)>[] steps = [.. tokens];
            for (int i = 0; i < steps.Length; i++)
            {
                for (int j = i + 1; j < steps.Length; j++)
                {
                    bool first = next[steps[i].Value.Result].TryGetValue(steps[j].Key, out (StrictOrder Result, bool Preserving) ij);
                    bool second = next[steps[j].Value.Result].TryGetValue(steps[i].Key, out (StrictOrder Result, bool Preserving) ji);
                    if (!first || !second)
                    {
                        _ = first || second ? oneOrder++ : neither++;
                    }
                    else if (ij.Result.Equals(ji.Result))
                    {
                        same++;
                    }
                    else
                    {
                        different++;
                        preservingButDifferent +=
                            steps[i].Value.Preserving && steps[j].Value.Preserving && ij.Preserving && ji.Preserving ? 1 : 0;
                    }
                }
            }
        }

        return (same, different, oneOrder, neither);
    }
}
