using System.Globalization;
using System.Numerics;
using System.Text;
using RCDS.Core.Rcds002;

namespace RCDS.Web.Laboratory;

/// <summary>
/// An eventually periodic sequence <c>p₁ … p_k (c₁ … c_l)(c₁ … c_l)…</c> indexed from 1, used for complexes of sectors and for
/// the vertical arrows of a candidate map of complexes.
/// </summary>
/// <typeparam name="T">The entry type.</typeparam>
/// <param name="Prefix">The entries before the repeating group.</param>
/// <param name="Cycle">The repeating group (nonempty).</param>
public sealed record Rcds002Sequence<T>(IReadOnlyList<T> Prefix, IReadOnlyList<T> Cycle)
{
    /// <summary>The entry at index <paramref name="k"/> (from 1).</summary>
    /// <param name="k">The index, at least 1.</param>
    /// <returns>The entry.</returns>
    public T At(int k)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(k, 1);
        return k <= Prefix.Count ? Prefix[k - 1] : Cycle[(k - 1 - Prefix.Count) % Cycle.Count];
    }

    /// <summary>The first <paramref name="count"/> entries.</summary>
    /// <param name="count">How many entries.</param>
    /// <returns>The entries at indices 1 to <paramref name="count"/>.</returns>
    public IReadOnlyList<T> Take(int count) => [.. Enumerable.Range(1, count).Select(At)];
}

/// <summary>
/// Parses RCDS-002 laboratory input strictly: sizes, endpoint maps, copy-tagged elements of <c>G(X)1</c>, rational points of
/// <c>[0, 1]</c>, sector sequences and arrow sequences. Malformed, over-limit and mistyped entries are rejected with an
/// actionable message; nothing is rounded, truncated, padded, reordered or replaced.
/// </summary>
/// <remarks>
/// <para>Sizes and endpoint maps reuse the RCDS-003 parsers: a finite set of size <c>n</c> is <c>{0, …, n − 1}</c> and a function is
/// written as its values, comma-separated, in the order of its inputs.</para>
/// <para>A sector sequence is written with the source's sector names separated by spaces or commas, ending with a repeating group
/// in parentheses: <c>[0,1/2] [1/2,1] [1/2,1] 1/2 (id)</c>. An arrow sequence uses <c>sigma</c>, <c>tau</c>, <c>id0</c> and <c>id1</c>
/// (or <c>σ</c>, <c>τ</c>) the same way: <c>tau tau (id0)</c>.</para>
/// </remarks>
public static class Rcds002InputParser
{
    /// <summary>Parses a size from 0 to <paramref name="max"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="max">The largest accepted size.</param>
    /// <param name="size">The parsed size, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the size is accepted.</returns>
    public static bool TryParseSize(string text, string label, int max, out int size, out string? error)
    {
        size = 0;
        if (!Rcds003InputParser.TryParseBoundedNatural(text, label, max, out long value, out error))
        {
            return false;
        }

        size = (int)value;
        return true;
    }

    /// <summary>Parses a truncation depth from 1 to <see cref="Rcds002Limits.MaxDepth"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="depth">The parsed depth, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the depth is accepted.</returns>
    public static bool TryParseDepth(string text, string label, out int depth, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (TryParseSize(text, label, Rcds002Limits.MaxDepth, out depth, out error) && depth >= 1)
        {
            return true;
        }

        error = error is not null && (error.Contains("not an integer", StringComparison.Ordinal) || error.Contains("is empty", StringComparison.Ordinal))
            ? error
            : $"{label} must be a whole number from 1 to {Rcds002Limits.MaxDepth}; {text.Trim()} was entered.";
        depth = 0;
        return false;
    }

    /// <summary>
    /// Parses the value table of a function <c>{0 … count − 1} → {0 … codomainSize − 1}</c>: exactly <paramref name="count"/>
    /// comma-separated values. A blank field is the empty function, accepted only when <paramref name="count"/> is 0.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="count">The size of the domain.</param>
    /// <param name="codomainSize">The size of the codomain.</param>
    /// <param name="values">The parsed values, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the table defines such a function.</returns>
    public static bool TryParseMap(string text, string label, int count, int codomainSize, out int[] values, out string? error)
    {
        values = [];
        if (!Rcds003InputParser.TryParseFunction(text, label, count, codomainSize, out RCDS.Core.Rcds003.FiniteFunction? function, out error))
        {
            return false;
        }

        values = [.. function!.Values];
        return true;
    }

