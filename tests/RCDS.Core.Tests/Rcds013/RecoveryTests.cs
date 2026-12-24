using RCDS.Core.Rcds013;
using static RCDS.Core.Tests.Rcds013.Support;

namespace RCDS.Core.Tests.Rcds013;

/// <summary>
/// RCDS-013 Phase 0D: what the result of one step recovers about the original and the outcome (M1 to M6, Table 1 and Z1 to
/// Z9). A decoder is modeled by grouping the enumerated realizations by what it is given; the stated criteria are evaluated
/// separately and compared.
/// </summary>
public sealed class RecoveryTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, StepCutoff)];

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M1_the_fibre_of_every_result(int size)
    {
        RealizationCensus census = Census(size);
        foreach (StrictOrder result in census.Orders)
        {
            IReadOnlyList<RealizationStep> all = census.Fibre(result, changeKnown: false);
            IReadOnlyList<RealizationStep> changed = census.Fibre(result, changeKnown: true);

            Assert.Equal(result.RelatedPairCount >= 1, all.Count > 0);
            Assert.Equal(result.RelatedPairCount >= 1, changed.Count > 0);
            Assert.Equal(result.RelatedPairs(), all.Where(step => !step.ChangesStructure).Select(step => step.Token));
            Assert.Equal(result.CoveringCode(), StrictOrder.CodeOf(size, changed.Select(step => step.Token)));
        }

        Assert.Equal(size <= 2, census.Orders.All(result => census.Fibre(result, changeKnown: true).Count <= 1));
        Assert.Equal(size == 1, census.Orders.All(result => census.Fibre(result, changeKnown: false).Count <= 1));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M2_the_sources_for_a_known_outcome_form_the_stated_interval(int size)
    {
        RealizationCensus census = Census(size);
        ulong[] codes = [.. census.Orders.Select(order => order.Code)];
        foreach (StrictOrder result in census.Orders)
        {
            ILookup<ElementPair, ulong> sources =
                census.Fibre(result, changeKnown: true).ToLookup(step => step.Token, step => step.Original.Code);
            foreach (ElementPair k in result.CoveringPairs())
            {
                ulong lower = WithoutCover(result, k).Code;
                ulong upper = result.Code & ~StrictOrder.Bit(size, k.First, k.Second);
                HashSet<ulong> interval = [.. codes.Where(code => (lower & ~code) == 0 && (code & ~upper) == 0)];
                Assert.True(interval.SetEquals(sources[k]));
                Assert.Contains(lower, interval);
                Assert.Contains(upper, interval);

                StrictOrder without = WithoutCover(result, k);
                bool stated = result.CoveringPairs().All(cover =>
                    (cover.Second != k.First || without.Precedes(cover.First, k.Second))
                    && (cover.First != k.Second || without.Precedes(k.First, cover.Second)));
                Assert.Equal(stated, interval.Count == 1);
                Assert.True(result.Height() > 2 || interval.Count == 1);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M3_named_recovery_from_the_result(int size)
    {
        foreach ((StrictOrder result, TallyPair tally) in TallyPair.Group(Census(size).Steps, step => step.Result))
        {
            bool single = result.RelatedPairCount == 1;

            // A2.
            Assert.False(tally.All.OriginalIsFixed);
            Assert.True(tally.Changed.Count > 0 && tally.Unchanged.Count > 0);
            Assert.Equal(single, tally.All.TokenIsFixed);

            // A2 with change known.
            Assert.Equal(single, tally.Changed.OriginalIsFixed);
            Assert.Equal(single, tally.Changed.TokenIsFixed);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M3_recovery_with_the_original_or_the_outcome_supplied(int size)
    {
        // A3: the original is known.
        foreach (((StrictOrder original, StrictOrder result), TallyPair tally) in
            TallyPair.Group(Census(size).Steps, step => (step.Original, step.Result)))
        {
            Assert.Equal(!original.Equals(result) || result.RelatedPairCount == 1, tally.All.TokenIsFixed);
        }

        // A4: the outcome is known, without and with the fact of change.
        foreach (((ElementPair token, StrictOrder result), TallyPair tally) in
            TallyPair.Group(Census(size).Steps, step => (step.Token, step.Result)))
        {
            ulong bit = StrictOrder.Bit(size, token.First, token.Second);
            bool covering = (result.CoveringCode() & bit) != 0;
            Assert.Equal(!covering, tally.All.OriginalIsFixed);
            Assert.Equal(covering, tally.Changed.Count > 0);
            Assert.True(tally.Unchanged.Count > 0);
            if (covering)
            {
                Assert.Equal(WithoutCover(result, token).Code == (result.Code & ~bit), tally.Changed.OriginalIsFixed);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M4_unnamed_recovery_is_symmetry_of_the_covering_pairs(int size)
    {
        Dictionary<StrictOrder, ulong> types = Census(size).Orders.ToDictionary(order => order, order => order.CanonicalCode());
        foreach (StrictOrder result in Census(size).Orders.Where(order => order.RelatedPairCount > 0))
        {
            IReadOnlyList<RealizationStep> all = Census(size).Fibre(result, changeKnown: false);
            IReadOnlyList<RealizationStep> changed = Census(size).Fibre(result, changeKnown: true);

            bool typeFixed = changed.Select(step => types[step.Original]).Distinct().Count() == 1;
            bool eventFixed = changed.Select(step => step.Original.CanonicalCode(step.Token)).Distinct().Count() == 1;
            bool symmetric = CarriesAnyToAny(result, result.CoveringCode());

            Assert.Equal(symmetric, typeFixed);
            Assert.Equal(symmetric, eventFixed);
            Assert.True(!symmetric || result.Height() == 2);

            // The A1 rows without the fact of change.
            Assert.True(all.Select(step => types[step.Original]).Distinct().Count() > 1);
            Assert.Equal(
                symmetric,
                CarriesAnyToAny(result, StrictOrder.CodeOf(size, all.Select(step => step.Token).Distinct())));
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M5_the_relations_that_certainly_held_before(int size)
    {
        foreach ((StrictOrder result, TallyPair tally) in TallyPair.Group(Census(size).Steps, step => step.Result))
        {
            Assert.Equal(UncutPairs(result), tally.All.InEveryOriginal);
            Assert.Equal(UncutPairs(result), tally.Changed.InEveryOriginal);
            Assert.Equal(0UL, tally.All.InEveryOriginal & result.CoveringCode());
            Assert.Equal(result.Code, tally.All.InSomeOriginal);
            Assert.Equal(result.RelatedPairCount == 1 ? 0 : result.Code, tally.Changed.InSomeOriginal);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void M6_bounds_on_the_original(int size)
    {
        foreach (IGrouping<StrictOrder, RealizationStep> fibre in Census(size).Steps.GroupBy(step => step.Result))
        {
            StrictOrder result = fibre.Key;
            int m = result.RelatedPairCount;
            int[] generated = [.. result.CoveringPairs().Select(k => WithoutCover(result, k).RelatedPairCount)];
            int least = generated.Min();
            int[] changedCounts =
                [.. fibre.Where(step => step.ChangesStructure).Select(step => step.Original.RelatedPairCount).Distinct().Order()];
            Assert.Equal(Enumerable.Range(least, m - least), changedCounts);
            Assert.Equal(generated.All(count => count == m - 1), changedCounts.Length == 1);

            foreach (StrictOrder source in fibre.Select(step => step.Original).Distinct())
            {
                Assert.InRange(result.Height(), source.Height(), 2 * source.Height());
                Assert.InRange(source.Width(), result.Width(), 2 * result.Width());
                Assert.InRange(source.ComponentCount(), result.ComponentCount(), result.ComponentCount() + 1);
                int extra = source.MinimalElements() & ~result.MinimalElements();
                Assert.Equal(0, result.MinimalElements() & ~source.MinimalElements());
                Assert.True(int.PopCount(extra) <= 1);
            }
        }
    }

    /// <summary>M6: the height and width bounds are attained. The width example has six elements, beyond the census.</summary>
    [Fact]
    public void M6_the_height_and_width_bounds_are_attained()
    {
        StrictOrder chain = StrictOrder.Generate(4, Ps("ab bc cd"))!;
        StrictOrder halves = WithoutCover(chain, P("bc"));
        Assert.Equal(chain, Realization.Realize(halves, P("bc")));
        Assert.Equal((4, 2), (chain.Height(), halves.Height()));

        StrictOrder joined = StrictOrder.Generate(6, Ps("ac bc cd de df"))!;
        StrictOrder split = WithoutCover(joined, P("cd"));
        Assert.Equal(joined, Realization.Realize(split, P("cd")));
        Assert.Equal((2, 4), (joined.Width(), split.Width()));
    }

    /// <summary>Table 1, written by hand in the packet.</summary>
    [Fact]
    public void Table_1_lists_every_way_to_reach_the_three_element_chain()
    {
        (string Original, string Token)[] expected =
        [
            ("ab bc ac", "ab"), ("ab bc ac", "bc"), ("ab bc ac", "ac"),
            ("bc", "ab"), ("ac bc", "ab"), ("ab", "bc"), ("ab ac", "bc"),
        ];

        IReadOnlyList<RealizationStep> fibre = Census(3).Fibre(Order(3, "ab bc ac"), changeKnown: false);

        Assert.Equal(7, fibre.Count);
        Assert.Equal(
            expected.Select(row => (Order(3, row.Original), P(row.Token))).ToHashSet(),
            fibre.Select(step => (step.Original, step.Token)).ToHashSet());
        Assert.Equal(4, fibre.Select(step => step.Original.CanonicalCode()).Distinct().Count());
    }

    [Fact]
    public void Z1_and_Z4_the_smallest_collision_and_the_smallest_recovery()
    {
        StrictOrder ab = Order(2, "ab");
        Assert.Equal(2, Census(2).Fibre(ab, changeKnown: false).Count);
        Assert.Single(Census(2).Fibre(ab, changeKnown: false).Select(step => step.Token).Distinct());

        RealizationStep only = Assert.Single(Census(2).Fibre(ab, changeKnown: true));
        Assert.Equal((Order(2, ""), P("ab")), (only.Original, only.Token));
    }

    [Fact]
    public void Z2_and_Z3_collisions_of_outcomes_and_of_originals()
    {
        StrictOrder chain = Order(3, "ab bc ac");
        Assert.Equal(chain, Realization.Realize(Order(3, "ab"), P("bc")));
        Assert.Equal(chain, Realization.Realize(Order(3, "bc"), P("ab")));
        Assert.Equal(Order(3, "ab").CanonicalCode(), Order(3, "bc").CanonicalCode());
        Assert.NotEqual(Order(3, "ab").CanonicalCode(P("bc")), Order(3, "bc").CanonicalCode(P("ab")));

        Assert.Equal(chain, Realization.Realize(Order(3, "ab ac"), P("bc")));
        Assert.NotEqual(Order(3, "ab").CanonicalCode(), Order(3, "ab ac").CanonicalCode());
    }

    [Fact]
    public void Z5_recovery_only_up_to_symmetry()
    {
        IReadOnlyList<RealizationStep> changed = Census(4).Fibre(Order(4, "ab cd"), changeKnown: true);

        Assert.Equal(2, changed.Count);
        Assert.Single(changed.Select(step => step.Original.CanonicalCode(step.Token)).Distinct());
    }

    [Fact]
    public void Z6_a_certain_relation_without_a_recoverable_event()
    {
        StrictOrder diamond = Order(4, "ab ac bd cd ad");
        IReadOnlyList<RealizationStep> changed = Census(4).Fibre(diamond, changeKnown: true);

        Assert.All(changed, step => Assert.True(step.Original.Contains(P("ad"))));
        Assert.Equal(4, changed.Select(step => step.Token).Distinct().Count());
        Assert.True(changed.Select(step => step.Original.CanonicalCode()).Distinct().Count() > 1);
    }

    [Fact]
    public void Z7_height_two_does_not_imply_recovery_up_to_symmetry()
    {
        StrictOrder result = Order(5, "ab cd ce");

        Assert.Equal(2, result.Height());
        Assert.NotEqual(Order(5, "cd ce").CanonicalCode(), Order(5, "ab ce").CanonicalCode());
    }

    /// <summary>Z8 and Z9: a promise about the original, or a log of the token, supplies what it seems to recover.</summary>
    [Fact]
    public void Z8_and_Z9_side_information_supplies_the_answer()
    {
        StrictOrder ab = Order(2, "ab");
        Assert.Single(Census(2).Fibre(ab, changeKnown: false), step => step.Original.RelatedPairCount == 0);

        // A log of the token names the outcome, and still leaves the original open.
        Assert.Equal(2, Census(2).Fibre(ab, changeKnown: false).Count(step => step.Token == P("ab")));
    }

    private static bool CarriesAnyToAny(StrictOrder order, ulong pairs)
    {
        IReadOnlyList<ElementPair> list = StrictOrder.PairsOf(order.Size, pairs);
        ulong reached = order.Symmetries().Aggregate(
            0UL, (orbit, image) => orbit | StrictOrder.Bit(order.Size, image[list[0].First], image[list[0].Second]));
        return (pairs & ~reached) == 0;
    }
}
