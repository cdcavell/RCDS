namespace RCDS.Core.Rcds003;

/// <summary>
/// The finite functor-law checks for <c>P</c> on one composable pair <c>f : X → Y</c>, <c>g : Y → Z</c> of finite
/// functions (record P1). Every equation is decided by comparing whole value tables with the same source and target.
/// </summary>
/// <param name="F">The function <c>f : X → Y</c>.</param>
/// <param name="G">The function <c>g : Y → Z</c>.</param>
/// <param name="Composite">The composite <c>g ∘ f : X → Z</c>.</param>
/// <param name="MapF">The arrow assignment <c>P(f) : P(X) → P(Y)</c>.</param>
/// <param name="MapG">The arrow assignment <c>P(g) : P(Y) → P(Z)</c>.</param>
/// <param name="MapOfComposite">The function <c>P(g ∘ f) : P(X) → P(Z)</c>.</param>
/// <param name="CompositeOfMaps">The function <c>P(g) ∘ P(f) : P(X) → P(Z)</c>.</param>
/// <param name="PreservesComposition">Whether <c>P(g ∘ f) = P(g) ∘ P(f)</c>.</param>
/// <param name="PreservesIdentityOnX">Whether <c>P(id_X) = id_P(X)</c>.</param>
/// <param name="PreservesIdentityOnY">Whether <c>P(id_Y) = id_P(Y)</c>.</param>
/// <param name="PreservesIdentityOnZ">Whether <c>P(id_Z) = id_P(Z)</c>.</param>
/// <param name="ProjectionsCommute">
/// Whether <c>π₁ ∘ P(f) = f ∘ π₁</c> and <c>π₂ ∘ P(f) = f ∘ π₂</c>, so that <c>P(f)</c> is the pairing
/// <c>⟨f ∘ π₁, f ∘ π₂⟩</c> named in the P1 derivation.
/// </param>
public sealed record FunctorLawCheck(
    FiniteFunction F,
    FiniteFunction G,
    FiniteFunction Composite,
    FiniteFunction MapF,
    FiniteFunction MapG,
    FiniteFunction MapOfComposite,
    FiniteFunction CompositeOfMaps,
    bool PreservesComposition,
    bool PreservesIdentityOnX,
    bool PreservesIdentityOnY,
    bool PreservesIdentityOnZ,
    bool ProjectionsCommute)
{
    /// <summary>Whether every checked equation holds.</summary>
    public bool AllHold =>
        PreservesComposition && PreservesIdentityOnX && PreservesIdentityOnY && PreservesIdentityOnZ && ProjectionsCommute;
}

/// <summary>Runs <see cref="FunctorLawCheck"/> for <c>P</c>.</summary>
public static class FunctorLaws
{
    /// <summary>Checks the functor laws of <c>P</c> on the composable pair <paramref name="f"/>, <paramref name="g"/>.</summary>
    /// <param name="f">The function <c>f : X → Y</c>.</param>
    /// <param name="g">The function <c>g : Y → Z</c>, whose source is the target of <paramref name="f"/>.</param>
    /// <returns>The check.</returns>
    /// <exception cref="ArgumentException">The functions are not composable.</exception>
    public static FunctorLawCheck Check(FiniteFunction f, FiniteFunction g)
    {
        ArgumentNullException.ThrowIfNull(f);
        ArgumentNullException.ThrowIfNull(g);

        FiniteFunction composite = f.Then(g);
        FiniteFunction mapF = ProductFunctor.Map(f);
        FiniteFunction mapG = ProductFunctor.Map(g);
        FiniteFunction mapOfComposite = ProductFunctor.Map(composite);
        FiniteFunction compositeOfMaps = mapF.Then(mapG);

        bool projectionsCommute =
            mapF.Then(ProductFunctor.FirstProjection(f.TargetSize))
                .Equals(ProductFunctor.FirstProjection(f.SourceSize).Then(f))
            && mapF.Then(ProductFunctor.SecondProjection(f.TargetSize))
                .Equals(ProductFunctor.SecondProjection(f.SourceSize).Then(f));

        return new FunctorLawCheck(
            f,
            g,
            composite,
            mapF,
            mapG,
            mapOfComposite,
            compositeOfMaps,
            mapOfComposite.Equals(compositeOfMaps),
            PreservesIdentity(f.SourceSize),
            PreservesIdentity(f.TargetSize),
            PreservesIdentity(g.TargetSize),
            projectionsCommute);
    }

    /// <summary>Whether <c>P(id_X) = id_P(X)</c> for a set <c>X</c> of size <paramref name="size"/>.</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <returns>The outcome of the comparison.</returns>
    public static bool PreservesIdentity(int size) =>
        ProductFunctor.Map(FiniteFunction.Identity(size)).Equals(FiniteFunction.Identity(ProductFunctor.ObjectSize(size)));
}
