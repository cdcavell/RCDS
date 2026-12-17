using RCDS.Core.Rcds001;

namespace RCDS.Web.Laboratory;

/// <summary>A position-wise letter operation offered by the feedback explorer.</summary>
/// <param name="Key">The form value.</param>
/// <param name="Formula">The formula in <c>x</c> (input letter) and <c>y</c> (feedback letter).</param>
/// <param name="Apply">The operation on integer letters.</param>
public sealed record Rcds001Operation(string Key, string Formula, Func<long, long, long> Apply)
{
    /// <summary>Gets the operation on the alphabet <c>{0, …, a − 1}</c>: the integer result reduced modulo <c>a</c>.</summary>
    /// <param name="alphabetSize">The alphabet size <c>a</c>.</param>
    /// <returns>The reduced operation.</returns>
    public Func<int, int, int> Modulo(int alphabetSize) =>
        (x, y) => Rcds001Laboratory.Reduce(Apply(x, y), alphabetSize);
}

/// <summary>
/// Runs the RCDS-001 laboratory calculations (issue #121) through the shared RCDS.Core component
/// <c>RCDS.Core.Rcds001</c>: <see cref="GuardedFeedbackChecks"/> and <see cref="TruncatedPrefixChecks"/>. This class only
/// arranges inputs and outputs for display; it holds no state and makes no mathematical decision of its own, except
/// for the causality witness, which it finds by direct search to explain a negative answer.
/// </summary>
/// <remarks>
/// Finite demonstrations only. Q1–Q6 concern streams, the infinite chain and every causal map; the record argues them
/// and these calculations do not establish them. Callers pass inputs already checked by <see cref="Rcds001InputParser"/>.
/// </remarks>
public static class Rcds001Laboratory
{
    /// <summary>Gets the position-wise operations offered for <c>h</c> and <c>f_out</c>, in menu order.</summary>
    public static IReadOnlyList<Rcds001Operation> Operations { get; } =
    [
        new("sum", "x + y", (x, y) => x + y),
        new("feedback", "y", (_, y) => y),
        new("successor", "y + 1", (_, y) => y + 1),
        new("input", "x", (x, _) => x),
    ];

    /// <summary>Gets the accepted form values of the operation fields, in menu order.</summary>
    public static IReadOnlyList<string> OperationKeys { get; } = [.. Operations.Select(operation => operation.Key)];

    /// <summary>Finds an operation by its form value.</summary>
    /// <param name="key">An accepted form value.</param>
    /// <returns>The operation.</returns>
    public static Rcds001Operation Operation(string key) => Operations.Single(operation => operation.Key == key);

    /// <summary>Reduces an integer to the alphabet <c>{0, …, a − 1}</c>, the least nonnegative residue modulo <c>a</c>.</summary>
    /// <param name="value">The integer.</param>
    /// <param name="alphabetSize">The alphabet size <c>a</c>, at least 1.</param>
    /// <returns>The residue.</returns>
    public static int Reduce(long value, int alphabetSize) => (int)(((value % alphabetSize) + alphabetSize) % alphabetSize);

