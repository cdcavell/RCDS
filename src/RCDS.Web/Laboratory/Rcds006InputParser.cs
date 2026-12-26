using System.Globalization;
using RCDS.Laboratory.Shared;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses RCDS-006 laboratory input strictly: domain dimensions, state vectors and finite families of integer
/// matrices. Malformed, over-limit and mismatched entries are rejected with an actionable message; nothing is
/// rounded, truncated, padded, reordered or replaced.
/// </summary>
/// <remarks>
/// <para>Family syntax. Observations are separated by <c>;</c> or by line breaks and keep their order: the first is
/// original index 0. The rows of one observation's matrix are separated by <c>|</c>, and the entries of a row by
/// commas. An observation may be written in square brackets, and a row in parentheses.</para>
/// <para>Special shapes. <c>[]</c> is a map to the zero space <c>R^0</c> (no rows). <c>()</c> is a row with no
/// entries, which only the zero-dimensional domain <c>n = 0</c> accepts. A blank family field is the empty family.
/// A blank observation between separators, including a blank line or a separator at either end of a non-blank
/// field, is rejected rather than skipped.</para>
/// </remarks>
public static class Rcds006InputParser
{
    /// <summary>Parses the domain dimension <c>n</c>, an integer from 0 to <see cref="Rcds006Limits.MaxDomainDimension"/>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="dimension">The parsed dimension, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the dimension is accepted.</returns>
    public static bool TryParseDimension(string text, string label, out int dimension, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        dimension = 0;
        error = null;
        if (!LaboratoryFieldParser.TryReadIntegerToken(text, out string token, out _, out string? reason))
        {
            error = $"{label}: {reason}";
            return false;
        }

        // Report the actual domain bound even when a syntactically valid integer overflows Int32.
        if (!int.TryParse(token, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int value)
            || value < 0
            || value > Rcds006Limits.MaxDomainDimension)
        {
            error = $"{label} must be between 0 and {Rcds006Limits.MaxDomainDimension}; {token} was entered.";
            return false;
        }

        dimension = value;
        return true;
    }

    /// <summary>
    /// Parses a state vector of exactly <paramref name="dimension"/> integer coordinates, written as comma-separated
    /// integers, optionally in one pair of parentheses. A blank value is the vector with no coordinates, accepted
    /// only when <paramref name="dimension"/> is 0.
    /// </summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="dimension">The required number of coordinates.</param>
    /// <param name="vector">The parsed vector, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the vector is accepted.</returns>
    public static bool TryParseState(string text, string label, int dimension, out long[] vector, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        vector = [];
        error = null;

        string body = StripEnclosing(text.Trim(), '(', ')');
        if (body.Contains('(') || body.Contains(')'))
        {
            error = $"{label} has unbalanced or nested parentheses. Write it as comma-separated integers, for example 3, 5.";
            return false;
        }

        string[] entries = body.Length == 0 ? [] : body.Split(',');
        if (entries.Length != dimension)
        {
            error = $"{label} has {Count(entries.Length, "coordinate")} but the domain dimension is n = {dimension}. "
                + $"Enter exactly {Count(dimension, "integer")}"
                + (dimension == 0 ? " (leave the field blank)." : ".");
            return false;
        }

        var parsed = new long[entries.Length];
        for (int index = 0; index < entries.Length; index++)
        {
            if (!LaboratoryFieldParser.TryParseInteger(entries[index], Rcds006Limits.MaxStateMagnitude, out long value, out string? reason))
            {
                error = $"{label}, coordinate {index + 1} (index {index}): {reason}";
                return false;
            }

            parsed[index] = value;
        }

        vector = parsed;
        return true;
    }

