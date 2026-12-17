namespace RCDS.Core.Rcds001;

/// <summary>
/// The outcome of the exhaustive solution census for one feedback equation on the truncated stream chain over
/// <c>{0, …, a−1}</c> (record Q4 and the failure checks).
/// </summary>
/// <param name="AlphabetSize">The alphabet size <c>a</c> (at least 1).</param>
/// <param name="Depth">The last stage <c>N</c>.</param>
/// <param name="ChainMapCount">The number of chain maps <c>s : σ → σ</c> on the truncated chain.</param>
/// <param name="SolutionCount">How many of them satisfy the equation at every stage.</param>
public sealed record FeedbackSolutionCensus(int AlphabetSize, int Depth, long ChainMapCount, long SolutionCount);

/// <summary>
/// Finite illustrations for RCDS-001 Q4–Q6 and the unguarded failure checks. Words are arrays of letters, position 0
/// first. A feedback map <c>h : σ × σ → σ</c> is given position-wise by a letter operation, which makes it a chain map.
/// The guarded solution follows the record's stage formula <c>s_{j+1}(x) = r · h_j(x↾j, s_j(x↾j))</c>; the census
/// enumerates every chain map without using that formula. Finite prefixes and truncated chains illustrate the
/// arguments; they do not prove Q4–Q6.
/// </summary>
public static class GuardedFeedbackChecks
{
    /// <summary>Applies a letter operation position-wise to two words of equal length.</summary>
    public static T[] PositionWise<T>(IReadOnlyList<T> x, IReadOnlyList<T> y, Func<T, T, T> letterOperation)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        ArgumentNullException.ThrowIfNull(letterOperation);
        if (x.Count != y.Count)
        {
            throw new ArgumentException("Both words must have the same length.", nameof(y));
        }

        var result = new T[x.Count];
        for (int k = 0; k < x.Count; k++)
        {
            result[k] = letterOperation(x[k], y[k]);
        }

