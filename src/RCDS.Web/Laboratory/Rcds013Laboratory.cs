using RCDS.Core.Rcds013;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Calculations for the RCDS-013 planning explorer (issue #300). Orders, admissibility, realization, readings, the census and the
/// genuine histories all come from <c>RCDS.Core.Rcds013</c> (issue #299). This class lists the enumerated cases that agree with
/// what a decoder is given and counts what still varies; it applies none of the packet's recovery criteria.
/// </summary>
public static class Rcds013Laboratory
{
    // A census depends on the carrier size only, never on a request, so each size is enumerated once per process.
    private static readonly Lazy<RealizationCensus>[] _censuses =
        [.. Enumerable.Range(1, Rcds013Limits.MaxStepSize).Select(n => new Lazy<RealizationCensus>(() => RealizationCensus.Create(n)))];
    private static readonly Lazy<ILookup<StrictOrder, RealizationHistory>>[] _historiesByResult =
    [
        .. Enumerable.Range(1, Rcds013Limits.MaxHistorySize).Select(n => new Lazy<ILookup<StrictOrder, RealizationHistory>>(
            () => _censuses[n - 1].Value.Orders.SelectMany(RealizationHistory.AllGenuine)
                .Where(history => history.Length > 0).ToLookup(history => history.Result))),
    ];

    /// <summary>Realizes one outcome and compares what five kinds of access leave open.</summary>
    /// <param name="start">The original, on at most <see cref="Rcds013Limits.MaxStepSize"/> elements.</param>
    /// <param name="token">An outcome admissible for the original.</param>
    /// <param name="mark">The marked element.</param>
    /// <returns>The result.</returns>
    public static Rcds013StepResult Step(Rcds013Order start, ElementPair token, int mark)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(start.Order.Size, Rcds013Limits.MaxStepSize);

        RealizationCensus census = _censuses[start.Order.Size - 1].Value;
        var step = new RealizationStep(start.Order, token, Realization.Realize(start.Order, token));
        HorizonReading before = HorizonReading.ReadFrom(step.Original, mark);
        HorizonReading after = HorizonReading.ReadFrom(step.Result, mark);
        IReadOnlyList<RealizationStep> fibre = census.Fibre(step.Result, changeKnown: false);
        RealizationStep[] sameReading = [.. census.Steps.Where(other => HorizonReading.ReadFrom(other.Result, mark) == after)];
        string h = Element(mark);
        return new Rcds013StepResult(
            start,
            step,
            mark,
            before,
            after,
            [
                new("The full result", fibre),
                new("The full result, and that the structure changed", step.ChangesStructure ? census.Fibre(step.Result, changeKnown: true) : null),
                new($"The reading of the result from {h}", sameReading),
                new($"The reading of the result from {h}, and that the structure changed", step.ChangesStructure ? [.. sameReading.Where(other => other.ChangesStructure)] : null),
                new($"The readings from {h} before and after", [.. sameReading.Where(other => HorizonReading.ReadFrom(other.Original, mark) == before)]),
            ],
            fibre);
    }

    /// <summary>Compares what four kinds of access leave open about a composed history.</summary>
    /// <param name="start">The entered start.</param>
    /// <param name="history">The composed history, on at most <see cref="Rcds013Limits.MaxHistorySize"/> elements.</param>
    /// <returns>The result.</returns>
    public static Rcds013HistoryResult History(Rcds013Order start, RealizationHistory history)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(history);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(history.Start.Size, Rcds013Limits.MaxHistorySize);

        if (history.Length == 0 || !history.IsGenuine)
        {
            return new Rcds013HistoryResult(start, history, null, [], []);
        }

        RealizationHistory[] sameResult = [.. _historiesByResult[history.Start.Size - 1].Value[history.Result]];
        RealizationHistory[] sameEnds = [.. sameResult.Where(other => other.Start.Equals(history.Start))];
        ulong tokens = TokenSet(history);

        // The start and the outcomes fix the result, so the matching histories are all among those with the same ends.
        RealizationHistory[] sameTokens = [.. sameEnds.Where(other => TokenSet(other) == tokens)];
        return new Rcds013HistoryResult(
            start,
            history,
            [
                Compare("The result", sameResult),
                Compare("The start and the result", sameEnds, startSupplied: true),
                Compare("The start, the result and the number of steps", [.. sameEnds.Where(other => other.Length == history.Length)],
                    startSupplied: true, lengthSupplied: true),
                Compare("The start and the set of outcomes", sameTokens, startSupplied: true, tokenSetSupplied: true),
            ],
            [.. sameTokens.Select(other => (IReadOnlyList<ElementPair>)other.Tokens.ToArray())],
            [
                .. from earlier in history.Tokens
                   from later in history.Tokens
                   where earlier != later && sameTokens.All(other => Position(other, earlier) < Position(other, later))
                   select (earlier, later),
            ]);
    }

    /// <summary>The letter of an element.</summary>
    /// <param name="index">The element index.</param>
    /// <returns><c>a</c> for 0, <c>b</c> for 1, and so on.</returns>
    public static string Element(int index) => ((char)('a' + index)).ToString();

    /// <summary>Formats an outcome, for example <c>(a,b)</c>.</summary>
    /// <param name="pair">The pair.</param>
    /// <returns>The text.</returns>
    public static string Pair(ElementPair pair) => $"({Element(pair.First)},{Element(pair.Second)})";

    /// <summary>Formats outcomes in order, or <c>none</c>.</summary>
    /// <param name="pairs">The pairs.</param>
    /// <returns>The text.</returns>
    public static string Pairs(IReadOnlyCollection<ElementPair> pairs) => pairs.Count == 0 ? "none" : string.Join(", ", pairs.Select(Pair));

    /// <summary>Formats every related pair of an order, for example <c>a ≺ b, a ≺ c</c>.</summary>
    /// <param name="order">The order.</param>
    /// <returns>The text.</returns>
    public static string Relations(StrictOrder order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return Relations(order.RelatedPairs());
    }

    /// <summary>Formats a reading: the visible elements and the relations among them.</summary>
    /// <param name="reading">The reading.</param>
    /// <returns>The text.</returns>
    public static string Reading(HorizonReading reading) =>
        $"elements {string.Join(", ", Enumerable.Range(0, reading.Size).Where(u => (reading.Visible & (1 << u)) != 0).Select(Element))}; "
            + $"relations: {Relations(StrictOrder.PairsOf(reading.Size, reading.RelationCode))}";

    private static string Relations(IReadOnlyList<ElementPair> pairs) =>
        pairs.Count == 0 ? "none" : string.Join(", ", pairs.Select(pair => $"{Element(pair.First)} ≺ {Element(pair.Second)}"));

    private static Rcds013HistoryAccess Compare(
        string access, RealizationHistory[] histories, bool startSupplied = false, bool lengthSupplied = false, bool tokenSetSupplied = false) => new(
        access,
        histories.Length,
        histories.Select(history => history.Start).Distinct().Count(),
        [.. histories.Select(history => history.Length).Distinct().Order()],
        histories.Select(TokenSet).Distinct().Count(),
        histories.Select(history => string.Concat(history.Tokens)).Distinct(StringComparer.Ordinal).Count(),
        startSupplied,
        lengthSupplied,
        tokenSetSupplied);

    private static ulong TokenSet(RealizationHistory history) => StrictOrder.CodeOf(history.Start.Size, history.Tokens);

    private static int Position(RealizationHistory history, ElementPair token) => history.Tokens.TakeWhile(other => other != token).Count();
}
