using RCDS.Core.Rcds003;

namespace RCDS.Core.Tests.Rcds003;

/// <summary>
/// Finite checks for RCDS-003 P2, P3 and P6 and validation cases 3 and 4: morphisms out of the empty algebra and into
/// the one-point coalgebra, and the missing morphisms that rule out a canonical fixed point.
/// </summary>
/// <remarks>
/// Each census quantifies over all functions between two given finite carriers only. Initiality and terminality
/// quantify over every algebra or coalgebra, including infinite ones, so these tests illustrate P2 and P3 on small
/// carriers and do not prove them.
/// </remarks>
public sealed class AlgebraTests
{
    [Fact]
    public void P2_TheEmptyAlgebra_HasExactlyOneMorphismToEveryAlgebraOnCarriersOfSizeAtMostTwo()
    {
        FiniteAlgebra empty = Algebras.EmptyAlgebra();
        int algebras = 0;
        for (int size = 0; size <= 2; size++)
        {
            foreach (FiniteFunction structure in FiniteFunction.All(size * size, size))
            {
                MorphismCensus census = Algebras.AlgebraMorphisms(empty, new FiniteAlgebra(structure));

                Assert.True(census.HasExactlyOneMorphism);
                Assert.Equal(0, census.Morphisms[0].SourceSize);
                algebras++;
            }
        }

        // 1 (empty) + 1^1 + 2^4 algebra structures.
        Assert.Equal(18, algebras);
    }

    [Fact]
    public void P3_EveryCoalgebraOnCarriersOfSizeAtMostTwo_HasExactlyOneMorphismToTheOnePointCoalgebra()
    {
        FiniteCoalgebra one = Algebras.OnePointCoalgebra();
        int coalgebras = 0;
        for (int size = 0; size <= 2; size++)
        {
            foreach (FiniteFunction structure in FiniteFunction.All(size, size * size))
            {
                MorphismCensus census = Algebras.CoalgebraMorphisms(new FiniteCoalgebra(structure), one);

                Assert.True(census.HasExactlyOneMorphism);
                Assert.All(census.Morphisms[0].Values, value => Assert.Equal(0, value));
                coalgebras++;
            }
        }

        // 1 (empty) + 1^1 + 4^2 coalgebra structures.
        Assert.Equal(18, coalgebras);
    }

    [Fact]
    public void ValidationCase3_FirstProjectionAlgebra_ReceivesOnlyTheEmptyFunction()
    {
        // ({x, y}, pi_1) with x = 0, y = 1: pi_1 is not injective.
        var algebra = new FiniteAlgebra(ProductFunctor.FirstProjection(2));
        Assert.False(algebra.Structure.IsInjective);

        MorphismCensus census = Algebras.AlgebraMorphisms(Algebras.EmptyAlgebra(), algebra);

        Assert.Single(census.Checks);
        Assert.True(census.HasExactlyOneMorphism);
        Assert.Equal(new FiniteFunction(0, 2, []), census.Morphisms[0]);
    }

    [Fact]
    public void ValidationCase3_DiagonalCoalgebra_HasOnlyTheConstantMorphismToOnePoint()
    {
        // ({x, y}, d) with d(u) = (u, u): (0,0) is pair 0 and (1,1) is pair 3 of P({0, 1}); d is not surjective.
        var coalgebra = new FiniteCoalgebra(new FiniteFunction(2, 4, [0, 3]));
        Assert.False(coalgebra.Structure.IsSurjective);

        MorphismCensus census = Algebras.CoalgebraMorphisms(coalgebra, Algebras.OnePointCoalgebra());

        Assert.Single(census.Checks);
        Assert.Equal(new FiniteFunction(2, 1, [0, 0]), census.Morphisms.Single());
    }

    [Fact]
    public void ValidationCase3_EmptyCoalgebra_HasOnlyTheEmptyMorphismToOnePoint()
    {
        var empty = new FiniteCoalgebra(FiniteFunction.Identity(0));

        MorphismCensus census = Algebras.CoalgebraMorphisms(empty, Algebras.OnePointCoalgebra());

        Assert.Equal(new FiniteFunction(0, 1, []), census.Morphisms.Single());
    }

    [Fact]
    public void P6_OnePointAlgebra_HasNoMorphismToTheEmptyAlgebra()
    {
        // (1, t^-1): t^-1 sends the single pair (*, *) to *, so the structure is the identity on a 1-element set.
        var onePointAlgebra = new FiniteAlgebra(FiniteFunction.Identity(1));

        MorphismCensus census = Algebras.AlgebraMorphisms(onePointAlgebra, Algebras.EmptyAlgebra());

        Assert.Empty(census.Checks);
        Assert.Empty(census.Morphisms);
        Assert.False(census.HasExactlyOneMorphism);
    }

    [Fact]
    public void P6_OnePointCoalgebra_HasNoMorphismToTheEmptyCoalgebra()
    {
        var emptyCoalgebra = new FiniteCoalgebra(FiniteFunction.Identity(0));

        MorphismCensus census = Algebras.CoalgebraMorphisms(Algebras.OnePointCoalgebra(), emptyCoalgebra);

        Assert.Empty(census.Morphisms);
    }

    [Fact]
    public void CheckAlgebraMorphism_ReportsBothSidesAtEveryInput()
    {
        // On ({0, 1}, pi_1), id and the swap are morphisms, since h(pi_1(u, v)) = h(u) = pi_1(h(u), h(v)).
        var algebra = new FiniteAlgebra(ProductFunctor.FirstProjection(2));
        var target = new FiniteAlgebra(ProductFunctor.SecondProjection(2));

        MorphismCheck identity = Algebras.CheckAlgebraMorphism(algebra, algebra, FiniteFunction.Identity(2));
        MorphismCheck swap = Algebras.CheckAlgebraMorphism(algebra, algebra, new FiniteFunction(2, 2, [1, 0]));
        MorphismCheck identityToSecond = Algebras.CheckAlgebraMorphism(algebra, target, FiniteFunction.Identity(2));

        Assert.True(identity.IsMorphism);
        Assert.Equal(4, identity.Rows.Count);
        Assert.True(swap.IsMorphism);

        // id from ({0, 1}, pi_1) to ({0, 1}, pi_2): id o pi_1 and pi_2 o P(id) differ at (0, 1) (pair 1) and (1, 0) (pair 2).
        Assert.False(identityToSecond.IsMorphism);
        Assert.Equal([1, 2], identityToSecond.Rows.Where(row => !row.Holds).Select(row => row.Input));
    }

    [Fact]
    public void StructureMaps_MustBeTyped()
    {
        Assert.Throws<ArgumentException>(() => new FiniteAlgebra(new FiniteFunction(2, 2, [0, 1])));
        Assert.Throws<ArgumentException>(() => new FiniteCoalgebra(new FiniteFunction(2, 2, [0, 1])));
        Assert.Throws<ArgumentException>(() =>
            Algebras.CheckAlgebraMorphism(Algebras.EmptyAlgebra(), Algebras.EmptyAlgebra(), new FiniteFunction(0, 1, [])));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Algebras.AlgebraMorphisms(
                new FiniteAlgebra(FiniteFunction.Constant(25, 5, 0)),
                Algebras.EmptyAlgebra()));
    }
}