        return result;
    }

    /// <summary>
    /// The guarded solution on every prefix of <paramref name="input"/>: element <c>j</c> is <c>s_j(x↾j)</c>, with
    /// <c>s_0</c> the empty word and <c>s_{j+1}(x↾(j+1)) = r · h(x↾j, s_j(x↾j))</c>.
    /// </summary>
    public static T[][] GuardedSolutionPrefixes<T>(IReadOnlyList<T> input, Func<T, T, T> letterOperation, T initialLetter)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(letterOperation);
        var stages = new T[input.Count + 1][];
        stages[0] = [];
        for (int j = 0; j < input.Count; j++)
        {
            T[] fed = PositionWise(input.Take(j).ToArray(), stages[j], letterOperation);
            stages[j + 1] = [initialLetter, .. fed];
        }

        return stages;
    }

    /// <summary>
    /// Whether a word <c>y</c> of length <c>n</c> satisfies Equation (1) at stage <c>n</c> for input <c>x</c>:
    /// <c>y = i^r(next(h(x, y)))</c>, that is <c>y</c> is empty when <c>n = 0</c> and otherwise <c>y = r · (h(x, y)↾(n−1))</c>.
    /// </summary>
    public static bool SatisfiesGuardedEquation<T>(IReadOnlyList<T> x, IReadOnlyList<T> y, Func<T, T, T> letterOperation, T initialLetter)
        where T : IEquatable<T>
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(y);
        ArgumentNullException.ThrowIfNull(letterOperation);
        if (x.Count != y.Count)
        {
            throw new ArgumentException("Both words must have the same length.", nameof(y));
        }

        if (y.Count == 0)
        {
            return true;
        }

        var comparer = EqualityComparer<T>.Default;
        if (!comparer.Equals(y[0], initialLetter))
        {
            return false;
        }

        // The guard discards the final feedback letter. Evaluate only the retained prefix.
        for (int k = 1; k < y.Count; k++)
        {
            if (!comparer.Equals(y[k], letterOperation(x[k - 1], y[k - 1])))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Whether <c>y = h(x, y)</c> at one stage: the unguarded equation.</summary>
    public static bool SatisfiesUnguardedEquation<T>(IReadOnlyList<T> x, IReadOnlyList<T> y, Func<T, T, T> letterOperation)
        where T : IEquatable<T>
    {
        return PositionWise(x, y, letterOperation).SequenceEqual(y);
    }

    /// <summary>The traced map on a finite prefix: <c>f_out(x, s(x))</c> with <c>s</c> the guarded solution.</summary>
    public static T[] TracedPrefix<T>(IReadOnlyList<T> input, Func<T, T, T> outputOperation, Func<T, T, T> feedbackOperation, T initialLetter)
    {
        T[][] solution = GuardedSolutionPrefixes(input, feedbackOperation, initialLetter);
        return PositionWise(input, solution[input.Count], outputOperation);
    }

    /// <summary>
    /// Counts, among all chain maps <c>s : σ → σ</c> on the truncated chain over <c>{0, …, a−1}</c>, those that satisfy
    /// the guarded equation (<paramref name="guarded"/> true, initial letter <paramref name="initialLetter"/>) or the
    /// unguarded equation <c>s = h ∘ ⟨id, s⟩</c> at every stage and on every word.
    /// The operation must map pairs of alphabet letters to alphabet letters. At positive depth its finite table
    /// is validated and captured once before enumeration. At depth zero there are no letters to evaluate.
    /// </summary>
    public static FeedbackSolutionCensus SolutionCensus(
        int alphabetSize, int depth, Func<int, int, int> letterOperation, bool guarded, int initialLetter = 0)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(alphabetSize, 1);
        ArgumentNullException.ThrowIfNull(letterOperation);
        if (initialLetter < 0 || initialLetter >= alphabetSize)
        {
            throw new ArgumentOutOfRangeException(nameof(initialLetter), "The initial letter must be in the alphabet.");
        }

        int[] domains = TruncatedPrefixChecks.CensusDomains(alphabetSize, depth);
        TruncatedPrefixChecks.GuardCandidateCount(domains, domains);

        if (depth == 0)
        {
            // Both equations on the single terminal stage hold for the only map.
            return new FeedbackSolutionCensus(alphabetSize, depth, 1, 1);
        }

        // Positive depth and the preflight bound keep the table small.
        var table = new int[alphabetSize * alphabetSize];
        for (int x = 0; x < alphabetSize; x++)
        {
            for (int y = 0; y < alphabetSize; y++)
            {
                int value = letterOperation(x, y);
                if (value < 0 || value >= alphabetSize)
                {
                    throw new ArgumentException("The feedback operation must return a letter in the alphabet.", nameof(letterOperation));
                }

                table[(x * alphabetSize) + y] = value;
            }
        }

        int Feedback(int x, int y) => table[(x * alphabetSize) + y];

        long chainMaps = 0;
        long solutions = 0;
        foreach (int[][] s in TruncatedPrefixChecks.AllFamilies(domains, domains))
        {
            if (!TruncatedPrefixChecks.IsChainMap(alphabetSize, s))
            {
                continue;
            }

            chainMaps++;
            bool solves = true;
            for (int n = 0; n <= depth && solves; n++)
            {
                for (int w = 0; w < domains[n] && solves; w++)
                {
                    int[] x = Decode(alphabetSize, n, w);
                    int[] y = Decode(alphabetSize, n, s[n][w]);
                    solves = guarded
                        ? SatisfiesGuardedEquation(x, y, Feedback, initialLetter)
                        : SatisfiesUnguardedEquation(x, y, Feedback);
                }
            }

            solutions += solves ? 1 : 0;
        }

        return new FeedbackSolutionCensus(alphabetSize, depth, chainMaps, solutions);
    }

    /// <summary>Decodes a word of length <paramref name="length"/> from its base-<c>a</c> code, first letter most significant.</summary>
    public static int[] Decode(int alphabetSize, int length, int code)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(alphabetSize, 1);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        ArgumentOutOfRangeException.ThrowIfNegative(code);
        int remaining = code;
        var letters = new int[length];
        for (int k = length - 1; k >= 0; k--)
        {
            letters[k] = remaining % alphabetSize;
            remaining /= alphabetSize;
        }

        if (remaining != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(code), "The code does not fit in the requested word length.");
        }

        return letters;
    }
}
