using RCDS.Core.Rcds013;
using static RCDS.Core.Tests.Rcds013.Support;

namespace RCDS.Core.Tests.Rcds013;

/// <summary>
/// RCDS-013 Phase 0A target proposal Q13 and Phase 0F: histories of several steps (D9, D10, D12, F1 to F6, J3, L1 to L10 and
/// PW1 to PW12). Q13 is a local proposal that was not selected as a target. Position in a sequence is an input here; nothing
/// in these tests derives a time or an order from data without one.
/// </summary>
public sealed class HistoryTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, HistoryCutoff)];

    /// <summary>
    /// The size of the enumeration: genuine histories, pairs of a start and a result, pairs of a start and a token set, and
    /// histories with a choice of retained stages.
    /// </summary>
    [Theory]
    [InlineData(1, 1, 1, 1, 1)]
    [InlineData(2, 5, 5, 5, 5)]
    [InlineData(3, 133, 79, 97, 253)]
    [InlineData(4, 37383, 3221, 6449, 421215)]
    public void The_enumeration_of_histories_has_the_recorded_size(
        int size, int histories, int endpoints, int tokenSets, int retainedChoices)
    {
        IReadOnlyList<RealizationHistory> all = Histories(size);

        Assert.Equal(
            (histories, endpoints, tokenSets, retainedChoices),
            (all.Count,
                all.Select(history => (history.Start, history.Result)).Distinct().Count(),
                all.Select(history => (history.Start, StrictOrder.CodeOf(size, history.Tokens))).Distinct().Count(),
                all.Sum(history => RetainedStages(history.Length).Count())));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void L1_the_orders_between_two_orders_form_a_convex_geometry(int size)
    {
        IReadOnlyList<StrictOrder> orders = Census(size).Orders;
        foreach (StrictOrder result in orders)
        {
            StrictOrder[] below = [.. orders.Where(order => order.IsContainedIn(result))];
            foreach (StrictOrder start in below)
            {
                StrictOrder[] between = [.. below.Where(start.IsContainedIn)];
                HashSet<ulong> codes = [.. between.Select(order => order.Code)];
                ulong removable = 0;
                foreach (ElementPair pair in StrictOrder.PairsOf(size, result.Code & ~start.Code))
                {
                    ulong bit = StrictOrder.Bit(size, pair.First, pair.Second);
                    removable |= codes.Contains(result.Code & ~bit) ? bit : 0;
                }

                Assert.Equal(result.CoveringCode() & ~start.Code, removable);
                foreach (StrictOrder c in between)
                {
                    Assert.All(between, other => Assert.Contains(c.Code & other.Code, codes));
                    Assert.True(c.Equals(result) || StrictOrder.PairsOf(size, result.Code & ~c.Code)
                        .Any(pair => codes.Contains(c.Code | StrictOrder.Bit(size, pair.First, pair.Second))));
                }
            }
        }
    }

    /// <summary>
    /// L3 on every token sequence up to the stated length, admissible or not: eligibility and result depend only on the set
    /// of tokens. The expected result is a transitive closure that does not use D4.
    /// </summary>
    [Theory]
    [InlineData(2, 5)]
    [InlineData(3, 5)]
    [InlineData(4, 3)]
    public void L3_eligibility_and_result_ignore_the_order_of_the_tokens(int size, int maxLength)
    {
        foreach (StrictOrder start in Census(size).Orders)
        {
            foreach (ElementPair[] tokens in Sequences(size, maxLength))
            {
                StrictOrder? expected = StrictOrder.GenerateFromCode(size, start.Code | StrictOrder.CodeOf(size, tokens));
                Assert.Equal(expected, RealizationHistory.Compose(start, tokens)?.Result);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void L4_two_genuine_steps_and_no_return(int size)
    {
        foreach (StrictOrder start in Census(size).Orders)
        {
            foreach (ElementPair r in Realization.DistinctPairs(size).Where(pair => !start.Contains(pair)))
            {
                foreach (ElementPair s in Realization.DistinctPairs(size).Where(pair => pair != r && !start.Contains(pair)))
                {
                    if (RealizationHistory.Compose(start, r, s) is not { } forward)
                    {
                        continue;
                    }

                    RealizationHistory backward = RealizationHistory.Compose(start, s, r)!;
                    Assert.Equal(!Realization.Realize(start, r).Contains(s), forward.IsGenuine);
                    Assert.True(forward.IsGenuine || backward.IsGenuine);
                    Assert.Equal(forward.Result, backward.Result);
                }
            }
        }

        Assert.All(Histories(size), history => Assert.Equal(history.Length + 1, history.Stages.Distinct().Count()));
    }

    /// <summary>L5 on three elements, for every token sequence of at most five steps, identity steps included.</summary>
    [Fact]
    public void L5_histories_that_may_contain_identity_steps()
    {
        const int size = 3;
        const int maxLength = 5;
        ElementPair[][] sequences = [.. Sequences(size, maxLength)];
        foreach (StrictOrder start in Census(size).Orders)
        {
            ILookup<StrictOrder, ElementPair[]> byResult = sequences
                .Select(tokens => (Tokens: tokens, RealizationHistory.Compose(start, tokens)?.Result))
                .Where(entry => entry.Result is not null)
                .ToLookup(entry => entry.Result!, entry => entry.Tokens);
            foreach (StrictOrder result in Census(size).Orders.Where(order =>
                start.IsContainedIn(order) && order.RelatedPairCount > 0))
            {
                ulong essential = result.CoveringCode() & ~start.Code;
                int stated = sequences.Count(tokens =>
                {
                    ulong set = StrictOrder.CodeOf(size, tokens);
                    return (essential & ~set) == 0 && (set & ~result.Code) == 0;
                });

                Assert.Equal(stated, byResult[result].Count());
                Assert.All(byResult[result], tokens => Assert.Equal(0UL, essential & ~StrictOrder.CodeOf(size, tokens)));
                Assert.Equal(
                    essential,
                    byResult[result].Aggregate(ulong.MaxValue, (common, tokens) => common & StrictOrder.CodeOf(size, tokens)));
                int least = (int)ulong.PopCount(essential);
                Assert.Equal(
                    Enumerable.Range(least, maxLength - least + 1),
                    byResult[result].Select(tokens => tokens.Length).Distinct().Order());
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void L6_and_L7_token_sets_last_tokens_and_the_forced_order(int size)
    {
        Dictionary<(ulong Start, ulong Tokens), HistoryTally> groups =
            HistoryTally.Group(Histories(size), history => (history.Start.Code, StrictOrder.CodeOf(size, history.Tokens)));
        ulong allPairs = PairsInto(size, (1 << size) - 1);
        int expectedGroups = 0;
        foreach (StrictOrder start in Census(size).Orders)
        {
            foreach (ulong set in Subsets(allPairs & ~start.Code))
            {
                if (StrictOrder.GenerateFromCode(size, start.Code | set) is not { } closure)
                {
                    continue;
                }

                expectedGroups++;
                HistoryTally group = groups[(start.Code, set)];
                Assert.Equal(closure.CoveringCode() & ~start.Code, group.LastTokens);
                IReadOnlyList<ElementPair> tokens = StrictOrder.PairsOf(size, set);
                foreach (ElementPair p in tokens)
                {
                    foreach (ElementPair q in tokens.Where(q => q != p))
                    {
                        bool forces = Realization.Realize(start, q).Contains(p);
                        Assert.Equal(
                            start.PrecedesOrEquals(p.First, q.First) && start.PrecedesOrEquals(q.Second, p.Second), forces);
                        Assert.Equal(forces, !group.HasBefore(q, p));
                    }
                }

                Assert.Equal(IsNested(start, set), group.Count == 1);
            }
        }

        Assert.Equal(expectedGroups, groups.Count);
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void L2_L6_L8_J3_and_Q13_parts_1_and_2_recovery_from_known_endpoints(int size)
    {
        Dictionary<(StrictOrder Start, StrictOrder Result), HistoryTally> groups =
            HistoryTally.Group(Histories(size), history => (history.Start, history.Result));
        Assert.Equal(
            Census(size).Orders.Sum(result => Census(size).Orders.Count(start => start.IsContainedIn(result))), groups.Count);
        foreach (((StrictOrder start, StrictOrder result), HistoryTally group) in groups)
        {
            ulong added = result.Code & ~start.Code;
            ulong essential = added & result.CoveringCode();
            int d = (int)ulong.PopCount(added);
            int k = (int)ulong.PopCount(essential);

            // J3, and L6 part 2.
            Assert.Equal(Enumerable.Range(k, d - k + 1), group.CountByLength.Keys.Order());
            Assert.Equal(1 << (d - k), group.TokenSets.Count);
            Assert.All(group.TokenSets, set => Assert.True((essential & ~set) == 0 && (set & ~added) == 0));

            // L2: the count carries no information exactly when every new pair is essential.
            Assert.Equal(d == k, group.CountByLength.Count == 1);
            Assert.True(d != k || group.Count == Enumerable.Range(1, d).Aggregate(1, (product, i) => product * i));

            // L8 part 1 (the token set), and Q13 part 1.
            Assert.Equal(d == k, group.TokenSets.Count == 1);
            Assert.Equal(d <= 1, group.Count == 1);

            // L8 part 2, L8 part 3 and Q13 part 2.
            foreach ((int n, int count) in group.CountByLength)
            {
                Assert.Equal(n == k || n == d, group.TokenSets.Count(set => (int)ulong.PopCount(set) == n) == 1);
                Assert.Equal(n <= 1 || (n == d && IsNested(start, added)), count == 1);
            }

            // L7 part 3.
            IReadOnlyList<ElementPair> pairs = StrictOrder.PairsOf(size, added);
            foreach (ElementPair p in pairs)
            {
                foreach (ElementPair q in pairs.Where(q => q != p))
                {
                    Assert.Equal(Realization.Realize(start, q).Contains(p), !group.HasBefore(q, p));
                    Assert.True(group.HasBefore(p, q) || group.HasBefore(q, p));
                }
            }
        }
    }

    /// <summary>
    /// Q13 parts 3 and 4, and the length, token-set and total-order entries of the B3 row of the Phase 0F access table: every
    /// genuine history with every set of retained stages that contains both ends.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void Q13_parts_3_and_4_recovery_from_retained_stages(int size)
    {
        Dictionary<ulong, int> index = Census(size).Orders.Select((order, i) => (order.Code, i)).ToDictionary();
        Dictionary<ulong, (int Count, int[] ByLength, HashSet<ulong> TokenSets)> groups = [];
        foreach (RealizationHistory history in Histories(size))
        {
            foreach (int retained in RetainedStages(history.Length))
            {
                ulong key = Key(history, retained);
                if (!groups.TryGetValue(key, out (int Count, int[] ByLength, HashSet<ulong> TokenSets) group))
                {
                    group = (0, new int[(size * size) + 1], []);
                }

                group.Count++;
                group.ByLength[history.Length]++;
                group.TokenSets.Add(StrictOrder.CodeOf(size, history.Tokens));
                groups[key] = group;
            }
        }

        foreach (RealizationHistory history in Histories(size))
        {
            bool singlePairs = history.Stages[^1].RelatedPairCount - history.Start.RelatedPairCount == history.Length;
            foreach (int retained in RetainedStages(history.Length))
            {
                StrictOrder[] stages = [.. history.Stages.Where((_, i) => (retained & (1 << i)) != 0)];
                (StrictOrder Low, ulong Added, ulong Essential)[] gaps =
                [
                    .. stages.Zip(stages.Skip(1), (low, high) =>
                        (low, high.Code & ~low.Code, high.CoveringCode() & ~low.Code)),
                ];
                (int count, int[] byLength, HashSet<ulong> tokenSets) = groups[Key(history, retained)];

                bool everyGapSingle = gaps.All(gap => ulong.PopCount(gap.Added) == 1);
                bool everyGapEssential = gaps.All(gap => gap.Added == gap.Essential);
                bool everyStage = stages.Length == history.Length + 1;
                bool nested = gaps.All(gap => IsNested(gap.Low, gap.Added));

                Assert.Equal(everyGapSingle, count == 1);
                Assert.Equal(everyStage || (singlePairs && nested), byLength[history.Length] == 1);
                Assert.Equal(everyGapEssential, byLength.Count(number => number > 0) == 1);
                Assert.Equal(everyGapEssential, tokenSets.Count == 1);
            }
        }

        // At most seven stages of at most 219 orders fit eight bits each. Inclusion orders them, so no position is encoded.
        ulong Key(RealizationHistory history, int retained)
        {
            ulong key = 0;
            for (int i = 0; i <= history.Length; i++)
            {
                if ((retained & (1 << i)) != 0)
                {
                    key = (key << 8) | (uint)(index[history.Stages[i].Code] + 1);
                }
            }

            return key;
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void L9_nothing_about_the_order_is_certain_from_the_result_alone(int size)
    {
        RealizationHistory[] nonempty = [.. Histories(size).Where(history => history.Length > 0)];
        foreach ((StrictOrder result, HistoryTally group) in HistoryTally.Group(nonempty, history => history.Result))
        {
            int m = result.RelatedPairCount;
            Assert.Equal(Enumerable.Range(1, m), group.CountByLength.Keys.Order());
            Assert.Equal(m == 1, group.Starts.Count == 1);
            Assert.Equal(m == 1, group.CountByLength.Count == 1);
            Assert.Equal(m == 1, group.TokenSets.Count == 1);
            Assert.Equal(m == 1, group.Count == 1);
            foreach (ElementPair p in result.RelatedPairs())
            {
                Assert.All(result.RelatedPairs().Where(q => q != p), q => Assert.True(group.HasBefore(q, p)));
            }
        }

        foreach (((StrictOrder result, int n), HistoryTally group) in
            HistoryTally.Group(nonempty, history => (history.Result, history.Length)))
        {
            int m = result.RelatedPairCount;
            Assert.Equal(result.CoveringCode(), group.LastTokens);
            Assert.Equal(n == m, group.Starts.Count == 1);
            Assert.True(n != m || group.Starts.Single() == 0);
            Assert.Equal(n == m, group.TokenSets.Count == 1);
            Assert.Equal(m == 1, group.Count == 1);
        }
    }

    /// <summary>L10 for the one selection used in PW11, which stops except at two shapes on four elements.</summary>
    [Fact]
    public void L10_and_PW11_a_declared_selection_recovers_the_path_only_from_a_known_start()
    {
        foreach (StrictOrder start in Census(4).Orders)
        {
            ElementPair? chosen = Select(start);
            foreach (int[] image in StrictOrder.WithoutRelations(4).Symmetries())
            {
                ElementPair? moved = chosen is { } token ? new(image[token.First], image[token.Second]) : null;
                Assert.Equal(moved, Select(start.Rename(image)));
            }

            // Part 1: along one trajectory no stage repeats, so the result picks out one prefix.
            List<StrictOrder> trajectory = [start];
            while (Select(trajectory[^1]) is { } next)
            {
                trajectory.Add(Realization.Realize(trajectory[^1], next));
            }

            Assert.Equal(trajectory.Count, trajectory.Distinct().Count());
        }

        // Part 2: two starts, one step each, one result.
        StrictOrder chain = Order(4, "ab bc cd ac bd ad");
        StrictOrder first = Order(4, "ab bc ac");
        StrictOrder second = Order(4, "ab ac cd ad");
        Assert.Equal(P("cd"), Select(first));
        Assert.Equal(P("bc"), Select(second));
        Assert.Equal(chain, Realization.Realize(first, P("cd")));
        Assert.Equal(chain, Realization.Realize(second, P("bc")));
        Assert.Single(first.Symmetries());
        Assert.Single(second.Symmetries());
    }

    /// <summary>L10 part 3: with no relations, no token is fixed by every symmetry.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void L10_no_renaming_invariant_selection_can_start_without_relations(int size)
    {
        IReadOnlyList<int[]> symmetries = StrictOrder.WithoutRelations(size).Symmetries();
        Assert.All(Realization.DistinctPairs(size), token => Assert.Contains(
            symmetries, image => image[token.First] != token.First || image[token.Second] != token.Second));
    }

    /// <summary>F1 to F6, PW1 to PW6: the listed histories, written by hand in the packet.</summary>
    [Fact]
    public void F1_to_F6_and_PW1_to_PW6_have_the_recorded_histories()
    {
        StrictOrder none = Order(3, "");
        StrictOrder chain = Order(3, "ab bc ac");

        AssertHistories(none, Order(3, "ac bc"), null, "ac bc", "bc ac");
        Assert.Equal(none.CanonicalCode(P("ac")), none.CanonicalCode(P("bc")));
        AssertHistories(Order(3, "ab"), chain, null, "bc", "ac bc");
        AssertHistories(Order(3, "ab"), chain, 2, "ac bc");
        Assert.Equal((2, 4), (Between(none, chain, 2).Count, Between(none, chain, 3).Count));

        StrictOrder start = Order(4, "ab bc ac");
        StrictOrder longChain = Order(4, "ab bc cd ac bd ad");
        AssertHistories(start, longChain, 2, "ad cd", "bd cd");
        AssertHistories(start, longChain, 3, "ad bd cd");

        // PW5: no token forces another, yet (a,c) cannot be last.
        Assert.All(Between(none, chain, 3), history => Assert.NotEqual(P("ac"), history.Tokens[^1]));
        Assert.All(Ps("ab bc ac"), q => Assert.Equal(1, Realization.Realize(none, q).RelatedPairCount));

        // PW6: three arrangements, with (a,c) before (b,c) in each.
        RealizationHistory[] partial =
        [
            .. RealizationHistory.AllGenuine(Order(4, "ab")).Where(history =>
                history.Length == 3 && StrictOrder.CodeOf(4, history.Tokens) == Code(4, "ac bc ad")),
        ];
        Assert.Equal(3, partial.Length);
        Assert.Equal(3, partial.Select(history => Position(history, P("ad"))).Distinct().Count());
        Assert.All(partial, history => Assert.True(Position(history, P("ac")) < Position(history, P("bc"))));
    }

    [Fact]
    public void PW7_the_promise_of_genuine_steps_does_the_work()
    {
        RealizationHistory forward = RealizationHistory.Compose(Order(3, "ab"), Ps("ac bc"))!;
        RealizationHistory backward = RealizationHistory.Compose(Order(3, "ab"), Ps("bc ac"))!;

        Assert.Equal(forward.Result, backward.Result);
        Assert.True(forward.IsGenuine);
        Assert.False(backward.IsGenuine);
    }

    [Fact]
    public void PW8_the_reset_rule_keeps_only_the_last_token()
    {
        StrictOrder none = Order(3, "");
        StrictOrder forward = ControlRules.Reset(ControlRules.Reset(none, P("ab")), P("bc"));
        StrictOrder backward = ControlRules.Reset(ControlRules.Reset(none, P("bc")), P("ab"));

        Assert.NotEqual(forward, backward);
        Assert.Equal(ControlRules.Reset(forward, P("ac")), ControlRules.Reset(backward, P("ac")));
        Assert.Equal(forward, ControlRules.Reset(forward, P("bc")));
        Assert.Throws<ArgumentException>(() => ControlRules.Reset(forward, P("cb")));
    }

    [Fact]
    public void PW9_and_PW10_reversible_steps_do_not_fix_the_path()
    {
        StrictOrder chain = Order(3, "ab bc ac");

        Assert.Equal(Order(3, "ca ab cb"), Exchange("ab", "bc"));
        Assert.Equal(Order(3, "bc ca ba"), Exchange("bc", "ab"));
        Assert.Equal(Exchange("ab", "bc"), Exchange("bc", "ac"));
        Assert.Equal(chain, Exchange("ab", "ab"));

        StrictOrder Exchange(string first, string second)
        {
            return ControlRules.Exchange(ControlRules.Exchange(chain, P(first)), P(second));
        }
    }

    /// <summary>PW12 and N6: a list of tokens with positions is read, not recovered from the structure.</summary>
    [Fact]
    public void PW12_supplied_positions_are_not_in_the_result()
    {
        RealizationHistory first = RealizationHistory.Compose(Order(3, ""), Ps("ac bc"))!;
        RealizationHistory second = RealizationHistory.Compose(Order(3, ""), Ps("bc ac"))!;

        Assert.Equal(first.Result, second.Result);
        Assert.NotEqual(first.Tokens, second.Tokens);
    }

    [Fact]
    public void Composition_stops_at_a_token_that_is_inadmissible_at_its_own_stage()
    {
        Assert.True(Realization.IsAdmissible(Order(3, ""), P("ca")));
        Assert.Null(RealizationHistory.Compose(Order(3, ""), Ps("ab bc ca")));
        Assert.True(RealizationHistory.Compose(Order(3, "ab"))!.IsGenuine);
    }

    private static ElementPair? Select(StrictOrder order)
    {
        // The two shapes of PW11, each with the token written for its representative.
        foreach ((StrictOrder shape, ElementPair token) in new[]
        {
            (Order(4, "ab bc ac"), P("cd")),
            (Order(4, "ab ac cd ad"), P("bc")),
        })
        {
            foreach (int[] image in StrictOrder.WithoutRelations(4).Symmetries())
            {
                if (shape.Rename(image).Equals(order))
                {
                    return new ElementPair(image[token.First], image[token.Second]);
                }
            }
        }

        return null;
    }

    private static List<RealizationHistory> Between(StrictOrder start, StrictOrder result, int? length)
    {
        return [.. RealizationHistory.AllGenuine(start)
            .Where(history => history.Result.Equals(result) && (length is null || history.Length == length))];
    }

    private static void AssertHistories(StrictOrder start, StrictOrder result, int? length, params string[] expected)
    {
        Assert.Equal(
            expected.Select(tokens => string.Join(' ', Ps(tokens))).ToHashSet(),
            Between(start, result, length).Select(history => string.Join(' ', history.Tokens)).ToHashSet());
    }

    private static int Position(RealizationHistory history, ElementPair token)
    {
        return history.Tokens.ToList().IndexOf(token);
    }

    private static IEnumerable<ElementPair[]> Sequences(int size, int maxLength)
    {
        ElementPair[] pairs = [.. Realization.DistinctPairs(size)];
        IEnumerable<ElementPair[]> current = [[]];
        IEnumerable<ElementPair[]> all = current;
        for (int length = 1; length <= maxLength; length++)
        {
            current = [.. current.SelectMany(prefix => pairs.Select(pair => (ElementPair[])[.. prefix, pair]))];
            all = all.Concat(current);
        }

        return all;
    }

    private static IEnumerable<ulong> Subsets(ulong set)
    {
        ulong subset = 0;
        do
        {
            yield return subset;
            subset = (subset - set) & set;
        }
        while (subset != 0);
    }

    private static IEnumerable<int> RetainedStages(int length)
    {
        int ends = 1 | (1 << length);
        return Enumerable.Range(0, 1 << (length + 1)).Where(retained => (retained & ends) == ends);
    }

    /// <summary>What the genuine histories in one group have in common.</summary>
    private sealed class HistoryTally
    {
        private readonly HashSet<(ElementPair Earlier, ElementPair Later)> _before = [];

        public int Count { get; private set; }

        public ulong LastTokens { get; private set; }

        public HashSet<ulong> Starts { get; } = [];

        public HashSet<ulong> TokenSets { get; } = [];

        public Dictionary<int, int> CountByLength { get; } = [];

        /// <summary>Whether some history in the group realizes the first token before the second.</summary>
        public bool HasBefore(ElementPair earlier, ElementPair later)
        {
            return _before.Contains((earlier, later));
        }

        public static Dictionary<TKey, HistoryTally> Group<TKey>(
            IEnumerable<RealizationHistory> histories, Func<RealizationHistory, TKey> key)
            where TKey : notnull
        {
            Dictionary<TKey, HistoryTally> groups = [];
            foreach (RealizationHistory history in histories)
            {
                TKey value = key(history);
                if (!groups.TryGetValue(value, out HistoryTally? tally))
                {
                    groups[value] = tally = new HistoryTally();
                }

                tally.Add(history);
            }

            return groups;
        }

        private void Add(RealizationHistory history)
        {
            int size = history.Start.Size;
            Count++;
            CountByLength[history.Length] = CountByLength.GetValueOrDefault(history.Length) + 1;
            _ = Starts.Add(history.Start.Code);
            _ = TokenSets.Add(StrictOrder.CodeOf(size, history.Tokens));
            for (int i = 0; i < history.Length; i++)
            {
                for (int j = i + 1; j < history.Length; j++)
                {
                    _ = _before.Add((history.Tokens[i], history.Tokens[j]));
                }
            }

            if (history.Length > 0)
            {
                LastTokens |= StrictOrder.Bit(size, history.Tokens[^1].First, history.Tokens[^1].Second);
            }
        }
    }
}
