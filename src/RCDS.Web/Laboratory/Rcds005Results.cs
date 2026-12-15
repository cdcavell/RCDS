namespace RCDS.Web.Laboratory;

/// <summary>Result of the RCDS-005 unfold/recompose demonstration (D4, D8; P1 to P3).</summary>
/// <param name="X">The source vector x.</param>
/// <param name="Even">E(x): coordinates at even indices 0, 2, 4, ....</param>
/// <param name="Odd">O(x): coordinates at odd indices 1, 3, 5, ....</param>
/// <param name="Recomposed">J(E(x), O(x)).</param>
/// <param name="ComponentMatches">For each index i, whether J(E(x), O(x))_i equals x_i exactly.</param>
/// <param name="DomainRoundTripHolds">Whether J(u(x)) = x holds exactly.</param>
/// <param name="ProductRoundTripHolds">Whether u(J(E(x), O(x))) = (E(x), O(x)) holds exactly.</param>
public sealed record UnfoldResult(
    IReadOnlyList<long> X,
    IReadOnlyList<long> Even,
    IReadOnlyList<long> Odd,
    IReadOnlyList<long> Recomposed,
    IReadOnlyList<bool> ComponentMatches,
    bool DomainRoundTripHolds,
    bool ProductRoundTripHolds);

/// <summary>Result of the RCDS-005 squared-norm demonstration (D3, D8; P2).</summary>
/// <param name="X">The source vector x.</param>
/// <param name="Squares">The exact square of each coordinate of x, by index.</param>
/// <param name="Even">E(x).</param>
/// <param name="Odd">O(x).</param>
/// <param name="SquaredNorm">The exact squared norm of x.</param>
/// <param name="EvenSquaredNorm">The exact squared norm of E(x).</param>
/// <param name="OddSquaredNorm">The exact squared norm of O(x).</param>
/// <param name="IdentityHolds">Whether the squared norm of x equals the sum of the two factor squared norms exactly.</param>
/// <param name="RoundedNorm">The square root of the squared norm, rounded for display only.</param>
public sealed record NormResult(
    IReadOnlyList<long> X,
    IReadOnlyList<long> Squares,
    IReadOnlyList<long> Even,
    IReadOnlyList<long> Odd,
    long SquaredNorm,
    long EvenSquaredNorm,
    long OddSquaredNorm,
    bool IdentityHolds,
    double RoundedNorm);

/// <summary>Result of the RCDS-005 finite linearity demonstration (D8).</summary>
/// <param name="A">The scalar a.</param>
/// <param name="X">The vector x.</param>
/// <param name="B">The scalar b.</param>
/// <param name="Y">The vector y.</param>
/// <param name="Combination">a x + b y.</param>
/// <param name="LeftEven">E(a x + b y).</param>
/// <param name="LeftOdd">O(a x + b y).</param>
/// <param name="RightEven">a E(x) + b E(y).</param>
/// <param name="RightOdd">a O(x) + b O(y).</param>
/// <param name="EvenMatches">Whether E(a x + b y) equals a E(x) + b E(y) exactly.</param>
/// <param name="OddMatches">Whether O(a x + b y) equals a O(x) + b O(y) exactly.</param>
public sealed record LinearityResult(
    long A,
    IReadOnlyList<long> X,
    long B,
    IReadOnlyList<long> Y,
    IReadOnlyList<long> Combination,
    IReadOnlyList<long> LeftEven,
    IReadOnlyList<long> LeftOdd,
    IReadOnlyList<long> RightEven,
    IReadOnlyList<long> RightOdd,
    bool EvenMatches,
    bool OddMatches)
{
    /// <summary>Gets a value indicating whether u(a x + b y) = a u(x) + b u(y) holds exactly for this input.</summary>
    public bool IdentityHolds => EvenMatches && OddMatches;
}

/// <summary>How two elements relate under an order.</summary>
public enum OrderRelation
{
    /// <summary>The two elements are equal.</summary>
    Equal,

    /// <summary>The first element is strictly below the second.</summary>
    LeftBelow,

    /// <summary>The second element is strictly below the first.</summary>
    RightBelow,

    /// <summary>Neither element is below the other.</summary>
    Incomparable,
}

/// <summary>Result of the RCDS-005 order demonstration (D5, D8; P5).</summary>
/// <param name="X">The vector x.</param>
/// <param name="Y">The vector y.</param>
/// <param name="XEven">E(x).</param>
/// <param name="XOdd">O(x).</param>
/// <param name="YEven">E(y).</param>
/// <param name="YOdd">O(y).</param>
/// <param name="CoordinatewiseSource">x versus y under the coordinatewise order.</param>
/// <param name="CoordinatewiseProduct">u(x) versus u(y) under the product of the coordinatewise orders.</param>
/// <param name="LexicographicSource">x versus y under the lexicographic order.</param>
/// <param name="LexicographicProduct">u(x) versus u(y) under the first-factor-first lexicographic order.</param>
public sealed record OrderResult(
    IReadOnlyList<long> X,
    IReadOnlyList<long> Y,
    IReadOnlyList<long> XEven,
    IReadOnlyList<long> XOdd,
    IReadOnlyList<long> YEven,
    IReadOnlyList<long> YOdd,
    OrderRelation CoordinatewiseSource,
    OrderRelation CoordinatewiseProduct,
    OrderRelation LexicographicSource,
    OrderRelation LexicographicProduct)
{
    /// <summary>Gets a value indicating whether the coordinatewise relation is the same before and after splitting.</summary>
    public bool CoordinatewiseAgrees => CoordinatewiseSource == CoordinatewiseProduct;

    /// <summary>Gets a value indicating whether the lexicographic relation is the same before and after splitting.</summary>
    public bool LexicographicAgrees => LexicographicSource == LexicographicProduct;
}

/// <summary>Result of the RCDS-005 partial-observation demonstration (D7, D8; P6).</summary>
/// <param name="X">The vector x.</param>
/// <param name="Y">The vector y.</param>
/// <param name="PrefixLength">The number n of leading coordinates observed.</param>
/// <param name="ObservedX">The observed prefix (x_0, ..., x_(n-1)).</param>
/// <param name="ObservedY">The observed prefix (y_0, ..., y_(n-1)).</param>
/// <param name="DifferingIndices">Every index at which x and y differ, observed or not.</param>
public sealed record ObservationResult(
    IReadOnlyList<long> X,
    IReadOnlyList<long> Y,
    int PrefixLength,
    IReadOnlyList<long> ObservedX,
    IReadOnlyList<long> ObservedY,
    IReadOnlyList<int> DifferingIndices)
{
    /// <summary>Gets a value indicating whether the two observed prefixes are equal.</summary>
    public bool ObservationsCoincide => ObservedX.SequenceEqual(ObservedY);

    /// <summary>Gets a value indicating whether the two full finite vectors are equal.</summary>
    public bool VectorsEqual => DifferingIndices.Count == 0;

    /// <summary>Gets a value indicating whether the observation fails to distinguish two different vectors.</summary>
    public bool IsCollision => ObservationsCoincide && !VectorsEqual;

    /// <summary>Gets the differing indices that the prefix does not observe.</summary>
    public IReadOnlyList<int> OmittedDifferingIndices => [.. DifferingIndices.Where(index => index >= PrefixLength)];
}
