using System.Collections.ObjectModel;
using System.Numerics;

namespace RCDS.Core.Rcds003;

/// <summary>
/// A function between finite sets in the category <c>Set</c> of the RCDS-003 record, with a specified source and
/// target. A finite set of size <c>n</c> is represented by the standard carrier <c>{0, 1, ..., n - 1}</c>; the empty
/// set has size 0.
/// </summary>
/// <remarks>
/// Two functions are equal exactly when they have the same source, the same target and agree on every input (record
/// convention C2). The value table is copied on construction and exposed read-only.
/// </remarks>
public sealed class FiniteFunction : IEquatable<FiniteFunction>
{
    /// <summary>The largest number of functions that <see cref="All"/> enumerates.</summary>
    public const int MaxEnumeration = 65_536;

    private readonly int[] _values;

    /// <summary>Creates the function whose value at <c>x</c> is <c>values[x]</c>.</summary>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <param name="values">One value in <c>{0, ..., targetSize - 1}</c> for each source element, in order.</param>
    /// <exception cref="ArgumentException">The table does not define a function between the stated sets.</exception>
    public FiniteFunction(int sourceSize, int targetSize, IEnumerable<int> values)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sourceSize);
        ArgumentOutOfRangeException.ThrowIfNegative(targetSize);
        ArgumentNullException.ThrowIfNull(values);

        int[] table = [.. values];
        if (table.Length != sourceSize)
        {
            throw new ArgumentException(
                $"A function on a set of size {sourceSize} needs exactly {sourceSize} values; {table.Length} were given.",
                nameof(values));
        }

        for (int x = 0; x < table.Length; x++)
        {
            if (table[x] < 0 || table[x] >= targetSize)
            {
                throw new ArgumentException(
                    $"The value at {x} is {table[x]}, which is not an element of a set of size {targetSize}.",
                    nameof(values));
            }
        }

        SourceSize = sourceSize;
        TargetSize = targetSize;
        _values = table;
        Values = Array.AsReadOnly(_values);
    }

    /// <summary>The size of the source set.</summary>
    public int SourceSize { get; }

    /// <summary>The size of the target set.</summary>
    public int TargetSize { get; }

    /// <summary>The value table: the value at each source element, in source order.</summary>
    public ReadOnlyCollection<int> Values { get; }

    /// <summary>Whether different inputs always have different values.</summary>
    public bool IsInjective => _values.Distinct().Count() == _values.Length;

    /// <summary>Whether every element of the target is a value.</summary>
    public bool IsSurjective => _values.Distinct().Count() == TargetSize;

    /// <summary>Whether the function is both injective and surjective.</summary>
    public bool IsBijective => IsInjective && IsSurjective;

    /// <summary>The identity function on a set of size <paramref name="size"/>.</summary>
    /// <param name="size">The size of the set.</param>
    /// <returns>The identity function.</returns>
    public static FiniteFunction Identity(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return new FiniteFunction(size, size, Enumerable.Range(0, size));
    }

    /// <summary>The constant function with value <paramref name="value"/>.</summary>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <param name="value">The constant value.</param>
    /// <returns>The constant function.</returns>
    public static FiniteFunction Constant(int sourceSize, int targetSize, int value) =>
        new(sourceSize, targetSize, Enumerable.Repeat(value, sourceSize));

    /// <summary>
    /// The number of functions from a set of size <paramref name="sourceSize"/> to a set of size
    /// <paramref name="targetSize"/>, <c>targetSize^sourceSize</c>, with <c>0^0 = 1</c> (the empty function).
    /// </summary>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <returns>The exact count.</returns>
    public static BigInteger Count(int sourceSize, int targetSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sourceSize);
        ArgumentOutOfRangeException.ThrowIfNegative(targetSize);
        return BigInteger.Pow(targetSize, sourceSize);
    }

    /// <summary>
    /// Enumerates every function from a set of size <paramref name="sourceSize"/> to a set of size
    /// <paramref name="targetSize"/>, in lexicographic order of value tables.
    /// </summary>
    /// <param name="sourceSize">The size of the source set.</param>
    /// <param name="targetSize">The size of the target set.</param>
    /// <returns>All functions; exactly one (the empty function) when the source is empty.</returns>
    /// <exception cref="ArgumentOutOfRangeException">There are more than <see cref="MaxEnumeration"/> functions.</exception>
    public static IEnumerable<FiniteFunction> All(int sourceSize, int targetSize)
    {
        return Count(sourceSize, targetSize) > MaxEnumeration
            ? throw new ArgumentOutOfRangeException(
                nameof(sourceSize),
                $"There are more than {MaxEnumeration} functions from a set of size {sourceSize} to a set of size {targetSize}.")
            : Enumerate(sourceSize, targetSize);
    }

    /// <summary>The value at <paramref name="input"/>.</summary>
    /// <param name="input">An element of the source.</param>
    /// <returns>The value.</returns>
    public int Apply(int input)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(input);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(input, SourceSize);
        return _values[input];
    }

    /// <summary>The composite <c>next ∘ this</c>: first this function, then <paramref name="next"/>.</summary>
    /// <param name="next">A function whose source is this function's target.</param>
    /// <returns>The composite.</returns>
    /// <exception cref="ArgumentException">The source of <paramref name="next"/> is not this function's target.</exception>
    public FiniteFunction Then(FiniteFunction next)
    {
        ArgumentNullException.ThrowIfNull(next);
        return next.SourceSize != TargetSize
            ? throw new ArgumentException(
                $"Cannot compose: the target has size {TargetSize} but the next source has size {next.SourceSize}.",
                nameof(next))
            : new FiniteFunction(SourceSize, next.TargetSize, _values.Select(next.Apply));
    }

    /// <inheritdoc/>
    public bool Equals(FiniteFunction? other) =>
        other is not null
        && other.SourceSize == SourceSize
        && other.TargetSize == TargetSize
        && other._values.AsSpan().SequenceEqual(_values);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => Equals(obj as FiniteFunction);

    /// <inheritdoc/>
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(SourceSize);
        hash.Add(TargetSize);
        foreach (int value in _values)
        {
            hash.Add(value);
        }

        return hash.ToHashCode();
    }

    private static IEnumerable<FiniteFunction> Enumerate(int sourceSize, int targetSize)
    {
        if (sourceSize > 0 && targetSize == 0)
        {
            yield break;
        }

        int[] table = new int[sourceSize];
        while (true)
        {
            yield return new FiniteFunction(sourceSize, targetSize, table);

            int position = sourceSize - 1;
            while (position >= 0 && table[position] == targetSize - 1)
            {
                table[position] = 0;
                position--;
            }

            if (position < 0)
            {
                yield break;
            }

            table[position]++;
        }
    }
}
