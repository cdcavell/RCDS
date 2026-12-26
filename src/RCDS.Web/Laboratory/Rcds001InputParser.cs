using RCDS.Core.Rcds001;
using RCDS.Laboratory.Shared;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses RCDS-001 laboratory input strictly: integer prefixes, alphabet sizes, census depths, letters and finite
/// functions on words. Malformed, over-limit and mistyped entries are rejected with an actionable message; nothing is
/// rounded, truncated, padded, reordered or replaced.
/// </summary>
/// <remarks>
/// <para>An integer prefix is written as comma-separated integers, optionally in one pair of parentheses, for example
/// <c>3, -1, 4</c>; a blank value is the empty prefix.</para>
/// <para>A word over <c>R = {0, …, a − 1}</c> is written as its letters without separators, first letter first, for
/// example <c>01</c>. A function <c>R^N → R^N</c> is written as its values, comma-separated, at the inputs listed in
/// lexicographic order, for example <c>00, 00, 01, 01</c> for <c>a = N = 2</c>.</para>
/// </remarks>
public static class Rcds001InputParser
{
    /// <summary>
    /// Parses an integer prefix of length at most <see cref="Rcds001Limits.MaxInputLength"/>, with every letter within
    /// <see cref="Rcds001Limits.MaxLetterMagnitude"/> in absolute value.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="prefix">The parsed prefix, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the prefix is accepted.</returns>
    public static bool TryParsePrefix(string text, string label, out long[] prefix, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        prefix = [];
        error = null;
        string body = text.Trim();
        if (body.StartsWith('(') && body.EndsWith(')') && body.Length >= 2)
        {
            body = body[1..^1].Trim();
        }

        if (body.Length == 0)
        {
            return true;
        }

        if (body.Contains('(') || body.Contains(')'))
        {
            error = $"{label} has unbalanced or nested parentheses. Write the prefix as comma-separated integers, for example 3, -1, 4.";
            return false;
        }

        string[] entries = body.Split(',');
        if (entries.Length > Rcds001Limits.MaxInputLength)
        {
            error = $"{label} has {entries.Length} entries; at most {Rcds001Limits.MaxInputLength} are supported.";
            return false;
        }

        var parsed = new long[entries.Length];
        for (int index = 0; index < entries.Length; index++)
        {
            if (!LaboratoryFieldParser.TryParseInteger(entries[index], Rcds001Limits.MaxLetterMagnitude, out long letter, out string? reason))
            {
                error = $"{label}, entry {index + 1} (position {index}): {reason}";
                return false;
            }

            parsed[index] = letter;
        }

        prefix = parsed;
        return true;
    }

    /// <summary>Parses an alphabet size, a whole number from 1 to <see cref="Rcds001Limits.MaxAlphabetSize"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="alphabetSize">The parsed size, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the size is accepted.</returns>
    public static bool TryParseAlphabetSize(string text, string label, out int alphabetSize, out string? error)
    {
        alphabetSize = 0;
        if (!Rcds003InputParser.TryParseBoundedNatural(text, label, Rcds001Limits.MaxAlphabetSize, out long value, out error))
        {
            return false;
        }

        if (value == 0)
        {
            error = $"{label} must be at least 1: the record assumes an inhabited alphabet R. The empty alphabet is discussed in the record (Q2, boundary outside the instance) but is not offered here.";
            return false;
        }

        alphabetSize = (int)value;
        return true;
    }

    /// <summary>Parses a census depth, a whole number from 0 to <see cref="Rcds001Limits.MaxDepthFor(int)"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="depth">The parsed depth, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the depth is accepted.</returns>
    public static bool TryParseDepth(string text, string label, int alphabetSize, out int depth, out string? error)
    {
        depth = 0;
        int max = Rcds001Limits.MaxDepthFor(alphabetSize);
        if (!Rcds003InputParser.TryParseBoundedNatural(text, label, max, out long value, out error))
        {
            error += $" For an alphabet of size {alphabetSize} the census depth is at most {max}, so that every census stays within its bound.";
            return false;
        }

        depth = (int)value;
        return true;
    }

    /// <summary>Parses a letter of the alphabet <c>{0, …, a − 1}</c>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="letter">The parsed letter, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the letter is accepted.</returns>
    public static bool TryParseLetter(string text, string label, int alphabetSize, out int letter, out string? error)
    {
        letter = 0;
        if (!Rcds003InputParser.TryParseBoundedNatural(text, label, alphabetSize - 1, out long value, out error))
        {
            return false;
        }

        letter = (int)value;
        return true;
    }

    /// <summary>
    /// Parses a function <c>R^N → R^N</c> on words over <c>{0, …, a − 1}</c>: exactly <c>a^N</c> comma-separated words of
    /// length <c>N</c>, the values at the inputs in lexicographic order. The result holds the base-<c>a</c> code of each value,
    /// first letter most significant, as <c>RCDS.Core.Rcds001</c> expects. Depth 0 has only one function and is not accepted.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="alphabetSize">The accepted alphabet size.</param>
    /// <param name="depth">The accepted depth.</param>
    /// <param name="function">The parsed value codes, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the function is accepted.</returns>
    public static bool TryParseWordFunction(string text, string label, int alphabetSize, int depth, out int[] function, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        function = [];
        error = null;
        if (depth == 0)
        {
            error = $"{label}: at depth N = 0 there is only one function, on the one-element set R⁰ = 1. Leave the field blank.";
            return false;
        }

        int count = TruncatedPrefixChecks.WordCount(alphabetSize, depth);
        string[] entries = text.Split(',');
        if (entries.Length != count)
        {
            error = $"{label} has {entries.Length} value(s) but R^{depth} has {count} word(s) for a = {alphabetSize}. "
                + $"Enter one word of length {depth} for each input, in the order {string.Join(", ", Enumerable.Range(0, Math.Min(count, 4)).Select(code => Word(alphabetSize, depth, code)))}{(count > 4 ? ", …" : string.Empty)}.";
            return false;
        }

        var parsed = new int[count];
        for (int index = 0; index < count; index++)
        {
            string word = entries[index].Trim();
            if (word.Length != depth)
            {
                error = $"{label}, value {index + 1} (input {Word(alphabetSize, depth, index)}): \"{word}\" has length {word.Length}; every value must be a word of length {depth}.";
                return false;
            }

            int code = 0;
            foreach (char letter in word)
            {
                int digit = letter - '0';
                if (digit < 0 || digit >= alphabetSize)
                {
                    error = $"{label}, value {index + 1} (input {Word(alphabetSize, depth, index)}): \"{word}\" contains '{letter}', which is not a letter of R = {{{string.Join(", ", Enumerable.Range(0, alphabetSize))}}}.";
                    return false;
                }

                code = (code * alphabetSize) + digit;
            }

            parsed[index] = code;
        }

        function = parsed;
        return true;
    }

    /// <summary>Writes the word with base-<c>a</c> code <paramref name="code"/> and length <paramref name="length"/>; the empty word is ⟨⟩.</summary>
    /// <param name="alphabetSize">The alphabet size.</param>
    /// <param name="length">The word length.</param>
    /// <param name="code">The base-<c>a</c> code, first letter most significant.</param>
    /// <returns>The word as letters without separators.</returns>
    public static string Word(int alphabetSize, int length, int code) =>
        length == 0 ? "⟨⟩" : string.Concat(GuardedFeedbackChecks.Decode(alphabetSize, length, code));
}
