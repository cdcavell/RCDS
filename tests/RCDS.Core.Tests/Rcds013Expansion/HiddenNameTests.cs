using System.Numerics;
using RCDS.Core.Rcds013;
using RCDS.Core.Rcds013Expansion;
using static RCDS.Core.Tests.Rcds013.Support;
using static RCDS.Core.Tests.Rcds013Expansion.ExpansionSupport;

namespace RCDS.Core.Tests.Rcds013Expansion;

/// <summary>
/// Phase E2 of the RCDS-013 expansion: hidden names and partial views, UH1 to UH6. Local planning statements under C0.
/// </summary>
public sealed class HiddenNameTests
{
    /// <summary>
    /// UH1 and the table of Phase E2. Event types come from the steps of one start of each type; orbits come from the
    /// criteria of TS3 and the symmetries of the result.
    /// </summary>
    [Theory]
    [InlineData(1, 1, 1, 0, 0, 0)]
    [InlineData(2, 2, 1, 1, 0, 0)]
    [InlineData(3, 5, 3, 1, 0, 1)]
    [InlineData(4, 16, 7, 4, 3, 5)]
    [InlineData(5, 63, 17, 17, 10, 29)]
    [InlineData(6, 318, 49, 65, 30, 204)]
    public void UH1_event_types_are_orbits(int size, int types, int none, int one, int oneSuitable, int several)
    {
        Dictionary<ulong, HashSet<(ulong, ulong, ulong)>> cd = EventTypesByResult(CD, size);
        Dictionary<ulong, HashSet<(ulong, ulong, ulong)>> rd = EventTypesByResult(RD, size);
        List<(int Orbits, int Suitable)> found = [];
        foreach (StrictOrder result in Types(size))
        {
            IReadOnlyList<ElementPair> suitable = SuitablePairs(result);
            ElementPair[] single = [.. IncomparablePairs(result).Where(pair => StrictOrder.IsStrictOrder(size, result.Code | Bit(result, pair)))];
            Assert.Equal(OrbitCount(result, suitable), cd.GetValueOrDefault(TypeOf(result))?.Count ?? 0);
            Assert.Equal(OrbitCount(result, single), rd.GetValueOrDefault(TypeOf(result))?.Count ?? 0);
            found.Add((OrbitCount(result, suitable), suitable.Count));
        }

        Assert.Equal(
            (types, none, one, oneSuitable, several),
            (found.Count, found.Count(r => r.Orbits == 0), found.Count(r => r.Orbits == 1),
                found.Count(r => r.Suitable == 1), found.Count(r => r.Orbits > 1)));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void UH2_one_event_type_with_several_possible_lengths(int k)
    {
        // a = 0, b = 1, c = 2 and d_i = 2 + i.
        ElementPair[] upper = [.. Enumerable.Range(3, k).Select(d => new ElementPair(d, 2))];
        StrictOrder result = StrictOrder.Generate(
            k + 3, [new(0, 1), new(1, 2), .. Enumerable.Range(3, k).Select(d => new ElementPair(0, d))])!;
        Assert.Equal(upper, SuitablePairs(result));
        Assert.Equal(1, OrbitCount(result, upper));

        HashSet<int> lengths = [];
        Queue<(StrictOrder Order, int Length)> open = new([(result, 0)]);
        while (open.TryDequeue(out (StrictOrder Order, int Length) state))
        {
            _ = lengths.Add(state.Length);
            foreach (ElementPair pair in SuitablePairs(state.Order))
            {
                StrictOrder start = StrictOrder.GenerateFromCode(k + 3, state.Order.Code | Bit(state.Order, pair))!;
                Assert.Equal(state.Order, CD.Apply(start, new StepToken(pair)));
                open.Enqueue((start, state.Length + 1));
            }
        }

        Assert.Equal(Enumerable.Range(0, k + 1), lengths.Order());
    }

    /// <summary>UH3 for unrestricted starts and for the closed class of starts with at most two covering pairs.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void UH3_no_final_reading_shows_two_steps(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD, SD, MD })
        {
            foreach (int bound in new[] { size * size, rule == RD ? size * size : 2 })
            {
                OrderHistory[] nonempty =
                [
                    .. Orders(size).Where(order => order.CoveringPairs().Count <= bound)
                        .SelectMany(start => AugmentedRule.Of(rule).Histories(start, size * size))
                        .Where(history => history.Tokens.Count > 0),
                ];
                Check(nonempty.GroupBy(history => (object)history.Result));
                Check(nonempty.GroupBy(history => (object)TypeOf(history.Result)));
                Check(nonempty.GroupBy(history => (object)View(history.Result, 0)));
            }
        }

        static void Check(IEnumerable<IGrouping<object, OrderHistory>> readings)
        {
            Assert.All(readings, compatible => Assert.Equal(1, compatible.Min(history => history.Tokens.Count)));
        }
    }

