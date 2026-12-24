namespace RCDS.Core.Rcds013;

/// <summary>
/// The admissibility rule D3 and the realization operator D4 of the RCDS-013 planning packet. Which admissible token is
/// realized is supplied by the caller; nothing here selects one, and no time, cause or probability is attached to a step.
/// </summary>
public static class Realization
{
    /// <summary>D3: the two entries differ and the second does not already precede the first.</summary>
    public static bool IsAdmissible(StrictOrder original, ElementPair token)
    {
        ArgumentNullException.ThrowIfNull(original);
        return token.First >= 0 && token.First < original.Size
            && token.Second >= 0 && token.Second < original.Size
            && token.First != token.Second && !original.Precedes(token.Second, token.First);
    }

    /// <summary>
    /// D4: adds every pair <c>(u, v)</c> with <c>u ⪯ x</c> and <c>y ⪯ v</c>. The formula is applied literally; that the
    /// result is a strict order is checked, not assumed.
    /// </summary>
    /// <exception cref="ArgumentException">The token is not admissible.</exception>
    public static StrictOrder Realize(StrictOrder original, ElementPair token)
    {
        return !IsAdmissible(original, token)
            ? throw new ArgumentException("The token is not admissible for this structure.", nameof(token))
            : StrictOrder.FromCode(original.Size, InsertedCode(original, token))
                ?? throw new InvalidOperationException("The insertion formula did not produce a strict order.");
    }

    /// <summary>
    /// The relation <c>≺ ∪ (↓x × ↑y)</c> as a bit set, for any token, admissible or not. For an inadmissible token it is
    /// not a strict order (V1).
    /// </summary>
    public static ulong InsertedCode(StrictOrder original, ElementPair token)
    {
        ArgumentNullException.ThrowIfNull(original);
        int below = original.DownSet(token.First);
        int above = original.UpSet(token.Second);
        ulong code = original.Code;
        for (int u = 0; u < original.Size; u++)
        {
            for (int v = 0; v < original.Size; v++)
            {
                if ((below & (1 << u)) != 0 && (above & (1 << v)) != 0)
                {
                    code |= StrictOrder.Bit(original.Size, u, v);
                }
            }
        }

        return code;
    }

    /// <summary>Every ordered pair of distinct elements, in lexicographic order.</summary>
    public static IReadOnlyList<ElementPair> DistinctPairs(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, StrictOrder.MaxSize);
        List<ElementPair> pairs = [];
        for (int u = 0; u < size; u++)
        {
            for (int v = 0; v < size; v++)
            {
                if (u != v)
                {
                    pairs.Add(new ElementPair(u, v));
                }
            }
        }

        return pairs;
    }
}

/// <summary>
/// Rules used only as controls in the packet (W5, W9, PW8, PW9 and PW10). None of them is the realization operator D4.
/// </summary>
public static class ControlRules
{
    /// <summary>W5: reverses the order and ignores the token.</summary>
    public static StrictOrder Reverse(StrictOrder original)
    {
        ArgumentNullException.ThrowIfNull(original);
        return StrictOrder.FromRelatedPairs(
            original.Size, [.. original.RelatedPairs().Select(pair => new ElementPair(pair.Second, pair.First))]);
    }

    /// <summary>W9: adds the token alone, without the pairs that transitivity forces. The bit set need not be an order.</summary>
    public static ulong InsertWithoutForcedPairs(StrictOrder original, ElementPair token)
    {
        ArgumentNullException.ThrowIfNull(original);
        return original.Code | StrictOrder.Bit(original.Size, token.First, token.Second);
    }

    /// <summary>PW8: forgets the original and keeps the token as the only related pair. Uses the admissibility rule D3.</summary>
    /// <exception cref="ArgumentException">The token is not admissible.</exception>
    public static StrictOrder Reset(StrictOrder original, ElementPair token)
    {
        return Realization.IsAdmissible(original, token)
            ? StrictOrder.FromRelatedPairs(original.Size, token)
            : throw new ArgumentException("The token is not admissible for this structure.", nameof(token));
    }

    /// <summary>PW9 and PW10: exchanges the names of the two entries of the token.</summary>
    public static StrictOrder Exchange(StrictOrder original, ElementPair token)
    {
        ArgumentNullException.ThrowIfNull(original);
        int[] image = [.. Enumerable.Range(0, original.Size)];
        (image[token.First], image[token.Second]) = (token.Second, token.First);
        return original.Rename(image);
    }
}
