namespace RCDS.Core.Rcds001;

/// <summary>
/// The outcome of the exhaustive finite check of the prefix correspondence (record Q2) on the truncated stream chain
/// <c>1 ← R ← R² ← … ← R^N</c> over the alphabet <c>R = {0, …, a−1}</c>.
/// </summary>
/// <param name="AlphabetSize">The alphabet size <c>a</c> (at least 1).</param>
/// <param name="Depth">The last stage <c>N</c>; the limit of the truncated chain is its last stage <c>R^N</c>.</param>
/// <param name="StageFamilyCount">The number of stage families <c>(g_0, …, g_N)</c>, <c>g_i : R^i → R^i</c>, enumerated.</param>
/// <param name="ChainMapCount">How many of those families commute with truncation.</param>
/// <param name="FunctionCount">The number of functions <c>R^N → R^N</c> enumerated.</param>
/// <param name="CausalFunctionCount">How many of those are prefix-causal.</param>
/// <param name="RoundTripsHold">
/// Whether, for every chain map <c>g</c>, the limit map <c>g_N</c> is prefix-causal and the prefix-extension inverse
/// returns <c>g</c>; and, for every prefix-causal <c>f</c>, the prefix-extension inverse is a chain map whose limit map is <c>f</c>.
/// </param>
public sealed record PrefixCorrespondenceCensus(
    int AlphabetSize,
    int Depth,
    long StageFamilyCount,
    long ChainMapCount,
    long FunctionCount,
    long CausalFunctionCount,
    bool RoundTripsHold);

/// <summary>
/// The outcome of the exhaustive search for a section of the counit (record Q2, Theorem 4's hypothesis) on the truncated
/// stream chain. A candidate is a family <c>s_i : R^i → R^N</c>, <c>0 ≤ i ≤ N</c>, into the constant chain at the limit <c>R^N</c>.
/// </summary>
/// <param name="AlphabetSize">The alphabet size <c>a</c> (0 allowed).</param>
/// <param name="Depth">The last stage <c>N</c>.</param>
/// <param name="FamilyCount">The number of families enumerated.</param>
/// <param name="NaturalFamilyCount">Families that are chain maps into the constant chain: <c>s_i ∘ trunc = s_{i+1}</c>.</param>
/// <param name="SplittingFamilyCount">Families that split every projection: <c>p_i ∘ s_i = id</c> (pointwise only).</param>
/// <param name="SectionCount">Families that are both, that is sections of the counit in the chain category.</param>
public sealed record SectionCensus(
    int AlphabetSize,
    int Depth,
    long FamilyCount,
    long NaturalFamilyCount,
    long SplittingFamilyCount,
    long SectionCount);

/// <summary>A pair of input words with equal prefixes but unequal output prefixes for a finite candidate function.</summary>
/// <param name="Length">The prefix length at which causality fails.</param>
/// <param name="First">The first encoded input word.</param>
/// <param name="Second">The second encoded input word.</param>
/// <param name="FirstValue">The encoded output at the first input.</param>
/// <param name="SecondValue">The encoded output at the second input.</param>
public sealed record PrefixCausalityWitness(int Length, int First, int Second, int FirstValue, int SecondValue);

/// <summary>
/// Finite illustrations for RCDS-001 Q2 on a <b>truncated</b> analogue of the stream chain. Words of length <c>i</c> over
/// <c>{0, …, a−1}</c> are encoded as integers in base <c>a</c>, first letter most significant, so truncation to a prefix is
/// integer division. Every check enumerates all candidates without using the record's derivations. The truncated chain
/// has a last stage and is not the <c>ω</c>-chain of the record: these checks illustrate Q2 and the section obstruction,
/// and do not prove either.
/// </summary>
public static class TruncatedPrefixChecks
{
    /// <summary>The largest number of candidates any single census may enumerate.</summary>
    public const long MaxCandidates = 1_000_000;

    /// <summary>The maximum census depth, including for degenerate alphabets with only one candidate.</summary>
    public const int MaxDepth = 64;

    /// <summary>The number of words of length <paramref name="length"/>, <c>a^length</c> (with <c>0^0 = 1</c>).</summary>
    public static int WordCount(int alphabetSize, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(alphabetSize);
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        int count = 1;
        for (int k = 0; k < length; k++)
        {
            count = checked(count * alphabetSize);
        }

        return count;
    }

    /// <summary>The prefix of length <paramref name="newLength"/> of an encoded word of length <paramref name="length"/>.</summary>
    public static int Truncate(int alphabetSize, int length, int word, int newLength)
    {
        return newLength < 0 || newLength > length
            ? throw new ArgumentOutOfRangeException(nameof(newLength), "A prefix cannot be longer than the word.")
            : word / WordCount(alphabetSize, length - newLength);
    }

