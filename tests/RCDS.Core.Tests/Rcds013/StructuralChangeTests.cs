using RCDS.Core.Rcds013;
using static RCDS.Core.Tests.Rcds013.Support;

namespace RCDS.Core.Tests.Rcds013;

/// <summary>
/// RCDS-013 Phase 0A and 0C: admissibility, the realization operator, structural change and its controls (D1 to D6, H1, V1
/// to V5, W1 to W6, W9). W7 and local finiteness need infinite carriers and cannot be represented; W8 changes the carrier,
/// which D4 cannot do.
/// </summary>
public sealed class StructuralChangeTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, StepCutoff)];

    /// <summary>Orders, admissible realizations and realizations that change the structure, for each carrier size.</summary>
    [Theory]
    [InlineData(1, 1, 0, 0)]
    [InlineData(2, 3, 4, 2)]
    [InlineData(3, 19, 78, 42)]
    [InlineData(4, 219, 1836, 1044)]
    [InlineData(5, 4231, 60140, 35660)]
    public void The_census_has_the_recorded_size(int size, int orders, int steps, int changes)
    {
        RealizationCensus census = Census(size);

        Assert.Equal(orders, census.Orders.Distinct().Count());
        Assert.Equal(orders, census.Orders.Count);
        Assert.Equal(steps, census.Steps.Count);
        Assert.Equal(changes, census.Steps.Count(step => step.ChangesStructure));
    }

    /// <summary>The packet's drafting checks reported totals over one to five elements; the committed census reproduces them.</summary>
    [Fact]
    public void The_census_reproduces_the_totals_of_the_drafting_checks()
    {
        Assert.Equal(62058, Enumerable.Range(1, StepCutoff).Sum(size => Census(size).Steps.Count));
        Assert.Equal(36748, Enumerable.Range(1, StepCutoff).Sum(size => Census(size).Steps.Count(step => step.ChangesStructure)));
    }

    /// <summary>
    /// V1: the insertion formula against the intersection of all enumerated orders that contain the original and the token.
    /// </summary>
    [Theory]
    [MemberData(nameof(Sizes))]
    public void V1_the_precondition_is_exact_and_the_result_is_the_smallest_extension(int size)
    {
        ulong[] codes = [.. Census(size).Orders.Select(order => order.Code)];
        foreach (StrictOrder original in Census(size).Orders)
        {
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    ElementPair token = new(x, y);
                    ulong required = original.Code | StrictOrder.Bit(size, x, y);
                    ulong common = ulong.MaxValue;
                    bool exists = false;
                    foreach (ulong code in codes)
                    {
                        if ((required & ~code) == 0)
                        {
                            exists = true;
                            common &= code;
                        }
                    }

                    ulong inserted = Realization.InsertedCode(original, token);
                    bool admissible = Realization.IsAdmissible(original, token);
                    Assert.Equal(exists, admissible);
                    Assert.Equal(admissible, StrictOrder.IsStrictOrder(size, inserted));
                    if (admissible)
                    {
                        Assert.Equal(common, inserted);
                    }
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void V2_change_incomparability_nonisomorphism_and_growth_coincide(int size)
    {
        Dictionary<StrictOrder, ulong> types = Census(size).Orders.ToDictionary(order => order, order => order.CanonicalCode());
        foreach (RealizationStep step in Census(size).Steps)
        {
            bool incomparable = !step.Original.Contains(step.Token)
                && !step.Original.Precedes(step.Token.Second, step.Token.First);

            Assert.Equal(incomparable, step.ChangesStructure);
            Assert.Equal(incomparable, types[step.Original] != types[step.Result]);
            Assert.Equal(incomparable, step.Result.RelatedPairCount > step.Original.RelatedPairCount);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void V3_the_added_pairs_and_the_changed_pasts_are_as_stated(int size)
    {
        foreach (RealizationStep step in Census(size).Steps.Where(step => step.ChangesStructure))
        {
            StrictOrder s = step.Original;
            (int x, int y) = step.Token;
            bool single = Enumerable.Range(0, size).All(u =>
                (!s.Precedes(u, x) || s.Precedes(u, y)) && (!s.Precedes(y, u) || s.Precedes(x, u)));
            Assert.Equal(single, step.Result.RelatedPairCount == s.RelatedPairCount + 1);

            for (int v = 0; v < size; v++)
            {
                int gained = step.Result.DownSet(v) & ~s.DownSet(v);
                Assert.Equal(s.PrecedesOrEquals(y, v) && !s.Precedes(x, v), gained != 0);
                Assert.Equal(gained == 0 ? 0 : s.DownSet(x) & ~s.DownSet(v), gained);
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void V4_what_a_step_preserves(int size)
    {
        foreach (RealizationStep step in Census(size).Steps)
        {
            (StrictOrder s, StrictOrder r) = (step.Original, step.Result);
            Assert.True(s.IsContainedIn(r));
            Assert.True(StrictOrder.IsStrictOrder(size, r.Code));
            Assert.True(r.Height() >= s.Height());
            Assert.True(r.Width() <= s.Width());
            Assert.Equal(s.MinimalElements() & ~(1 << step.Token.Second), r.MinimalElements());
            Assert.Equal(s.MaximalElements() & ~(1 << step.Token.First), r.MaximalElements());
            Assert.Equal(s.ComponentCount() - (InSameComponent(s, step.Token) ? 0 : 1), r.ComponentCount());
        }
    }

    [Fact]
    public void V4_counterexamples_to_wider_preservation()
    {
        // E4: the covering pair (a,c) is lost while the number of covering pairs stays at two.
        StrictOrder fork = Order(3, "ab ac");
        StrictOrder chain = Realization.Realize(fork, P("bc"));
        Assert.Equal(Ps("ab ac"), fork.CoveringPairs());
        Assert.Equal(Ps("ab bc"), chain.CoveringPairs());

        // a, b before c, d with token (a,b): four covering pairs become three.
        StrictOrder square = Order(4, "ac ad bc bd");
        Assert.Equal(4, square.CoveringPairs().Count);
        Assert.Equal(Ps("ab bc bd"), Realization.Realize(square, P("ab")).CoveringPairs());

        // E2: covering pairs, height, width and components all change.
        StrictOrder pair = Order(3, "ab");
        StrictOrder result = Realization.Realize(pair, P("bc"));
        Assert.Equal((1, 2, 2, 2), (pair.CoveringPairs().Count, pair.Height(), pair.Width(), pair.ComponentCount()));
        Assert.Equal((2, 3, 1, 1), (result.CoveringPairs().Count, result.Height(), result.Width(), result.ComponentCount()));
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void V5_some_outcome_changes_the_structure_exactly_when_the_order_is_not_total(int size)
    {
        ILookup<StrictOrder, RealizationStep> steps = Census(size).Steps.ToLookup(step => step.Original);
        int allPairs = size * (size - 1) / 2;
        foreach (StrictOrder order in Census(size).Orders)
        {
            int incomparable = allPairs - order.RelatedPairCount;
            Assert.Equal(2 * incomparable, steps[order].Count(step => step.ChangesStructure));
        }

        Assert.Equal(size == 1, Census(size).Steps.Count == 0);
    }

    /// <summary>D6: admissibility and the operator commute with every renaming.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void D6_the_rule_commutes_with_renaming(int size)
    {
        int[][] renamings = [.. StrictOrder.WithoutRelations(size).Symmetries()];
        foreach (StrictOrder order in Census(size).Orders)
        {
            foreach (int[] image in renamings)
            {
                StrictOrder renamed = order.Rename(image);
                foreach (ElementPair token in Realization.DistinctPairs(size))
                {
                    ElementPair moved = new(image[token.First], image[token.Second]);
                    bool admissible = Realization.IsAdmissible(order, token);
                    Assert.Equal(admissible, Realization.IsAdmissible(renamed, moved));
                    if (admissible)
                    {
                        Assert.Equal(Realization.Realize(order, token).Rename(image), Realization.Realize(renamed, moved));
                    }
                }
            }
        }
    }

    [Fact]
    public void Examples_E1_to_E8_have_the_recorded_results()
    {
        StrictOrder none = Order(3, "");
        StrictOrder ab = Order(3, "ab");
        StrictOrder chain = Order(3, "ab bc ac");

        Assert.Equal(ab, Realization.Realize(ab, P("ab")));
        Assert.Equal(chain, Realization.Realize(ab, P("bc")));
        Assert.Equal(chain, Realization.Realize(Order(3, "bc"), P("ab")));
        Assert.Equal(chain, Realization.Realize(Order(3, "ab ac"), P("bc")));
        Assert.NotEqual(ab.CanonicalCode(), Order(3, "ab ac").CanonicalCode());
        Assert.Equal(ab, Realization.Realize(none, P("ab")));
        Assert.Equal(chain, RealizationHistory.Compose(none, Ps("ab bc"))!.Result);
        Assert.Equal(chain, RealizationHistory.Compose(none, Ps("bc ab"))!.Result);
        Assert.NotEqual(HorizonReading.ReadFrom(none, 1), HorizonReading.ReadFrom(ab, 1));
        Assert.Equal(HorizonReading.ReadFrom(none, 2), HorizonReading.ReadFrom(ab, 2));
    }

    [Fact]
    public void N7_an_inadmissible_token_is_rejected_and_is_not_an_identity_step()
    {
        StrictOrder ab = Order(2, "ab");

        Assert.False(Realization.IsAdmissible(ab, P("ba")));
        Assert.False(Realization.IsAdmissible(ab, P("aa")));
        Assert.Throws<ArgumentException>(() => Realization.Realize(ab, P("ba")));
    }

    [Fact]
    public void W3_a_chain_admits_outcomes_but_no_change()
    {
        StrictOrder chain = Order(3, "ab bc ac");
        RealizationStep[] steps = [.. Census(3).Steps.Where(step => step.Original.Equals(chain))];

        Assert.Equal(3, steps.Length);
        Assert.DoesNotContain(steps, step => step.ChangesStructure);
    }

    /// <summary>W4 and W5: without the add-only hypothesis a different result can be isomorphic to the original.</summary>
    [Fact]
    public void W4_and_W5_other_internal_rules_break_V2()
    {
        StrictOrder ab = Order(2, "ab");
        StrictOrder exchanged = ControlRules.Exchange(ab, P("ab"));
        Assert.NotEqual(ab, exchanged);
        Assert.Equal(ab.CanonicalCode(), exchanged.CanonicalCode());

        StrictOrder reversed = ControlRules.Reverse(ab);
        Assert.NotEqual(ab, reversed);
        Assert.Equal(ab.CanonicalCode(), reversed.CanonicalCode());

        StrictOrder fork = Order(3, "ab ac");
        Assert.NotEqual(fork.CanonicalCode(), ControlRules.Reverse(fork).CanonicalCode());
    }

    /// <summary>W6 and N1: a mark changes the decorated structure only, and the token is read from the mark.</summary>
    [Fact]
    public void W6_a_decoration_does_not_change_the_structure()
    {
        StrictOrder none = Order(3, "");
        (StrictOrder Structure, ElementPair Mark) first = (none, P("ab"));
        (StrictOrder Structure, ElementPair Mark) second = (none, P("bc"));

        Assert.NotEqual(first, second);
        Assert.Equal(first.Structure, second.Structure);
    }

    [Fact]
    public void W9_dropping_the_forced_pairs_leaves_the_class()
    {
        ulong code = ControlRules.InsertWithoutForcedPairs(Order(3, "ab"), P("bc"));

        Assert.False(StrictOrder.IsStrictOrder(3, code));
        Assert.Equal(Order(3, "ab bc ac"), StrictOrder.GenerateFromCode(3, code));
    }

    [Fact]
    public void Constructors_reject_relations_outside_the_class()
    {
        Assert.Throws<ArgumentException>(() => StrictOrder.FromRelatedPairs(3, P("ab"), P("bc")));
        Assert.Throws<ArgumentException>(() => StrictOrder.FromRelatedPairs(2, P("aa")));
        Assert.Null(StrictOrder.Generate(3, Ps("ab bc ca")));
        Assert.Throws<ArgumentOutOfRangeException>(() => StrictOrder.WithoutRelations(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => StrictOrder.WithoutRelations(StrictOrder.MaxSize + 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StrictOrder.FromRelatedPairs(2, new ElementPair(0, 2)));
        Assert.Throws<ArgumentOutOfRangeException>(() => RealizationCensus.Create(RealizationCensus.MaxSize + 1));
    }

    [Fact]
    public void Invalid_element_indices_cannot_alias_bits_on_the_carrier()
    {
        StrictOrder ab = Order(2, "ab");
        ElementPair invalid = new(32, 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => StrictOrder.Bit(2, 32, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ab.Precedes(0, 33));
        Assert.Throws<ArgumentOutOfRangeException>(() => ab.PrecedesOrEquals(32, 32));
        Assert.Throws<ArgumentOutOfRangeException>(() => ab.DownSet(32));
        Assert.Throws<ArgumentOutOfRangeException>(() => ab.UpSet(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => StrictOrder.PairsOf(2, 1UL << 4));
        Assert.False(Realization.IsAdmissible(ab, invalid));
        Assert.False(Realization.IsAdmissible(ab, new ElementPair(0, -1)));
        Assert.Null(RealizationHistory.Compose(ab, invalid));
    }

    [Fact]
    public void Returned_symmetries_do_not_allow_mutating_the_permutation_cache()
    {
        StrictOrder chain = Order(3, "ab ac bc");
        int[] symmetry = Assert.Single(chain.Symmetries());
        symmetry[0] = 1;

        Assert.Equal(Enumerable.Range(0, chain.Size), Assert.Single(chain.Symmetries()));
        Assert.Equal(chain.CanonicalCode(), chain.Rename([2, 1, 0]).CanonicalCode());
    }

    private static bool InSameComponent(StrictOrder order, ElementPair pair)
    {
        int reached = 1 << pair.First;
        for (int round = 0; round < order.Size; round++)
        {
            for (int u = 0; u < order.Size; u++)
            {
                if ((reached & (1 << u)) != 0)
                {
                    reached |= order.DownSet(u) | order.UpSet(u);
                }
            }
        }

        return (reached & (1 << pair.Second)) != 0;
    }
}
