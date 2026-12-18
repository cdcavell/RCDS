using RCDS.Core.Rcds002;
using RCDS.Core.Unfolding;
using FiniteFixedPoints = RCDS.Core.Rcds003.FiniteFixedPoints;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Runs the RCDS-002 laboratory calculations (issue #140) through the shared RCDS.Core component <c>RCDS.Core.Rcds002</c>:
/// <see cref="IntervalDiagram"/>, <see cref="GluingAndTensor"/>, <see cref="FreydSystem"/>, <see cref="FiniteCoalgebra"/>,
/// <see cref="IntervalCoalgebras"/> and <see cref="SectorComplexes"/>. The comparison page also calls
/// <see cref="EvenOddUnfolding"/> (RCDS-005) and <see cref="FiniteFixedPoints"/> (RCDS-003). This class only arranges inputs and
/// outputs for display; it holds no state beyond a cached bounded census and makes no categorical decision of its own.
/// </summary>
/// <remarks>
/// Finite demonstrations only. Terminality, the natural isomorphism of G2, the connected components of Example 6.4 and the
/// comparison outcomes quantify over infinitely many objects or indices; the record argues them and these calculations do not
/// establish them. Callers pass inputs already checked by <see cref="Rcds002InputParser"/>.
/// </remarks>
public static class Rcds002Laboratory
{
    private static readonly Lazy<Rcds002Census> _census = new(ComputeCensus);

    /// <summary>The test object <c>Y0 = ({•} ⇉ {0, 1})</c>, <c>u(•) = 0</c>, <c>v(•) = 1</c>, of the RCDS-003 comparison.</summary>
    public static IntervalDiagram Y0 { get; } = new(1, 2, [0], [1]);

    /// <summary>The bounded census of PR #164, computed once by the existing enumerators.</summary>
    public static Rcds002Census Census => _census.Value;

    /// <summary>The RCDS-003 finite witness at <c>Y0</c> (V3, V5).</summary>
    public static Rcds002Rcds003Witness Rcds003Witness { get; } = ComputeRcds003Witness();

    /// <summary>Classifies a well-formed diagram against <c>C</c>.</summary>
    /// <param name="diagram">The diagram.</param>
    /// <returns>The classification.</returns>
    public static Rcds002DiagramSummary Summarize(IntervalDiagram diagram)
    {
        ArgumentNullException.ThrowIfNull(diagram);
        (bool nd1, bool nd2, _) = FreydSystem.CheckNondegeneracyConditions(diagram);
        return new Rcds002DiagramSummary(diagram, diagram.ConstraintViolations(), nd1, nd2);
    }

    /// <summary>Computes <c>G(X)</c>, <c>M ⊗ X</c>, <c>η_X</c> and, within bounds, the naturality of η at every endomap of <c>X</c>.</summary>
    /// <param name="diagram">A well-formed diagram.</param>
    /// <returns>The result.</returns>
    public static Rcds002GluingResult Gluing(IntervalDiagram diagram)
    {
        ArgumentNullException.ThrowIfNull(diagram);
        GluedObject glued = GluingAndTensor.Glue(diagram);
        long candidates = Power(diagram.Size0, diagram.Size0) * Power(diagram.Size1, diagram.Size1);
        int? naturalMaps = null;
        bool? natural = null;
        if (candidates <= Rcds002Limits.MaxNaturalityCandidates)
        {
            DiagramMap[] maps = [.. GluingAndTensor.NaturalMaps(diagram, diagram)];
            naturalMaps = maps.Length;
            natural = maps.All(map => GluingAndTensor.CheckEtaNaturality(diagram, diagram, map));
        }

        IReadOnlyList<Rcds002GluedElement> elements = Elements(glued);
        return new Rcds002GluingResult(
            Summarize(diagram),
            glued,
            elements,
            [.. Enumerable.Range(0, diagram.Size0).Select(a =>
                new Rcds002Identification(a, diagram.V[a], diagram.U[a], elements[glued.Left[diagram.V[a]]].Name))],
            Summarize(glued.Diagram),
            GluingAndTensor.Tensor(diagram),
            GluingAndTensor.CheckEta(diagram),
            naturalMaps,
            natural,
            candidates);
    }

    /// <summary>Types a complex and computes its exact enclosures, and checks the squares of an optional candidate map.</summary>
    /// <param name="depth">The truncation depth, at least 1.</param>
    /// <param name="source">The source complex.</param>
    /// <param name="target">The optional target complex.</param>
    /// <param name="arrows">The vertical arrows; required when <paramref name="target"/> is given.</param>
    /// <returns>The result.</returns>
    public static Rcds002SectorsResult Sectors(int depth, Rcds002Sequence<Sector> source, Rcds002Sequence<Sector>? target, Rcds002Sequence<IntervalArrow>? arrows)
    {
        ArgumentNullException.ThrowIfNull(source);
        Rcds002ComplexSummary sourceSummary = Complex(source, depth);
        Rcds002ComplexSummary? targetSummary = target is null ? null : Complex(target, depth);
        IReadOnlyList<ComplexSquare>? squares = null;
        if (target is not null && arrows is not null && sourceSummary.IsTyped && targetSummary!.IsTyped)
        {
            squares = SectorComplexes.ComplexMapSquares(source.At, target.At, arrows.At, depth);
        }

        return new Rcds002SectorsResult(depth, sourceSummary, targetSummary, arrows, squares);
    }

    /// <summary>Computes the digits of a rational point of <c>(I, ι)</c> under both overlap choices.</summary>
    /// <param name="t">A rational number in <c>[0, 1]</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds002DigitsResult Digits(Fraction t) =>
        new(
            t,
            new Rcds002DigitRow(OverlapChoice.Left, IntervalCoalgebras.UnitIntervalDigits(t, OverlapChoice.Left)),
            new Rcds002DigitRow(OverlapChoice.Right, IntervalCoalgebras.UnitIntervalDigits(t, OverlapChoice.Right)));

    /// <summary>Summarizes a carrier that is not in <c>C</c>; no structure map is interpreted.</summary>
    /// <param name="carrier">A well-formed diagram outside <c>C</c>.</param>
    /// <returns>The result.</returns>
    public static Rcds002CoalgebraResult CoalgebraOutsideC(IntervalDiagram carrier)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        GluedObject glued = GluingAndTensor.Glue(carrier);
        return new Rcds002CoalgebraResult(Summarize(carrier), glued.Diagram.Size1, Elements(glued), null, null, [], false, null, null, null, []);
    }

    /// <summary>Checks a candidate structure map on a carrier in <c>C</c> and, when it is a map in <c>C</c>, computes the digit map.</summary>
    /// <param name="carrier">An object of <c>C</c>.</param>
    /// <param name="xi0">The component <c>ξ0 : X0 → X0</c>.</param>
    /// <param name="xi1">The component <c>ξ1 : X1 → G(X)1</c>, as class labels of <see cref="GluingAndTensor.Glue"/>.</param>
    /// <returns>The result.</returns>
    public static Rcds002CoalgebraResult Coalgebra(IntervalDiagram carrier, IReadOnlyList<int> xi0, IReadOnlyList<int> xi1)
    {
        ArgumentNullException.ThrowIfNull(carrier);
        ArgumentNullException.ThrowIfNull(xi0);
        ArgumentNullException.ThrowIfNull(xi1);
        GluedObject glued = GluingAndTensor.Glue(carrier);
        IReadOnlyList<Rcds002GluedElement> elements = Elements(glued);
        var coalgebra = new FiniteCoalgebra(carrier, glued, xi0, xi1);
        Rcds002EndpointSquare[] squares =
        [
            .. Enumerable.Range(0, carrier.Size0).Select(a => new Rcds002EndpointSquare(
                a,
                elements[xi1[carrier.U[a]]].Name,
                elements[glued.Diagram.U[xi0[a]]].Name,
                elements[xi1[carrier.V[a]]].Name,
                elements[glued.Diagram.V[xi0[a]]].Name)),
        ];
        if (!coalgebra.IsMapInC)
        {
            return new Rcds002CoalgebraResult(Summarize(carrier), glued.Diagram.Size1, elements, xi0, xi1, squares, false, null, null, null, []);
        }

        (bool independent, bool morphism, IReadOnlyList<Fraction> values) = IntervalCoalgebras.CheckDigitMap(coalgebra);
        Rcds002CoalgebraRow[] rows =
        [
            .. Enumerable.Range(0, carrier.Size1).Select(x => new Rcds002CoalgebraRow(
                x,
                elements[xi1[x]].Name,
                string.Join(" = ", coalgebra.Representations(x).Select(r => $"i_{(r.Digit == 0 ? "L" : "R")}({r.Next})")),
                IntervalCoalgebras.Digits(coalgebra, x, OverlapChoice.Left),
                IntervalCoalgebras.Digits(coalgebra, x, OverlapChoice.Right),
                values[x])),
        ];
        return new Rcds002CoalgebraResult(
            Summarize(carrier), glued.Diagram.Size1, elements, xi0, xi1, squares, true, coalgebra.IsInvertible, independent, morphism, rows);
    }

    /// <summary>Splits a finite vector into its even and odd places and recomposes it (RCDS-005 D4, D8).</summary>
    /// <param name="x">A vector of even length.</param>
    /// <returns>The witness.</returns>
    public static Rcds002ComparisonResult Comparison(long[] x)
    {
        ArgumentNullException.ThrowIfNull(x);
        (long[] even, long[] odd) = EvenOddUnfolding.Split<long>(x);
        long[] zeros = new long[even.Length];
        long[] evenCopy = EvenOddUnfolding.Interleave<long>(even, zeros);
        long[] oddCopy = EvenOddUnfolding.Interleave<long>(zeros, odd);
        long[] sum = FiniteLinearCombination.Combine<long>(1, evenCopy, 1, oddCopy);
        return new Rcds002ComparisonResult(new Rcds002Rcds005Witness(x, even, odd, evenCopy, oddCopy, sum));
    }

    /// <summary>Writes a list of elements as <c>[a, b, …]</c>.</summary>
    /// <param name="values">The elements.</param>
    /// <returns>The list as text.</returns>
    public static string Values(IEnumerable<int> values) => "[" + string.Join(", ", values) + "]";

    /// <summary>Writes an exact rational in lowest terms, <c>p/q</c> or a whole number.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value as text.</returns>
    public static string Rational(Fraction value) => value.ToString();

    /// <summary>Writes an enclosure as <c>[low, high]</c>, or <c>{x}</c> when it is a single point.</summary>
    /// <param name="enclosure">The enclosure.</param>
    /// <returns>The enclosure as text.</returns>
    public static string Enclosure(DyadicEnclosure enclosure)
    {
        ArgumentNullException.ThrowIfNull(enclosure);
        return enclosure.IsSingleton ? "{" + Rational(enclosure.Low) + "}" : "[" + Rational(enclosure.Low) + ", " + Rational(enclosure.High) + "]";
    }

    /// <summary>Writes eventually periodic digits as <c>0.p₁…p_k(c₁…c_l)</c>, optionally abbreviating a long repeating group.</summary>
    /// <param name="digits">The digits.</param>
    /// <param name="abbreviate">Whether a long repeating group should be abbreviated for display.</param>
    /// <returns>The digits as text.</returns>
    public static string DigitString(EventuallyPeriodicDigits digits, bool abbreviate = true)
    {
        ArgumentNullException.ThrowIfNull(digits);
        string prefix = string.Concat(digits.Prefix);
        string cycle = !abbreviate || digits.Cycle.Count <= Rcds002Limits.MaxShownDigits
            ? string.Concat(digits.Cycle)
            : string.Concat(digits.Cycle.Take(Rcds002Limits.MaxShownDigits)) + $"… ({digits.Cycle.Count} digits)";
        return "0." + prefix + "(" + cycle + ")";
    }

    /// <summary>Writes a sector sequence in the entry syntax, with the repeating group in parentheses.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The sequence as text.</returns>
    public static string Sequence(Rcds002Sequence<Sector> sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        return SequenceText(sequence.Prefix.Select(Rcds002InputParser.SectorName), sequence.Cycle.Select(Rcds002InputParser.SectorName));
    }

    /// <summary>Writes an arrow sequence in the entry syntax, with the repeating group in parentheses.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The sequence as text.</returns>
    public static string Sequence(Rcds002Sequence<IntervalArrow> sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        return SequenceText(sequence.Prefix.Select(Rcds002InputParser.ArrowName), sequence.Cycle.Select(Rcds002InputParser.ArrowName));
    }

    /// <summary>Describes a violated condition of <c>C</c> in words.</summary>
    /// <param name="violation">The violation.</param>
    /// <returns>The description.</returns>
    public static string Describe(DiagramConstraintViolation violation)
    {
        ArgumentNullException.ThrowIfNull(violation);
        return violation.Constraint switch
        {
            DiagramConstraint.UInjective => $"u is not injective: u({violation.First}) = u({violation.Second}) = {violation.Image}",
            DiagramConstraint.VInjective => $"v is not injective: v({violation.First}) = v({violation.Second}) = {violation.Image}",
            DiagramConstraint.DisjointImages => $"the images of u and v meet: u({violation.First}) = v({violation.Second}) = {violation.Image}",
            _ => throw new ArgumentOutOfRangeException(nameof(violation)),
        };
    }

    private static string SequenceText(IEnumerable<string> prefix, IEnumerable<string> cycle)
    {
        string head = string.Join(" ", prefix);
        return (head.Length == 0 ? string.Empty : head + " ") + "(" + string.Join(" ", cycle) + ")";
    }

    private static Rcds002ComplexSummary Complex(Rcds002Sequence<Sector> sequence, int depth)
    {
        // Typing involves only m₁'s target and adjacent pairs, so the prefix, one period and the first entry of the next period
        // contain every pair that occurs anywhere in the infinite sequence.
        int checkedLength = sequence.Prefix.Count + sequence.Cycle.Count + 1;
        int? firstIllTyped = null;
        for (int k = 1; k <= checkedLength; k++)
        {
            if (!SectorComplexes.IsWellTyped(sequence.Take(k)))
            {
                firstIllTyped = k;
                break;
            }
        }

        Rcds002EnclosureRow[] rows = firstIllTyped is not null
            ? []
            : [.. Enumerable.Range(1, depth).Select(n => new Rcds002EnclosureRow(n, sequence.At(n), SectorComplexes.Enclosure(sequence.Take(n))))];
        return new Rcds002ComplexSummary(sequence, firstIllTyped, rows);
    }

    private static IReadOnlyList<Rcds002GluedElement> Elements(GluedObject glued)
    {
        int size = glued.Diagram.Size1;
        return
        [
            .. Enumerable.Range(0, size).Select(c => new Rcds002GluedElement(
                c,
                [.. Enumerable.Range(0, glued.Left.Count).Where(y => glued.Left[y] == c)],
                [.. Enumerable.Range(0, glued.Right.Count).Where(z => glued.Right[z] == c)])),
        ];
    }

    private static long Power(int value, int exponent)
    {
        long result = 1;
        for (int i = 0; i < exponent; i++)
        {
            result *= value;
        }

        return result;
    }

    private static Rcds002Rcds003Witness ComputeRcds003Witness()
    {
        GluedObject glued = GluingAndTensor.Glue(Y0);
        return new Rcds002Rcds003Witness(glued, Elements(glued), Y0.Size1 * Y0.Size1);
    }

    private static Rcds002Census ComputeCensus()
    {
        var y1 = new IntervalDiagram(0, 1, [], []);
        int objects = 0;
        int coalgebras = 0;
        int uniqueFromBoth = 0;
        var invertible = new List<(int, int)>();
        foreach (IntervalDiagram carrier in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            objects++;
            if (GluingAndTensor.NaturalMaps(Y0, carrier).Count() == 1 && GluingAndTensor.NaturalMaps(y1, carrier).Count() == 1)
            {
                uniqueFromBoth++;
            }

            foreach (FiniteCoalgebra coalgebra in FiniteCoalgebra.EnumerateAll(carrier))
            {
                coalgebras++;
                if (coalgebra.IsInvertible)
                {
                    invertible.Add((carrier.Size0, carrier.Size1));
                }
            }
        }

        int[] productSizes = [.. Enumerable.Range(0, 4).Where(size => FiniteFixedPoints.Census(size).HasFixedPoint)];
        return new Rcds002Census(objects, coalgebras, invertible, uniqueFromBoth, productSizes);
    }
}
