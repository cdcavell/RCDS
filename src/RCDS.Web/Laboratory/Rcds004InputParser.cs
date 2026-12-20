using System.Globalization;
using System.Numerics;
using RCDS.Core.Rcds004;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses RCDS-004 laboratory input strictly: finite sets of events of <c>𝕃²</c> with exact rational coordinates, and a claimed
/// abstract order as rows of <c>0</c> and <c>1</c>. Malformed, over-limit and repeated entries are rejected with an actionable
/// message; nothing is rounded, truncated, padded, reordered or replaced.
/// </summary>
/// <remarks>
/// <para>An event set is written <c>t, x</c> per event, events separated by <c>;</c> or a new line, for example
/// <c>0,0; 1,-1/2; 1,1/2; 2,0</c>. A coordinate is an integer <c>p</c> or a fraction <c>p/q</c> with an optional sign on
/// <c>p</c>. The events are indexed from 0 in the order entered.</para>
/// <para>A claimed order is written as one row per event, rows separated by spaces, commas or <c>;</c>: row <c>i</c>, column
/// <c>j</c> is <c>1</c> when the order claims <c>i ≤ j</c>, for example <c>1111 0101 0011 0001</c>.</para>
/// </remarks>
public static class Rcds004InputParser
{
    private static readonly char[] _eventSeparators = [';', '\n'];
    private static readonly char[] _rowSeparators = [' ', ',', ';', '\n', '\t'];

    /// <summary>Parses a finite set of distinct events.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="events">The parsed events in entry order, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the set is accepted.</returns>
    public static bool TryParseEvents(string text, string label, out MinkowskiEvent[]? events, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        events = null;
        error = null;
        string body = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Trim();
        if (body.Length == 0)
        {
            error = $"{label} must contain at least one event, written t, x, for example 0, 0; 1, 1/2.";
            return false;
        }

        string[] items = body.Split(_eventSeparators);
        if (items.Length > Rcds004Limits.MaxEvents)
        {
            error = $"{label} has {items.Length} events; at most {Rcds004Limits.MaxEvents} are accepted.";
            return false;
        }

        var parsed = new MinkowskiEvent[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            string item = items[i].Trim();
            string[] parts = item.Split(',');
            if (item.Length == 0 || parts.Length != 2)
            {
                error = $"{label}: event {i} must be two coordinates t, x separated by a comma; \"{item}\" was entered. "
                    + "Separate events with ; or a new line, with no blank entries.";
                return false;
            }

            if (!TryParseCoordinate(parts[0], $"{label}: event {i}, t", out ExactRational t, out error)
                || !TryParseCoordinate(parts[1], $"{label}: event {i}, x", out ExactRational x, out error))
            {
                return false;
            }

            parsed[i] = new MinkowskiEvent(t, x);
            for (int j = 0; j < i; j++)
            {
                if (parsed[j] == parsed[i])
                {
                    error = $"{label}: events {j} and {i} are both {parsed[i]}. F is a set, so each event may appear only once.";
                    return false;
                }
            }
        }

        events = parsed;
        return true;
    }

    /// <summary>Parses one exact rational coordinate <c>p</c> or <c>p/q</c>.</summary>
    /// <param name="text">The raw coordinate.</param>
    /// <param name="label">The label used in error messages.</param>
    /// <param name="value">The parsed value, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the coordinate is accepted.</returns>
    public static bool TryParseCoordinate(string text, string label, out ExactRational value, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        value = ExactRational.Zero;
        error = null;
        string body = text.Trim();
        string usage = string.Create(
            CultureInfo.InvariantCulture,
            $"{label} must be an integer p or a fraction p/q with |p| ≤ {Rcds004Limits.MaxNumerator:N0} and 1 ≤ q ≤ {Rcds004Limits.MaxDenominator:N0}, for example -1/2");
        string[] parts = body.Split('/');
        if (parts.Length > 2
            || !TryParseBoundedInteger(parts[0], allowSign: true, Rcds004Limits.MaxNumerator, out long numerator)
            || (parts.Length == 2 && !TryParseBoundedInteger(parts[1], allowSign: false, Rcds004Limits.MaxDenominator, out _)))
        {
            error = $"{usage}; \"{body}\" was entered.";
            return false;
        }

        long denominator = 1;
        if (parts.Length == 2)
        {
            _ = TryParseBoundedInteger(parts[1], allowSign: false, Rcds004Limits.MaxDenominator, out denominator);
            if (denominator == 0)
            {
                error = $"{usage}; the denominator in \"{body}\" is 0.";
                return false;
            }
        }

        value = new ExactRational(new BigInteger(numerator), new BigInteger(denominator));
        return true;
    }

    /// <summary>Parses a claimed abstract order on <paramref name="size"/> elements as rows of <c>0</c> and <c>1</c>.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="size">The number of events, which is the required number of rows and of columns.</param>
    /// <param name="relation">The parsed relation, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the rows are accepted.</returns>
    public static bool TryParseRelation(string text, string label, int size, out FiniteRelation? relation, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        relation = null;
        error = null;
        string[] rows = text.Split(_rowSeparators, StringSplitOptions.RemoveEmptyEntries);
        string usage = $"{label} must be {size} rows of {size} digits 0 or 1, one row per event, separated by spaces, for example "
            + (size == 2 ? "11 01" : "111 011 001");
        if (rows.Length != size)
        {
            error = $"{usage}; {rows.Length} rows were entered.";
            return false;
        }

        for (int i = 0; i < rows.Length; i++)
        {
            if (rows[i].Length != size || rows[i].Any(c => c is not ('0' or '1')))
            {
                error = $"{usage}; row {i} is \"{rows[i]}\".";
                return false;
            }
        }

        relation = FiniteRelation.FromRows(rows);
        return true;
    }

    private static bool TryParseBoundedInteger(string text, bool allowSign, int max, out long value)
    {
        value = 0;
        string body = text.Trim();
        int start = allowSign && body.Length > 0 && (body[0] == '-' || body[0] == '+') ? 1 : 0;
        string digits = body[start..];
        if (digits.Length == 0 || digits.Length > 5 || !digits.All(char.IsAsciiDigit))
        {
            return false;
        }

        long magnitude = long.Parse(digits, NumberStyles.None, CultureInfo.InvariantCulture);
        if (magnitude > max)
        {
            return false;
        }

        value = start == 1 && body[0] == '-' ? -magnitude : magnitude;
        return true;
    }
}
