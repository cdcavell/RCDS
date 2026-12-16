using System.Numerics;

namespace RCDS.Core.Rcds003;

/// <summary>
/// The decoding of one natural number by the inverse Cantor pairing <c>c</c> of record P5: the unique diagonal
/// <c>s</c> with <c>T(s) ≤ N &lt; T(s + 1)</c> (Lemma C), the remainder <c>r = N - T(s)</c> and
/// <c>c(N) = (s - r, r)</c>.
/// </summary>
/// <param name="Number">The natural number <c>N</c>.</param>
/// <param name="Diagonal">The diagonal <c>s</c>.</param>
/// <param name="DiagonalStart">The triangular number <c>T(s) = s(s + 1)/2</c>.</param>
/// <param name="NextDiagonalStart">The triangular number <c>T(s + 1)</c>.</param>
/// <param name="Remainder">The remainder <c>r</c>, with <c>0 ≤ r ≤ s</c>.</param>
/// <param name="First">The first component <c>s - r</c> of <c>c(N)</c>.</param>
/// <param name="Second">The second component <c>r</c> of <c>c(N)</c>.</param>
public sealed record CantorDecoding(
    BigInteger Number,
    BigInteger Diagonal,
    BigInteger DiagonalStart,
    BigInteger NextDiagonalStart,
    BigInteger Remainder,
    BigInteger First,
    BigInteger Second);

/// <summary>
/// One row of the coalgebra-morphism check for a map <c>h : ℕ → ℕ</c> from <c>(ℕ, c)</c> to itself: both sides of
/// <c>c ∘ h = P(h) ∘ c</c> at one natural number <c>N</c>.
/// </summary>
/// <param name="Number">The input <c>N</c>.</param>
/// <param name="Image">The value <c>h(N)</c>.</param>
/// <param name="Left">The left side <c>c(h(N))</c>.</param>
/// <param name="Decoded">The pair <c>c(N) = (m, n)</c>.</param>
/// <param name="Right">The right side <c>P(h)(c(N)) = (h(m), h(n))</c>.</param>
public sealed record CantorMorphismRow(
    BigInteger Number,
    BigInteger Image,
    (BigInteger First, BigInteger Second) Left,
    (BigInteger First, BigInteger Second) Decoded,
    (BigInteger First, BigInteger Second) Right)
{
    /// <summary>Whether the two sides agree at <c>N</c>.</summary>
    public bool Holds => Left == Right;
}

/// <summary>
/// The Cantor pairing <c>q(m, n) = T(m + n) + n</c> and its inverse <c>c</c> on the natural numbers (record P5), in
/// exact integer arithmetic. The record argues bijectivity for all natural numbers; these methods evaluate the maps
/// and their inverse identities only at the inputs given.
/// </summary>
public static class CantorPairing
{
    /// <summary>The triangular number <c>T(s) = s(s + 1)/2</c>.</summary>
    /// <param name="s">A natural number.</param>
    /// <returns><c>T(s)</c>.</returns>
    public static BigInteger Triangular(BigInteger s)
    {
        RequireNatural(s, nameof(s));
        return s * (s + 1) / 2;
    }

    /// <summary>The pairing <c>q(m, n) = T(m + n) + n</c>.</summary>
    /// <param name="m">The first component.</param>
    /// <param name="n">The second component.</param>
    /// <returns><c>q(m, n)</c>.</returns>
    public static BigInteger Pair(BigInteger m, BigInteger n)
    {
        RequireNatural(m, nameof(m));
        RequireNatural(n, nameof(n));
        return Triangular(m + n) + n;
    }

    /// <summary>
    /// The inverse <c>c(N) = (s - r, r)</c>, computing the diagonal of Lemma C exactly by an integer square root and
    /// confirming <c>T(s) ≤ N &lt; T(s + 1)</c> before use.
    /// </summary>
    /// <param name="number">A natural number <c>N</c>.</param>
    /// <returns>The decoding.</returns>
    public static CantorDecoding Unpair(BigInteger number)
    {
        RequireNatural(number, nameof(number));

        // s is the largest natural number with T(s) <= N, i.e. floor((isqrt(8N + 1) - 1) / 2).
        BigInteger s = (IntegerSquareRoot((8 * number) + 1) - 1) / 2;
        BigInteger start = Triangular(s);
        BigInteger next = Triangular(s + 1);
        if (start > number || number >= next)
        {
            throw new InvalidOperationException($"The diagonal {s} does not bracket {number}; Lemma C was not met.");
        }

        BigInteger r = number - start;
        return new CantorDecoding(number, s, start, next, r, s - r, r);
    }

    /// <summary>The largest natural number whose square is at most <paramref name="value"/>, by exact Newton iteration.</summary>
    /// <param name="value">A natural number.</param>
    /// <returns><c>⌊√value⌋</c>.</returns>
    public static BigInteger IntegerSquareRoot(BigInteger value)
    {
        RequireNatural(value, nameof(value));
        if (value < 2)
        {
            return value;
        }

        BigInteger x = value;
        BigInteger y = (x + 1) / 2;
        while (y < x)
        {
            x = y;
            y = (x + (value / x)) / 2;
        }

        return x;
    }

    /// <summary>
    /// The natural numbers <c>N ≤ bound</c> with <c>q(N, N) = N</c>. These are the values <c>k(*)</c> of the coalgebra
    /// morphisms <c>(1, t) → (ℕ, c)</c> in the record's failed approach; only <c>N = 0</c> qualifies.
    /// </summary>
    /// <param name="bound">The largest <c>N</c> checked.</param>
    /// <returns>The qualifying numbers, in increasing order.</returns>
    public static IReadOnlyList<BigInteger> DiagonalFixedPoints(int bound)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bound);
        return [.. Enumerable.Range(0, bound + 1).Select(n => (BigInteger)n).Where(n => Pair(n, n) == n)];
    }

    /// <summary>
    /// Evaluates both sides of the coalgebra-morphism equation <c>c ∘ h = P(h) ∘ c</c> for a map
    /// <c>h : ℕ → ℕ</c> at <c>N = 0, ..., bound</c>. The record's P5 uses <c>h = id</c> and <c>h = 0</c> (constant);
    /// agreement on a bounded range does not establish the equation for all of ℕ.
    /// </summary>
    /// <param name="map">The map <c>h</c>; it must return a natural number.</param>
    /// <param name="bound">The largest <c>N</c> checked.</param>
    /// <returns>One row per <c>N</c>, in increasing order.</returns>
    public static IReadOnlyList<CantorMorphismRow> CheckEndomorphism(Func<BigInteger, BigInteger> map, int bound)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentOutOfRangeException.ThrowIfNegative(bound);

        List<CantorMorphismRow> rows = [];
        for (int number = 0; number <= bound; number++)
        {
            BigInteger image = map(number);
            RequireNatural(image, nameof(map));
            CantorDecoding left = Unpair(image);
            CantorDecoding decoded = Unpair(number);
            BigInteger rightFirst = map(decoded.First);
            BigInteger rightSecond = map(decoded.Second);
            RequireNatural(rightFirst, nameof(map));
            RequireNatural(rightSecond, nameof(map));
            rows.Add(new CantorMorphismRow(
                number,
                image,
                (left.First, left.Second),
                (decoded.First, decoded.Second),
                (rightFirst, rightSecond)));
        }

        return rows;
    }

    private static void RequireNatural(BigInteger value, string name)
    {
        if (value.Sign < 0)
        {
            throw new ArgumentOutOfRangeException(name, "A natural number must not be negative.");
        }
    }
}
