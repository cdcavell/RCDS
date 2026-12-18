using System.Text;
using RCDS.Core.Rcds002;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-002 calculation: the request, the inputs, the exact
/// outputs and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds002Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-002 finite Freyd interval demonstration (Set; C = <A, Set>; G = gluing). "
        + "Independent human review pending (issue #141). Not a proof; finite checks do not establish terminality, "
        + "the natural isomorphism of G2, connected components of infinite complexes or the comparison outcomes.";

    /// <summary>Builds the record for the interval gluing explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds002GluingResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines =
        [
            DiagramLine("X", result.Input),
            "G(X)1 = {" + string.Join("; ", result.Elements.Select(element => element.Name)) + "}",
            "i_L = " + Rcds002Laboratory.Values(result.Glued.Left) + "; i_R = " + Rcds002Laboratory.Values(result.Glued.Right)
                + " (class labels of G(X)1)",
            "identifications: " + (result.Identifications.Count == 0
                ? "none"
                : string.Join("; ", result.Identifications.Select(i => $"a = {i.Endpoint}: {i.LeftElement}_L = {i.RightElement}_R"))),
            $"|G(X)1| = {result.GluedSize}; 2|X1| - |X0| = {result.PredictedSize}",
            DiagramLine("G(X)", result.GluedSummary),
            $"M (x) X sizes: {result.Tensor.Diagram.Size0}, {result.Tensor.Diagram.Size1}; eta well defined: {YesNo(result.Eta.WellDefined)}; "
                + $"bijective: {YesNo(result.Eta.Bijective)}; commutes with endpoint maps: {YesNo(result.Eta.CommutesWithEndpoints)}",
            result.NaturalEndomaps is int maps
                ? $"natural endomaps X -> X: {maps}; eta natural at all of them: {YesNo(result.EtaNaturalOnAll == true)}"
                : $"eta naturality: not run ({result.NaturalityCandidates} candidate endomaps exceed the bound {Rcds002Limits.MaxNaturalityCandidates})",
        ];
        return Build(request, "Interval gluing (Lemma P, G2)", lines);
    }

    /// <summary>Builds the record for the sector complex explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds002SectorsResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines = [$"depth = {result.Depth}"];
        lines.AddRange(ComplexLines("source", result.Source));
        if (result.Target is { } target)
        {
            lines.AddRange(ComplexLines("target", target));
            lines.Add("arrows f_k (k >= 1, f_0 = id1): " + Rcds002Laboratory.Sequence(result.Arrows!));
            if (result.Squares is { } squares)
            {
                lines.AddRange(squares.Select(SquareLine));
                lines.Add(squares.Count < result.Depth
                    ? $"inspected {squares.Count} of {result.Depth} requested squares; candidate is ill typed; later squares were not checked"
                    : $"all {result.Depth} checked squares commute: {YesNo(result.AllSquaresCommute)} (finite check; no infinite map is inferred)");
            }
        }

        return Build(request, "Sector complexes (G6; Example 6.4)", lines);
    }

    /// <summary>Builds the record for the rational digit explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds002DigitsResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        return Build(
            request,
            "Digits of rational points of (I, iota) (G4, G5(ii))",
            [
                $"t = {Rcds002Laboratory.Rational(result.Value)}",
                $"left choice: {Rcds002Laboratory.DigitString(result.Left.Digits, abbreviate: false)}; value {Rcds002Laboratory.Rational(result.Left.Digits.Value)}",
                $"right choice: {Rcds002Laboratory.DigitString(result.Right.Digits, abbreviate: false)}; value {Rcds002Laboratory.Rational(result.Right.Digits.Value)}",
                $"choices differ: {YesNo(result.ChoicesDiffer)}; both values equal t: {YesNo(result.BothValuesEqualInput)}",
                $"t dyadic: {YesNo(result.Value.IsDyadic)}; 2t = {Rcds002Laboratory.Rational(result.Doubled)} dyadic: {YesNo(result.Doubled.IsDyadic)}; "
                    + $"t/2 = {Rcds002Laboratory.Rational(result.Halved)} dyadic: {YesNo(result.Halved.IsDyadic)}",
            ]);
    }

    /// <summary>Builds the record for the finite coalgebra explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds002CoalgebraResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines =
        [
            DiagramLine("X", result.Carrier),
            $"|G(X)1| = {result.GluedSize}: {{" + string.Join("; ", result.Elements.Select(element => element.Name)) + "}",
        ];
        if (!result.Carrier.IsInC)
        {
            lines.Add("X is not an object of C; no structure map is interpreted and the digit argument does not apply.");
            return Build(request, "Finite coalgebras (G4, G5)", lines);
        }

        lines.Add("xi0 = " + Rcds002Laboratory.Values(result.Xi0!) + "; xi1 = ["
            + string.Join(", ", result.Xi1!.Select(c => result.Elements[c].Name)) + "]");
        lines.AddRange(result.EndpointSquares.Select(square =>
            $"a = {square.Endpoint}: xi1(u a) = {square.UpperLeft}, i_L(u(xi0 a)) = {square.UpperRight}; "
                + $"xi1(v a) = {square.LowerLeft}, i_R(v(xi0 a)) = {square.LowerRight}; holds: {YesNo(square.Holds)}"));
        lines.Add($"xi is a map in C: {YesNo(result.IsMapInC)}");
        if (result.IsMapInC)
        {
            lines.AddRange(result.Rows.Select(row =>
                $"x = {row.Element}: xi1(x) = {row.Image} ({row.Representations}); left {Rcds002Laboratory.DigitString(row.Left, abbreviate: false)}, "
                    + $"right {Rcds002Laboratory.DigitString(row.Right, abbreviate: false)}; f1(x) = {Rcds002Laboratory.Rational(row.Value)}"));
            lines.Add($"choice independent: {YesNo(result.ChoiceIndependent == true)}; morphism into (I, iota): {YesNo(result.IsMorphism == true)}; "
                + $"xi invertible (fixed point): {YesNo(result.IsInvertible == true)}");
        }

        return Build(request, "Finite coalgebras (G4, G5)", lines);
    }

    /// <summary>Builds the record for the structural comparisons page.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds002ComparisonResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        Rcds002Rcds005Witness w = result.Rcds005;
        Rcds002Rcds003Witness y = Rcds002Laboratory.Rcds003Witness;
        Rcds002Census census = Rcds002Laboratory.Census;
        return Build(
            request,
            "Structural comparisons (RCDS-005 K5; RCDS-003 V3, V5, Lemmas F and Z)",
            [
                $"x = {LaboratoryFormat.Vector(w.Vector)}; E5 x = {LaboratoryFormat.Vector(w.Even)}; O5 x = {LaboratoryFormat.Vector(w.Odd)}",
                $"a(E5 x) = {LaboratoryFormat.Vector(w.EvenCopy)}; b(O5 x) = {LaboratoryFormat.Vector(w.OddCopy)}; sum = {LaboratoryFormat.Vector(w.Sum)}; "
                    + $"sum = x: {YesNo(w.SumRecomposes)}",
                $"x in image of a: {YesNo(w.InEvenImage)}; x in image of b: {YesNo(w.InOddImage)}",
                $"Y0: |G(Y0)1| = {y.Glued.Diagram.Size1}; |Y0,1 x Y0,1| = {y.SquareSize}; i_L(1) = i_R(0): {YesNo(y.OverlapPointShared)}",
                $"census (|X0| <= 2, |X1| <= 4): objects of C {census.Objects}; G-coalgebras {census.Coalgebras}; invertible structure maps on carriers "
                    + string.Join(", ", census.InvertibleCarriers.Select(c => $"({c.Size0}, {c.Size1})"))
                    + $"; objects with exactly one map from Y0 and from Y1: {census.ObjectsWithUniqueMapsFromBoth}",
                "P(X) = X x X has a bijection X -> P(X) for |X| <= 3 exactly at sizes " + string.Join(", ", census.ProductFixedPointSizes),
            ]);
    }

    private static string DiagramLine(string name, Rcds002DiagramSummary summary)
    {
        IntervalDiagram d = summary.Diagram;
        string status = summary.IsInC
            ? "in C"
            : "not in C (" + string.Join("; ", summary.Violations.Select(Rcds002Laboratory.Describe)) + ")";
        return $"{name}: |X0| = {d.Size0}; |X1| = {d.Size1}; u = {Rcds002Laboratory.Values(d.U)}; v = {Rcds002Laboratory.Values(d.V)}; "
            + $"{status}; ND1: {YesNo(summary.Nd1)}; ND2: {YesNo(summary.Nd2)}";
    }

    private static IEnumerable<string> ComplexLines(string name, Rcds002ComplexSummary summary)
    {
        yield return $"{name}: {Rcds002Laboratory.Sequence(summary.Sequence)}; typed: "
            + (summary.IsTyped ? "yes" : $"no (first ill-typed index k = {summary.FirstIllTypedIndex})");
        foreach (Rcds002EnclosureRow row in summary.Rows)
        {
            yield return $"  depth {row.Depth}: m = {Rcds002InputParser.SectorName(row.Sector)}; enclosure {Rcds002Laboratory.Enclosure(row.Enclosure)}";
        }
    }

    private static string SquareLine(ComplexSquare square) =>
        square.IsTyped
            ? $"  k = {square.Index}: m' . f_k = {Rcds002InputParser.SectorName(square.Target)} . {Rcds002InputParser.ArrowName(square.Current)} = "
                + $"{Rcds002InputParser.SectorName(square.Left!.Value)}; f_(k-1) . m = {Rcds002InputParser.ArrowName(square.Previous)} . "
                + $"{Rcds002InputParser.SectorName(square.Source)} = {Rcds002InputParser.SectorName(square.Right!.Value)}; commutes: {YesNo(square.Commutes)}"
            : $"  k = {square.Index}: ill typed (f_(k-1) = {Rcds002InputParser.ArrowName(square.Previous)}, f_k = {Rcds002InputParser.ArrowName(square.Current)}); "
                + "later squares were not checked";

    private static string Build(string request, string demonstration, IEnumerable<string> lines)
    {
        var builder = new StringBuilder();
        builder.AppendLine(_header);
        builder.AppendLine("Demonstration: " + demonstration);
        foreach (string line in lines)
        {
            builder.AppendLine(line);
        }

        builder.AppendLine("Request: " + request);
        builder.Append("RCDS.Core version: " + LaboratoryFormat.CoreVersion);
        return builder.ToString();
    }

    private static string YesNo(bool value) => value ? "yes" : "no";
}
