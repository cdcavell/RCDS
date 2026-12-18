using RCDS.Core.Rcds002;

namespace RCDS.Core.Tests.Rcds002;

/// <summary>
/// Checks for the small RCDS-002 engine helpers added for the laboratory specimen (issue #140): the itemized constraint report
/// for the category C, invertibility of a finite coalgebra structure map and the per-square detail of a candidate map of
/// complexes. Each helper is compared with the existing predicate it refines; none adds a mathematical claim.
/// </summary>
public sealed class LaboratorySupportTests
{
    private static Sector Family29(int k) => k == 1 ? Sector.PointHalf : Sector.Id;

    private static Sector Family30(int k) => k == 1 ? Sector.Upper : Sector.Lower;

    [Fact]
    public void ConstraintViolations_AreEmptyExactlyForObjectsOfC()
    {
        int count = 0;
        foreach (IntervalDiagram x in IntervalDiagram.EnumerateAll(3, 3))
        {
            Assert.Equal(x.IsInC, x.ConstraintViolations().Count == 0);
            count++;
        }

        Assert.True(count > 0);
    }

    [Fact]
    public void ConstraintViolations_NameTheFailingElements()
    {
        // T = ({⋆} ⇉ {⋆}): u(⋆) = v(⋆) = ⋆, so only disjointness fails.
        DiagramConstraintViolation collapse = Assert.Single(new IntervalDiagram(1, 1, [0], [0]).ConstraintViolations());
        Assert.Equal(new DiagramConstraintViolation(DiagramConstraint.DisjointImages, 0, 0, 0), collapse);

        // u(0) = u(1) = 0; v is injective with image {1, 2}.
        DiagramConstraintViolation shared = Assert.Single(new IntervalDiagram(2, 3, [0, 0], [1, 2]).ConstraintViolations());
        Assert.Equal(new DiagramConstraintViolation(DiagramConstraint.UInjective, 0, 1, 0), shared);

        IReadOnlyList<DiagramConstraintViolation> both = new IntervalDiagram(2, 2, [0, 1], [1, 1]).ConstraintViolations();
        Assert.Equal(
            [
                new DiagramConstraintViolation(DiagramConstraint.VInjective, 0, 1, 1),
                new DiagramConstraintViolation(DiagramConstraint.DisjointImages, 1, 0, 1),
                new DiagramConstraintViolation(DiagramConstraint.DisjointImages, 1, 1, 1),
            ],
            both);
    }

    [Fact]
    public void ConstraintViolations_RejectMalformedDiagrams()
    {
        Assert.Throws<InvalidOperationException>(() => new IntervalDiagram(1, 2, [0], [2]).ConstraintViolations());
    }

    [Fact]
    public void IsInvertible_HoldsOnlyOnTheEmptyObjectInTheBoundedCensus()
    {
        int coalgebras = 0;
        var invertible = new List<FiniteCoalgebra>();
        foreach (IntervalDiagram carrier in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            foreach (FiniteCoalgebra coalgebra in FiniteCoalgebra.EnumerateAll(carrier))
            {
                coalgebras++;
                if (coalgebra.IsInvertible)
                {
                    invertible.Add(coalgebra);
                }
            }
        }

        Assert.Equal(5047, coalgebras);
        FiniteCoalgebra only = Assert.Single(invertible);
        Assert.Equal((0, 0), (only.Carrier.Size0, only.Carrier.Size1));
    }

    [Fact]
    public void IsInvertible_IsUndefinedForAMalformedStructureMap()
    {
        var carrier = new IntervalDiagram(0, 1, [], []);
        var invalid = new FiniteCoalgebra(carrier, GluingAndTensor.Glue(carrier), [], [5]);

        Assert.Throws<InvalidOperationException>(() => invalid.IsInvertible);
    }

    [Fact]
    public void ComplexMapSquares_ShowBothSidesOfTheSourceConnectingSquares()
    {
        IReadOnlyList<ComplexSquare> squares = SectorComplexes.ComplexMapSquares(Family29, Family30, _ => IntervalArrow.Sigma, 3);

        Assert.Equal(3, squares.Count);
        Assert.All(squares, square => Assert.True(square.Commutes));

        // k = 1: [½,1] · σ = ½ = id₁ · ½; k ≥ 2: [0,½] · σ = 0 = σ · id.
        Assert.Equal((Sector.PointHalf, Sector.PointHalf), (squares[0].Left, squares[0].Right));
        Assert.Equal((Sector.Point0, Sector.Point0), (squares[1].Left, squares[1].Right));
        Assert.Equal(IntervalArrow.Identity1, squares[0].Previous);
        Assert.Equal(IntervalArrow.Sigma, squares[1].Previous);
    }

    [Fact]
    public void ComplexMapSquares_ReportAFailingSquareAndStopAtAnIllTypedOne()
    {
        IReadOnlyList<ComplexSquare> wrong = SectorComplexes.ComplexMapSquares(Family29, Family30, _ => IntervalArrow.Tau, 2);
        Assert.Equal(2, wrong.Count);
        Assert.True(wrong[0].IsTyped);
        Assert.False(wrong[0].Commutes);

        // [½,1] · τ = 1, but id₁ · ½ = ½.
        Assert.Equal((Sector.Point1, Sector.PointHalf), (wrong[0].Left, wrong[0].Right));
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family30, _ => IntervalArrow.Tau, 2));

        // id₀ cannot be f₁ when m₁ = ½ has type 0 but m'₁ = [½,1] has type 1.
        IReadOnlyList<ComplexSquare> untyped = SectorComplexes.ComplexMapSquares(Family29, Family30, _ => IntervalArrow.Identity0, 4);
        ComplexSquare first = Assert.Single(untyped);
        Assert.False(first.IsTyped);
        Assert.Null(first.Left);
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family30, _ => IntervalArrow.Identity0, 4));
    }
}
