namespace RCDS.Core.Rcds003;

/// <summary>An ordered pair of elements of a finite carrier (record convention C1).</summary>
/// <param name="First">The first component.</param>
/// <param name="Second">The second component.</param>
public readonly record struct OrderedPair(int First, int Second)
{
    /// <inheritdoc/>
    public override string ToString() => $"({First}, {Second})";
}

/// <summary>
/// The RCDS-003 product endofunctor <c>P(X) = X × X</c>, <c>P(f) = f × f</c> on <c>Set</c>, restricted to the finite
/// carriers <c>{0, ..., n - 1}</c>. The record's P1 argues that <c>P</c> is an endofunctor on all of <c>Set</c>; this
/// class only evaluates it on finite sets and functions.
/// </summary>
/// <remarks>
/// <c>P(X)</c> for a carrier of size <c>n</c> is represented by the carrier of size <c>n²</c>: the pair
/// <c>(i, j)</c> is the element <c>i n + j</c>, so the elements of <c>P(X)</c> are listed in lexicographic order of
/// pairs. <see cref="PairAt"/> and <see cref="IndexOf"/> translate between the two.
/// </remarks>
public static class ProductFunctor
{
    /// <summary>The size of <c>P(X) = X × X</c> for a set <c>X</c> of size <paramref name="size"/>.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <returns><c>size²</c>.</returns>
    public static int ObjectSize(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return checked(size * size);
    }

    /// <summary>The ordered pair represented by an element of <c>P(X)</c>.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <param name="index">An element of <c>P(X)</c>, from 0 to <c>size² - 1</c>.</param>
    /// <returns>The pair.</returns>
    public static OrderedPair PairAt(int size, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, ObjectSize(size));
        return new OrderedPair(index / size, index % size);
    }

    /// <summary>The element of <c>P(X)</c> that represents an ordered pair.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <param name="pair">A pair of elements of <c>X</c>.</param>
    /// <returns>The element <c>first × size + second</c>.</returns>
    public static int IndexOf(int size, OrderedPair pair)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return pair.First < 0 || pair.First >= size || pair.Second < 0 || pair.Second >= size
            ? throw new ArgumentOutOfRangeException(nameof(pair), $"{pair} is not a pair of elements of a set of size {size}.")
            : checked((pair.First * size) + pair.Second);
    }

    /// <summary>All elements of <c>P(X)</c> as ordered pairs, in lexicographic order.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <returns>The pairs.</returns>
    public static IReadOnlyList<OrderedPair> Pairs(int size) =>
        [.. Enumerable.Range(0, ObjectSize(size)).Select(index => PairAt(size, index))];

    /// <summary>The arrow assignment <c>P(f) = f × f</c>, <c>(x, y) ↦ (f(x), f(y))</c>.</summary>
    /// <param name="function">A function <c>f : X → Y</c>.</param>
    /// <returns>The function <c>P(f) : P(X) → P(Y)</c>.</returns>
    public static FiniteFunction Map(FiniteFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        int source = function.SourceSize;
        int target = function.TargetSize;
        return new FiniteFunction(
            ObjectSize(source),
            ObjectSize(target),
            Pairs(source).Select(pair =>
                IndexOf(target, new OrderedPair(function.Apply(pair.First), function.Apply(pair.Second)))));
    }

    /// <summary>The first projection <c>π₁ : X × X → X</c>, <c>(x, y) ↦ x</c>.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <returns>The projection.</returns>
    public static FiniteFunction FirstProjection(int size) =>
        new(ObjectSize(size), size, Pairs(size).Select(pair => pair.First));

    /// <summary>The second projection <c>π₂ : X × X → X</c>, <c>(x, y) ↦ y</c>.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <returns>The projection.</returns>
    public static FiniteFunction SecondProjection(int size) =>
        new(ObjectSize(size), size, Pairs(size).Select(pair => pair.Second));
}