    [Fact]
    public void UH4_endpoint_types_do_not_fix_the_event_type()
    {
        Assert.Equal(TypeOf(Run(CD, Chain(3), "ab")), TypeOf(Run(CD, Chain(3), "bc")));
        Assert.NotEqual(OrderTypes.EventType(Chain(3), T("ab")), OrderTypes.EventType(Chain(3), T("bc")));
    }

    [Fact]
    public void Detection_can_be_harder_without_names()
    {
        StrictOrder[] starts = [Chain(3), Covers(3, "bc")];
        StrictOrder result = Run(CD, Chain(3), "bc");

        Assert.Equal(Covers(3, "ab"), result);
        Assert.DoesNotContain(result, starts);
        Assert.Contains(TypeOf(result), starts.Select(TypeOf));
    }

    /// <summary>UH5 at every mark: visible and invisible last steps, and the two-element exception for event types.</summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void UH5_a_partial_view_never_places_the_last_event(int size)
    {
        foreach (OrderRule rule in new[] { CD, RD })
        {
            Dictionary<(int, ulong, int), LastSteps> readings = LastStepsByView(rule, size);
            KeyValuePair<(int VisibleCount, ulong, int), LastSteps>[] partial = [.. readings.Where(entry => entry.Key.Item1 < size)];
            Assert.All(partial, entry =>
            {
                Assert.True(entry.Value is { SomeVisible: true, SomeInvisible: true });
                Assert.Equal(size == 2, entry.Value.EventTypes.Count == 1);
            });

            // Every partial reading that any order has is covered.
            Assert.Equal(
                Types(size).SelectMany(order => Enumerable.Range(0, size).Select(h => View(order, h)))
                    .Where(view => view.VisibleCount < size).Distinct().Count(),
                partial.Length);
        }
    }

    /// <summary>UH6: a full view is the type of an order with a maximum, and the smallest recoverable cases.</summary>
    [Theory]
    [InlineData(2, 0, 0)]
    [InlineData(3, 0, 1)]
    [InlineData(4, 1, 3)]
    [InlineData(5, 5, 7)]
    public void UH6_full_views_that_fix_the_event_type(int size, int cd, int rd)
    {
        Assert.Equal((cd, rd), (Recoverable(CD), Recoverable(RD)));

        int Recoverable(OrderRule rule)
        {
            Dictionary<ulong, HashSet<(ulong, ulong, ulong)>> byType = EventTypesByResult(rule, size);
            KeyValuePair<(int VisibleCount, ulong, int), LastSteps>[] full =
                [.. LastStepsByView(rule, size).Where(entry => entry.Key.Item1 == size)];
            Assert.All(full, entry =>
            {
                Assert.False(entry.Value.SomeInvisible);
                Assert.True(entry.Value.EventTypes.SetEquals(byType[Assert.Single(entry.Value.ResultTypes)]));
            });
            return full.Count(entry => entry.Value.EventTypes.Count == 1);
        }
    }

