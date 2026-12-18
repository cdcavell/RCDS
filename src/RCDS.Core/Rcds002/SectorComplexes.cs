namespace RCDS.Core.Rcds002;

/// <summary>A sector of Freyd's module (p. 16), with its type and target.</summary>
public enum Sector
{
    /// <summary><c>id ∈ M(0, 0)</c>, a sector <c>0 ⇸ 0</c>.</summary>
    Id,

    /// <summary><c>0 ∈ M(0, 1)</c>, a sector <c>0 ⇸ 1</c>.</summary>
    Point0,

    /// <summary><c>½ ∈ M(0, 1)</c>, a sector <c>0 ⇸ 1</c>.</summary>
    PointHalf,

    /// <summary><c>1 ∈ M(0, 1)</c>, a sector <c>0 ⇸ 1</c>.</summary>
    Point1,

    /// <summary><c>[0, ½] ∈ M(1, 1)</c>, a sector <c>1 ⇸ 1</c>.</summary>
    Lower,

    /// <summary><c>[½, 1] ∈ M(1, 1)</c>, a sector <c>1 ⇸ 1</c>.</summary>
    Upper,
}

/// <summary>
/// The exact enclosure of a truncated complex: a closed dyadic interval <c>[Low, High]</c> (a singleton when <c>Low = High</c>).
/// </summary>
/// <param name="Low">The lower end.</param>
/// <param name="High">The upper end.</param>
public sealed record DyadicEnclosure(Fraction Low, Fraction High)
{
    /// <summary>Whether <paramref name="value"/> lies in the enclosure.</summary>
    /// <param name="value">A rational number.</param>
    /// <returns><c>Low ≤ value ≤ High</c>.</returns>
    public bool Contains(Fraction value)
    {
        return Low <= value && value <= High;
    }

    /// <summary>Whether the enclosure is a single point.</summary>
    public bool IsSingleton => Low == High;
}

/// <summary>
/// Finite validation for obligation G6: truncations of the Example 6.4 complexes (pp. 37–38). A complex
/// <c>··· ⇸ a₂ ⇸ a₁ ⇸ a₀ = 1</c> is given by its sectors <c>m₁, m₂, …</c>, where <c>m₁</c> is the sector nearest <c>a₀</c> (the
/// rightmost in the source's pictures) and <c>mₖ : aₖ ⇸ aₖ₋₁</c>. The depth-<c>n</c> enclosure is
/// <c>φ_{m₁} ∘ ⋯ ∘ φ_{mₙ}(I(aₙ))</c> with <c>I(1) = [0, 1]</c>, <c>I(0) = {⋆}</c>, <c>φ_{[0,½]}(t) = t/2</c>,
/// <c>φ_{[½,1]}(t) = (t+1)/2</c>, <c>φ_c(⋆) = c</c> for <c>c ∈ {0, ½, 1}</c> and <c>φ_id(⋆) = ⋆</c>. These maps are
/// <c>ι⁻¹ ∘ η_I</c> restricted to each sector (record, G6). Enclosures never identify an infinite complex (Warning 6.2).
/// </summary>
public static class SectorComplexes
{
    /// <summary>The type <c>b</c> of a sector <c>b ⇸ a</c>.</summary>
    /// <param name="sector">The sector.</param>
    /// <returns>0 or 1.</returns>
    public static int TypeOf(Sector sector)
    {
        return sector is Sector.Lower or Sector.Upper ? 1 : 0;
    }

    /// <summary>The target <c>a</c> of a sector <c>b ⇸ a</c>.</summary>
    /// <param name="sector">The sector.</param>
    /// <returns>0 or 1.</returns>
    public static int TargetOf(Sector sector)
    {
        return sector == Sector.Id ? 0 : 1;
    }