    /// <summary>
    /// Parses exactly <paramref name="count"/> elements of <c>G(X)1</c>, each written as the copy and the element of <c>X1</c> it
    /// comes from: <c>L2</c> is <c>i_L(2)</c> and <c>R0</c> is <c>i_R(0)</c>. Glued elements may be written either way.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="count">The required number of entries, <c>|X1|</c>.</param>
    /// <param name="glued">The glued object whose copy maps interpret the entries.</param>
    /// <param name="values">The parsed elements of <c>G(X)1</c> as class labels, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when every entry names an element of <c>G(X)1</c>.</returns>
    public static bool TryParseCopyElements(string text, string label, int count, GluedObject glued, out int[] values, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(glued);

        values = [];
        error = null;
        string body = text.Trim();
        string[] entries = body.Length == 0 ? [] : body.Split(',');
        if (entries.Length != count)
        {
            error = count == 0
                ? $"{label}: X1 is empty, so ξ1 has no values. Leave the field blank."
                : $"{label} needs exactly {count} comma-separated entries such as L0 or R1, one for each element 0 to {count - 1} of X1; {entries.Length} were entered.";
            return false;
        }

        int size = glued.Left.Count;
        var parsed = new int[count];
        for (int x = 0; x < count; x++)
        {
            string entry = entries[x].Trim();
            bool left = entry.StartsWith('L') || entry.StartsWith('l');
            bool right = entry.StartsWith('R') || entry.StartsWith('r');
            if ((!left && !right)
                || !Rcds003InputParser.TryParseBoundedNatural(entry[1..], label, Math.Max(size - 1, 0), out long y, out _)
                || size == 0)
            {
                error = $"{label}, entry for x = {x}: write L or R followed by an element of X1 from 0 to {size - 1}, for example L0; \"{entry}\" was entered.";
                return false;
            }

            parsed[x] = left ? glued.Left[(int)y] : glued.Right[(int)y];
        }

        values = parsed;
        return true;
    }

    /// <summary>
    /// Parses a rational number <c>t ∈ [0, 1]</c> written as <c>p/q</c> or as a whole number, with <c>1 ≤ q ≤ MaxDenominator</c>.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="value">The parsed value in lowest terms, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the value is accepted.</returns>
    public static bool TryParseUnitRational(string text, string label, out Fraction value, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        value = Fraction.Zero;
        error = null;
        string body = text.Trim();
        string[] parts = body.Split('/');
        string usage = $"{label} must be a fraction p/q from 0 to 1 with a denominator from 1 to {Rcds002Limits.MaxDenominator.ToString("N0", CultureInfo.InvariantCulture)}, for example 7/16";
        if (parts.Length > 2
            || !Rcds003InputParser.TryParseBoundedNatural(parts[0], label, Rcds002Limits.MaxDenominator, out long numerator, out _))
        {
            error = $"{usage}; \"{body}\" was entered.";
            return false;
        }

        long denominator = 1;
        if (parts.Length == 2
            && (!Rcds003InputParser.TryParseBoundedNatural(parts[1], label, Rcds002Limits.MaxDenominator, out denominator, out _)
                || denominator == 0))
        {
            error = $"{usage}; \"{body}\" was entered.";
            return false;
        }

        if (numerator > denominator)
        {
            error = $"{label} must lie in [0, 1]; {numerator}/{denominator} is greater than 1.";
            return false;
        }

        value = new Fraction(new BigInteger(numerator), new BigInteger(denominator));
        return true;
    }

    /// <summary>Parses a sector sequence ending with a repeating group, for example <c>[0,1/2] [1/2,1] [1/2,1] 1/2 (id)</c>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="sequence">The parsed sequence, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the sequence is accepted.</returns>
    public static bool TryParseSectors(string text, string label, out Rcds002Sequence<Sector>? sequence, out string? error) =>
        TryParseSequence(text, label, TryParseSector, "sector names [0,1/2], [1/2,1], 0, 1/2, 1 or id", "1/2 (id)", out sequence, out error);

    /// <summary>Parses an arrow sequence ending with a repeating group, for example <c>tau tau (id0)</c>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="sequence">The parsed sequence, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the sequence is accepted.</returns>
    public static bool TryParseArrows(string text, string label, out Rcds002Sequence<IntervalArrow>? sequence, out string? error) =>
        TryParseSequence(text, label, TryParseArrow, "arrow names sigma, tau, id0 or id1", "(sigma)", out sequence, out error);

    /// <summary>Writes a sector with the source's name.</summary>
    /// <param name="sector">The sector.</param>
    /// <returns>The name.</returns>
    public static string SectorName(Sector sector) =>
        FreydSystem.SectorName(SectorComplexes.TypeOf(sector), SectorComplexes.TargetOf(sector), SectorComplexes.IndexOf(sector));