    /// <summary>Extends an encoded word of length <paramref name="length"/> to <paramref name="targetLength"/> by repeating <paramref name="letter"/>.</summary>
    public static int Pad(int alphabetSize, int length, int word, int targetLength, int letter)
    {
        if (letter < 0 || letter >= alphabetSize)
        {
            throw new ArgumentOutOfRangeException(nameof(letter), "The padding letter must be in the alphabet.");
        }

        for (int k = length; k < targetLength; k++)
        {
            word = checked((word * alphabetSize) + letter);
        }

        return word;
    }

    /// <summary>Whether <c>f : R^N → R^N</c> is prefix-causal: equal input prefixes give equal output prefixes at every length.</summary>
    public static bool IsPrefixCausal(int alphabetSize, int depth, IReadOnlyList<int> function) =>
        FindPrefixCausalityWitness(alphabetSize, depth, function) is null;

    /// <summary>
    /// Finds the first witness of noncausality in prefix-length and input-code order, or returns null for a causal function.
    /// The input table must define a total function on the finite word set.
    /// </summary>
    public static PrefixCausalityWitness? FindPrefixCausalityWitness(int alphabetSize, int depth, IReadOnlyList<int> function)
    {
        ArgumentNullException.ThrowIfNull(function);
        int words = WordCount(alphabetSize, depth);
        if (function.Count != words || function.Any(value => value < 0 || value >= words))
        {
            throw new ArgumentException("The function must have one in-range output code for every input word.", nameof(function));
        }

        for (int i = 1; i < depth; i++)
        {
            for (int u = 0; u < words; u++)
            {
                for (int v = u + 1; v < words; v++)
                {
                    if (Truncate(alphabetSize, depth, u, i) == Truncate(alphabetSize, depth, v, i)
                        && Truncate(alphabetSize, depth, function[u], i) != Truncate(alphabetSize, depth, function[v], i))
                    {
                        return new PrefixCausalityWitness(i, u, v, function[u], function[v]);
                    }
                }
            }
        }

        return null;
    }

