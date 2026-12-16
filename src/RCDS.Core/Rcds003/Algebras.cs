namespace RCDS.Core.Rcds003;

/// <summary>
/// A finite <c>P</c>-algebra <c>(A, a)</c> with <c>a : P(A) → A</c> (record definitions). No condition is placed on
/// <c>a</c>: it need not be injective, surjective or invertible, and <c>A</c> may be empty.
/// </summary>
public sealed class FiniteAlgebra
{
    /// <summary>Creates the algebra with the given structure map.</summary>
    /// <param name="structure">A function <c>a : P(A) → A</c>, with source size <c>|A|²</c> and target size <c>|A|</c>.</param>
    /// <exception cref="ArgumentException">The structure map is not typed <c>P(A) → A</c>.</exception>
    public FiniteAlgebra(FiniteFunction structure)
    {
        ArgumentNullException.ThrowIfNull(structure);
        if (structure.SourceSize != ProductFunctor.ObjectSize(structure.TargetSize))
        {
            throw new ArgumentException(
                $"An algebra structure map must have source P(A) of size {ProductFunctor.ObjectSize(structure.TargetSize)} "
                    + $"for a carrier of size {structure.TargetSize}; its source has size {structure.SourceSize}.",
                nameof(structure));
        }

        Structure = structure;
    }

    /// <summary>The size of the carrier <c>A</c>.</summary>
    public int CarrierSize => Structure.TargetSize;

    /// <summary>The structure map <c>a : P(A) → A</c>.</summary>
    public FiniteFunction Structure { get; }
}

/// <summary>
/// A finite <c>P</c>-coalgebra <c>(B, b)</c> with <c>b : B → P(B)</c> (record definitions). No condition is placed on
/// <c>b</c>, and <c>B</c> may be empty.
/// </summary>
public sealed class FiniteCoalgebra
{
    /// <summary>Creates the coalgebra with the given structure map.</summary>
    /// <param name="structure">A function <c>b : B → P(B)</c>, with source size <c>|B|</c> and target size <c>|B|²</c>.</param>
    /// <exception cref="ArgumentException">The structure map is not typed <c>B → P(B)</c>.</exception>
    public FiniteCoalgebra(FiniteFunction structure)
    {
        ArgumentNullException.ThrowIfNull(structure);
        if (structure.TargetSize != ProductFunctor.ObjectSize(structure.SourceSize))
        {
            throw new ArgumentException(
                $"A coalgebra structure map must have target P(B) of size {ProductFunctor.ObjectSize(structure.SourceSize)} "
                    + $"for a carrier of size {structure.SourceSize}; its target has size {structure.TargetSize}.",
                nameof(structure));
        }

        Structure = structure;
    }

    /// <summary>The size of the carrier <c>B</c>.</summary>
    public int CarrierSize => Structure.SourceSize;

    /// <summary>The structure map <c>b : B → P(B)</c>.</summary>
    public FiniteFunction Structure { get; }
}

/// <summary>
/// One row of a morphism compatibility check: the two sides of the defining equation evaluated at one input.
/// </summary>
/// <param name="Input">The input: an element of <c>P(A)</c> for an algebra check, of <c>B</c> for a coalgebra check.</param>
/// <param name="Left">The value of the left side.</param>
/// <param name="Right">The value of the right side.</param>
public sealed record CompatibilityRow(int Input, int Left, int Right)
{
    /// <summary>Whether the two sides agree at this input.</summary>
    public bool Holds => Left == Right;
}

/// <summary>The outcome of checking whether one function is an algebra or coalgebra morphism.</summary>
/// <param name="Map">The function checked.</param>
/// <param name="Rows">The two sides of the defining equation at every input, in input order.</param>
public sealed record MorphismCheck(FiniteFunction Map, IReadOnlyList<CompatibilityRow> Rows)
{
    /// <summary>Whether the defining equation holds at every input, that is, whether the function is a morphism.</summary>
    public bool IsMorphism => Rows.All(row => row.Holds);
}

/// <summary>
/// An exhaustive census of all functions between two finite carriers, each checked against the morphism equation.
/// </summary>
/// <param name="Checks">Every function from the source carrier to the target carrier, with its check, in lexicographic order.</param>
public sealed record MorphismCensus(IReadOnlyList<MorphismCheck> Checks)
{
    /// <summary>The functions that are morphisms.</summary>
    public IReadOnlyList<FiniteFunction> Morphisms { get; } = [.. Checks.Where(check => check.IsMorphism).Select(check => check.Map)];

    /// <summary>Whether there is exactly one morphism, as initiality or terminality would require for this pair.</summary>
    public bool HasExactlyOneMorphism => Morphisms.Count == 1;
}

/// <summary>
/// Morphism checks for finite <c>P</c>-algebras and <c>P</c>-coalgebras (record definitions; P2, P3, P5, P6 and the
/// validation cases). A census quantifies over every function between the two given finite carriers, but only for
/// that one pair of structures: it never decides initiality or terminality, which quantify over all algebras or all
/// coalgebras, including infinite ones.
/// </summary>
public static class Algebras
{
    /// <summary>The largest carrier size accepted by the census methods.</summary>
    public const int MaxCensusCarrierSize = 4;

