using System.Globalization;
using RCDS.Core.Rcds003;
using RCDS.Laboratory.Shared;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses RCDS-003 laboratory input strictly: carrier sizes, function value tables, lists of ordered pairs and natural
/// numbers. Malformed, over-limit and mistyped entries are rejected with an actionable message; nothing is rounded,
/// truncated, padded, reordered or replaced.
/// </summary>
/// <remarks>
/// <para>A finite set of size <c>n</c> is the carrier <c>{0, ..., n - 1}</c>. A function is written as its values,
/// comma-separated, in the order of its inputs 0, 1, 2, …; a blank field is the empty function, accepted only when the
/// source is empty.</para>
/// <para>A list of ordered pairs is written as <c>(i, j)</c> entries separated by commas, semicolons or spaces, for
/// example <c>(0, 1), (1, 1)</c>; a blank field is the empty list.</para>
/// </remarks>
public static class Rcds003InputParser
{
    /// <summary>Parses a carrier size, an integer from 0 to <see cref="Rcds003Limits.MaxCarrierSize"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="size">The parsed size, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the size is accepted.</returns>
    public static bool TryParseSize(string text, string label, out int size, out string? error)
    {
        size = 0;
        if (!TryParseBoundedNatural(text, label, Rcds003Limits.MaxCarrierSize, out long value, out error))
        {
            return false;
        }

        size = (int)value;
        return true;
    }

    /// <summary>Parses a natural number from 0 to <paramref name="max"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="max">The largest accepted value.</param>
    /// <param name="value">The parsed number, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the number is accepted.</returns>
    public static bool TryParseBoundedNatural(string text, string label, long max, out long value, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        value = 0;
        error = null;
        if (!LaboratoryFieldParser.TryReadIntegerToken(text, out string token, out int digitCount, out string? reason))
        {
            error = $"{label}: {reason}";
            return false;
        }

        if (digitCount > 18
            || !long.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long parsed)
            || parsed < 0
            || parsed > max)
        {
            error = $"{label} must be a whole number from 0 to {max.ToString("N0", CultureInfo.InvariantCulture)}; {token} was entered.";
            return false;
        }

        value = parsed;
        return true;
    }

    /// <summary>
    /// Parses the value table of a function from a set of size <paramref name="sourceSize"/> to a set of size
    /// <paramref name="targetSize"/>: exactly <paramref name="sourceSize"/> comma-separated values, each from 0 to
    /// <c>targetSize - 1</c>.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <param name="function">The parsed function, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the table defines a function between the stated sets.</returns>
    public static bool TryParseFunction(
        string text,
        string label,
        int sourceSize,
        int targetSize,
        out FiniteFunction? function,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        function = null;
        error = null;
        string body = text.Trim();
        string[] entries = body.Length == 0 ? [] : body.Split(',');
        if (entries.Length != sourceSize)
        {
            error = sourceSize == 0
                ? $"{label}: the source is empty, so the function has no values. Leave the field blank."
                : $"{label} needs exactly {sourceSize} comma-separated value(s), one for each input 0 to {sourceSize - 1}; {entries.Length} were entered.";
            return false;
        }

        int[] values = new int[sourceSize];
        for (int input = 0; input < entries.Length; input++)
        {
            if (!TryParseElement(entries[input], targetSize, out values[input], out string? reason))
            {
                error = $"{label}, value at input {input}: {reason}";
                return false;
            }
        }

        function = new FiniteFunction(sourceSize, targetSize, values);
        return true;
    }

    /// <summary>
    /// Parses exactly <paramref name="count"/> ordered pairs <c>(i, j)</c> of elements of a set of size
    /// <paramref name="size"/>, and returns them as a function from a set of size <paramref name="count"/> to
    /// <c>P(X)</c>, of size <c>size²</c>.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="count">The required number of pairs.</param>
    /// <param name="size">The size of the set the pair components belong to.</param>
    /// <param name="function">The parsed function into <c>P(X)</c>, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the pairs are accepted.</returns>
    public static bool TryParsePairFunction(
        string text,
        string label,
        int count,
        int size,
        out FiniteFunction? function,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        function = null;
        error = null;
        if (!TrySplitPairs(text, label, out List<string> pairs, out error))
        {
            return false;
        }

        if (pairs.Count != count)
        {
            error = count == 0
                ? $"{label}: the source is empty, so no pairs are needed. Leave the field blank."
                : $"{label} needs exactly {count} pair(s) (i, j), one for each input 0 to {count - 1}; {pairs.Count} were entered.";
            return false;
        }

        int[] values = new int[count];
        for (int input = 0; input < count; input++)
        {
            string[] components = pairs[input].Split(',');
            if (components.Length != 2)
            {
                error = $"{label}, pair at input {input}: write it as (i, j) with exactly two components.";
                return false;
            }

            if (!TryParseElement(components[0], size, out int first, out string? reason)
                || !TryParseElement(components[1], size, out int second, out reason))
            {
                error = $"{label}, pair at input {input}: {reason}";
                return false;
            }

            values[input] = ProductFunctor.IndexOf(size, new OrderedPair(first, second));
        }

        function = new FiniteFunction(count, ProductFunctor.ObjectSize(size), values);
        return true;
    }

    private static bool TrySplitPairs(string text, string label, out List<string> pairs, out string? error)
    {
        pairs = [];
        error = null;
        int position = 0;
        while (position < text.Length && char.IsWhiteSpace(text[position]))
        {
            position++;
        }

        while (position < text.Length)
        {
            if (text[position] != '(')
            {
                error = $"{label}: expected \"(\" at character {position + 1}. Write pairs as (i, j), for example (0, 1), (1, 1).";
                return false;
            }

            int close = text.IndexOf(')', position + 1);
            int nestedOpen = text.IndexOf('(', position + 1);
            if (close < 0 || (nestedOpen >= 0 && nestedOpen < close))
            {
                error = $"{label}: the pair starting at character {position + 1} is not closed with \")\".";
                return false;
            }

            pairs.Add(text[(position + 1)..close]);
            position = close + 1;

            // Between pairs, require whitespace or a single comma or semicolon.
            int separatorStart = position;
            while (position < text.Length && char.IsWhiteSpace(text[position]))
            {
                position++;
            }

            if (position == text.Length)
            {
                return true;
            }

            if (text[position] is ',' or ';')
            {
                position++;
                while (position < text.Length && char.IsWhiteSpace(text[position]))
                {
                    position++;
                }

                if (position == text.Length)
                {
                    error = $"{label}: expected \"(\" after the separator.";
                    return false;
                }
            }
            else if (position == separatorStart)
            {
                error = $"{label}: expected a separator between pairs at character {position + 1}.";
                return false;
            }
        }

        return true;
    }

    private static bool TryParseElement(string text, int size, out int element, out string? reason)
    {
        element = 0;
        if (!LaboratoryFieldParser.TryReadIntegerToken(text, out string token, out int digitCount, out reason))
        {
            return false;
        }

        if (digitCount > 9
            || !int.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out element)
            || element < 0
            || element >= size)
        {
            element = 0;
            reason = size == 0
                ? $"{token} cannot be a value: the target is the empty set, which has no elements."
                : $"{token} is not an element of the set {{0, …, {size - 1}}}.";
            return false;
        }

        return true;
    }
}
