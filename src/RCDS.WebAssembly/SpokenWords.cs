using System.Text.RegularExpressions;

namespace RCDS.WebAssembly;

/// <summary>A piece of displayed text.</summary>
/// <param name="Text">The text as displayed and copied.</param>
/// <param name="Words">The words a screen reader gets instead, or <see langword="null"/> when the text speaks for itself.</param>
public sealed record SpokenPart(string Text, string? Words = null);

/// <summary>
/// Finds the signed values, halves and the index range in displayed text and gives them in words, because a screen reader may
/// drop a minus sign (issue #370). It never changes the displayed text.
/// </summary>
public static partial class SpokenWords
{
    /// <summary>The index range of <see cref="Laboratory.Shared.Rcds007Limits"/> in words.</summary>
    public const string IndexRange = "minus sixteen to plus sixteen";

    /// <summary>The visible help text of the three index fields.</summary>
    public const string IndexHint = $"An integer from {IndexRange}. Each step is pi/2 in the dimensionless angle omega tau.";

    /// <summary>Splits text into parts. The displayed parts together are the original text.</summary>
    /// <param name="text">The displayed text.</param>
    /// <returns>The parts in order.</returns>
    public static IReadOnlyList<SpokenPart> Split(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        List<SpokenPart> parts = [];
        int position = 0;
        foreach (Match match in SignedPattern().Matches(text))
        {
            if (match.Index > position)
            {
                parts.Add(new(text[position..match.Index]));
            }

            parts.Add(new(match.Value, WordsFor(match.Value)));
            position = match.Index + match.Length;
        }

        if (position < text.Length)
        {
            parts.Add(new(text[position..]));
        }

        return parts;
    }

    private static string WordsFor(string value) => value switch
    {
        "-16 to 16" => IndexRange,
        "-16 to 16." => IndexRange + ".",
        "1/2" => "one half",
        "-1/2" => "minus one half",
        _ => string.Concat("minus ", value.AsSpan(1)),
    };

    // The full stop after the range belongs to it: browsers put a space after the words, and a full stop on its own may be read out.
    // The range, a half, or a hyphen that starts a number or symbol. A hyphen inside a word is not a sign.
    [GeneratedRegex(@"(?<![\w-])(?:-16 to 16\b\.?|1/2\b|-\w+(?:[./]\w+)*)")]
    private static partial Regex SignedPattern();
}