    /// <summary>
    /// Checks whether <c>h : A → A'</c> is an algebra morphism <c>(A, a) → (A', a')</c>, that is,
    /// <c>h ∘ a = a' ∘ P(h)</c>. Each row compares the two sides at one element of <c>P(A)</c>.
    /// </summary>
    /// <param name="source">The algebra <c>(A, a)</c>.</param>
    /// <param name="target">The algebra <c>(A', a')</c>.</param>
    /// <param name="map">The function <c>h</c>.</param>
    /// <returns>The check.</returns>
    /// <exception cref="ArgumentException"><paramref name="map"/> is not typed <c>A → A'</c>.</exception>
    public static MorphismCheck CheckAlgebraMorphism(FiniteAlgebra source, FiniteAlgebra target, FiniteFunction map)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        RequireTyped(map, source.CarrierSize, target.CarrierSize);

        FiniteFunction left = source.Structure.Then(map);
        FiniteFunction right = ProductFunctor.Map(map).Then(target.Structure);
        return new MorphismCheck(map, Rows(left, right));
    }

    /// <summary>
    /// Checks whether <c>k : B → B'</c> is a coalgebra morphism <c>(B, b) → (B', b')</c>, that is,
    /// <c>b' ∘ k = P(k) ∘ b</c>. Each row compares the two sides, elements of <c>P(B')</c>, at one element of <c>B</c>.
    /// </summary>
    /// <param name="source">The coalgebra <c>(B, b)</c>.</param>
    /// <param name="target">The coalgebra <c>(B', b')</c>.</param>
    /// <param name="map">The function <c>k</c>.</param>
    /// <returns>The check.</returns>
    /// <exception cref="ArgumentException"><paramref name="map"/> is not typed <c>B → B'</c>.</exception>
    public static MorphismCheck CheckCoalgebraMorphism(FiniteCoalgebra source, FiniteCoalgebra target, FiniteFunction map)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        RequireTyped(map, source.CarrierSize, target.CarrierSize);

        FiniteFunction left = map.Then(target.Structure);
        FiniteFunction right = source.Structure.Then(ProductFunctor.Map(map));
        return new MorphismCheck(map, Rows(left, right));
    }

    /// <summary>Checks every function <c>A → A'</c> against the algebra morphism equation.</summary>
    /// <param name="source">The algebra <c>(A, a)</c>.</param>
    /// <param name="target">The algebra <c>(A', a')</c>.</param>
    /// <returns>The census.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A carrier is larger than <see cref="MaxCensusCarrierSize"/>.</exception>
    public static MorphismCensus AlgebraMorphisms(FiniteAlgebra source, FiniteAlgebra target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        RequireCensusSize(source.CarrierSize, target.CarrierSize);

        return new MorphismCensus(
            [.. FiniteFunction.All(source.CarrierSize, target.CarrierSize).Select(map => CheckAlgebraMorphism(source, target, map))]);
    }

    /// <summary>Checks every function <c>B → B'</c> against the coalgebra morphism equation.</summary>
    /// <param name="source">The coalgebra <c>(B, b)</c>.</param>
    /// <param name="target">The coalgebra <c>(B', b')</c>.</param>
    /// <returns>The census.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A carrier is larger than <see cref="MaxCensusCarrierSize"/>.</exception>
    public static MorphismCensus CoalgebraMorphisms(FiniteCoalgebra source, FiniteCoalgebra target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        RequireCensusSize(source.CarrierSize, target.CarrierSize);

        return new MorphismCensus(
            [.. FiniteFunction.All(source.CarrierSize, target.CarrierSize).Select(map => CheckCoalgebraMorphism(source, target, map))]);
    }

    /// <summary>The empty algebra <c>(∅, e)</c> with <c>e = id_∅ : P(∅) = ∅ → ∅</c> (record P2).</summary>
    /// <returns>The algebra.</returns>
    public static FiniteAlgebra EmptyAlgebra() => new(FiniteFunction.Identity(0));

    /// <summary>The one-point coalgebra <c>(1, t)</c> with <c>t(*) = (*, *)</c>; <c>*</c> is the element 0 (record P3).</summary>
    /// <returns>The coalgebra.</returns>
    public static FiniteCoalgebra OnePointCoalgebra() => new(FiniteFunction.Identity(1));

    private static List<CompatibilityRow> Rows(FiniteFunction left, FiniteFunction right) =>
        [.. Enumerable.Range(0, left.SourceSize).Select(input => new CompatibilityRow(input, left.Apply(input), right.Apply(input)))];

    private static void RequireTyped(FiniteFunction map, int sourceSize, int targetSize)
    {
        ArgumentNullException.ThrowIfNull(map);
        if (map.SourceSize != sourceSize || map.TargetSize != targetSize)
        {
            throw new ArgumentException(
                $"The map must be typed from a set of size {sourceSize} to a set of size {targetSize}; "
                    + $"it is typed from size {map.SourceSize} to size {map.TargetSize}.",
                nameof(map));
        }
    }

    private static void RequireCensusSize(int sourceSize, int targetSize)
    {
        if (sourceSize > MaxCensusCarrierSize || targetSize > MaxCensusCarrierSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sourceSize),
                $"A census accepts carriers of size at most {MaxCensusCarrierSize}.");
        }
    }
}