    /// <summary>Parses a finite family of integer matrices on <c>R^n</c>; see the class remarks for the syntax.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="dimension">The domain dimension <c>n</c>; every row must have exactly this many entries.</param>
    /// <param name="observations">The parsed matrices in original order, each a list of rows.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the family is accepted.</returns>
    public static bool TryParseFamily(
        string text,
        string label,
        int dimension,
        out IReadOnlyList<IReadOnlyList<int[]>> observations,
        out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        observations = [];
        error = null;

        // A wholly blank field is the empty family. Otherwise the field is split as entered, so that a blank
        // observation is rejected the same way whether it sits between ; separators or line breaks, including at
        // either end of the field.
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        string body = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');

        string[] tokens = body.Split([';', '\n']);
        if (tokens.Length > Rcds006Limits.MaxObservations)
        {
            error = $"{label} has {tokens.Length} observations; at most {Rcds006Limits.MaxObservations} are supported.";
            return false;
        }

        List<IReadOnlyList<int[]>> parsed = [];
        int totalRows = 0;
        for (int index = 0; index < tokens.Length; index++)
        {
            string where = $"{label}, observation T{Subscript(index)} (index {index})";
            string token = tokens[index].Trim();
            if (token.Length == 0)
            {
                error = $"{where} is blank. Remove the extra separator or blank line, or write [] for a map to the zero space R^0.";
                return false;
            }

            bool bracketed = token.StartsWith('[');
            if (bracketed != token.EndsWith(']') || (bracketed && token.Length < 2))
            {
                error = $"{where} has an unmatched square bracket. Write an observation as [row | row | ...] or without brackets.";
                return false;
            }

            string inner = bracketed ? token[1..^1].Trim() : token;
            if (inner.Contains('[') || inner.Contains(']'))
            {
                error = $"{where} has nested square brackets. Separate observations with ; or a new line.";
                return false;
            }

            if (inner.Length == 0)
            {
                parsed.Add([]);
                continue;
            }

            string[] rowTokens = inner.Split('|');
            if (rowTokens.Length > Rcds006Limits.MaxRowsPerObservation)
            {
                error = $"{where} has {rowTokens.Length} rows; at most {Rcds006Limits.MaxRowsPerObservation} are supported per observation.";
                return false;
            }

            totalRows += rowTokens.Length;
            if (totalRows > Rcds006Limits.MaxTotalRows)
            {
                error = $"{label} has more than {Rcds006Limits.MaxTotalRows} matrix rows in total; at most {Rcds006Limits.MaxTotalRows} are supported.";
                return false;
            }

            var rows = new int[rowTokens.Length][];
            for (int row = 0; row < rowTokens.Length; row++)
            {
                if (!TryParseRow(rowTokens[row], $"{where}, row {row + 1}", dimension, out rows[row], out error))
                {
                    return false;
                }
            }

            parsed.Add(rows);
        }

        observations = parsed;
        return true;
    }

    /// <summary>Formats an index as Unicode subscript digits, for labels such as T₀.</summary>
    /// <param name="index">A non-negative index.</param>
    /// <returns>The subscript digits.</returns>
    public static string Subscript(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);

        return string.Concat(index.ToString(CultureInfo.InvariantCulture).Select(digit => (char)('₀' + (digit - '0'))));
    }

    private static bool TryParseRow(string text, string where, int dimension, out int[] row, out string? error)
    {
        row = [];
        error = null;

        string token = text.Trim();
        if (token.Length == 0)
        {
            error = $"{where} is blank. Remove the extra |, or write () for a row with no entries (only when n = 0).";
            return false;
        }

        bool enclosed = token.StartsWith('(') && token.EndsWith(')') && token.Length >= 2;
        string body = enclosed ? token[1..^1].Trim() : token;
        if (body.Contains('(') || body.Contains(')'))
        {
            error = $"{where} has unbalanced or nested parentheses.";
            return false;
        }

        string[] entries = body.Length == 0 ? [] : body.Split(',');
        if (entries.Length != dimension)
        {
            error = $"{where} has {Count(entries.Length, "entry", "entries")} but the domain dimension is n = {dimension}. "
                + $"Every row needs exactly {Count(dimension, "entry", "entries")}"
                + (dimension == 0 ? "; write the row as ()." : ".");
            return false;
        }

        var parsed = new int[entries.Length];
        for (int column = 0; column < entries.Length; column++)
        {
            if (!LaboratoryFieldParser.TryParseInteger(entries[column], Rcds006Limits.MaxCoefficientMagnitude, out long value, out string? reason))
            {
                error = $"{where}, entry {column + 1}: {reason}";
                return false;
            }

            parsed[column] = (int)value;
        }

        row = parsed;
        return true;
    }

    private static string StripEnclosing(string text, char open, char close) =>
        text.Length >= 2 && text[0] == open && text[^1] == close ? text[1..^1].Trim() : text;

    private static string Count(int count, string singular, string? plural = null) =>
        count.ToString(CultureInfo.InvariantCulture) + " " + (count == 1 ? singular : (plural ?? (singular + "s")));
}