    [Fact]
    public void UH6_the_named_example_and_row_3_of_the_comparison()
    {
        // a ≺ b ≺ h and c ≺ h, written with h = d.
        StrictOrder example = Covers(4, "ab bd cd");
        Assert.Equal(P("ac"), Assert.Single(SuitablePairs(example)));
        Assert.Equal(Covers(4, "ab ac bd cd"), Assert.Single(Steps(CD, 4).EndingAt(example)).Start);

        // a ≺ b ≺ h, d_1 ≺ h, d_2 ≺ h, written with d_1 = c, d_2 = d and h = e.
        StrictOrder wide = Covers(5, "ab be ce de");
        Assert.Equal([P("ac"), P("ad")], SuitablePairs(wide));
        Assert.Equal(1, OrbitCount(wide, SuitablePairs(wide)));
        Assert.True(IsSuitable(Covers(5, "ab ac be ce de"), P("ad")));

        // RD by type: three unrelated elements fix the last event type and allow one, two or three steps.
        StrictOrder unrelated = Covers(3, "");
        _ = Assert.Single(EventTypesByResult(RD, 3)[TypeOf(unrelated)]);
        Assert.Equal([0, 1, 2, 3], Steps(RD, 3).Reaching(unrelated).Select(start => start.RelatedPairCount).Distinct().Order());
    }

    [Fact]
    public void Row_5_type_endpoints_leave_the_RD_events_open()
    {
        StrictOrder first = Run(RD, Chain(3), "bc");
        StrictOrder second = Run(RD, Chain(3), "ab");

        Assert.NotEqual(TypeOf(first), TypeOf(second));
        Assert.Equal(TypeOf(Run(RD, first, "ac")), TypeOf(Run(RD, second, "ac")));
        Assert.All([first, second], order => Assert.Equal(1, Run(RD, order, "ac").RelatedPairCount));
    }

    /// <summary>The table of preserved and changed quantities for one element: the view never grows.</summary>
    [Theory]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void The_number_of_visible_elements_never_rises_under_deletion(int size)
    {
        foreach (OrderStep step in Steps(CD, size).Steps.Concat(Steps(RD, size).Steps))
        {
            Assert.All(Enumerable.Range(0, size), h => Assert.Equal(0, step.Result.DownSet(h) & ~step.Start.DownSet(h)));
        }

        HashSet<int> coverChanges = [.. Steps(RD, size).Steps.Select(step =>
            Math.Sign(BitOperations.PopCount(step.Result.CoveringCode()) - BitOperations.PopCount(step.Start.CoveringCode())))];
        Assert.Equal(size == 3 ? [-1, 0] : [-1, 0, 1], coverChanges.Order());
    }

    private static Dictionary<ulong, HashSet<(ulong, ulong, ulong)>> EventTypesByResult(OrderRule rule, int size)
    {
        return Types(size).SelectMany(rule.Steps)
            .GroupBy(step => TypeOf(step.Result))
            .ToDictionary(steps => steps.Key, steps => steps.Select(step => OrderTypes.EventType(step.Start, step.Token)).ToHashSet());
    }

    /// <summary>
    /// The last steps compatible with each pointed reading. One start of each type is enough, because every mark is tried and
    /// the reading, visibility and event type do not change under a renaming that also moves the mark.
    /// </summary>
    private static Dictionary<(int, ulong, int), LastSteps> LastStepsByView(OrderRule rule, int size)
    {
        Dictionary<(int, ulong, int), LastSteps> readings = [];
        foreach (OrderStep step in Types(size).SelectMany(rule.Steps))
        {
            (ulong, ulong, ulong) type = OrderTypes.EventType(step.Start, step.Token);
            for (int h = 0; h < size; h++)
            {
                (int, ulong, int) reading = View(step.Result, h);
                if (!readings.TryGetValue(reading, out LastSteps? last))
                {
                    readings[reading] = last = new LastSteps();
                }

                bool isVisible = HorizonReading.ReadFrom(step.Start, h) != HorizonReading.ReadFrom(step.Result, h);
                last.SomeVisible |= isVisible;
                last.SomeInvisible |= !isVisible;
                _ = last.EventTypes.Add(type);
                _ = last.ResultTypes.Add(TypeOf(step.Result));
            }
        }

        return readings;
    }

    private sealed class LastSteps
    {
        public bool SomeVisible { get; set; }

        public bool SomeInvisible { get; set; }

        public HashSet<(ulong, ulong, ulong)> EventTypes { get; } = [];

        public HashSet<ulong> ResultTypes { get; } = [];
    }
}
