using System.Globalization;

namespace RCDS.Laboratory.Shared;

/// <summary>
/// Checks one submitted laboratory field strictly: how often it was supplied, its length and its integer syntax.
/// Rejected values get an actionable message; nothing is rounded, truncated, joined or replaced.
/// </summary>
public static class LaboratoryFieldParser
{
    /// <summary>
    /// Reads a single submitted value. Returns <see langword="false"/> with an error when the field is repeated or the
    /// value is longer than <see cref="LaboratoryFieldLimits.MaxCharacters"/>.
    /// </summary>
    /// <param name="values">The raw submitted values for the field, without joining repeats.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="value">The single value, or <see langword="null"/> when the field is absent.</param>
    /// <param name="error">The error message, when the value is rejected.</param>
    /// <returns><see langword="true"/> when the field is absent or holds one acceptable value.</returns>
    public static bool TryReadSingle(IReadOnlyList<string?> values, string label, out string? value, out string? error) =>
        TryReadSingle(values, label, LaboratoryFieldLimits.MaxCharacters, out value, out error);

    /// <summary>
    /// Reads a single submitted value with an explicit character bound. Returns <see langword="false"/> with an error
    /// when the field is repeated or the value is longer than <paramref name="maxCharacters"/>.
    /// </summary>
    /// <param name="values">The raw submitted values for the field, without joining repeats.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    /// <param name="value">The single value, or <see langword="null"/> when the field is absent.</param>
    /// <param name="error">The error message, when the value is rejected.</param>
    /// <returns><see langword="true"/> when the field is absent or holds one acceptable value.</returns>
    public static bool TryReadSingle(IReadOnlyList<string?> values, string label, int maxCharacters, out string? value, out string? error)
    {
        ArgumentNullException.ThrowIfNull(values);

        value = null;
        error = null;

        if (values.Count == 0)
        {
            return true;
        }

        if (values.Count > 1)
        {
            error = $"{label} was supplied more than once. Supply it once.";
            return false;
        }

        string raw = values[0] ?? string.Empty;
        if (raw.Length > maxCharacters)
        {
            error = $"{label} is longer than {maxCharacters} characters. Shorten it.";
            return false;
        }

        value = raw;
        return true;
    }

    /// <summary>
    /// Parses one integer within <paramref name="maxMagnitude"/> in absolute value. On rejection,
    /// <paramref name="reason"/> describes the problem without a field label.
    /// </summary>
    /// <param name="text">The raw text.</param>
    /// <param name="maxMagnitude">The largest accepted absolute value.</param>
    /// <param name="value">The parsed integer, when accepted.</param>
    /// <param name="reason">The reason for rejection.</param>
    /// <returns><see langword="true"/> when the integer is accepted.</returns>
    public static bool TryParseInteger(string text, int maxMagnitude, out long value, out string? reason)
    {
        value = 0;
        if (!TryReadIntegerToken(text, out string token, out int digitCount, out reason))
        {
            return false;
        }

        if (digitCount > 9
            || !long.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value)
            || Math.Abs(value) > maxMagnitude)
        {
            value = 0;
            reason = $"{token} is outside the supported range -{maxMagnitude} to {maxMagnitude}.";
            return false;
        }

        return true;
    }

    /// <summary>Validates the shared integer syntax without imposing a numeric range.</summary>
    /// <param name="text">The raw text, already bounded in length.</param>
    /// <param name="token">The trimmed token.</param>
    /// <param name="digitCount">The number of digits, excluding any leading sign.</param>
    /// <param name="reason">The syntax error on rejection.</param>
    /// <returns>Whether the token contains digits and at most one leading sign.</returns>
    public static bool TryReadIntegerToken(string text, out string token, out int digitCount, out string? reason)
    {
        ArgumentNullException.ThrowIfNull(text);

        digitCount = 0;
        reason = null;
        token = text.Trim();
        if (token.Length == 0)
        {
            reason = "the entry is empty. Enter an integer.";
            return false;
        }

        // Only ASCII digits and an optional leading sign are accepted.
        int digitsStart = token[0] is '+' or '-' ? 1 : 0;
        digitCount = token.Length - digitsStart;
        bool allDigits = digitCount > 0;
        for (int index = digitsStart; index < token.Length && allDigits; index++)
        {
            allDigits = char.IsAsciiDigit(token[index]);
        }

        if (!allDigits)
        {
            reason = $"\"{token}\" is not an integer. Use digits with an optional leading sign; decimals, exponents and other symbols are not accepted.";
            return false;
        }

        return true;
    }
}