    /// <summary>The index of a sector in <c>M(b, a)</c> as used by <see cref="FreydSystem"/>.</summary>
    /// <param name="sector">The sector.</param>
    /// <returns>The element index.</returns>
    public static int IndexOf(Sector sector)
    {
        return sector switch
        {
            Sector.Id => 0,
            Sector.Point0 => 0,
            Sector.PointHalf => 1,
            Sector.Point1 => 2,
            Sector.Lower => 0,
            Sector.Upper => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(sector)),
        };
    }

    /// <summary>The sector with a given type, target and index.</summary>
    /// <param name="b">The type.</param>
    /// <param name="a">The target.</param>
    /// <param name="index">The index in <c>M(b, a)</c>.</param>
    /// <returns>The sector.</returns>
    public static Sector FromIndex(int b, int a, int index)
    {
        return (b, a, index) switch
        {
            (0, 0, 0) => Sector.Id,
            (0, 1, 0) => Sector.Point0,
            (0, 1, 1) => Sector.PointHalf,
            (0, 1, 2) => Sector.Point1,
            (1, 1, 0) => Sector.Lower,
            (1, 1, 1) => Sector.Upper,
            _ => throw new ArgumentOutOfRangeException(nameof(index), "No such sector."),
        };
    }

    /// <summary>Whether <c>m₁ … mₙ</c> is a well-typed truncation ending at <c>a₀ = 1</c>: <c>target(m₁) = 1</c> and
    /// <c>target(mₖ₊₁) = type(mₖ)</c>.</summary>
    /// <param name="sectors">The sectors <c>m₁ … mₙ</c>.</param>
    /// <returns>Whether the truncation is typed.</returns>
    public static bool IsWellTyped(IReadOnlyList<Sector> sectors)
    {
        ArgumentNullException.ThrowIfNull(sectors);
        int expectedTarget = 1;
        foreach (Sector sector in sectors)
        {
            if (!Enum.IsDefined(sector) || TargetOf(sector) != expectedTarget)
            {
                return false;
            }

            expectedTarget = TypeOf(sector);
        }

        return true;
    }

    /// <summary>The first <paramref name="depth"/> sectors of a complex given by a rule <c>k ↦ mₖ</c> (<c>k ≥ 1</c>).</summary>
    /// <param name="complex">The rule.</param>
    /// <param name="depth">The truncation depth <c>n ≥ 1</c>.</param>
    /// <returns><c>m₁ … mₙ</c>.</returns>
    public static IReadOnlyList<Sector> Truncate(Func<int, Sector> complex, int depth)
    {
        ArgumentNullException.ThrowIfNull(complex);
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1);
        return Enumerable.Range(1, depth).Select(complex).ToArray();
    }

    /// <summary>The exact enclosure of a well-typed truncation <c>m₁ … mₙ</c> ending at 1.</summary>
    /// <param name="sectors">The sectors <c>m₁ … mₙ</c>, <c>n ≥ 1</c>.</param>
    /// <returns>The dyadic enclosure.</returns>
    public static DyadicEnclosure Enclosure(IReadOnlyList<Sector> sectors)
    {
        ArgumentNullException.ThrowIfNull(sectors);
        if (sectors.Count == 0 || !IsWellTyped(sectors))
        {
            throw new ArgumentException("The truncation must be nonempty and well typed, ending at object 1.", nameof(sectors));
        }

        // Start from I(aₙ) with aₙ = type(mₙ); null stands for the one-point set I(0) = {⋆}.
        (Fraction Low, Fraction High)? current = TypeOf(sectors[^1]) == 1 ? (Fraction.Zero, Fraction.One) : null;
        Fraction two = Fraction.FromInteger(2);
        for (int k = sectors.Count - 1; k >= 0; k--)
        {
            current = sectors[k] switch
            {
                Sector.Id => null,
                Sector.Point0 => (Fraction.Zero, Fraction.Zero),
                Sector.PointHalf => (Fraction.Half, Fraction.Half),
                Sector.Point1 => (Fraction.One, Fraction.One),
                Sector.Lower => (current!.Value.Low / two, current.Value.High / two),
                Sector.Upper => ((current!.Value.Low + Fraction.One) / two, (current.Value.High + Fraction.One) / two),
                _ => throw new InvalidOperationException("Unknown sector."),
            };
        }

        return new DyadicEnclosure(current!.Value.Low, current.Value.High);
    }

    /// <summary>
    /// Checks the first <paramref name="depth"/> squares of a map in the category of complexes ending at object 1 (pp. 35, 71): arrows
    /// <c>fₖ : aₖ → a'ₖ</c> with <c>f₀ = id₁</c> such that <c>m'ₖ · fₖ = fₖ₋₁ · mₖ</c> for <c>1 ≤ k ≤ depth</c>.
    /// </summary>
    /// <param name="source">The source complex <c>k ↦ mₖ</c>.</param>
    /// <param name="target">The target complex <c>k ↦ m'ₖ</c>.</param>
    /// <param name="arrows">The vertical arrows <c>k ↦ fₖ</c> (<c>k ≥ 1</c>); <c>f₀ = id₁</c> is fixed.</param>
    /// <param name="depth">How many squares to check (at least one).</param>
    /// <returns>Whether every checked square is typed and commutes.</returns>
    public static bool CheckComplexMap(Func<int, Sector> source, Func<int, Sector> target, Func<int, IntervalArrow> arrows, int depth)
    {
        IReadOnlyList<ComplexSquare> squares = ComplexMapSquares(source, target, arrows, depth);
        return squares.Count == depth && squares.All(square => square.Commutes);
    }

    /// <summary>
    /// The first <paramref name="depth"/> squares of a candidate map of complexes, as in <see cref="CheckComplexMap"/>, with both sides
    /// of each square. The list stops after the first square that is ill typed or uses an undefined sector or arrow, since the
    /// later squares are then not defined; it is shorter than <paramref name="depth"/> exactly in that case.
    /// </summary>
    /// <param name="source">The source complex <c>k ↦ mₖ</c>.</param>
    /// <param name="target">The target complex <c>k ↦ m'ₖ</c>.</param>
    /// <param name="arrows">The vertical arrows <c>k ↦ fₖ</c> (<c>k ≥ 1</c>); <c>f₀ = id₁</c> is fixed.</param>
    /// <param name="depth">How many squares to compute (at least one).</param>
    /// <returns>The squares <c>k = 1, 2, …</c>.</returns>
    public static IReadOnlyList<ComplexSquare> ComplexMapSquares(
        Func<int, Sector> source, Func<int, Sector> target, Func<int, IntervalArrow> arrows, int depth)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(arrows);
        ArgumentOutOfRangeException.ThrowIfLessThan(depth, 1);
        var squares = new List<ComplexSquare>(depth);
        IntervalArrow fPrevious = IntervalArrow.Identity1;
        for (int k = 1; k <= depth; k++)
        {
            Sector m = source(k);
            Sector mPrime = target(k);
            IntervalArrow fk = arrows(k);
            if (!Enum.IsDefined(m) || !Enum.IsDefined(mPrime) || !Enum.IsDefined(fk))
            {
                squares.Add(new ComplexSquare(k, m, mPrime, fPrevious, fk, false, null, null));
                break;
            }

            bool typed = FreydSystem.Domain(fk) == TypeOf(m) && FreydSystem.Codomain(fk) == TypeOf(mPrime)
                && FreydSystem.Domain(fPrevious) == TargetOf(m) && FreydSystem.Codomain(fPrevious) == TargetOf(mPrime);
            if (!typed)
            {
                squares.Add(new ComplexSquare(k, m, mPrime, fPrevious, fk, false, null, null));
                break;
            }

            // m'ₖ · fₖ ∈ M(aₖ, a'ₖ₋₁) and fₖ₋₁ · mₖ ∈ M(aₖ, a'ₖ₋₁).
            int left = FreydSystem.ActContravariant(fk, TargetOf(mPrime), IndexOf(mPrime));
            int right = FreydSystem.ActCovariant(fPrevious, TypeOf(m), IndexOf(m));
            int b = FreydSystem.Domain(fk);
            int a = FreydSystem.Codomain(fPrevious);
            squares.Add(new ComplexSquare(k, m, mPrime, fPrevious, fk, true, FromIndex(b, a, left), FromIndex(b, a, right)));
            fPrevious = fk;
        }

        return squares;
    }
}

