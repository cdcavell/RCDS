namespace RCDS.Web.Laboratory;

/// <summary>
/// Input bounds for the RCDS interactive laboratory (issue #93). Every bound is checked before any vector is
/// allocated or any calculation runs.
/// </summary>
/// <remarks>
/// With these bounds every intermediate value of the RCDS-005 demonstrations fits in <see cref="long"/>: the largest
/// linear-combination coordinate is <c>2 * 100 * 1,000 = 200,000</c>, its square is <c>4 * 10^10</c> and a sum of
/// eight such squares is <c>3.2 * 10^11</c>. The core operations still use checked arithmetic.
/// </remarks>
public static class LaboratoryLimits
{
    /// <summary>The largest accepted source length. Accepted lengths are the even numbers 0 through this value.</summary>
    public const int MaxVectorLength = 8;

    /// <summary>The largest accepted absolute value of a vector component.</summary>
    public const int MaxComponentMagnitude = 1_000;

    /// <summary>The largest accepted absolute value of a scalar coefficient.</summary>
    public const int MaxScalarMagnitude = 100;

    /// <summary>The largest accepted number of characters in one input field, checked before parsing.</summary>
    public const int MaxFieldCharacters = 100;
}
