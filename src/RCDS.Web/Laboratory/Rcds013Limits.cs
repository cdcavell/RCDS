using RCDS.Core.Rcds013;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-013 planning explorer (issue #300). They are the cutoffs up to which the tests of issue #299
/// compared the planning statements with complete enumeration. The core types accept larger carriers; the laboratory does not.
/// </summary>
public static class Rcds013Limits
{
    /// <summary>The largest carrier for single steps, the size of the largest enumerated census.</summary>
    public const int MaxStepSize = RealizationCensus.MaxSize;

    /// <summary>The largest carrier on which every genuine history was enumerated.</summary>
    public const int MaxHistorySize = 4;

    /// <summary>The largest number of outcomes in a history: four elements allow at most six genuine steps.</summary>
    public const int MaxTokens = 6;

    /// <summary>
    /// The longest sequence containing a step that changes nothing which the tests covered: three outcomes on four elements,
    /// five on fewer.
    /// </summary>
    /// <param name="size">The carrier size.</param>
    /// <returns>The largest accepted length.</returns>
    public static int MaxTokensWithIdentityStep(int size) => size == MaxHistorySize ? 3 : 5;
}