    /// <summary>Writes an arrow of <c>A</c> as entered: <c>sigma</c>, <c>tau</c>, <c>id0</c> or <c>id1</c>.</summary>
    /// <param name="arrow">The arrow.</param>
    /// <returns>The name.</returns>
    public static string ArrowName(IntervalArrow arrow) => arrow switch
    {
        IntervalArrow.Sigma => "sigma",
        IntervalArrow.Tau => "tau",
        IntervalArrow.Identity0 => "id0",
        IntervalArrow.Identity1 => "id1",
        _ => throw new ArgumentOutOfRangeException(nameof(arrow)),
    };

    private delegate bool TokenParser<T>(string token, out T value);

    private static bool TryParseSector(string token, out Sector sector)
    {
        (bool ok, sector) = token switch
        {
            "[0,1/2]" or "[0,½]" => (true, Sector.Lower),
            "[1/2,1]" or "[½,1]" => (true, Sector.Upper),
            "0" => (true, Sector.Point0),
            "1/2" or "½" => (true, Sector.PointHalf),
            "1" => (true, Sector.Point1),
            "id" => (true, Sector.Id),
            _ => (false, Sector.Id),
        };
        return ok;
    }

    private static bool TryParseArrow(string token, out IntervalArrow arrow)
    {
        (bool ok, arrow) = token.ToLowerInvariant() switch
        {
            "sigma" or "σ" => (true, IntervalArrow.Sigma),
            "tau" or "τ" => (true, IntervalArrow.Tau),
            "id0" => (true, IntervalArrow.Identity0),
            "id1" => (true, IntervalArrow.Identity1),
            _ => (false, IntervalArrow.Identity0),
        };
        return ok;
    }

    private static bool TryParseSequence<T>(
        string text,
        string label,
        TokenParser<T> parse,
        string names,
        string example,
        out Rcds002Sequence<T>? sequence,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        sequence = null;
        error = null;
        var prefix = new List<T>();
        var cycle = new List<T>();
        bool inCycle = false;
        bool closed = false;
        int count = 0;
        foreach ((string token, bool open, bool close) in Tokenize(text))
        {
            if (closed)
            {
                error = $"{label}: the repeating group in parentheses must come last; \"{token}\" follows it.";
                return false;
            }

            if (open)
            {
                if (inCycle)
                {
                    error = $"{label}: only one repeating group in parentheses is allowed.";
                    return false;
                }

                inCycle = true;
            }

            if (token.Length > 0)
            {
                if (!parse(token, out T value))
                {
                    error = $"{label}: \"{token}\" is not one of the {names}.";
                    return false;
                }

                if (++count > Rcds002Limits.MaxSequenceTokens)
                {
                    error = $"{label} accepts at most {Rcds002Limits.MaxSequenceTokens} entries, including the repeating group.";
                    return false;
                }

                (inCycle ? cycle : prefix).Add(value);
            }

            if (close)
            {
                if (!inCycle)
                {
                    error = $"{label}: a closing parenthesis has no matching opening parenthesis.";
                    return false;
                }

                closed = true;
            }
        }

        if (!closed || cycle.Count == 0)
        {
            error = inCycle
                ? $"{label}: close the repeating group with a nonempty parenthesis, for example {example}."
                : $"{label}: a complex is infinite, so end the sequence with a nonempty repeating group in parentheses, for example {example}.";
            return false;
        }

        sequence = new Rcds002Sequence<T>(prefix, cycle);
        return true;
    }

    // Splits on spaces and commas outside square brackets; '(' and ')' mark the repeating group.
    private static IEnumerable<(string Token, bool Open, bool Close)> Tokenize(string text)
    {
        var current = new StringBuilder();
        bool open = false;
        int depth = 0;
        foreach (char c in text.Trim())
        {
            if (c == '[')
            {
                depth++;
            }
            else if (c == ']')
            {
                depth--;
            }

            bool separator = depth == 0 && (char.IsWhiteSpace(c) || c == ',');
            if (separator || (depth == 0 && c is '(' or ')'))
            {
                if (current.Length > 0 || open || c == ')')
                {
                    yield return (current.ToString(), open, c == ')');
                    current.Clear();
                    open = false;
                }

                open = c == '(';
                continue;
            }

            if (!char.IsWhiteSpace(c))
            {
                _ = current.Append(c);
            }
        }

        if (current.Length > 0 || open)
        {
            yield return (current.ToString(), open, false);
        }
    }
}
