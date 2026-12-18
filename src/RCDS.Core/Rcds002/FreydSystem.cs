namespace RCDS.Core.Rcds002;

/// <summary>An arrow of the category <c>A = (0 ⇉ 1)</c> of Leinster's Example 2.4 (arXiv v2, p. 16).</summary>
public enum IntervalArrow
{
    /// <summary>The identity of object 0.</summary>
    Identity0,

    /// <summary>The identity of object 1.</summary>
    Identity1,

    /// <summary>The arrow <c>σ : 0 → 1</c> (convention C-1: <c>Xσ = u</c>).</summary>
    Sigma,

    /// <summary>The arrow <c>τ : 0 → 1</c> (convention C-1: <c>Xτ = v</c>).</summary>
    Tau,
}

/// <summary>
/// A functor <c>A → Set</c> with finite values, that is a diagram <c>X0 ⇉ X1</c> of finite sets. Elements of <c>X0</c> are
/// <c>0 … Size0−1</c> and elements of <c>X1</c> are <c>0 … Size1−1</c>; <see cref="U"/> is <c>Xσ</c> and <see cref="V"/> is <c>Xτ</c>.
/// </summary>
/// <param name="Size0">The size of <c>X0</c>.</param>
/// <param name="Size1">The size of <c>X1</c>.</param>
/// <param name="U">The function <c>u = Xσ : X0 → X1</c>, as an array of length <see cref="Size0"/>.</param>
/// <param name="V">The function <c>v = Xτ : X0 → X1</c>, as an array of length <see cref="Size0"/>.</param>
public sealed record IntervalDiagram(int Size0, int Size1, IReadOnlyList<int> U, IReadOnlyList<int> V)
{
    /// <summary>The size of <c>X(object)</c>.</summary>
    /// <param name="objectIndex">0 or 1.</param>
    /// <returns>The number of elements.</returns>
    public int Size(int objectIndex)
    {
        return objectIndex == 0 ? Size0 : Size1;
    }

    /// <summary>The action <c>Xf</c> of an arrow on an element of its domain.</summary>
    /// <param name="arrow">The arrow <c>f</c>.</param>
    /// <param name="element">An element of <c>X(dom f)</c>.</param>
    /// <returns>The element <c>(Xf)(element)</c> of <c>X(cod f)</c>.</returns>
    public int Apply(IntervalArrow arrow, int element)
    {
        return arrow switch
        {
            IntervalArrow.Sigma => U[element],
            IntervalArrow.Tau => V[element],
            IntervalArrow.Identity0 or IntervalArrow.Identity1 => element,
            _ => throw new ArgumentOutOfRangeException(nameof(arrow)),
        };
    }

    /// <summary>Whether the sizes, lengths and ranges define functions <c>X0 → X1</c> for both endpoints.</summary>
    public bool IsWellFormed =>
        Size0 >= 0 && Size1 >= 0 && U is not null && V is not null && U.Count == Size0 && V.Count == Size0
        && U.All(x => x >= 0 && x < Size1) && V.All(x => x >= 0 && x < Size1);

