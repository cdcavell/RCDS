using System.Globalization;
using Microsoft.Extensions.Primitives;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses laboratory form input strictly. Malformed, over-limit and unsupported entries are rejected with an
/// actionable message; nothing is rounded, truncated, padded or replaced.
/// </summary>
public static class LaboratoryInputParser
{
    /// <summary>
    /// Reads a single query value. Returns <see langword="false"/> with an error when the key is repeated or the
    /// value is longer than <see cref="LaboratoryLimits.MaxFieldCharacters"/>.
    /// </summary>
    /// <param name="values">The raw query values for the key.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="value">The single value, or <see langword="null"/> when the key is absent.</param>
    /// <param name="error">The error message, when the value is rejected.</param>
    /// <returns><see langword="true"/> when the key is absent or holds one acceptable value.</returns>
    public static bool TryReadSingle(StringValues values, string label, out string? value, out string? error) =>
        TryReadSingle(values, label, LaboratoryLimits.MaxFieldCharacters, out value, out error);

    /// <summary>
    /// Reads a single query value with an explicit character bound. Returns <see langword="false"/> with an error
    /// when the key is repeated or the value is longer than <paramref name="maxCharacters"/>.
    /// </summary>
    /// <param name="values">The raw query values for the key.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="maxCharacters">The largest accepted number of characters.</param>
    /// <param name="value">The single value, or <see langword="null"/> when the key is absent.</param>
    /// <param name="error">The error message, when the value is rejected.</param>
    /// <returns><see langword="true"/> when the key is absent or holds one acceptable value.</returns>
    public static bool TryReadSingle(StringValues values, string label, int maxCharacters, out string? value, out string? error)
    {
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
    /// Parses a vector written as comma-separated integers, optionally enclosed in one pair of parentheses. A blank
    /// value is the empty vector (length 0). The length must be even and at most
    /// <see cref="LaboratoryLimits.MaxVectorLength"/>, and every component must lie within
    /// <see cref="LaboratoryLimits.MaxComponentMagnitude"/> in absolute value.
    /// </summary>
    /// <param name="text">The raw field value, already bounded by <see cref="TryReadSingle(StringValues, string, out string?, out string?)"/>.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="vector">The parsed vector, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the vector is accepted.</returns>
    public static bool TryParseVector(string text, string label, out long[] vector, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        vector = [];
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
            error = $"{label} has unbalanced or nested parentheses. Write the vector as comma-separated integers, for example 3, 4, 0, 12.";
            return false;
        }

        string[] entries = body.Split(',');
        if (entries.Length > LaboratoryLimits.MaxVectorLength)
        {
            error = $"{label} has {entries.Length} entries; at most {LaboratoryLimits.MaxVectorLength} are supported.";
            return false;
        }

        if (entries.Length % 2 != 0)
        {
            error = $"{label} has odd length {entries.Length}. This equal-factor interface needs an even length "
                + $"(0, 2, 4, 6 or 8) so that E(x) and O(x) have the same length. D8 also defines an odd-length "
                + "truncation, with the even factor one entry longer, but this laboratory does not offer it.";
            return false;
        }

        var parsed = new long[entries.Length];
        for (int index = 0; index < entries.Length; index++)
        {
            if (!TryParseInteger(entries[index], LaboratoryLimits.MaxComponentMagnitude, out long component, out string? reason))
            {
                error = $"{label}, entry {index + 1} (index {index}): {reason}";
                return false;
            }

            parsed[index] = component;
        }

        vector = parsed;
        return true;
    }

    /// <summary>
    /// Parses a scalar coefficient within <see cref="LaboratoryLimits.MaxScalarMagnitude"/> in absolute value.
    /// </summary>
    /// <param name="text">The raw field value, already bounded by <see cref="TryReadSingle(StringValues, string, out string?, out string?)"/>.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="scalar">The parsed scalar, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the scalar is accepted.</returns>
    public static bool TryParseScalar(string text, string label, out long scalar, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        error = null;
        if (!TryParseInteger(text, LaboratoryLimits.MaxScalarMagnitude, out scalar, out string? reason))
        {
            error = $"{label}: {reason}";
            return false;
        }

        return true;
    }

    /// <summary>Parses a prefix length <c>n</c> with <c>0 &lt;= n &lt;= length</c>.</summary>
    /// <param name="text">The raw field value, already bounded by <see cref="TryReadSingle(StringValues, string, out string?, out string?)"/>.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="length">The common length of the compared vectors.</param>
    /// <param name="prefixLength">The parsed prefix length, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the prefix length is accepted.</returns>
    public static bool TryParsePrefixLength(string text, string label, int length, out int prefixLength, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        prefixLength = 0;
        error = null;
        if (!TryParseInteger(text, LaboratoryLimits.MaxVectorLength, out long value, out string? reason))
        {
            error = $"{label}: {reason}";
            return false;
        }

        if (value < 0 || value > length)
        {
            error = $"{label} must be between 0 and the vector length {length}; {value} was entered.";
            return false;
        }

        prefixLength = (int)value;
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
    /// <param name="text">The raw text, already bounded by the form reader.</param>
    /// <param name="token">The trimmed token.</param>
    /// <param name="digitCount">The number of digits, excluding any leading sign.</param>
    /// <param name="reason">The syntax error on rejection.</param>
    /// <returns>Whether the token contains digits and at most one leading sign.</returns>
    internal static bool TryReadIntegerToken(string text, out string token, out int digitCount, out string? reason)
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
