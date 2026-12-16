using System.Globalization;
using System.Numerics;
using System.Text;
using RCDS.Core.Rcds003;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-003 calculation: the request, the inputs, the
/// exact outputs and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds003Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-003 finite fixed-point demonstration (Set, P(X) = X x X). "
        + "Independent human review pending (issue #104). Not a proof; finite checks do not establish initiality, "
        + "terminality, canonicality or bijectivity on N.";

    /// <summary>Builds the record for the functor explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds003FunctorResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        FunctorLawCheck check = result.Check;
        return Build(
            request,
            "Functor laws (P1)",
            [
                $"|X| = {result.SizeX}; |Y| = {result.SizeY}; |Z| = {result.SizeZ}; |P(X)| = {result.SizeX * result.SizeX}",
                $"f = {Rcds003Laboratory.Values(check.F)} : X -> Y; g = {Rcds003Laboratory.Values(check.G)} : Y -> Z; "
                    + $"g o f = {Rcds003Laboratory.Values(check.Composite)}",
                .. result.Rows.Select(row =>
                    $"{row.Input}: P(f) = {row.MapF}; P(g o f) = {row.MapOfComposite}; P(g) o P(f) = {row.CompositeOfMaps}"),
                $"P(g o f) = P(g) o P(f): {YesNo(check.PreservesComposition)}",
                $"P(id) = id on X, Y, Z: {YesNo(check.PreservesIdentityOnX)}, {YesNo(check.PreservesIdentityOnY)}, {YesNo(check.PreservesIdentityOnZ)}",
                $"pi_1 o P(f) = f o pi_1 and pi_2 o P(f) = f o pi_2: {YesNo(check.ProjectionsCommute)}",
            ]);
    }

    /// <summary>Builds the record for the morphism explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds003MorphismResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        string equation = result.IsAlgebra ? "h o a = a' o P(h)" : "b' o k = P(k) o b";
        List<string> lines =
        [
            $"kind = {result.Kind}; source carrier size {result.SourceSize}; target carrier size {result.TargetSize}; equation {equation}",
            "source structure: " + Table(result.SourceStructure) + $"; invertible: {YesNo(result.SourceStructureIsInvertible)}",
            "target structure: " + Table(result.TargetStructure) + $"; invertible: {YesNo(result.TargetStructureIsInvertible)}",
            $"functions enumerated: {result.CensusRows.Count}; morphisms: {result.MorphismCount}",
            .. result.CensusRows.Select(row =>
                $"  {row.Values}: {(row.IsMorphism ? "morphism" : $"not a morphism (fails at {row.FailingInputs} input(s))")}"),
        ];
        if (result.Candidate is { } candidate)
        {
            lines.Add($"candidate {Rcds003Laboratory.Values(candidate.Map)}: morphism: {YesNo(candidate.IsMorphism)}");
            lines.AddRange(result.CandidateRows.Select(row =>
                $"  at {row.Input}: left {row.Left}; right {row.Right}; equal: {YesNo(row.Holds)}"));
        }

        return Build(request, "Algebra and coalgebra morphisms (P2, P3, P6; validation cases 3 and 4)", lines);
    }

    /// <summary>Builds the record for the finite fixed-point explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds003FixedPointResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        List<string> lines =
        [
            $"|X| = {result.Size}; |P(X)| = {result.PairCount}",
            $"functions X -> P(X) enumerated: {Number(result.Census.FunctionCount)}; bijections: {Number(result.Census.BijectionCount)}",
        ];
        if (result.FirstBijection is { } first)
        {
            lines.Add("first bijection: " + Table(first));
        }

        if (result.Candidate is { } candidate)
        {
            lines.Add("candidate delta: " + Table(result.CandidateTable!));
            lines.Add($"injective: {YesNo(candidate.IsInjective)}; surjective: {YesNo(candidate.IsSurjective)}; bijection: {YesNo(candidate.IsBijection)}");
            lines.Add("pairs hit more than once: " + (candidate.CollidingPairs.Count == 0
                ? "none"
                : string.Join("; ", candidate.CollidingPairs.Select(pair => $"{pair.Key} from {string.Join(", ", pair.Value)}"))));
            lines.Add("pairs missed: " + (candidate.MissedPairs.Count == 0 ? "none" : string.Join(", ", candidate.MissedPairs)));
        }

        return Build(request, "Finite fixed points (P4; validation case 1)", lines);
    }

    /// <summary>Builds the record for the Cantor pairing explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds003PairingResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        CantorDecoding d = result.Decoding;
        CantorDecoding e = result.EncodedDecoding;
        return Build(
            request,
            "Cantor pairing on N (P5; failed approach)",
            [
                $"N = {Number(d.Number)}; s = {Number(d.Diagonal)}; T(s) = {Number(d.DiagonalStart)}; T(s + 1) = {Number(d.NextDiagonalStart)}; "
                    + $"r = {Number(d.Remainder)}; c(N) = ({Number(d.First)}, {Number(d.Second)}); q(c(N)) = {Number(result.Reencoded)}; "
                    + $"q(c(N)) = N: {YesNo(result.DecodingRoundTrips)}",
                $"(m, n) = ({Number(result.M)}, {Number(result.N)}); q(m, n) = {Number(result.Encoded)}; "
                    + $"c(q(m, n)) = ({Number(e.First)}, {Number(e.Second)}); c(q(m, n)) = (m, n): {YesNo(result.EncodingRoundTrips)}",
                $"K = {result.Bound}; c(0..K) = "
                    + string.Join(", ", result.Table.Select(row => $"({Number(row.Decoding.First)}, {Number(row.Decoding.Second)})")),
                $"q(c(N)) = N for N = 0..K: {YesNo(result.Table.All(row => row.RoundTrips))}",
                $"c o id = P(id) o c for N = 0..K: {YesNo(result.IdentityRows.All(row => row.Holds))}",
                $"c o z = P(z) o c (z = constant 0) for N = 0..K: {YesNo(result.ZeroRows.All(row => row.Holds))}",
                $"N <= K with q(N, N) = N: {string.Join(", ", result.DiagonalFixedPoints.Select(Number))}",
            ]);
    }

    private static string Table(IReadOnlyList<Rcds003TableRow> rows) =>
        rows.Count == 0 ? "empty function" : string.Join("; ", rows.Select(row => $"{row.Input} -> {row.Output}"));

    private static string Number(BigInteger value) => value.ToString(CultureInfo.InvariantCulture);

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
