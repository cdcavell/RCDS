using RCDS.Core.Rcds013;
using static RCDS.Core.Tests.Rcds013.Support;

namespace RCDS.Core.Tests.Rcds013;

/// <summary>
/// RCDS-013 Phase 0E: what a declared family of marked elements reads of a result (D8, D11, H6, Y1 to Y5 and X1 to X10).
/// Every nonempty family is tested. A mark is supplied from outside and is not a physical horizon.
/// </summary>
public sealed class HorizonTests
{
    public static TheoryData<int> Sizes => [.. Enumerable.Range(1, StepCutoff)];

    public static TheoryData<int> SmallSizes => [.. Enumerable.Range(1, HistoryCutoff)];

    [Theory]
    [MemberData(nameof(SmallSizes))]
    public void Y1_equal_readings_mean_equal_pasts_and_joint_readings_are_lists_of_single_ones(int size)
    {
        IReadOnlyList<StrictOrder> orders = Census(size).Orders;
        for (int marks = 1; marks < 1 << size; marks++)
        {
            HorizonReading[] joint = [.. orders.Select(order => HorizonReading.Read(order, marks))];
            HorizonReading[][] single =
                [.. Elements(marks).Select(h => orders.Select(order => HorizonReading.ReadFrom(order, h)).ToArray())];
            for (int i = 0; i < orders.Count; i++)
            {
                for (int j = 0; j < orders.Count; j++)
                {
                    bool equal = joint[i] == joint[j];
                    Assert.Equal(Elements(joint[i].Visible).All(v => orders[i].DownSet(v) == orders[j].DownSet(v)), equal);
                    Assert.Equal(single.All(readings => readings[i] == readings[j]), equal);
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Y1_when_a_reading_fixes_the_structure(int size)
    {
        int everything = (1 << size) - 1;
        for (int marks = 1; marks <= everything; marks++)
        {
            Dictionary<HorizonReading, int> counts = Census(size).Orders
                .CountBy(order => HorizonReading.Read(order, marks)).ToDictionary();
            Assert.All(counts, entry => Assert.Equal(entry.Key.Visible == everything, entry.Value == 1));
            foreach (StrictOrder order in Census(size).Orders)
            {
                bool allMaximalMarked = (order.MaximalElements() & ~marks) == 0;
                Assert.Equal(allMaximalMarked, HorizonReading.Read(order, marks).Visible == everything);
            }

            Assert.Equal(size == 1 || marks == everything, counts.Count == Census(size).Orders.Count);
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Y2_a_change_is_visible_exactly_at_or_after_its_second_entry(int size)
    {
        for (int marks = 1; marks < 1 << size; marks++)
        {
            Dictionary<StrictOrder, HorizonReading> readings = ReadAll(size, marks);
            foreach (RealizationStep step in Census(size).Steps)
            {
                (HorizonReading before, HorizonReading after) = (readings[step.Original], readings[step.Result]);
                bool visible = step.ChangesStructure && (before.Visible & (1 << step.Token.Second)) != 0;
                Assert.Equal(visible, before != after);
                Assert.Equal(visible ? before.Visible | step.Original.DownSet(step.Token.First) : before.Visible, after.Visible);
                Assert.True(!visible || ulong.PopCount(after.RelationCode) > ulong.PopCount(before.RelationCode));
                if (step.ChangesStructure && int.PopCount(marks) == 1)
                {
                    Assert.Equal((step.Original.UpSet(step.Token.Second) & marks) != 0, before != after);
                    Assert.Equal(step.Original.UpSet(step.Token.Second), step.Result.UpSet(step.Token.Second));
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(SmallSizes))]
    public void Y2_unnamed_single_readings_show_the_same_changes(int size)
    {
        for (int h = 0; h < size; h++)
        {
            Dictionary<StrictOrder, HorizonReading> readings = ReadAll(size, 1 << h);
            Dictionary<HorizonReading, (int, ulong, int)> unnamed =
                readings.Values.Distinct().ToDictionary(reading => reading, reading => reading.Unnamed());
            Assert.All(Census(size).Steps, step => Assert.Equal(
                readings[step.Original] != readings[step.Result],
                unnamed[readings[step.Original]] != unnamed[readings[step.Result]]));
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Y3_and_Y4_what_the_reading_of_the_result_recovers(int size)
    {
        for (int marks = 1; marks < 1 << size; marks++)
        {
            Dictionary<StrictOrder, HorizonReading> readings = ReadAll(size, marks);
            foreach ((HorizonReading reading, TallyPair tally) in
                TallyPair.Group(Census(size).Steps, step => readings[step.Result]))
            {
                StrictOrder seen = StrictOrder.FromCode(size, reading.RelationCode)!;
                ulong outside = PairsInto(size, reading.Hidden);
                bool recoverable = reading.Hidden == 0 ? seen.RelatedPairCount == 1 : size == 2;

                // Y3, parts 1 and 2.
                Assert.Equal(seen.CoveringCode() | outside, tally.Changed.Tokens);
                Assert.Equal(recoverable, tally.Changed.TokenIsFixed);
                Assert.Equal(recoverable, tally.Changed.OriginalIsFixed);
                Assert.True(!recoverable || tally.Changed.InSomeOriginal == 0);

                // Y3, part 3.
                Assert.False(recoverable && size >= 3 && int.PopCount(marks) == 1);

                // Y3, part 4.
                Assert.Equal(seen.Code | outside, tally.All.Tokens);
                Assert.Equal(recoverable, tally.All.TokenIsFixed);
                Assert.False(tally.All.OriginalIsFixed);
                Assert.True(tally.Changed.Count > 0 && tally.Unchanged.Count > 0);

                // Y3, part 5: tokens with their second entry inside or outside the horizon.
                Assert.Equal(reading.Hidden == 0, (tally.Changed.Tokens & outside) == 0);
                Assert.Equal(seen.RelatedPairCount == 0, (tally.Changed.Tokens & ~outside) == 0);

                // Y4, parts 1 and 2.
                Assert.Equal(UncutPairs(seen), tally.All.InEveryOriginal);
                Assert.Equal(UncutPairs(seen), tally.Changed.InEveryOriginal);
                Assert.Equal(seen.Code | outside, tally.All.InSomeOriginal);
                Assert.Equal(recoverable ? 0 : seen.Code | outside, tally.Changed.InSomeOriginal);
            }

            // Y4, part 1: inside the horizon the answer is the one that the full result gives (M5).
            foreach ((StrictOrder order, HorizonReading reading) in readings)
            {
                ulong inside = PairsInto(size, reading.Visible);
                Assert.Equal(UncutPairs(order) & inside, UncutPairs(StrictOrder.FromCode(size, reading.RelationCode)!));
            }
        }
    }

    [Theory]
    [MemberData(nameof(Sizes))]
    public void Y5_what_the_readings_before_and_after_recover(int size)
    {
        int everything = (1 << size) - 1;
        for (int marks = 1; marks <= everything; marks++)
        {
            Dictionary<StrictOrder, HorizonReading> readings = ReadAll(size, marks);
            foreach (((HorizonReading before, HorizonReading after), TallyPair tally) in
                TallyPair.Group(Census(size).Steps, step => (readings[step.Original], readings[step.Result])))
            {
                ulong outside = PairsInto(size, after.Hidden);
                if (before == after)
                {
                    // Part 4.
                    Assert.True(tally.Unchanged.Count > 0);
                    Assert.Equal(after.Hidden != 0, tally.Changed.Count > 0);
                    Assert.Equal(after.RelationCode | outside, tally.All.Tokens);
                    if (after.Hidden != 0)
                    {
                        Assert.Equal(outside, tally.Changed.Tokens);
                        Assert.Equal(size == 2, tally.Changed.TokenIsFixed);
                        Assert.Equal(size == 2, tally.Changed.OriginalIsFixed);
                    }

                    continue;
                }

                // Part 1: new pairs into the old view were created, the others only became visible.
                ulong created = after.RelationCode & ~before.RelationCode & PairsInto(size, before.Visible);
                StrictOrder seen = StrictOrder.FromCode(size, after.RelationCode)!;
                IReadOnlyList<ElementPair> pairs = StrictOrder.PairsOf(size, created);

                // Part 2.
                ElementPair token = Assert.Single(pairs, candidate => pairs.All(pair =>
                    seen.PrecedesOrEquals(pair.First, candidate.First) && seen.PrecedesOrEquals(candidate.Second, pair.Second)));
                Assert.Equal(StrictOrder.Bit(size, token.First, token.Second), tally.All.Tokens);
                Assert.Equal(0, tally.Unchanged.Count);

                // Part 3: every original agrees with the later reading minus the created pairs, inside the horizon.
                ulong inside = PairsInto(size, after.Visible);
                Assert.Equal(after.RelationCode & ~created, tally.All.InEveryOriginal & inside);
                Assert.Equal(after.RelationCode & ~created, tally.All.InSomeOriginal & inside);
                Assert.Equal(after.Visible == everything, tally.All.OriginalIsFixed);
            }
        }
    }

    [Fact]
    public void X1_and_X2_one_horizon_loses_what_a_family_keeps()
    {
        StrictOrder ab = Order(3, "ab");
        StrictOrder chain = Order(3, "ab bc ac");
        Assert.Equal(HorizonReading.ReadFrom(ab, 1), HorizonReading.ReadFrom(chain, 1));
        Assert.NotEqual(HorizonReading.ReadFrom(ab, 2), HorizonReading.ReadFrom(chain, 2));

        Assert.Equal(Code(3, "ab"), PossibleTokens(ab, Set("abc")));
        Assert.Equal(Code(3, "ab ac bc"), PossibleTokens(ab, Set("b")));
        Assert.Equal(4, StrictOrder.PairsOf(3, PossibleTokens(ab, Set("c"))).Count);
        Assert.Equal(Code(3, "ab"), PossibleTokens(ab, Set("bc")));
    }

    [Fact]
    public void X3_and_X8_a_full_horizon_does_not_help_but_a_mark_chosen_by_the_outcome_does()
    {
        StrictOrder chain = Order(3, "ab bc ac");
        Assert.Equal(chain.Code, HorizonReading.ReadFrom(chain, 2).RelationCode);
        Assert.Equal(Code(3, "ab bc"), PossibleTokens(chain, Set("c")));

        // X8: declaring the mark to be the second entry of the token encodes the answer. D11 excludes this.
        ILookup<int, ElementPair> byEncodedMark = Census(3).Fibre(chain, changeKnown: true)
            .Select(step => step.Token).Distinct().ToLookup(token => token.Second);
        Assert.Equal(2, byEncodedMark.Count);
        Assert.All(byEncodedMark, tokens => Assert.Single(tokens));
    }

    [Fact]
    public void X4_a_certain_relation_can_be_out_of_reach()
    {
        StrictOrder diamond = Order(4, "ab ac bd cd ad");
        Assert.Equal(Code(4, "ad"), UncutPairs(diamond));
        Assert.True((HorizonReading.ReadFrom(diamond, 3).RelationCode & Code(4, "ad")) != 0);
        Assert.Equal(Code(4, "ab"), HorizonReading.ReadFrom(diamond, 1).RelationCode);
    }

    [Fact]
    public void X5_to_X7_updates_are_not_the_same_as_changes_or_larger_views()
    {
        StrictOrder ab = Order(3, "ab");
        HorizonReading before = HorizonReading.ReadFrom(ab, 2);
        HorizonReading after = HorizonReading.ReadFrom(Realization.Realize(ab, P("bc")), 2);
        Assert.Equal((Set("c"), 0UL), (before.Visible, before.RelationCode));
        Assert.Equal((Set("abc"), Code(3, "ab bc ac")), (after.Visible, after.RelationCode));
        Assert.True(ab.Contains(P("ab")));

        StrictOrder none = Order(3, "");
        Assert.Equal(HorizonReading.ReadFrom(none, 2), HorizonReading.ReadFrom(Realization.Realize(none, P("ab")), 2));
        Assert.Equal(before, HorizonReading.ReadFrom(Realization.Realize(ab, P("ab")), 2));

        StrictOrder joined = Order(3, "ac bc");
        HorizonReading first = HorizonReading.ReadFrom(joined, 2);
        HorizonReading second = HorizonReading.ReadFrom(Realization.Realize(joined, P("ab")), 2);
        Assert.Equal(first.Visible, second.Visible);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void X9_separate_unnamed_readings_do_not_combine()
    {
        // c, d, g, h are written a, b, c, d here.
        StrictOrder shared = Order(4, "ac ad");
        StrictOrder separate = Order(4, "ac bd");
        foreach (int mark in new[] { 2, 3 })
        {
            Assert.Equal(HorizonReading.ReadFrom(shared, mark).Unnamed(), HorizonReading.ReadFrom(separate, mark).Unnamed());
        }

        Assert.NotEqual(
            HorizonReading.Read(shared, Set("cd")).Unnamed(), HorizonReading.Read(separate, Set("cd")).Unnamed());
    }

    [Fact]
    public void X10_equal_results_have_equal_readings_for_every_family()
    {
        StrictOrder first = Realization.Realize(Order(3, "ab"), P("bc"));
        StrictOrder second = Realization.Realize(Order(3, "bc"), P("ab"));
        for (int marks = 1; marks < 8; marks++)
        {
            Assert.Equal(HorizonReading.Read(first, marks), HorizonReading.Read(second, marks));
        }
    }

    [Fact]
    public void A_reading_needs_at_least_one_mark_inside_the_carrier()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => HorizonReading.Read(Order(3, "ab"), 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => HorizonReading.Read(Order(3, "ab"), 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => HorizonReading.ReadFrom(Order(3, "ab"), 32));
        Assert.Throws<ArgumentOutOfRangeException>(() => HorizonReading.ReadFrom(Order(3, "ab"), -1));
    }

    [Fact]
    public void Unnamed_readings_do_not_encode_the_hidden_carrier()
    {
        HorizonReading full = HorizonReading.ReadFrom(Order(3, "ab ac bc"), 2);
        HorizonReading partial = HorizonReading.ReadFrom(Order(5, "bc bd cd"), 3);

        Assert.NotEqual(full, partial);
        Assert.Equal(full.Unnamed(), partial.Unnamed());
        Assert.NotEqual(full.Unnamed(), HorizonReading.ReadFrom(Order(5, "bd cd"), 3).Unnamed());
    }

    private static Dictionary<StrictOrder, HorizonReading> ReadAll(int size, int marks)
    {
        return Census(size).Orders.ToDictionary(order => order, order => HorizonReading.Read(order, marks));
    }

    private static ulong PossibleTokens(StrictOrder result, int marks)
    {
        HorizonReading reading = HorizonReading.Read(result, marks);
        return StrictOrder.CodeOf(result.Size, Census(result.Size).Steps
            .Where(step => step.ChangesStructure && HorizonReading.Read(step.Result, marks) == reading)
            .Select(step => step.Token));
    }

    private static IEnumerable<int> Elements(int elements)
    {
        return Enumerable.Range(0, StrictOrder.MaxSize).Where(u => (elements & (1 << u)) != 0);
    }
}