    /// <summary>
    /// Whether the diagram is an object of the category <c>C</c> of p. 11: <c>u</c> and <c>v</c> are injective with disjoint images.
    /// </summary>
    public bool IsInC
    {
        get
        {
            if (!IsWellFormed)
            {
                return false;
            }

            var seen = new HashSet<int>();
            for (int a = 0; a < Size0; a++)
            {
                if (!seen.Add(U[a]))
                {
                    return false;
                }
            }

            for (int a = 0; a < Size0; a++)
            {
                if (!seen.Add(V[a]))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>
    /// Lists every violation of the conditions defining the category <c>C</c> (p. 11) by a well-formed diagram: pairs
    /// <c>a ≠ a'</c> with <c>u(a) = u(a')</c> or <c>v(a) = v(a')</c>, and pairs with <c>u(a) = v(a')</c> (shared images). The list
    /// is empty exactly when <see cref="IsInC"/> holds. Each unordered pair is listed once for injectivity, with <c>a &lt; a'</c>.
    /// </summary>
    /// <returns>The violations, in the order: <c>u</c> injectivity, <c>v</c> injectivity, disjointness.</returns>
    /// <exception cref="InvalidOperationException">The diagram is not well formed.</exception>
    public IReadOnlyList<DiagramConstraintViolation> ConstraintViolations()
    {
        if (!IsWellFormed)
        {
            throw new InvalidOperationException("Constraint violations are defined only for a well-formed diagram.");
        }

        var violations = new List<DiagramConstraintViolation>();
        for (int a = 0; a < Size0; a++)
        {
            for (int b = a + 1; b < Size0; b++)
            {
                if (U[a] == U[b])
                {
                    violations.Add(new DiagramConstraintViolation(DiagramConstraint.UInjective, a, b, U[a]));
                }
            }
        }

        for (int a = 0; a < Size0; a++)
        {
            for (int b = a + 1; b < Size0; b++)
            {
                if (V[a] == V[b])
                {
                    violations.Add(new DiagramConstraintViolation(DiagramConstraint.VInjective, a, b, V[a]));
                }
            }
        }

        for (int a = 0; a < Size0; a++)
        {
            for (int b = 0; b < Size0; b++)
            {
                if (U[a] == V[b])
                {
                    violations.Add(new DiagramConstraintViolation(DiagramConstraint.DisjointImages, a, b, U[a]));
                }
            }
        }

        return violations;
    }

    /// <summary>Enumerates every well-formed diagram with <c>|X0| ≤ maxSize0</c> and <c>|X1| ≤ maxSize1</c>.</summary>
    /// <param name="maxSize0">The largest size of <c>X0</c>.</param>
    /// <param name="maxSize1">The largest size of <c>X1</c>.</param>
    /// <returns>All such diagrams, each once.</returns>
    public static IEnumerable<IntervalDiagram> EnumerateAll(int maxSize0, int maxSize1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxSize0);
        ArgumentOutOfRangeException.ThrowIfNegative(maxSize1);
        for (int n0 = 0; n0 <= maxSize0; n0++)
        {
            for (int n1 = 0; n1 <= maxSize1; n1++)
            {
                foreach (int[] u in FiniteFunctions.All(n0, n1))
                {
                    foreach (int[] v in FiniteFunctions.All(n0, n1))
                    {
                        yield return new IntervalDiagram(n0, n1, u, v);
                    }
                }
            }
        }
    }
}

/// <summary>A condition in the definition of the category <c>C</c> (p. 11).</summary>
public enum DiagramConstraint
{
    /// <summary><c>u = Xσ</c> is injective.</summary>
    UInjective,

    /// <summary><c>v = Xτ</c> is injective.</summary>
    VInjective,

    /// <summary>The images of <c>u</c> and <c>v</c> are disjoint.</summary>
    DisjointImages,
}

/// <summary>One violation of a condition defining <c>C</c>.</summary>
/// <param name="Constraint">The violated condition.</param>
/// <param name="First">The first element of <c>X0</c>: <c>a</c>.</param>
/// <param name="Second">The second element of <c>X0</c>: <c>a'</c> (for disjointness, the element whose <c>v</c>-image is shared).</param>
/// <param name="Image">The shared element of <c>X1</c>.</param>
public sealed record DiagramConstraintViolation(DiagramConstraint Constraint, int First, int Second, int Image);

/// <summary>Enumeration of all functions between finite sets <c>{0 … n−1} → {0 … m−1}</c>, as arrays.</summary>
internal static class FiniteFunctions
{
    public static IEnumerable<int[]> All(int domainSize, int codomainSize)
    {
        if (domainSize == 0)
        {
            yield return [];
            yield break;
        }

        if (codomainSize == 0)
        {
            yield break;
        }

        int[] current = new int[domainSize];
        while (true)
        {
            yield return (int[])current.Clone();
            int position = 0;
            while (position < domainSize && current[position] == codomainSize - 1)
            {
                current[position] = 0;
                position++;
            }

            if (position == domainSize)
            {
                yield break;
            }

            current[position]++;
        }
    }
}

/// <summary>
/// The category <c>A = (0 ⇉ 1)</c>, Freyd's module <c>M : A ⇸ A</c> as transcribed in the RCDS-002 record from Example 2.4 and
/// diagram (20) of Leinster (arXiv v2, p. 16), and finite checks for obligation G1. Element indices:
/// <c>M(0,0) = {id}</c> (index 0); <c>M(0,1) = {0, ½, 1}</c> (indices 0, 1, 2); <c>M(1,0) = ∅</c>;
/// <c>M(1,1) = {[0,½], [½,1]}</c> (indices 0, 1). The names are labels, not numbers.
/// </summary>
public static class FreydSystem
{
    /// <summary>Every arrow of <c>A</c>.</summary>
    public static IReadOnlyList<IntervalArrow> Arrows { get; } =
        [IntervalArrow.Identity0, IntervalArrow.Identity1, IntervalArrow.Sigma, IntervalArrow.Tau];

    /// <summary>The domain of an arrow of <c>A</c>.</summary>
    /// <param name="arrow">The arrow.</param>
    /// <returns>0 or 1.</returns>
    public static int Domain(IntervalArrow arrow)
    {
        return arrow == IntervalArrow.Identity1 ? 1 : 0;
    }

    /// <summary>The codomain of an arrow of <c>A</c>.</summary>
    /// <param name="arrow">The arrow.</param>
    /// <returns>0 or 1.</returns>
    public static int Codomain(IntervalArrow arrow)
    {
        return arrow == IntervalArrow.Identity0 ? 0 : 1;
    }

    /// <summary>The identity arrow of an object.</summary>
    /// <param name="objectIndex">0 or 1.</param>
    /// <returns>The identity.</returns>
    public static IntervalArrow Identity(int objectIndex)
    {
        return objectIndex == 0 ? IntervalArrow.Identity0 : IntervalArrow.Identity1;
    }

    /// <summary>
    /// The composite <c>second ∘ first</c> in <c>A</c>, or <see langword="null"/> when the arrows are not composable. Besides
    /// identities, <c>A</c> has no composites (p. 16), so every defined composite involves an identity.
    /// </summary>
    /// <param name="second">The arrow applied second.</param>
    /// <param name="first">The arrow applied first.</param>
    /// <returns>The composite, if defined.</returns>
    public static IntervalArrow? Compose(IntervalArrow second, IntervalArrow first)
    {
        if (Domain(second) != Codomain(first))
        {
            return null;
        }

        if (first == Identity(Domain(first)))
        {
            return second;
        }

        // first is σ or τ, so cod(first) = 1 = dom(second); the only arrow out of 1 is its identity.
        return first;
    }

    /// <summary>The size of <c>M(b, a)</c>.</summary>
    /// <param name="b">The source type <c>b</c> (contravariant variable).</param>
    /// <param name="a">The target <c>a</c> (covariant variable).</param>
    /// <returns>The number of sectors of type <c>b</c> in <c>a</c>.</returns>
    public static int ModuleSize(int b, int a)
    {
        return (b, a) switch
        {
            (0, 0) => 1,
            (0, 1) => 3,
            (1, 0) => 0,
            _ => 2,
        };
    }

    /// <summary>The name of a sector, as printed on p. 16.</summary>
    /// <param name="b">The type <c>b</c>.</param>
    /// <param name="a">The target <c>a</c>.</param>
    /// <param name="index">The element index in <c>M(b, a)</c>.</param>
    /// <returns>The printed name.</returns>
    public static string SectorName(int b, int a, int index)
    {
        return (b, a, index) switch
        {
            (0, 0, 0) => "id",
            (0, 1, 0) => "0",
            (0, 1, 1) => "1/2",
            (0, 1, 2) => "1",
            (1, 1, 0) => "[0,1/2]",
            (1, 1, 1) => "[1/2,1]",
            _ => throw new ArgumentOutOfRangeException(nameof(index), "No such sector."),
        };
    }

    /// <summary>
    /// The covariant action <c>f · m</c> of <c>f : a → a'</c> on <c>m ∈ M(b, a)</c>, per diagram (20): <c>σ · id = 0</c>,
    /// <c>τ · id = 1</c>; identities act trivially; the action on <c>M(1, 0) = ∅</c> is the empty function.
    /// </summary>
    /// <param name="arrow">The arrow <c>f</c>.</param>
    /// <param name="b">The type <c>b</c> of the sector.</param>
    /// <param name="sector">The index of <c>m</c> in <c>M(b, dom f)</c>.</param>
    /// <returns>The index of <c>f · m</c> in <c>M(b, cod f)</c>.</returns>
    public static int ActCovariant(IntervalArrow arrow, int b, int sector)
    {
        CheckSector(b, Domain(arrow), sector);
        return arrow switch
        {
            IntervalArrow.Sigma => 0,
            IntervalArrow.Tau => 2,
            IntervalArrow.Identity0 or IntervalArrow.Identity1 => sector,
            _ => throw new ArgumentOutOfRangeException(nameof(arrow)),
        };
    }

    /// <summary>
    /// The contravariant action <c>m · g</c> of <c>g : b' → b</c> on <c>m ∈ M(b, a)</c>, per diagram (20): <c>−·σ</c> is
    /// <i>inf</i> and <c>−·τ</c> is <i>sup</i> on <c>M(1, 1)</c>; identities act trivially; the action on <c>M(1, 0) = ∅</c> is empty.
    /// </summary>
    /// <param name="arrow">The arrow <c>g</c>.</param>
    /// <param name="a">The target <c>a</c> of the sector.</param>
    /// <param name="sector">The index of <c>m</c> in <c>M(cod g, a)</c>.</param>
    /// <returns>The index of <c>m · g</c> in <c>M(dom g, a)</c>.</returns>
    public static int ActContravariant(IntervalArrow arrow, int a, int sector)
    {
        CheckSector(Codomain(arrow), a, sector);
        return arrow switch
        {
            // [0,1/2]·σ = 0, [1/2,1]·σ = 1/2.
            IntervalArrow.Sigma => sector == 0 ? 0 : 1,

            // [0,1/2]·τ = 1/2, [1/2,1]·τ = 1.
            IntervalArrow.Tau => sector == 0 ? 1 : 2,
            IntervalArrow.Identity0 or IntervalArrow.Identity1 => sector,
            _ => throw new ArgumentOutOfRangeException(nameof(arrow)),
        };
    }

    /// <summary>The functor <c>M(b, −) : A → Set</c> as a finite diagram (used for nondegeneracy, Definition 2.7).</summary>
    /// <param name="b">0 or 1.</param>
    /// <returns>The diagram <c>M(b,0) ⇉ M(b,1)</c> given by <c>σ·−</c> and <c>τ·−</c>.</returns>
    public static IntervalDiagram CovariantSlice(int b)
    {
        int n0 = ModuleSize(b, 0);
        int[] u = Enumerable.Range(0, n0).Select(m => ActCovariant(IntervalArrow.Sigma, b, m)).ToArray();
        int[] v = Enumerable.Range(0, n0).Select(m => ActCovariant(IntervalArrow.Tau, b, m)).ToArray();
        return new IntervalDiagram(n0, ModuleSize(b, 1), u, v);
    }

    /// <summary>
    /// Checks that <c>M</c> is a functor <c>A^op × A → Set</c>: both actions are well typed, identities act trivially, each action
    /// respects every defined composite of <c>A</c>, and the two actions commute: <c>(f · m) · g = f · (m · g)</c>.
    /// </summary>
    /// <returns>The number of equations checked, or a description of the first failure.</returns>
    public static (bool Holds, int EquationsChecked, string? Failure) CheckModuleLaws()
    {
        int checkedCount = 0;
        foreach (int b in new[] { 0, 1 })
        {
            foreach (int a in new[] { 0, 1 })
            {
                for (int m = 0; m < ModuleSize(b, a); m++)
                {
                    checkedCount += 2;
                    if (ActCovariant(Identity(a), b, m) != m || ActContravariant(Identity(b), a, m) != m)
                    {
                        return (false, checkedCount, $"identity law fails at M({b},{a}) element {m}");
                    }
                }
            }
        }

        foreach (IntervalArrow first in Arrows)
        {
            foreach (IntervalArrow second in Arrows)
            {
                IntervalArrow? composite = Compose(second, first);
                if (composite is null)
                {
                    continue;
                }

                foreach (int b in new[] { 0, 1 })
                {
                    for (int m = 0; m < ModuleSize(b, Domain(first)); m++)
                    {
                        checkedCount++;
                        int stepwise = ActCovariant(second, b, ActCovariant(first, b, m));
                        if (stepwise != ActCovariant(composite.Value, b, m))
                        {
                            return (false, checkedCount, $"covariant composition fails for {second}∘{first}");
                        }
                    }
                }

                foreach (int a in new[] { 0, 1 })
                {
                    for (int m = 0; m < ModuleSize(Codomain(second), a); m++)
                    {
                        // Contravariant: m · (second ∘ first) = (m · second) · first.
                        checkedCount++;
                        int stepwise = ActContravariant(first, a, ActContravariant(second, a, m));
                        if (stepwise != ActContravariant(composite.Value, a, m))
                        {
                            return (false, checkedCount, $"contravariant composition fails for {second}∘{first}");
                        }
                    }
                }
            }
        }

        foreach (IntervalArrow f in Arrows)
        {
            foreach (IntervalArrow g in Arrows)
            {
                // m ∈ M(cod g, dom f); f · (m · g) and (f · m) · g both lie in M(dom g, cod f).
                for (int m = 0; m < ModuleSize(Codomain(g), Domain(f)); m++)
                {
                    checkedCount++;
                    int left = ActCovariant(f, Domain(g), ActContravariant(g, Domain(f), m));
                    int right = ActContravariant(g, Codomain(f), ActCovariant(f, Codomain(g), m));
                    if (left != right)
                    {
                        return (false, checkedCount, $"interchange fails for f={f}, g={g}, m={m}");
                    }
                }
            }
        }

        return (true, checkedCount, null);
    }

    /// <summary>
    /// Counts the objects and arrows of the category of elements <c>E(M(−, a))</c> (Definition 2.6, p. 17). Objects are pairs
    /// <c>(b, m)</c> with <c>m ∈ M(b, a)</c>; an arrow <c>(b', m') → (b, m)</c> is <c>g : b' → b</c> with <c>m · g = m'</c>.
    /// </summary>
    /// <param name="a">0 or 1.</param>
    /// <returns>The numbers of objects and arrows.</returns>
    public static (int Objects, int Arrows) CategoryOfElementsSize(int a)
    {
        int objects = ModuleSize(0, a) + ModuleSize(1, a);
        int arrows = Arrows.Sum(g => ModuleSize(Codomain(g), a));
        return (objects, arrows);
    }

    /// <summary>
    /// Checks conditions ND1 and ND2 of Leinster §4 (pp. 20–21) for a finite functor <c>X : A → Set</c> by exhaustive search
    /// over the arrows of <c>A</c>. Theorem 4.11 (statement read, proof not checked) says these conditions characterize nondegeneracy.
    /// </summary>
    /// <param name="x">The functor.</param>
    /// <returns>Whether ND1 and ND2 hold, with the first failing instance if not.</returns>
    public static (bool Nd1, bool Nd2, string? Failure) CheckNondegeneracyConditions(IntervalDiagram x)
    {
        ArgumentNullException.ThrowIfNull(x);
        if (!x.IsWellFormed)
        {
            throw new ArgumentException("The diagram must be well formed.", nameof(x));
        }

        string? failure = null;
        bool nd1 = true;
        foreach (IntervalArrow f in Arrows)
        {
            foreach (IntervalArrow fPrime in Arrows)
            {
                if (Codomain(f) != Codomain(fPrime))
                {
                    continue;
                }

                for (int e = 0; e < x.Size(Domain(f)); e++)
                {
                    for (int ePrime = 0; ePrime < x.Size(Domain(fPrime)); ePrime++)
                    {
                        if (x.Apply(f, e) != x.Apply(fPrime, ePrime) || HasSquare(x, f, fPrime, e, ePrime))
                        {
                            continue;
                        }

                        nd1 = false;
                        failure ??= $"ND1 fails for f={f}, f'={fPrime}, x={e}, x'={ePrime}";
                    }
                }
            }
        }

        bool nd2 = true;
        foreach (IntervalArrow f in Arrows)
        {
            foreach (IntervalArrow fPrime in Arrows)
            {
                if (Domain(f) != Domain(fPrime) || Codomain(f) != Codomain(fPrime))
                {
                    continue;
                }

                for (int e = 0; e < x.Size(Domain(f)); e++)
                {
                    if (x.Apply(f, e) != x.Apply(fPrime, e) || HasFork(x, f, fPrime, e))
                    {
                        continue;
                    }

                    nd2 = false;
                    failure ??= $"ND2 fails for f={f}, f'={fPrime}, x={e}";
                }
            }
        }

        return (nd1, nd2, failure);
    }

    private static bool HasSquare(IntervalDiagram x, IntervalArrow f, IntervalArrow fPrime, int e, int ePrime)
    {
        foreach (IntervalArrow g in Arrows)
        {
            foreach (IntervalArrow gPrime in Arrows)
            {
                if (Domain(g) != Domain(gPrime) || Codomain(g) != Domain(f) || Codomain(gPrime) != Domain(fPrime))
                {
                    continue;
                }

                if (Compose(f, g) != Compose(fPrime, gPrime))
                {
                    continue;
                }

                for (int z = 0; z < x.Size(Domain(g)); z++)
                {
                    if (x.Apply(g, z) == e && x.Apply(gPrime, z) == ePrime)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static bool HasFork(IntervalDiagram x, IntervalArrow f, IntervalArrow fPrime, int e)
    {
        foreach (IntervalArrow g in Arrows)
        {
            if (Codomain(g) != Domain(f) || Compose(f, g) != Compose(fPrime, g))
            {
                continue;
            }

            for (int z = 0; z < x.Size(Domain(g)); z++)
            {
                if (x.Apply(g, z) == e)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static void CheckSector(int b, int a, int sector)
    {
        if (sector < 0 || sector >= ModuleSize(b, a))
        {
            throw new ArgumentOutOfRangeException(nameof(sector), $"M({b},{a}) has no element {sector}.");
        }
    }
}