    /// <summary>Whether a stage family <c>g_i : R^i → R^i</c> commutes with truncation by one letter at every stage.</summary>
    public static bool IsChainMap(int alphabetSize, IReadOnlyList<int[]> stages)
    {
        ArgumentNullException.ThrowIfNull(stages);
        for (int i = 0; i + 1 < stages.Count; i++)
        {
            for (int u = 0; u < WordCount(alphabetSize, i + 1); u++)
            {
                int down = Truncate(alphabetSize, i + 1, stages[i + 1][u], i);
                if (down != stages[i][Truncate(alphabetSize, i + 1, u, i)])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>
    /// The prefix-extension inverse: <c>X(f)_i(u) = (f(u padded with letter)) restricted to i</c>. The padding family is a
    /// pointwise splitting of the projections; it is not itself a chain map when <c>a ≥ 2</c> and <c>N ≥ 1</c>.
    /// </summary>
    public static int[][] PrefixExtensionInverse(int alphabetSize, int depth, IReadOnlyList<int> function, int letter)
    {
        ArgumentNullException.ThrowIfNull(function);
        var stages = new int[depth + 1][];
        for (int i = 0; i <= depth; i++)
        {
            stages[i] = new int[WordCount(alphabetSize, i)];
            for (int u = 0; u < stages[i].Length; u++)
            {
                int extended = Pad(alphabetSize, i, u, depth, letter);
                stages[i][u] = Truncate(alphabetSize, depth, function[extended], i);
            }
        }

        return stages;
    }

    /// <summary>Whether the padding family <c>e_i(u) = u·letter^(N−i)</c> is a chain map into the constant chain at <c>R^N</c>.</summary>
    public static bool PaddingFamilyIsNatural(int alphabetSize, int depth, int letter)
    {
        for (int i = 0; i < depth; i++)
        {
            for (int u = 0; u < WordCount(alphabetSize, i + 1); u++)
            {
                int viaTruncation = Pad(alphabetSize, i, Truncate(alphabetSize, i + 1, u, i), depth, letter);
                if (viaTruncation != Pad(alphabetSize, i + 1, u, depth, letter))
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <summary>Enumerates all chain maps and all prefix-causal functions on the truncated chain and checks the round trips.</summary>
    public static PrefixCorrespondenceCensus CorrespondenceCensus(int alphabetSize, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(alphabetSize, 1);
        int[] domains = CensusDomains(alphabetSize, depth);
        int top = domains[^1];
        GuardCandidateCount(domains, domains);
        GuardCandidateCount([top], [top]);

        bool roundTrips = true;
        long families = 0;
        long chainMaps = 0;
        foreach (int[][] g in AllFamilies(domains, domains))
        {
            families++;
            if (!IsChainMap(alphabetSize, g))
            {
                continue;
            }

            chainMaps++;
            int[] limit = g[depth];
            roundTrips &= IsPrefixCausal(alphabetSize, depth, limit)
                && SameStages(PrefixExtensionInverse(alphabetSize, depth, limit, 0), g);
        }

        long functions = 0;
        long causal = 0;
        foreach (int[] f in AllFunctions(top, top))
        {
            functions++;
            if (!IsPrefixCausal(alphabetSize, depth, f))
            {
                continue;
            }

            causal++;
            // At depth zero every padding letter gives exactly the same empty word.
            int paddingLetters = depth == 0 ? 1 : alphabetSize;
            for (int letter = 0; letter < paddingLetters; letter++)
            {
                int[][] inverse = PrefixExtensionInverse(alphabetSize, depth, f, letter);
                roundTrips &= IsChainMap(alphabetSize, inverse) && inverse[depth].SequenceEqual(f);
            }
        }

        return new PrefixCorrespondenceCensus(alphabetSize, depth, families, chainMaps, functions, causal, roundTrips);
    }

    /// <summary>Enumerates every family <c>s_i : R^i → R^N</c> and counts the natural ones, the splittings and the sections.</summary>
    public static SectionCensus SectionSearch(int alphabetSize, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(alphabetSize);
        int[] domains = CensusDomains(alphabetSize, depth);
        int top = domains[^1];
        int[] codomains = Enumerable.Repeat(top, depth + 1).ToArray();
        GuardCandidateCount(domains, codomains);

        long families = 0;
        long natural = 0;
        long splitting = 0;
        long sections = 0;
        foreach (int[][] s in AllFamilies(domains, codomains))
        {
            families++;
            bool isNatural = true;
            for (int i = 0; i < depth && isNatural; i++)
            {
                for (int u = 0; u < domains[i + 1] && isNatural; u++)
                {
                    isNatural = s[i][Truncate(alphabetSize, i + 1, u, i)] == s[i + 1][u];
                }
            }

            bool isSplitting = true;
            for (int i = 0; i <= depth && isSplitting; i++)
            {
                for (int u = 0; u < domains[i] && isSplitting; u++)
                {
                    isSplitting = Truncate(alphabetSize, depth, s[i][u], i) == u;
                }
            }

            natural += isNatural ? 1 : 0;
            splitting += isSplitting ? 1 : 0;
            sections += isNatural && isSplitting ? 1 : 0;
        }

        return new SectionCensus(alphabetSize, depth, families, natural, splitting, sections);
    }

    /// <summary>All functions <c>{0..domain−1} → {0..codomain−1}</c> as value arrays, in lexicographic order.</summary>
    public static IEnumerable<int[]> AllFunctions(int domain, int codomain)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domain);
        ArgumentOutOfRangeException.ThrowIfNegative(codomain);
        if (domain > 0 && codomain == 0)
        {
            yield break;
        }

        int[] values = new int[domain];
        while (true)
        {
            yield return (int[])values.Clone();
            int k = domain - 1;
            while (k >= 0 && values[k] == codomain - 1)
            {
                values[k] = 0;
                k--;
            }

            if (k < 0)
            {
                yield break;
            }

            values[k]++;
        }
    }

    internal static IEnumerable<int[][]> AllFamilies(int[] domains, int[] codomains)
    {
        return Build(0, []);

        IEnumerable<int[][]> Build(int stage, int[][] prefix)
        {
            if (stage == domains.Length)
            {
                yield return prefix;
                yield break;
            }

            foreach (int[] function in AllFunctions(domains[stage], codomains[stage]))
            {
                foreach (int[][] family in Build(stage + 1, [.. prefix, function]))
                {
                    yield return family;
                }
            }
        }
    }

    internal static int[] CensusDomains(int alphabetSize, int depth)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(depth);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(depth, MaxDepth);
        var domains = new int[depth + 1];
        domains[0] = 1;
        for (int i = 1; i <= depth; i++)
        {
            long count = (long)domains[i - 1] * alphabetSize;
            if (count > MaxCandidates)
            {
                throw new ArgumentOutOfRangeException(nameof(alphabetSize), "The stage size exceeds the census bound.");
            }

            domains[i] = (int)count;
        }

        return domains;
    }

    internal static void GuardCandidateCount(int[] domains, int[] codomains)
    {
        long total = 1;
        for (int i = 0; i < domains.Length; i++)
        {
            if (domains[i] == 0 || codomains[i] == 1)
            {
                continue;
            }

            if (codomains[i] == 0)
            {
                return; // A nonempty domain into the empty set gives no families.
            }

            for (int k = 0; k < domains[i]; k++)
            {
                if (total > MaxCandidates / codomains[i])
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(domains), $"The census would exceed the bound of {MaxCandidates} candidates.");
                }

                total *= codomains[i];
            }
        }
    }

    private static bool SameStages(int[][] left, int[][] right)
    {
        return left.Length == right.Length && left.Zip(right).All(pair => pair.First.SequenceEqual(pair.Second));
    }
}
