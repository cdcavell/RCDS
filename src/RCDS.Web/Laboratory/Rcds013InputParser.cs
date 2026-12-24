using RCDS.Core.Rcds013;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Parses RCDS-013 laboratory input strictly. Elements are the letters <c>a</c> to <c>e</c>, as many as the carrier has, and a
/// pair is two letters: <c>ab</c> reads "a precedes b". Pairs are separated by spaces or commas.
/// </summary>
public static class Rcds013InputParser
{
    private static readonly char[] _separators = [' ', ',', '\n', '\r', '\t'];

    /// <summary>Parses a list of pairs of distinct elements. A blank list is accepted and has no pairs.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="size">The carrier size.</param>
    /// <param name="pairs">The pairs in entry order, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the list is accepted.</returns>
    public static bool TryParsePairs(string text, string label, int size, out ElementPair[]? pairs, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        pairs = null;
        error = null;
        List<ElementPair> parsed = [];
        foreach (string item in text.Split(_separators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (item.Length != 2 || !IsElement(item[0], size) || !IsElement(item[1], size) || item[0] == item[1])
            {
                error = $"{label}: \"{item}\" is not a pair of two different elements. Elements are {Elements(size)}; write a pair as two letters, for example ab.";
                return false;
            }

            parsed.Add(new ElementPair(item[0] - 'a', item[1] - 'a'));
        }

        pairs = [.. parsed];
        return true;
    }

    /// <summary>Parses pairs and returns the smallest strict order that contains them.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="size">The carrier size.</param>
    /// <param name="order">The entered pairs and the order they generate, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the pairs contain no directed cycle.</returns>
    public static bool TryParseOrder(string text, string label, int size, out Rcds013Order? order, out string? error)
    {
        order = null;
        if (!TryParsePairs(text, label, size, out ElementPair[]? pairs, out error))
        {
            return false;
        }

        if (StrictOrder.Generate(size, pairs!) is not { } generated)
        {
            error = $"{label}: the pairs contain a directed cycle, so no strict order contains them.";
            return false;
        }

        order = new Rcds013Order(generated, [.. generated.RelatedPairs().Except(pairs!)]);
        return true;
    }

    /// <summary>Parses one element.</summary>
    /// <param name="text">The raw field value, already bounded in length.</param>
    /// <param name="label">The field label used in error messages.</param>
    /// <param name="size">The carrier size.</param>
    /// <param name="element">The element index, when accepted.</param>
    /// <param name="error">The error message, when rejected.</param>
    /// <returns><see langword="true"/> when the element is accepted.</returns>
    public static bool TryParseElement(string text, string label, int size, out int element, out string? error)
    {
        ArgumentNullException.ThrowIfNull(text);

        string body = text.Trim();
        bool accepted = body.Length == 1 && IsElement(body[0], size);
        element = accepted ? body[0] - 'a' : 0;
        error = accepted ? null : $"{label} must be one element. Elements are {Elements(size)}.";
        return accepted;
    }

    private static bool IsElement(char letter, int size) => letter >= 'a' && letter < 'a' + size;

    private static string Elements(int size) => string.Join(", ", Enumerable.Range(0, size).Select(Rcds013Laboratory.Element));
}