    /// <summary>
    /// Computes the guarded solution and the traced map stage by stage on the input prefix (Q4–Q6), checks an optional
    /// candidate, and takes the finite-alphabet census of guarded and unguarded solutions (Q4 and the failure checks).
    /// </summary>
    /// <param name="input">The input prefix <c>x</c>.</param>
    /// <param name="initialLetter">The initial letter <c>r</c>.</param>
    /// <param name="feedback">The feedback operation <c>h</c>.</param>
    /// <param name="output">The output operation <c>f_out</c>.</param>
    /// <param name="candidate">An optional candidate <c>y</c> of the same length as <paramref name="input"/>.</param>
    /// <param name="alphabetSize">The census alphabet size <c>a</c>.</param>
    /// <param name="depth">The census depth <c>N</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds001FeedbackResult Feedback(
        long[] input,
        long initialLetter,
        Rcds001Operation feedback,
        Rcds001Operation output,
        long[]? candidate,
        int alphabetSize,
        int depth)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(feedback);
        ArgumentNullException.ThrowIfNull(output);

        long[][] solution = GuardedFeedbackChecks.GuardedSolutionPrefixes(input, feedback.Apply, initialLetter);
        List<Rcds001FeedbackStage> stages = [];
        for (int j = 0; j <= input.Length; j++)
        {
            long[] prefix = input[..j];
            stages.Add(new Rcds001FeedbackStage(
                j,
                prefix,
                solution[j],
                GuardedFeedbackChecks.SatisfiesGuardedEquation(prefix, solution[j], feedback.Apply, initialLetter),
                j == 0 || solution[j].AsSpan(0, j - 1).SequenceEqual(solution[j - 1]),
                GuardedFeedbackChecks.PositionWise(prefix, solution[j], output.Apply)));
        }

        long[] last = solution[input.Length];
        long[] traced = GuardedFeedbackChecks.TracedPrefix(input, output.Apply, feedback.Apply, initialLetter);
        Rcds001CandidateCheck? check = candidate is null
            ? null
            : new Rcds001CandidateCheck(
                candidate,
                GuardedFeedbackChecks.SatisfiesGuardedEquation(input, candidate, feedback.Apply, initialLetter),
                GuardedFeedbackChecks.SatisfiesUnguardedEquation(input, candidate, feedback.Apply),
                candidate.SequenceEqual(last),
                [.. Enumerable.Range(0, candidate.Length).Where(k => candidate[k] != last[k])]);

        int letter = Reduce(initialLetter, alphabetSize);
        Func<int, int, int> reduced = feedback.Modulo(alphabetSize);
        var census = new Rcds001FeedbackCensus(
            alphabetSize,
            depth,
            letter,
            GuardedFeedbackChecks.SolutionCensus(alphabetSize, depth, reduced, guarded: true, letter),
            GuardedFeedbackChecks.SolutionCensus(alphabetSize, depth, reduced, guarded: false));

        return new Rcds001FeedbackResult(
            input,
            initialLetter,
            feedback,
            output,
            stages,
            traced.SequenceEqual(stages[^1].Traced),
            GuardedFeedbackChecks.SatisfiesUnguardedEquation(input, last, feedback.Apply),
            check,
            census);
    }

    /// <summary>
    /// Takes the chain-map and section censuses on the truncated chain (Q2 and the section obstruction), checks the
    /// padding splitting, and checks an optional function <c>f : R^N → R^N</c> for prefix-causality.
    /// </summary>
    /// <param name="alphabetSize">The alphabet size <c>a</c>.</param>
    /// <param name="depth">The depth <c>N</c>.</param>
    /// <param name="letter">The padding letter.</param>
    /// <param name="function">An optional function, as base-<c>a</c> value codes at the inputs in order.</param>
    /// <returns>The result.</returns>
    public static Rcds001ChainsResult Chains(int alphabetSize, int depth, int letter, int[]? function)
    {
        PrefixCorrespondenceCensus correspondence = TruncatedPrefixChecks.CorrespondenceCensus(alphabetSize, depth);
        SectionCensus sections = TruncatedPrefixChecks.SectionSearch(alphabetSize, depth);
        bool padding = TruncatedPrefixChecks.PaddingFamilyIsNatural(alphabetSize, depth, letter);
        Rcds001CausalCheck? check = function is null ? null : CheckFunction(alphabetSize, depth, letter, function);
        return new Rcds001ChainsResult(alphabetSize, depth, letter, correspondence, sections, padding, check);
    }

    /// <summary>Formats a word over the alphabet from its base-<c>a</c> code.</summary>
    /// <param name="alphabetSize">The alphabet size.</param>
    /// <param name="length">The word length.</param>
    /// <param name="code">The code.</param>
    /// <returns>The word.</returns>
    public static string Word(int alphabetSize, int length, int code) => Rcds001InputParser.Word(alphabetSize, length, code);

    private static Rcds001CausalCheck CheckFunction(int alphabetSize, int depth, int letter, int[] function)
    {
        int count = TruncatedPrefixChecks.WordCount(alphabetSize, depth);
        bool causal = TruncatedPrefixChecks.IsPrefixCausal(alphabetSize, depth, function);
        int[][] inverse = TruncatedPrefixChecks.PrefixExtensionInverse(alphabetSize, depth, function, letter);
        List<Rcds001StageTable> tables =
        [
            .. inverse.Select((stage, i) => new Rcds001StageTable(
                i,
                [.. stage.Select((value, u) => new Rcds003TableRow(Word(alphabetSize, i, u), Word(alphabetSize, i, value)))])),
        ];

        return new Rcds001CausalCheck(
            [.. Enumerable.Range(0, count).Select(u => new Rcds003TableRow(Word(alphabetSize, depth, u), Word(alphabetSize, depth, function[u])))],
            causal,
            causal ? null : FindWitness(alphabetSize, depth, function),
            tables,
            TruncatedPrefixChecks.IsChainMap(alphabetSize, inverse),
            inverse[depth].SequenceEqual(function));
    }

    private static Rcds001CausalityWitness? FindWitness(int alphabetSize, int depth, int[] function)
    {
        int count = TruncatedPrefixChecks.WordCount(alphabetSize, depth);
        for (int i = 1; i <= depth; i++)
        {
            for (int u = 0; u < count; u++)
            {
                for (int v = u + 1; v < count; v++)
                {
                    if (TruncatedPrefixChecks.Truncate(alphabetSize, depth, u, i) == TruncatedPrefixChecks.Truncate(alphabetSize, depth, v, i)
                        && TruncatedPrefixChecks.Truncate(alphabetSize, depth, function[u], i)
                            != TruncatedPrefixChecks.Truncate(alphabetSize, depth, function[v], i))
                    {
                        return new Rcds001CausalityWitness(
                            i,
                            Word(alphabetSize, depth, u),
                            Word(alphabetSize, depth, v),
                            Word(alphabetSize, depth, function[u]),
                            Word(alphabetSize, depth, function[v]));
                    }
                }
            }
        }

        return null;
    }
}