/// <summary>
/// One square <c>m'ₖ · fₖ = fₖ₋₁ · mₖ</c> of a candidate map of complexes ending at object 1 (pp. 35, 71).
/// </summary>
/// <param name="Index">The index <c>k ≥ 1</c>.</param>
/// <param name="Source">The source sector <c>mₖ : aₖ ⇸ aₖ₋₁</c>.</param>
/// <param name="Target">The target sector <c>m'ₖ : a'ₖ ⇸ a'ₖ₋₁</c>.</param>
/// <param name="Previous">The arrow <c>fₖ₋₁ : aₖ₋₁ → a'ₖ₋₁</c> (<c>f₀ = id₁</c>).</param>
/// <param name="Current">The arrow <c>fₖ : aₖ → a'ₖ</c>.</param>
/// <param name="IsTyped">Whether all four are defined and the arrows have the domains and codomains the square needs.</param>
/// <param name="Left">The sector <c>m'ₖ · fₖ</c>, when typed.</param>
/// <param name="Right">The sector <c>fₖ₋₁ · mₖ</c>, when typed.</param>
public sealed record ComplexSquare(
    int Index,
    Sector Source,
    Sector Target,
    IntervalArrow Previous,
    IntervalArrow Current,
    bool IsTyped,
    Sector? Left,
    Sector? Right)
{
    /// <summary>Whether the square is typed and both sides are the same sector.</summary>
    public bool Commutes => IsTyped && Left == Right;
}
