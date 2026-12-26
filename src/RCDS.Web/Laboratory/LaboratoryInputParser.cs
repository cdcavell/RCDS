using RCDS.Laboratory.Shared;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses the vector, scalar and prefix-length input of the laboratory pages strictly. Malformed, over-limit and
/// unsupported entries are rejected with an actionable message; nothing is rounded, truncated, padded or replaced.
/// Single-value and integer checks come from <see cref="LaboratoryFieldParser"/>.
/// </summary>
public static class LaboratoryInputParser
{
    /// <summary>
    /// Parses a vector written as comma-separated integers, optionally enclosed in one pair of parentheses. A blank
    /// value is the empty vector (length 0). The length must be even and at most
    /// <see cref="LaboratoryLimits.MaxVectorLength"/>, and every component must lie within
    /// <see cref="LaboratoryLimits.MaxComponentMagnitude"/> in absolute value.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length by the form reader.</param>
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
            if (!LaboratoryFieldParser.TryParseInteger(entries[index], LaboratoryLimits.MaxComponentMagnitude, out long component, out string? reason))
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
    /// <param name="text">The raw field value, already bounded in length by the form reader.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="scalar">The parsed scalar, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the scalar is accepted.</returns>
    public static bool TryParseScalar(string text, string label, out long scalar, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        error = null;
        if (!LaboratoryFieldParser.TryParseInteger(text, LaboratoryLimits.MaxScalarMagnitude, out scalar, out string? reason))
        {
            error = $"{label}: {reason}";
            return false;
        }

        return true;
    }

    /// <summary>Parses a prefix length <c>n</c> with <c>0 &lt;= n &lt;= length</c>.</summary>
    /// <param name="text">The raw field value, already bounded in length by the form reader.</param>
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
        if (!LaboratoryFieldParser.TryParseInteger(text, LaboratoryLimits.MaxVectorLength, out long value, out string? reason))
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
}
