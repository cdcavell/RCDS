namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-002 Freyd interval explorer (issue #140). Every bound is checked while parsing, before any
/// diagram, coalgebra or complex is constructed.
/// </summary>
/// <remarks>
/// <para>A diagram <c>X0 ⇉ X1</c> has <c>|X0| ≤ 3</c> and <c>|X1| ≤ 6</c>, so <c>G(X)1</c> has at most 12 elements and the coend
/// generators of <c>M ⊗ X</c> number at most 3·3 + 2·6 = 21 at object 1.</para>
/// <para>The η-naturality check enumerates every pair of component functions <c>X → X</c>, which is
/// <c>|X0|^|X0| · |X1|^|X1|</c> candidates; it runs only when that number is at most <see cref="MaxNaturalityCandidates"/>.</para>
/// <para>Rational inputs of <c>(I, ι)</c> have denominators at most <see cref="MaxDenominator"/>, so a digit orbit has at most that
/// many states. Complexes are entered as at most <see cref="MaxSequenceTokens"/> tokens and truncated at depth at most
/// <see cref="MaxDepth"/>; enclosures are exact fractions with denominators at most <c>2^MaxDepth</c>.</para>
/// </remarks>
public static class Rcds002Limits
{
    /// <summary>The largest accepted size of <c>X0</c>, the endpoint set.</summary>
    public const int MaxEndpointSize = 3;

    /// <summary>The largest accepted size of <c>X1</c>, the interval set.</summary>
    public const int MaxIntervalSize = 6;

    /// <summary>The largest number of candidate endomaps enumerated for the η-naturality check.</summary>
    public const long MaxNaturalityCandidates = 50_000;

    /// <summary>The largest accepted denominator of a rational point <c>t ∈ [0, 1]</c>.</summary>
    public const int MaxDenominator = 1_000;

    /// <summary>The number of digits shown in full before a long digit sequence is abbreviated.</summary>
    public const int MaxShownDigits = 48;

    /// <summary>The largest accepted number of tokens in a sector or arrow sequence, including the repeating group.</summary>
    public const int MaxSequenceTokens = 12;

    /// <summary>The largest accepted truncation depth of a complex.</summary>
    public const int MaxDepth = 32;
}
