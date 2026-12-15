namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS-006 joint-observation explorer (laboratory Stage 3, issue #94). Every bound is checked
/// while parsing, before any observation is constructed or any calculation runs.
/// </summary>
/// <remarks>
/// The bounds keep each request small: at most <see cref="MaxTotalRows"/> rows of at most
/// <see cref="MaxDomainDimension"/> entries, so exact row reduction in RCDS.Core works on a matrix of at most
/// 16 by 6 integers of absolute value at most 100. RCDS.Core uses <see cref="System.Numerics.BigInteger"/> and exact
/// rationals, so no value is rounded or overflows. The domain bound covers the record's coordinate-map sharpness
/// case for <c>2 &lt;= n &lt;= 6</c> (RCDS-006 validation case 4).
/// </remarks>
public static class Rcds006Limits
{
    /// <summary>The largest accepted domain dimension <c>n</c>. Accepted values are 0 through this value.</summary>
    public const int MaxDomainDimension = 6;

    /// <summary>The largest accepted number of observations in a family.</summary>
    public const int MaxObservations = 8;

    /// <summary>The largest accepted number of matrix rows (codomain dimension) of one observation.</summary>
    public const int MaxRowsPerObservation = 6;

    /// <summary>The largest accepted total number of matrix rows over the whole family.</summary>
    public const int MaxTotalRows = 16;

    /// <summary>The largest accepted absolute value of a matrix entry or map coefficient.</summary>
    public const int MaxCoefficientMagnitude = 100;

    /// <summary>The largest accepted absolute value of a state (input vector) coordinate.</summary>
    public const int MaxStateMagnitude = 1_000;

    /// <summary>The largest accepted number of characters in the family field, checked before parsing.</summary>
    public const int MaxFamilyCharacters = 300;
}
