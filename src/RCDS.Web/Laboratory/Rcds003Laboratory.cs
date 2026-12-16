using System.Numerics;
using RCDS.Core.Rcds003;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Runs the RCDS-003 laboratory calculations (laboratory Stage 4, issue #105) through the shared RCDS.Core component
/// <c>RCDS.Core.Rcds003</c>: <see cref="ProductFunctor"/>, <see cref="FunctorLaws"/>, <see cref="Algebras"/>,
/// <see cref="FiniteFixedPoints"/> and <see cref="CantorPairing"/>. This class only arranges inputs and outputs for
/// display; it holds no state and makes no categorical decision of its own.
/// </summary>
/// <remarks>
/// Finite demonstrations only. Initiality, terminality, canonicality and bijectivity on ℕ quantify over infinitely
/// many objects or inputs; the record argues them and these calculations do not establish them. Callers pass inputs
/// already checked by <see cref="Rcds003InputParser"/>.
/// </remarks>
public static class Rcds003Laboratory
{
    /// <summary>The accepted values of the morphism explorer's kind field.</summary>
    public static IReadOnlyList<string> Kinds { get; } = ["algebra", "coalgebra"];

    /// <summary>Checks the functor laws of <c>P</c> on <c>f : X → Y</c> and <c>g : Y → Z</c> (P1).</summary>
    /// <param name="f">The function <c>f</c>.</param>
    /// <param name="g">The function <c>g</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds003FunctorResult Functor(FiniteFunction f, FiniteFunction g)
    {
        FunctorLawCheck check = FunctorLaws.Check(f, g);
        int x = f.SourceSize;
        int y = f.TargetSize;
        int z = g.TargetSize;
        List<Rcds003FunctorRow> rows =
        [
            .. ProductFunctor.Pairs(x).Select((pair, index) => new Rcds003FunctorRow(
                pair,
                ProductFunctor.PairAt(y, check.MapF.Apply(index)),
                ProductFunctor.PairAt(z, check.MapOfComposite.Apply(index)),
                ProductFunctor.PairAt(z, check.CompositeOfMaps.Apply(index)))),
        ];

        return new Rcds003FunctorResult(x, y, z, check, rows);
    }

    /// <summary>Takes the census of algebra morphisms between two finite algebras, and checks an optional candidate.</summary>
    /// <param name="source">The source structure map <c>a : P(A) → A</c>.</param>
    /// <param name="target">The target structure map <c>a' : P(A') → A'</c>.</param>
    /// <param name="candidate">An optional candidate <c>h : A → A'</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds003MorphismResult AlgebraMorphisms(FiniteFunction source, FiniteFunction target, FiniteFunction? candidate)
    {
        var sourceAlgebra = new FiniteAlgebra(source);
        var targetAlgebra = new FiniteAlgebra(target);
        MorphismCensus census = Algebras.AlgebraMorphisms(sourceAlgebra, targetAlgebra);
        MorphismCheck? check = candidate is null ? null : Algebras.CheckAlgebraMorphism(sourceAlgebra, targetAlgebra, candidate);
        int a = sourceAlgebra.CarrierSize;

        return new Rcds003MorphismResult(
            true,
            a,
            targetAlgebra.CarrierSize,
            AlgebraTable(source),
            AlgebraTable(target),
            source.IsBijective,
            target.IsBijective,
            census,
            CensusRows(census),
            check,
            check is null
                ? []
                : [.. check.Rows.Select(row => new Rcds003CompatibilityRow(
                    ProductFunctor.PairAt(a, row.Input).ToString(),
                    Element(row.Left),
                    Element(row.Right),
                    row.Holds))]);
    }

    /// <summary>Takes the census of coalgebra morphisms between two finite coalgebras, and checks an optional candidate.</summary>
    /// <param name="source">The source structure map <c>b : B → P(B)</c>.</param>
    /// <param name="target">The target structure map <c>b' : B' → P(B')</c>.</param>
    /// <param name="candidate">An optional candidate <c>k : B → B'</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds003MorphismResult CoalgebraMorphisms(FiniteFunction source, FiniteFunction target, FiniteFunction? candidate)
    {
        var sourceCoalgebra = new FiniteCoalgebra(source);
        var targetCoalgebra = new FiniteCoalgebra(target);
        MorphismCensus census = Algebras.CoalgebraMorphisms(sourceCoalgebra, targetCoalgebra);
        MorphismCheck? check = candidate is null ? null : Algebras.CheckCoalgebraMorphism(sourceCoalgebra, targetCoalgebra, candidate);
        int b = targetCoalgebra.CarrierSize;

        return new Rcds003MorphismResult(
            false,
            sourceCoalgebra.CarrierSize,
            b,
            CoalgebraTable(source),
            CoalgebraTable(target),
            source.IsBijective,
            target.IsBijective,
            census,
            CensusRows(census),
            check,
            check is null
                ? []
                : [.. check.Rows.Select(row => new Rcds003CompatibilityRow(
                    Element(row.Input),
                    ProductFunctor.PairAt(b, row.Left).ToString(),
                    ProductFunctor.PairAt(b, row.Right).ToString(),
                    row.Holds))]);
    }

    /// <summary>Runs the finite fixed-point census for <c>|X| = size</c>, and checks an optional candidate (P4).</summary>
    /// <param name="size">The size of <c>X</c>.</param>
    /// <param name="candidate">An optional candidate <c>δ : X → P(X)</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds003FixedPointResult FixedPoints(int size, FiniteFunction? candidate)
    {
        FixedPointCensus census = FiniteFixedPoints.Census(size);
        CandidateCheck? check = candidate is null ? null : FiniteFixedPoints.CheckCandidate(candidate);
        return new Rcds003FixedPointResult(
            size,
            census,
            census.FirstBijection is null ? null : CoalgebraTable(census.FirstBijection),
            check,
            candidate is null ? null : CoalgebraTable(candidate));
    }

    /// <summary>Decodes <c>N</c>, encodes <c>(m, n)</c> and tabulates <c>N = 0, ..., K</c> (P5 and the failed approach).</summary>
    /// <param name="number">The number <c>N</c> to decode.</param>
    /// <param name="m">The first component of the pair to encode.</param>
    /// <param name="n">The second component of the pair to encode.</param>
    /// <param name="bound">The bound <c>K</c> of the tabulated range.</param>
    /// <returns>The result.</returns>
    public static Rcds003PairingResult Pairing(long number, long m, long n, int bound)
    {
        CantorDecoding decoding = CantorPairing.Unpair(number);
        BigInteger encoded = CantorPairing.Pair(m, n);
        List<Rcds003PairingRow> table = [];
        for (int value = 0; value <= bound; value++)
        {
            CantorDecoding row = CantorPairing.Unpair(value);
            table.Add(new Rcds003PairingRow(value, row, CantorPairing.Pair(row.First, row.Second)));
        }

        return new Rcds003PairingResult(
            number,
            decoding,
            CantorPairing.Pair(decoding.First, decoding.Second),
            m,
            n,
            encoded,
            CantorPairing.Unpair(encoded),
            bound,
            table,
            CantorPairing.CheckEndomorphism(value => value, bound),
            CantorPairing.CheckEndomorphism(_ => BigInteger.Zero, bound),
            CantorPairing.DiagonalFixedPoints(bound));
    }

    /// <summary>Writes an element of a finite carrier.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The element as text.</returns>
    public static string Element(int element) => LaboratoryFormat.Number(element);

    /// <summary>
    /// Writes a function's value table in square brackets, <c>[h(0), h(1), ...]</c>, so that it is not mistaken for an
    /// ordered pair; the empty function is <c>[]</c>.
    /// </summary>
    /// <param name="function">The function.</param>
    /// <returns>The table as text.</returns>
    public static string Values(FiniteFunction function)
    {
        ArgumentNullException.ThrowIfNull(function);
        return "[" + string.Join(", ", function.Values.Select(Element)) + "]";
    }


    private static List<Rcds003TableRow> AlgebraTable(FiniteFunction structure)
    {
        int size = structure.TargetSize;
        return [.. ProductFunctor.Pairs(size).Select((pair, index) => new Rcds003TableRow(pair.ToString(), Element(structure.Apply(index))))];
    }

    private static List<Rcds003TableRow> CoalgebraTable(FiniteFunction structure)
    {
        int size = structure.SourceSize;
        return
        [
            .. Enumerable.Range(0, size).Select(input =>
                new Rcds003TableRow(Element(input), ProductFunctor.PairAt(size, structure.Apply(input)).ToString())),
        ];
    }

    private static List<Rcds003CensusRow> CensusRows(MorphismCensus census) =>
        [.. census.Checks.Select(check => new Rcds003CensusRow(Values(check.Map), check.IsMorphism, check.Rows.Count(row => !row.Holds)))];
}
