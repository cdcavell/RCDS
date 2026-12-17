namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-001 feedback and chain explorers (issue #121). Every bound is checked while parsing, before
/// any calculation or enumeration runs.
/// </summary>
/// <remarks>
/// <para>The feedback page computes exact prefixes of integer streams with C# <see cref="long"/> arithmetic. With at
/// most <see cref="MaxInputLength"/> letters of magnitude at most <see cref="MaxLetterMagnitude"/>, every value stays
/// far inside the range of <see cref="long"/>, so no result is reduced or rounded.</para>
/// <para>The censuses enumerate every candidate on the truncated chain <c>1 ← R ← … ← R^N</c> over
/// <c>R = {0, …, a − 1}</c>. The depth bound depends on the alphabet so that every census stays within the
/// <c>RCDS.Core.Rcds001</c> bound of 10⁶ candidates, which the core enforces again: the largest accepted censuses
/// enumerate 1,024 chain-map candidates (<c>a = N = 2</c>) and 16,384 section candidates.</para>
/// </remarks>
public static class Rcds001Limits
{
    /// <summary>The largest accepted length of an input or candidate prefix.</summary>
    public const int MaxInputLength = 12;

    /// <summary>The largest accepted absolute value of an input letter, a candidate letter and the initial letter <c>r</c>.</summary>
    public const int MaxLetterMagnitude = 1_000;

    /// <summary>The largest accepted alphabet size <c>a</c> of a census. Accepted sizes are 1 through this value.</summary>
    public const int MaxAlphabetSize = 4;

    /// <summary>Gets the largest accepted census depth <c>N</c> for an alphabet of size <paramref name="alphabetSize"/>.</summary>
    /// <param name="alphabetSize">The alphabet size, from 1 to <see cref="MaxAlphabetSize"/>.</param>
    /// <returns>4 for <c>a = 1</c>, 2 for <c>a = 2</c> and 1 for <c>a = 3</c> or <c>4</c>.</returns>
    public static int MaxDepthFor(int alphabetSize) => alphabetSize switch
    {
        1 => 4,
        2 => 2,
        3 or 4 => 1,
        _ => throw new ArgumentOutOfRangeException(nameof(alphabetSize), "The alphabet size must be from 1 to 4."),
    };
}
