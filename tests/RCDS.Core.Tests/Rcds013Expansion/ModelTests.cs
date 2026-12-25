using System.Numerics;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013.Support;
using static RCDS.Core.Tests.Rcds013Expansion.ExpansionSupport;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Phases E0 and E1 of the RCDS-013 expansion: the rules, TS1 to TS9, controls TC1 to TC12 and AU1 to AU3. These are local
/// planning statements under C0, not proof obligations.
/// </summary>
public sealed class ModelTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, NamedCutoff)];

    [Theory]
    [InlineData(1, 1, 0, 0, 0, 0, 0)]
    [InlineData(2, 3, 2, 2, 0, 2, 2)]
    [InlineData(3, 19, 30, 30, 0, 24, 102)]
    [InlineData(4, 219, 588, 588, 72, 408, 3876)]
    [InlineData(5, 4231, 16780, 16780, 5040, 10520, 179380)]
    public void The_enumeration_of_single_steps_has_the_recorded_size(
        int size, int orders, int cd, int rd, int sd, int md, int rw)
    {
        Assert.Equal(
            (orders, cd, rd, sd, md, rw),
            (Orders(size).Count, Steps(CD, size).Steps.Count, Steps(RD, size).Steps.Count, Steps(SD, size).Steps.Count,
                Steps(MD, size).Steps.Count, Steps(RW, size).Steps.Count));
    }

    /// <summary>Reachability follows the rule through orders that are not declared starts; possible starts stay declared (TD7).</summary>
    [Fact]
    public void A_census_with_one_start_still_follows_every_step()
    {
        RuleCensus census = new(CD, [Chain(3)]);
        StrictOrder none = Covers(3, "");

        Assert.Equal(new HashSet<StrictOrder> { Chain(3), Covers(3, "ab"), Covers(3, "bc"), none }, census.ReachableFrom(Chain(3)));
        Assert.Equal(new HashSet<StrictOrder> { none }, census.ReachableFrom(none));
        Assert.Equal(new HashSet<StrictOrder> { Chain(3) }, census.Reaching(none));
        Assert.Equal(new HashSet<StrictOrder> { Chain(3) }, census.Reaching(Chain(3)));
        Assert.Empty(census.Reaching(Covers(3, "ac")));
        Assert.Empty(census.EndingAt(none));
    }

    [Fact]
    public void TD7_lazy_reverse_reachability_uses_the_original_starts()
    {
        List<StrictOrder> starts = [Chain(3)];
        RuleCensus census = new(CD, starts);
        starts.Clear();

        Assert.Equal(Chain(3), Assert.Single(census.Starts));
        Assert.Equal(Chain(3), Assert.Single(census.Reaching(Covers(3, ""))));
    }

    [Fact]
    public void TD1_rejects_indices_and_carriers_that_wrap_bit_shifts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CoverGraph.AreConnected(2, 0, 0, 32));
        Assert.Throws<ArgumentOutOfRangeException>(() => CoverGraph.AreConnected(2, 0, 0, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => CoverGraph.ComponentCount(0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CoverGraph.ComponentCount(32, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderSummary.CharacteristicPolynomial(-1, 0, true));
    }

    [Fact]
    public void SH7_only_the_declared_wait_token_is_a_wait()
    {
        StepToken diagonal = new(new ElementPair(1, 1));
        Assert.False(diagonal.IsWait);
        Assert.Throws<ArgumentException>(() => OrderRule.DeletionWithWaiting.Apply(Chain(2), diagonal));
    }

    [Fact]
    public void TD6_interleaved_isomorphism_enumerators_keep_separate_permutations()
    {
        StrictOrder empty = Covers(3, "");
        IEnumerable<IReadOnlyList<int>> images = OrderTypes.Isomorphisms(empty, empty);
        using IEnumerator<IReadOnlyList<int>> first = images.GetEnumerator();
        Assert.True(first.MoveNext());
        Assert.Equal(6, images.Count());
        Assert.True(first.MoveNext());
        Assert.Equal(3, first.Current.Distinct().Count());
    }

    /// <summary>TD4: admissible tokens and results commute with every renaming.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void TD4_every_order_rule_commutes_with_renaming(int size)
    {
        OrderRule[] rules = [CD, RD, SD, MD, RW, OrderRule.PairDeletionWithReclosure, OrderRule.DeletionWithWaiting];
        foreach (OrderRule rule in rules)
        {
            foreach (StrictOrder order in Orders(size))
            {
                IReadOnlyList<OrderStep> steps = rule.Steps(order);
                foreach (int[] image in Permutations.All(size))
                {
                    HashSet<(StepToken, StrictOrder)> renamed =
                        [.. steps.Select(step => (Rename(step.Token, image), step.Result.Rename(image)))];
                    Assert.True(renamed.SetEquals(rule.Steps(order.Rename(image)).Select(step => (step.Token, step.Result))));
                }
            }
        }

        static StepToken Rename(StepToken token, int[] image)
        {
            return token.IsWait ? token : new StepToken(Move(token.Removed), token.Inserted is { } inserted ? Move(inserted) : null);
            ElementPair Move(ElementPair pair) => new(image[pair.First], image[pair.Second]);
        }
    }

    /// <summary>A related pair is admissible under RD exactly when it is covering, so CD and RD have the same tokens.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void CD_and_RD_have_the_same_tokens(int size)
    {
        Assert.All(Orders(size), order => Assert.Equal(CD.Tokens(order), RD.Tokens(order)));
    }

    /// <summary>
    /// TS1 for four classes of starts and three readings. The left side lists histories; the right side only asks whether the
    /// reading occurs in the class.
    /// </summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void TS1_a_step_is_certain_exactly_when_no_start_has_the_reading(int size)
    {
        StrictOrder[][] classes =
        [
            [.. Orders(size)],
            [.. Orders(size).Where(IsTotal)],
            [.. Orders(size).Where(order => order.DownSet(0) == (1 << size) - 1)],
            [Chain(size), StrictOrder.WithoutRelations(size)],
        ];
        Func<StrictOrder, object>[] readings = [order => order, order => TypeOf(order), order => View(order, 0)];
        foreach (OrderRule rule in new[] { CD, RD })
        {
            foreach (StrictOrder[] starts in classes)
            {
                OrderHistory[] histories = [.. starts.SelectMany(start => AugmentedRule.Of(rule).Histories(start, size * size))];
                foreach (Func<StrictOrder, object> reading in readings)
                {
                    HashSet<object> atStart = [.. starts.Select(reading)];
                    foreach (IGrouping<object, OrderHistory> compatible in histories.GroupBy(history => reading(history.Result)))
                    {
                        Assert.Equal(!atStart.Contains(compatible.Key), compatible.All(history => history.Tokens.Count > 0));
                    }
                }
            }
        }
    }

    /// <summary>TS2 and rows 1 and 2 of the matrix: what every step does to the counts.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS2_deletions_lower_a_count_that_steps_can_be_read_from(int size)
    {
        Assert.All(Steps(CD, size).Steps, step =>
        {
            Assert.Equal(BitOperations.PopCount(step.Start.CoveringCode()) - 1, BitOperations.PopCount(step.Result.CoveringCode()));
            Assert.True(step.Result.RelatedPairCount < step.Start.RelatedPairCount);
        });
        Assert.All(Steps(RD, size).Steps, step => Assert.Equal(step.Start.RelatedPairCount - 1, step.Result.RelatedPairCount));
        Assert.All(Steps(RW, size).Steps, step =>
            Assert.Equal(0UL, step.Result.CoveringCode() & Bit(step.Start, step.Token.Removed)));
    }

    /// <summary>TS3: the possible last tokens and their starts, found by listing all steps, match both criteria.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS3_both_deletions_reverse_an_insertion(int size)
    {
        foreach (StrictOrder result in Orders(size))
        {
            ElementPair[] single = [.. IncomparablePairs(result).Where(pair => StrictOrder.IsStrictOrder(size, result.Code | Bit(result, pair)))];
            Compare(RD, single);
            Compare(CD, SuitablePairs(result));

            void Compare(OrderRule rule, IEnumerable<ElementPair> criterion)
            {
                HashSet<(ElementPair, StrictOrder)> expected =
                    [.. criterion.Select(pair => (pair, StrictOrder.GenerateFromCode(size, result.Code | Bit(result, pair))!))];
                Assert.True(expected.SetEquals(Steps(rule, size).EndingAt(result).Select(step => (step.Token.Removed, step.Start))));
            }
        }
    }

    /// <summary>TS4 and TS9: reachable orders, and the number of histories to each of them.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS4_and_TS9_histories_are_all_orderings_of_the_deleted_covers(int size)
    {
        foreach (StrictOrder start in Orders(size))
        {
            ulong covers = start.CoveringCode();
            int components = CoverGraph.ComponentCount(size, covers);
            Compare(CD, _ => true);
            Compare(SD, kept => CoverGraph.ComponentCount(size, kept) == components);

            void Compare(OrderRule rule, Func<ulong, bool> isReachable)
            {
                Dictionary<StrictOrder, long> expected = [];
                foreach (ulong kept in Subsets(covers).Where(isReachable))
                {
                    StrictOrder result = StrictOrder.GenerateFromCode(size, kept)!;
                    Assert.Equal(kept, result.CoveringCode());
                    expected.Add(result, Factorial(BitOperations.PopCount(covers & ~kept)));
                }

                Dictionary<StrictOrder, long> found = [];
                foreach (OrderHistory history in AugmentedRule.Of(rule).Histories(start, size * size))
                {
                    found[history.Result] = found.GetValueOrDefault(history.Result) + 1;
                }

                Assert.Equal(expected.Count, found.Count);
                Assert.All(expected, entry => Assert.Equal(entry.Value, found[entry.Key]));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS5_RD_never_reveals_its_last_event(int size)
    {
        foreach (StrictOrder result in Orders(size))
        {
            OrderStep[] last = [.. Steps(RD, size).EndingAt(result)];
            if (IsTotal(result))
            {
                Assert.Empty(last);
            }
            else
            {
                Assert.True(last.Select(step => step.Start).Distinct().Count() >= 2);
                Assert.True(last.Select(step => step.Token).Distinct().Count() >= 2);
            }
        }
    }

    [Theory]
    [InlineData(1, 1, 0, 0)]
    [InlineData(2, 2, 0, 1)]
    [InlineData(3, 12, 0, 7)]
    [InlineData(4, 74, 72, 73)]
    [InlineData(5, 780, 840, 2611)]
    public void TS6_results_with_no_one_or_several_possible_last_CD_tokens(int size, int none, int one, int several)
    {
        int[] counts = [.. Orders(size).Select(result => Steps(CD, size).EndingAt(result).Count())];

        Assert.Equal((none, one, several), (counts.Count(c => c == 0), counts.Count(c => c == 1), counts.Count(c => c > 1)));
    }

    [Fact]
    public void TS6_the_three_named_examples()
    {
        Assert.Empty(Steps(CD, 3).EndingAt(Covers(3, "ab ac")));
        OrderStep only = Assert.Single(Steps(CD, 4).EndingAt(Covers(4, "ab bc ad")));
        Assert.Equal((T("dc"), Covers(4, "ab ad bc dc")), (only.Token, only.Start));
        Assert.Empty(Steps(CD, 4).EndingAt(only.Start));
        Assert.Equal([T("ab"), T("ba")], Steps(CD, 2).EndingAt(Covers(2, "")).Select(step => step.Token).Order(Comparer<StepToken>.Create(
            (left, right) => left.Removed.First.CompareTo(right.Removed.First))));
    }

    /// <summary>TS7 at every mark. For RW only the stated sufficient condition is compared.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS7_a_deletion_is_visible_exactly_from_above_its_upper_end(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD, SD })
        {
            foreach (OrderStep step in Steps(rule, size).Steps)
            {
                for (int h = 0; h < size; h++)
                {
                    Assert.Equal(step.Start.PrecedesOrEquals(step.Token.Removed.Second, h), IsVisible(step, h));
                }
            }
        }

        foreach (OrderStep step in Steps(RW, size).Steps)
        {
            StrictOrder without = OrderRule.WithoutCover(step.Start, step.Token.Removed);
            for (int h = 0; h < size; h++)
            {
                if (!step.Start.PrecedesOrEquals(step.Token.Removed.Second, h)
                    && !without.PrecedesOrEquals(step.Token.Inserted!.Value.Second, h))
                {
                    Assert.False(IsVisible(step, h));
                }
            }
        }

        static bool IsVisible(OrderStep step, int mark)
        {
            return HorizonReading.ReadFrom(step.Start, mark) != HorizonReading.ReadFrom(step.Result, mark);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void TS8_rewiring_never_adds_a_cover(int size)
    {
        foreach (OrderStep step in Steps(RW, size).Steps)
        {
            ulong without = OrderRule.WithoutCover(step.Start, step.Token.Removed).CoveringCode();
            ulong covers = step.Result.CoveringCode();
            Assert.Equal(0UL, covers & ~(without | Bit(step.Start, step.Token.Inserted!.Value)));
            Assert.Equal(
                OrderRule.IsCoverPreserving(step),
                BitOperations.PopCount(covers) == BitOperations.PopCount(step.Start.CoveringCode()));
        }

        if (size == 4)
        {
            Assert.Equal(Covers(4, "ab bc"), Run(RW, Covers(4, "ab ac ad"), "ad>bc"));
        }
    }

    [Fact]
    public void TC1_a_step_need_not_change_the_order()
    {
        ulong arcs = Code(3, "ab bc ac");
        ulong fewer = GeneratorDeletion.Delete(3, arcs, P("ac"));

        Assert.NotEqual(arcs, fewer);
        Assert.Equal(GeneratorDeletion.OrderOf(3, arcs), GeneratorDeletion.OrderOf(3, fewer));
        Assert.Equal(Chain(3), Run(OrderRule.PairDeletionWithReclosure, Chain(3), "ac"));
        Assert.Throws<ArgumentException>(() => GeneratorDeletion.Delete(3, fewer, P("ac")));
        Assert.Throws<ArgumentException>(() => GeneratorDeletion.Delete(2, Code(2, "ab ba"), P("ab")));
    }

    /// <summary>The reclosure variant: covering pairs behave as in RD, and the others return at once.</summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void The_reclosure_variant_only_adds_steps_without_effect(int size)
    {
        foreach (OrderStep step in Orders(size).SelectMany(OrderRule.PairDeletionWithReclosure.Steps))
        {
            Assert.Equal(
                RD.Tokens(step.Start).Contains(step.Token) ? RD.Apply(step.Start, step.Token) : step.Start, step.Result);
        }
    }

    [Fact]
    public void TC2_two_histories_with_the_same_endpoints()
    {
        Same(CD, Covers(4, "ab cd"), "ab", "cd");
        Same(RD, Covers(4, "ab cd"), "ab", "cd");
        Same(SD, Covers(5, "ac ad ae bc bd be"), "ac", "bd");
        Same(RW, Covers(4, "ab cd"), "ab>ad", "cd>cb");

        static void Same(OrderRule rule, StrictOrder start, string first, string second)
        {
            Assert.Equal(Run(rule, start, first, second), Run(rule, start, second, first));
        }
    }

    [Fact]
    public void TC3_and_TC4_distinct_starts_with_one_endpoint_and_a_change_within_a_type()
    {
        StrictOrder join = Covers(3, "ac bc");
        Assert.Equal(Run(CD, Chain(3), "ab"), Run(CD, join, "ac"));
        Assert.NotEqual(TypeOf(Chain(3)), TypeOf(join));
        Assert.Equal(Run(RW, Covers(3, "ab"), "ab>ac"), Run(RW, Covers(3, "bc"), "bc>ac"));

        StrictOrder moved = Run(RW, Covers(3, "ab"), "ab>ac");
        Assert.NotEqual(Covers(3, "ab"), moved);
        Assert.Equal(TypeOf(Covers(3, "ab")), TypeOf(moved));

        // Row 9 for RW: the same step on four elements is invisible from the unrelated element d.
        StrictOrder wide = Covers(4, "ab");
        Assert.Equal(HorizonReading.ReadFrom(wide, 3), HorizonReading.ReadFrom(Run(RW, wide, "ab>ac"), 3));
    }

    [Fact]
    public void TC5_a_change_that_one_element_does_not_see()
    {
        StrictOrder cd = Run(CD, Chain(3), "bc");
        StrictOrder rd = Run(RD, Chain(3), "bc");

        Assert.Equal(HorizonReading.ReadFrom(Chain(3), 1), HorizonReading.ReadFrom(cd, 1));
        Assert.Equal(HorizonReading.ReadFrom(Chain(3), 1), HorizonReading.ReadFrom(rd, 1));
        Assert.Equal((Set("c"), 0UL), (HorizonReading.ReadFrom(cd, 2).Visible, HorizonReading.ReadFrom(cd, 2).RelationCode));
        Assert.Equal((Set("ac"), Code(3, "ac")), (HorizonReading.ReadFrom(rd, 2).Visible, HorizonReading.ReadFrom(rd, 2).RelationCode));
    }

    [Fact]
    public void TC6_TC7_and_TC9_counts_that_miss_a_rewiring()
    {
        StrictOrder up = Run(RW, Chain(3), "bc>ac");
        StrictOrder down = Run(RW, Chain(3), "bc>ca");
        Assert.All([Chain(3), up, down], order => Assert.Equal(2, order.CoveringPairs().Count));
        Assert.Equal((2, 1), (BitOperations.PopCount((uint)up.MaximalElements()), BitOperations.PopCount((uint)down.MaximalElements())));
        Assert.NotEqual(TypeOf(up), TypeOf(down));
        Assert.NotEqual(TypeOf(Chain(3)), TypeOf(up));
        Assert.All(RW.Steps(Chain(3)).Where(step => step.Result.Equals(up) || step.Result.Equals(down)),
            step => Assert.True(OrderRule.IsCoverPreserving(step)));

        Assert.Equal(Covers(3, "ab"), Run(RW, Covers(3, "ab"), "ab>ac", "ac>ab"));
    }

    [Fact]
    public void TC10_to_TC12_partiality_origin_class_and_event_log()
    {
        Assert.Throws<ArgumentException>(() => RD.Apply(Chain(3), T("ac")));
        Assert.Throws<ArgumentException>(() => CD.Apply(Chain(3), T("ac")));
        Assert.Throws<ArgumentException>(() => RW.Apply(Chain(3), T("ab")));

        // TC11: "not total, so a deletion occurred" is sound for total starts and false for the empty history below.
        Assert.All(Orders(3).Where(IsTotal).SelectMany(CD.Steps), step => Assert.False(IsTotal(step.Result)));
        Assert.False(IsTotal(AugmentedRule.Of(CD).Histories(Covers(2, ""), 0).Single().Result));

        // TC12: a stored list answers what the endpoints leave open, because it was supplied.
        OrderHistory[] full = [.. AugmentedRule.Of(CD).Histories(Covers(4, "ab cd"), 2).Where(history => history.Tokens.Count == 2)];
        Assert.Equal(2, full.Length);
        Assert.Single(full.Select(history => history.Result).Distinct());
        Assert.Equal(2, full.Select(history => string.Join(' ', history.Tokens)).Distinct().Count());
    }

    [Fact]
    public void The_restricted_origin_example_separates_CD_from_RD()
    {
        Assert.Equal(TypeOf(Run(CD, Chain(3), "ab")), TypeOf(Run(CD, Chain(3), "bc")));
        Assert.NotEqual(TypeOf(Run(RD, Chain(3), "ab")), TypeOf(Run(RD, Chain(3), "bc")));

        StrictOrder[] total = [.. Orders(3).Where(IsTotal)];
        Assert.Equal(2, new RuleCensus(RD, total).EndingAt(Covers(3, "ac bc")).Count());
        Assert.Equal(2, new RuleCensus(CD, total).EndingAt(Covers(3, "bc")).Count());
    }

    [Fact]
    public void Matrix_rows_4_5_and_7_named_witnesses()
    {
        // Row 4, SD: the result of TC2 has at least two possible last tokens. Row 5, SD: the TS6 example.
        StrictOrder result = Run(SD, Covers(5, "ac ad ae bc bd be"), "ac", "bd");
        HashSet<StepToken> last = [.. Steps(SD, 5).EndingAt(result).Select(step => step.Token)];
        Assert.Contains(T("ac"), last);
        Assert.Contains(T("bd"), last);
        Assert.Equal(T("dc"), Assert.Single(Steps(SD, 4).EndingAt(Covers(4, "ab bc ad"))).Token);

        // Row 5, RW on two elements.
        Assert.Equal(T("ab>ba"), Assert.Single(Steps(RW, 2).EndingAt(Covers(2, "ba"))).Token);

        // Row 5, GD: the only acyclic set that loses one arc and leaves {ab, bc}.
        ElementPair[] added = [.. Realization.DistinctPairs(3).Where(arc => (Code(3, "ab bc") & StrictOrder.Bit(3, arc.First, arc.Second)) == 0
            && GeneratorDeletion.OrderOf(3, Code(3, "ab bc") | StrictOrder.Bit(3, arc.First, arc.Second)) is not null)];
        Assert.Equal(P("ac"), Assert.Single(added));

        // Row 7, RD.
        Assert.Equal("bc ac", Assert.Single(Schedules(RD, Chain(3), "bc", "ac")).Schedule);
    }

    /// <summary>
    /// AU1: the deletion branch of the link move, coded from its description (delete the rectangle, then restore a pair when
    /// some element between its ends is unrelated to x or to y), gives the same result as CD.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void AU1_the_literal_link_removal_is_CD(int size)
    {
        foreach (OrderStep step in Steps(CD, size).Steps)
        {
            (int x, int y) = (step.Token.Removed.First, step.Token.Removed.Second);
            StrictOrder start = step.Start;
            ulong kept = StrictOrder.CodeOf(size, start.RelatedPairs().Where(pair =>
                !(start.PrecedesOrEquals(pair.First, x) && start.PrecedesOrEquals(y, pair.Second))
                || Enumerable.Range(0, size).Any(w => start.Precedes(pair.First, w) && start.Precedes(w, pair.Second)
                    && (IsUnrelated(start, w, x) || IsUnrelated(start, w, y)))));
            Assert.Equal(step.Result.Code, kept);
        }

        static bool IsUnrelated(StrictOrder order, int u, int v)
        {
            return u != v && !order.Precedes(u, v) && !order.Precedes(v, u);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void AU2_one_CD_predecessor_means_one_step(int size)
    {
        foreach (StrictOrder result in Orders(size))
        {
            OrderStep[] last = [.. Steps(CD, size).EndingAt(result)];
            if (last.Length == 1)
            {
                Assert.Empty(Steps(CD, size).EndingAt(last[0].Start));
            }
        }
    }

    [Fact]
    public void AU3_natural_labels_and_the_wording_point()
    {
        StrictOrder[] natural = [.. Orders(2).Where(order => order.RelatedPairs().All(pair => pair.First < pair.Second))];
        Assert.Equal(T("ab"), Assert.Single(new RuleCensus(CD, natural).EndingAt(Covers(2, ""))).Token);
        Assert.Equal(2, Steps(CD, 2).EndingAt(Covers(2, "")).Count());

        // Inserting (b, c) into {ab, ac} creates no further link, yet it destroys (a, c).
        StrictOrder inserted = Realization.Realize(Covers(3, "ab ac"), P("bc"));
        Assert.Equal(Code(3, "ab bc"), inserted.CoveringCode());
        Assert.False(IsSuitable(Covers(3, "ab ac"), P("bc")));
    }
}
