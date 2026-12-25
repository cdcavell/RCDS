using System.Numerics;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013.Support;
using static RCDS.Core.Tests.Rcds013Expansion.ExpansionSupport;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Phase E5 of the RCDS-013 expansion: what a final reading can recover, IR1 to IR8. Local planning statements under C0. A
/// view is the part of a finite order at or below a supplied mark, not a physical horizon.
/// </summary>
public sealed class FinalReadingTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(2, NamedCutoff - 1)];

    [Fact]
    public void IR1_type_and_view_do_not_determine_each_other()
    {
        Assert.Equal(TypeOf(Covers(2, "ab")), TypeOf(Covers(2, "ba")));
        Assert.NotEqual(View(Covers(2, "ab"), 1), View(Covers(2, "ba"), 1));
        Assert.Equal(View(Covers(3, "ab"), 2), View(Covers(3, ""), 2));
        Assert.NotEqual(TypeOf(Covers(3, "ab")), TypeOf(Covers(3, "")));
    }

    [Fact]
    public void IR1_witnesses_for_the_implications_that_fail()
    {
        // Q1 without Q2. The start and the final order are fixed and of one type.
        Assert.Equal(Covers(3, "ac"), Run(RW, Covers(3, "ab"), "ab>ac"));
        Assert.Equal(OrderSummary.Of(Covers(3, "ab")), OrderSummary.Of(Covers(3, "ac")));

        // Q2 without Q3 to Q5.
        Assert.Equal(2, Steps(CD, 2).EndingAt(Covers(2, "")).Count());

        // Q3 without Q4 or Q5. The immediate predecessor is the same from either start.
        OrderHistory[] third = Compatible(RD, [Covers(3, "ab bc"), Covers(3, "ab ac")], Covers(3, "ab"));
        Assert.All(third, history => Assert.Equal(T("ac"), history.Tokens[^1]));
        Assert.Equal(2, third.Select(history => history.Start).Distinct().Count());
        Assert.All(third.Where(history => history.Tokens.Count == 2), history => Assert.Equal(T("bc"), history.Tokens[0]));

        // Q4 without Q5, and Q4 without Q1.
        Assert.Equal(2, Compatible(CD, [Covers(4, "ab cd")], Covers(4, "")).Length);
        Assert.Contains(Compatible(CD, [Covers(4, "ab cd")], Covers(4, "ab cd")), history => history.Tokens.Count == 0);

        // Q5 and Q4 without Q1.
        Assert.Empty(Assert.Single(Compatible(CD, [Covers(3, "")], Covers(3, ""))).Tokens);

        // Q3 without Q2: the last token is certain, and a round trip restores the start.
        Assert.Equal(T("ba>ab"), Assert.Single(Steps(RW, 2).EndingAt(Covers(2, "ab"))).Token);
        Assert.Equal(Covers(2, "ab"), Run(RW, Covers(2, "ab"), "ab>ba", "ba>ab"));

        // A named RW token and its result can leave two event types.
        Assert.Equal(Run(RW, Covers(4, "ab ac"), "ab>cd"), Run(RW, Covers(4, "ab ac ad"), "ab>cd"));
        Assert.NotEqual(
            OrderTypes.EventType(Covers(4, "ab ac"), T("ab>cd")), OrderTypes.EventType(Covers(4, "ab ac ad"), T("ab>cd")));
    }

    /// <summary>
    /// IR2, part 1, for every class of starts at once. A class makes the last token certainly p exactly when each of its
    /// starts that reach R does so with p as the only possible last token. So the claim holds for every class exactly when,
    /// for each R and p, all such starts together have a single history.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR2_a_certain_last_token_means_a_certain_history_for_CD_and_SD(int size)
    {
        foreach (OrderRule rule in new[] { CD, SD })
        {
            Dictionary<(StrictOrder Result, ulong Token), int> histories = [];
            foreach (StrictOrder start in Orders(size))
            {
                foreach (IGrouping<StrictOrder, OrderHistory> group in AugmentedRule.Of(rule).Histories(start, size * size)
                    .Where(history => history.Tokens.Count > 0).GroupBy(history => history.Result))
                {
                    ulong last = group.Aggregate(0UL, (tokens, history) => tokens | Bit(start, history.Tokens[^1].Removed));
                    if (BitOperations.IsPow2(last))
                    {
                        histories[(group.Key, last)] = histories.GetValueOrDefault((group.Key, last)) + group.Count();
                    }
                }
            }

            Assert.All(histories.Values, count => Assert.Equal(1, count));
        }
    }

    /// <summary>
    /// IR2, part 2: with unrestricted starts, one start means one history. Without a step before the last one, the number of
    /// histories is the number of last steps.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR2_a_certain_start_means_a_certain_history_for_unrestricted_starts(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD, SD, MD })
        {
            RuleCensus census = Steps(rule, size);
            foreach (StrictOrder result in Orders(size))
            {
                OrderStep[] last = [.. census.EndingAt(result)];
                int starts = census.Reaching(result).Count - 1;
                bool oneHistory = last.Length == 1 && !census.EndingAt(last[0].Start).Any();
                Assert.Equal(oneHistory, starts == 1);
            }
        }
    }

    [Fact]
    public void IR2_MD_with_a_restricted_start_is_an_exception_to_one_step()
    {
        OrderHistory only = Assert.Single(Compatible(MD, [Chain(3)], Covers(3, "")));
        Assert.Equal([T("ab"), T("bc")], only.Tokens);
    }

    /// <summary>
    /// IR3 and the count table of Phase E5: results with a step, and those from which the last event, the start and the whole
    /// history are fixed up to renaming.
    /// </summary>
    [Theory]
    [InlineData(2, 1, 1, 1, 1, 1, 1, 1, 1)]
    [InlineData(3, 2, 1, 0, 0, 4, 3, 2, 2)]
    [InlineData(4, 9, 4, 3, 3, 15, 7, 3, 3)]
    [InlineData(5, 46, 17, 10, 10, 62, 12, 4, 4)]
    [InlineData(6, 269, 65, 30, 30, 317, 21, 5, 5)]
    public void IR3_what_the_type_of_the_result_fixes(
        int size, int cdResults, int cdEvent, int cdStart, int cdHistory, int rdResults, int rdEvent, int rdStart, int rdHistory)
    {
        TypeGraph rd = new(RD, size);
        Assert.Equal((cdResults, cdEvent, cdStart, cdHistory), new TypeGraph(CD, size).Counts());
        Assert.Equal((rdResults, rdEvent, rdStart, rdHistory), rd.Counts());

        // Part 2: exactly one incomparable pair, which is two ordered pairs.
        Assert.All(Types(size), result => Assert.Equal(IncomparablePairs(result).Count() == 2, rd.StartTypes(TypeOf(result)).Count == 1));
        Assert.Equal(size - 1, Types(size).Count(result => IncomparablePairs(result).Count() == 2));
        foreach (OrderRule rule in new[] { CD, RD, SD, MD })
        {
            // Part 1: a start fixed up to renaming has no predecessor of its own.
            TypeGraph graph = new(rule, size);
            Assert.All(Types(size).Select(TypeOf).Where(result => graph.StartTypes(result).Count == 1),
                result => Assert.Empty(graph.StartTypes(graph.StartTypes(result).Single())));
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR3_every_larger_order_is_a_possible_RD_start(int size)
    {
        // The representatives of the results are enough, since the rule commutes with renaming.
        foreach (StrictOrder result in Types(size))
        {
            Assert.Equal(Orders(size).Where(result.IsContainedIn).ToHashSet(), Steps(RD, size).Reaching(result));
        }
    }

    /// <summary>The table of IR4: the directions that occur from starts of every type on two to five elements.</summary>
    [Fact]
    public void IR4_directions_of_the_ten_summaries()
    {
        (string Summary, string Cd, string Rd, string Rw)[] table =
        [
            ("Related pairs", "-", "-", "-0+"),
            ("Covering pairs", "-", "-0+", "-0"),
            ("Order ideals", "+", "+", "-0+"),
            ("Height", "-0", "-0", "-0+"),
            ("Width", "0+", "0+", "-0+"),
            ("Components", "0+", "0+", "-0+"),
            ("Automorphisms", "-0+", "-0+", "-0+"),
            ("Profile", "changes", "changes", "both"),
            ("Comparability spectrum", "changes", "changes", "both"),
            ("Cover spectrum", "changes", "both", "both"),
        ];
        Dictionary<StrictOrder, OrderSummary> summaries = [];
        List<string[]> columns = [];
        foreach (OrderRule rule in new[] { CD, RD, RW })
        {
            (OrderSummary Before, OrderSummary After)[] steps = [.. Enumerable.Range(2, 4).SelectMany(Types).SelectMany(rule.Steps)
                .Select(step => (SummaryOf(step.Start), SummaryOf(step.Result)))];
            columns.Add(
            [
                Signs(s => s.RelatedPairs), Signs(s => s.CoveringPairs), Signs(s => s.Ideals), Signs(s => s.Height),
                Signs(s => s.Width), Signs(s => s.Components), Signs(s => s.Automorphisms),
                Changes(s => s.Profile), Changes(s => s.ComparabilitySpectrum), Changes(s => s.CoverSpectrum),
            ]);

            // Bounds for one step.
            Assert.All(steps, step =>
            {
                Assert.True(rule == RW || step.After.Components - step.Before.Components <= 1);
                Assert.True(rule != CD || (2 * step.After.Height >= step.Before.Height && step.After.Width <= 2 * step.Before.Width));
                Assert.True(rule != RD || (step.Before.Height - step.After.Height <= 1 && step.After.Width - step.Before.Width <= 1));
                Assert.True(rule != CD || step.Before.CoveringPairs - step.After.CoveringPairs == 1);
            });

            string Signs(Func<OrderSummary, int> read)
            {
                HashSet<int> signs = [.. steps.Select(step => Math.Sign(read(step.After) - read(step.Before)))];
                return string.Concat(signs.Order().Select(sign => sign switch { < 0 => '-', 0 => '0', _ => '+' }));
            }

            string Changes(Func<OrderSummary, string> read)
            {
                bool[] changes = [.. steps.Select(step => read(step.Before) != read(step.After)).Distinct()];
                return changes.Length == 2 ? "both" : changes[0] ? "changes" : "never";
            }
        }

        Assert.Equal(table.Select(row => row.Cd), columns[0]);
        Assert.Equal(table.Select(row => row.Rd), columns[1]);
        Assert.Equal(table.Select(row => row.Rw), columns[2]);

        OrderSummary SummaryOf(StrictOrder order)
        {
            return summaries.TryGetValue(order, out OrderSummary? known) ? known : summaries[order] = OrderSummary.Of(order);
        }
    }

    /// <summary>The bounds of IR4 for several steps, on every pair of a start and a reachable result.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR4_partial_step_counts(int size)
    {
        foreach (StrictOrder start in Types(size))
        {
            foreach (StrictOrder result in Steps(CD, size).ReachableFrom(start))
            {
                int k = start.CoveringPairs().Count - result.CoveringPairs().Count;
                Assert.True((k + 1) * result.Height() >= start.Height());
            }

            foreach (StrictOrder result in Steps(RD, size).ReachableFrom(start))
            {
                int k = start.RelatedPairCount - result.RelatedPairCount;
                Assert.True(k >= start.Height() - result.Height() && k >= result.Width() - start.Width());
            }
        }
    }

    [Fact]
    public void IR4_named_witnesses()
    {
        OrderSummary chain = OrderSummary.Of(Chain(3));
        OrderSummary fork = OrderSummary.Of(Covers(3, "ab ac"));
        Assert.Equal((3, 3, 1, 4, 1), (chain.RelatedPairs, chain.Height, chain.Width, chain.Ideals, chain.Automorphisms));
        Assert.Equal((2, 2, 2, 5, 2), (fork.RelatedPairs, fork.Height, fork.Width, fork.Ideals, fork.Automorphisms));
        Assert.Equal(Covers(3, "ab ac"), Run(RW, Chain(3), "bc>ac"));
        Assert.Equal(Chain(3), Run(RW, Covers(3, "ab ac"), "ac>bc"));
        Assert.Equal(Covers(3, "ab ac"), Run(RD, Chain(3), "bc"));
        Assert.Equal(chain.CoverSpectrum, fork.CoverSpectrum);

        StrictOrder cycle = Covers(5, "ac ad bc bd");
        StrictOrder path = Run(RW, cycle, "bd>de");
        Assert.Equal(Covers(5, "ac ad bc de"), path);
        Assert.Equal(cycle, Run(RW, path, "de>bd"));
        Assert.Equal((2, 1), (OrderSummary.Of(cycle).Components, OrderSummary.Of(path).Components));

        Assert.Equal((1, 6), (OrderSummary.Of(Covers(3, "ab")).Automorphisms, OrderSummary.Of(Covers(3, "")).Automorphisms));
    }

    /// <summary>The matrix of the strict order itself has characteristic polynomial xⁿ, whatever the order.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR4_the_directed_spectrum_says_nothing(int size)
    {
        string power = $"1,{string.Join(',', Enumerable.Repeat(0, size))}";
        Assert.All(Types(size), order => Assert.Equal(power, OrderSummary.CharacteristicPolynomial(size, order.Code, symmetric: false)));
    }

    /// <summary>
    /// The characteristic polynomials against hand values: a path on three elements has x³ − 2x, a triangle x³ − 3x − 2 and
    /// a cycle of four x⁴ − 4x².
    /// </summary>
    [Fact]
    public void The_exact_spectrum_matches_hand_values()
    {
        Assert.Equal("1,0,-2,0", OrderSummary.CharacteristicPolynomial(3, Code(3, "ab bc"), symmetric: true));
        Assert.Equal("1,0,-3,-2", OrderSummary.CharacteristicPolynomial(3, Code(3, "ab bc ac"), symmetric: true));
        Assert.Equal("1,0,-4,0,0", OrderSummary.CharacteristicPolynomial(4, Code(4, "ac ad bc bd"), symmetric: true));
    }

    /// <summary>IR5, part 1, on named orders with one comparability graph.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR5_six_summaries_depend_on_the_comparability_graph(int size)
    {
        Assert.All(Orders(size).GroupBy(order => order.Code | Reverse(order).Code), group => Assert.Single(group
            .Select(OrderSummary.Of)
            .Select(s => (s.RelatedPairs, s.Ideals, s.Components, s.Height, s.Width, s.ComparabilitySpectrum))
            .Distinct()));
    }

    /// <summary>IR5, part 2: reversal can change only the profile.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR5_reversal_is_missed_by_nine_summaries(int size)
    {
        Assert.All(Types(size), order => Assert.Equal(
            OrderSummary.Of(order) with { Profile = "" }, OrderSummary.Of(Reverse(order)) with { Profile = "" }));
        if (size == 3)
        {
            StrictOrder fork = Run(RD, Chain(3), "bc");
            StrictOrder join = Run(RD, Chain(3), "ab");
            Assert.Equal(TypeOf(join), TypeOf(Reverse(fork)));
            Assert.NotEqual(TypeOf(join), TypeOf(fork));
            Assert.NotEqual(OrderSummary.Of(join).Profile, OrderSummary.Of(fork).Profile);
        }
    }

    [Fact]
    public void IR5_all_ten_summaries_miss_one_of_two_deletions()
    {
        StrictOrder start = Covers(7, "af ag bc bf ce de dg");
        Assert.Equal(Code(7, "be"), start.Code & ~start.CoveringCode());
        StrictOrder first = Run(CD, start, "dg");
        StrictOrder second = Run(CD, start, "af");

        Assert.Equal((first, second), (Run(RD, start, "dg"), Run(RD, start, "af")));
        Assert.Equal(OrderSummary.Of(first), OrderSummary.Of(second));
        Assert.Equal("0/1 0/2 0/3 1/0 1/1 2/0 3/0", OrderSummary.Of(first).Profile);
        Assert.Equal(1, OrderSummary.Of(first).Automorphisms);
        Assert.False(OrderTypes.AreIsomorphic(first, second));
    }

    /// <summary>The number of types, and of values of all ten summaries that more than one type shares.</summary>
    [Theory]
    [InlineData(2, 2, 0)]
    [InlineData(3, 5, 0)]
    [InlineData(4, 16, 0)]
    [InlineData(5, 63, 0)]
    [InlineData(6, 318, 0)]
    [InlineData(7, 2045, 3)]
    public void IR5_collisions_of_all_ten_summaries(int size, int types, int shared)
    {
        Assert.Equal(types, Types(size).Count);
        Assert.Equal(shared, Types(size).GroupBy(OrderSummary.Of).Count(group => group.Count() > 1));
    }

    /// <summary>IR6: for each reading, which positions of the deleted pair give the same value.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    public void IR6_which_readings_locate_one_deletion_from_a_total_order(int size)
    {
        static object Position(int i) => i;
        object Unordered(int i) => Math.Min(i, size - i);
        static object Nothing(int _) => 0;
        object AtAnEnd(int i) => i == 1 || i == size - 1;
        object InTheMiddle(int i) => 2 * i == size;

        Compare(CD, order => TypeOf(order), Unordered);
        Compare(CD, order => HorizonReading.ReadFrom(order, size - 1).Unnamed(), Position);
        Compare(CD, order => HorizonReading.ReadFrom(order, 0).Unnamed(), Nothing);
        Compare(CD, order => order.RelatedPairCount, Unordered);
        Compare(CD, order => order.Height(), Unordered);
        Compare(CD, order => OrderSummary.Of(order).Ideals, Unordered);
        Compare(CD, order => OrderSummary.Of(order).ComparabilitySpectrum, Unordered);
        Compare(CD, order => order.CoveringPairs().Count, Nothing);
        Compare(CD, order => (order.Width(), OrderSummary.Of(order).Components), Nothing);
        Compare(CD, order => OrderSummary.Of(order).Automorphisms, InTheMiddle);
        Compare(CD, OrderSummary.ProfileOf, Unordered);
        Compare(CD, order => OrderSummary.Of(order).CoverSpectrum, Unordered);

        Compare(RD, order => TypeOf(order), Position);
        Compare(RD, order => HorizonReading.ReadFrom(order, size - 1).Unnamed(), Position);
        Compare(RD, order => HorizonReading.ReadFrom(order, 0).Unnamed(), Nothing);
        Compare(RD, order => (order.RelatedPairCount, order.Height(), OrderSummary.Of(order).Ideals), Nothing);
        Compare(RD, order => OrderSummary.Of(order).ComparabilitySpectrum, Nothing);
        Compare(RD, order => order.CoveringPairs().Count, AtAnEnd);
        Compare(RD, order => (order.Width(), OrderSummary.Of(order).Components, OrderSummary.Of(order).Automorphisms), Nothing);
        Compare(RD, OrderSummary.ProfileOf, Position);
        Compare(RD, order => OrderSummary.Of(order).CoverSpectrum, Unordered);

        // Position i deletes the pair of the i-th and the next element, counted from the bottom.
        void Compare(OrderRule rule, Func<StrictOrder, object> reading, Func<int, object> expected)
        {
            object[] values = [.. Enumerable.Range(1, size - 1)
                .Select(i => reading(rule.Apply(Chain(size), new StepToken(new ElementPair(i - 1, i)))))];
            for (int i = 1; i < size; i++)
            {
                for (int j = 1; j < size; j++)
                {
                    Assert.Equal(expected(i).Equals(expected(j)), values[i - 1].Equals(values[j - 1]));
                }
            }
        }
    }

    /// <summary>IR7: several deletions from a total order, read by type and from the maximum of the start.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void IR7_several_deletions_from_a_total_order(int size)
    {
        OrderHistory[] histories = [.. AugmentedRule.Of(CD).Histories(Chain(size), size)];
        foreach (IGrouping<ulong, OrderHistory> byType in histories.GroupBy(history => TypeOf(history.Result)))
        {
            StrictOrder result = byType.First().Result;
            int[] chains = [.. Enumerable.Range(0, size).Where(u => (result.MinimalElements() & (1 << u)) != 0)
                .Select(u => BitOperations.PopCount((uint)result.UpSet(u)))];
            Assert.All(byType, history => Assert.Equal(chains.Length - 1, history.Tokens.Count));
            Assert.Equal(chains.Distinct().Count() == 1, byType.Select(history => BitsOf(size, history.Tokens)).Distinct().Count() == 1);
            Assert.Equal(chains.Length == 1 || (chains.Length == 2 && chains[0] == chains[1]), byType.Count() == 1);
        }

        foreach (IGrouping<int, OrderHistory> byView in histories.GroupBy(
            history => HorizonReading.ReadFrom(history.Result, size - 1).Unnamed().VisibleCount))
        {
            int seen = byView.Key;
            IEnumerable<int> lengths = byView.Select(history => history.Tokens.Count).Distinct().Order();
            Assert.Equal(seen == size ? [0] : Enumerable.Range(1, size - seen), lengths);
            Assert.True(seen == size || byView.All(history =>
                history.Tokens.Contains(new StepToken(new ElementPair(size - seen - 1, size - seen)))));
            Assert.Equal(seen >= size - 1, byView.Count() == 1);
        }
    }

    [Fact]
    public void IR7_one_original_position_with_two_event_types()
    {
        StrictOrder direct = Chain(3);
        StrictOrder after = Run(CD, direct, "ab");
        Assert.Equal(View(Run(CD, direct, "bc"), 2), View(Run(CD, after, "bc"), 2));
        Assert.NotEqual(OrderTypes.EventType(direct, T("bc")), OrderTypes.EventType(after, T("bc")));
    }

    /// <summary>IR8, parts 1 and 2: another start one step away, and a round trip that changes nothing.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void IR8_rewiring_never_fixes_the_named_start(int size)
    {
        RuleCensus census = Steps(RW, size);
        foreach (StrictOrder result in Orders(size).Where(order => census.EndingAt(order).Any()))
        {
            StrictOrder[] back = [.. census.EndingAt(result).Select(step => step.Start).Where(start => !start.Equals(result))];
            Assert.NotEmpty(back);
            Assert.Contains(back, start => census.From(result).Any(step => step.Result.Equals(start)));
        }
    }

    /// <summary>
    /// IR8, part 3, and the entries marked "none found" for RW: no type or view fixes the last event, and with two or more
    /// covering pairs none fixes the start up to renaming.
    /// </summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void IR8_what_the_type_or_a_view_fixes_under_rewiring(int size)
    {
        TypeGraph graph = new(RW, size);
        StrictOrder[] results = [.. Types(size).Where(result => graph.StartTypes(TypeOf(result)).Count > 0)];
        Assert.All(results, result =>
        {
            Assert.True(graph.EventTypes(TypeOf(result)).Count > 1);
            Assert.Equal(result.CoveringPairs().Count == 1, graph.StartTypes(TypeOf(result)).Count == 1);
        });

        foreach (IGrouping<(int, ulong, int), StrictOrder> view in results
            .SelectMany(result => Enumerable.Range(0, size).Select(h => (Result: result, Mark: h)))
            .GroupBy(entry => View(entry.Result, entry.Mark), entry => entry.Result))
        {
            Assert.True(view.SelectMany(result => graph.EventTypes(TypeOf(result))).Distinct().Count() > 1);
            Assert.True(view.SelectMany(result => graph.StartTypes(TypeOf(result))).Distinct().Count() > 1);
        }
    }

    /// <summary>The first matrix, Q4 for CD and RD from a view: a partial view on three or more elements never fixes the start.</summary>
    [Theory]
    [InlineData(2, 1, 1, 0, 0)]
    [InlineData(3, 0, 0, 0, 1)]
    [InlineData(4, 0, 0, 1, 2)]
    [InlineData(5, 0, 0, 3, 3)]
    public void Matrix_the_start_from_a_view(int size, int cdPartial, int rdPartial, int cdFull, int rdFull)
    {
        Assert.Equal((cdPartial, cdFull), Fixed(CD));
        Assert.Equal((rdPartial, rdFull), Fixed(RD));

        (int Partial, int Full) Fixed(OrderRule rule)
        {
            TypeGraph graph = new(rule, size);
            (int VisibleCount, ulong, int)[] views =
            [
                .. Types(size).SelectMany(result => Enumerable.Range(0, size).Select(h => (Result: result, Mark: h)))
                    .GroupBy(entry => View(entry.Result, entry.Mark), entry => entry.Result)
                    .Where(view => view.SelectMany(result => graph.StartTypes(TypeOf(result))).Distinct().Count() == 1)
                    .Select(view => view.Key),
            ];
            return (views.Count(view => view.VisibleCount < size), views.Count(view => view.VisibleCount == size));
        }
    }

    /// <summary>The second matrix: named witnesses for readings before and after.</summary>
    [Fact]
    public void Matrix_witnesses_for_readings_before_and_after()
    {
        // Equal views at an isolated h = c, although the relation count falls.
        Assert.Equal(View(Covers(3, "ab"), 2), View(Run(CD, Covers(3, "ab"), "ab"), 2));
        Assert.Equal(View(Covers(3, "ab"), 2), View(Run(RD, Covers(3, "ab"), "ab"), 2));

        // Under RW with h = d isolated on four elements.
        StrictOrder rewired = Run(RW, Covers(4, "ab bc"), "bc>ac");
        Assert.Equal(View(Covers(4, "ab bc"), 3), View(rewired, 3));
        Assert.Equal((3, 2), (Covers(4, "ab bc").RelatedPairCount, rewired.RelatedPairCount));

        // The view a ≺ b ≺ h, then h alone: one CD step or two.
        Assert.Equal(View(Run(CD, Chain(3), "bc"), 2), View(Run(CD, Chain(3), "ab", "bc"), 2));

        // RD on four elements with h = b: the unseen c and d may or may not have lost a relation.
        Assert.Equal(View(Covers(4, "ab"), 1), View(Covers(4, "ab cd"), 1));
        Assert.Equal(View(Run(RD, Covers(4, "ab"), "ab"), 1), View(Run(RD, Covers(4, "ab cd"), "cd", "ab"), 1));
    }

    private static StrictOrder Reverse(StrictOrder order)
    {
        return ControlRules.Reverse(order);
    }

    private static OrderHistory[] Compatible(OrderRule rule, IEnumerable<StrictOrder> starts, StrictOrder result)
    {
        return [.. starts.SelectMany(start => AugmentedRule.Of(rule).Histories(start, 64)).Where(history => history.Result.Equals(result))];
    }

    /// <summary>
    /// The steps of a rule between isomorphism types. Starts are unrestricted and at least one step is promised, so the
    /// compatible starts are all types from which the result is reached in one or more steps.
    /// </summary>
    private sealed class TypeGraph
    {
        private readonly Dictionary<ulong, HashSet<ulong>> _before = [];
        private readonly Dictionary<ulong, HashSet<(ulong, ulong, ulong)>> _events = [];

        public TypeGraph(OrderRule rule, int size)
        {
            foreach (OrderStep step in Types(size).SelectMany(rule.Steps))
            {
                ulong result = TypeOf(step.Result);
                _ = _before.TryAdd(result, []);
                _ = _events.TryAdd(result, []);
                _ = _before[result].Add(TypeOf(step.Start));
                _ = _events[result].Add(OrderTypes.EventType(step.Start, step.Token));
            }
        }

        public HashSet<(ulong, ulong, ulong)> EventTypes(ulong result)
        {
            return _events.GetValueOrDefault(result) ?? [];
        }

        public HashSet<ulong> StartTypes(ulong result)
        {
            HashSet<ulong> found = [];
            Stack<ulong> open = new([result]);
            while (open.TryPop(out ulong type))
            {
                foreach (ulong start in (_before.GetValueOrDefault(type) ?? []).Where(found.Add))
                {
                    open.Push(start);
                }
            }

            return found;
        }

        /// <summary>
        /// Results, and those with one event type, one start type and one history up to renaming. The history is fixed exactly
        /// when there is one event type and no step can come before it.
        /// </summary>
        public (int Results, int Event, int Start, int History) Counts()
        {
            return (
                _events.Count,
                _events.Values.Count(types => types.Count == 1),
                _events.Keys.Count(result => StartTypes(result).Count == 1),
                _events.Count(entry => entry.Value.Count == 1 && _before[entry.Key].All(start => !_before.ContainsKey(start))));
        }
    }
}
