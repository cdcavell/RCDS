namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-004 finite causal-set explorer (issue #186). Every bound is checked while parsing, before any
/// relation is computed.
/// </summary>
/// <remarks>
/// <para>An event set has at most <see cref="MaxEvents"/> events of <c>𝕃²</c>, written <c>t, x</c> with exact rational
/// coordinates <c>p</c> or <c>p/q</c>, <c>|p| ≤ </c><see cref="MaxNumerator"/> and <c>1 ≤ q ≤ </c><see cref="MaxDenominator"/>.
/// The order-isomorphism search of <c>RCDS.Core.Rcds004.FiniteRelation</c> accepts at most 8 elements, so it examines at most
/// 8! = 40,320 bijections.</para>
/// <para>A claimed abstract order is written as rows of <c>0</c> and <c>1</c>, one row per event.</para>
/// </remarks>
public static class Rcds004Limits
{
    /// <summary>The largest accepted number of events in one set.</summary>
    public const int MaxEvents = 8;

    /// <summary>The largest accepted absolute value of a coordinate numerator.</summary>
    public const int MaxNumerator = 10_000;

    /// <summary>The largest accepted coordinate denominator.</summary>
    public const int MaxDenominator = 1_000;

    /// <summary>The largest accepted length of an event-set field.</summary>
    public const int MaxEventCharacters = 240;
}
