using System.Text;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-005 demonstration: the request, the inputs,
/// the exact outputs, the verdict and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds005Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-005 finite-dimensional computational demonstration. "
        + "Accepted by the maintainer; independent human review pending (issue #21). Not a proof.";

    /// <summary>Builds the record for the unfold/recompose demonstration.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, UnfoldResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Unfold / recompose (D4, D8; P1-P3)",
            $"x = {LaboratoryFormat.Vector(result.X)}",
            $"E(x) = {LaboratoryFormat.Vector(result.Even)}",
            $"O(x) = {LaboratoryFormat.Vector(result.Odd)}",
            $"J(E(x), O(x)) = {LaboratoryFormat.Vector(result.Recomposed)}",
            $"J(u(x)) = x exactly: {YesNo(result.DomainRoundTripHolds)}",
            $"u(J(E(x), O(x))) = (E(x), O(x)) exactly: {YesNo(result.ProductRoundTripHolds)}");
    }

    /// <summary>Builds the record for the squared-norm demonstration.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, NormResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Squared norm decomposition (D3, D8; P2)",
            $"x = {LaboratoryFormat.Vector(result.X)}",
            $"squares x_i^2 = {LaboratoryFormat.Vector(result.Squares)}",
            $"||x||^2 = {LaboratoryFormat.Number(result.SquaredNorm)}",
            $"||E(x)||^2 = {LaboratoryFormat.Number(result.EvenSquaredNorm)}",
            $"||O(x)||^2 = {LaboratoryFormat.Number(result.OddSquaredNorm)}",
            $"||x||^2 = ||E(x)||^2 + ||O(x)||^2 exactly: {YesNo(result.IdentityHolds)}");
    }

    /// <summary>Builds the record for the linearity demonstration.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, LinearityResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Linearity (D8)",
            $"a = {LaboratoryFormat.Number(result.A)}, x = {LaboratoryFormat.Vector(result.X)}",
            $"b = {LaboratoryFormat.Number(result.B)}, y = {LaboratoryFormat.Vector(result.Y)}",
            $"a x + b y = {LaboratoryFormat.Vector(result.Combination)}",
            $"E(a x + b y) = {LaboratoryFormat.Vector(result.LeftEven)}; a E(x) + b E(y) = {LaboratoryFormat.Vector(result.RightEven)}",
            $"O(a x + b y) = {LaboratoryFormat.Vector(result.LeftOdd)}; a O(x) + b O(y) = {LaboratoryFormat.Vector(result.RightOdd)}",
            $"u(a x + b y) = a u(x) + b u(y) exactly: {YesNo(result.IdentityHolds)}");
    }

    /// <summary>Builds the record for the order demonstration.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, OrderResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Order (D5, D8; P5)",
            $"x = {LaboratoryFormat.Vector(result.X)}, u(x) = ({LaboratoryFormat.Vector(result.XEven)}, {LaboratoryFormat.Vector(result.XOdd)})",
            $"y = {LaboratoryFormat.Vector(result.Y)}, u(y) = ({LaboratoryFormat.Vector(result.YEven)}, {LaboratoryFormat.Vector(result.YOdd)})",
            $"coordinatewise: {LaboratoryFormat.Relation(result.CoordinatewiseSource, "x", "y")}; product: {LaboratoryFormat.Relation(result.CoordinatewiseProduct, "u(x)", "u(y)")}; agree: {YesNo(result.CoordinatewiseAgrees)}",
            $"lexicographic: {LaboratoryFormat.Relation(result.LexicographicSource, "x", "y")}; first-factor-first: {LaboratoryFormat.Relation(result.LexicographicProduct, "u(x)", "u(y)")}; agree: {YesNo(result.LexicographicAgrees)}");
    }

    /// <summary>Builds the record for the partial-observation demonstration.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, ObservationResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Partial observation (D7, D8; P6)",
            $"x = {LaboratoryFormat.Vector(result.X)}",
            $"y = {LaboratoryFormat.Vector(result.Y)}",
            $"n = {LaboratoryFormat.Number(result.PrefixLength)}",
            $"pi_n(x) = {LaboratoryFormat.Vector(result.ObservedX)}; pi_n(y) = {LaboratoryFormat.Vector(result.ObservedY)}",
            $"observations coincide: {YesNo(result.ObservationsCoincide)}; full vectors equal: {YesNo(result.VectorsEqual)}",
            $"differing indices: {LaboratoryFormat.Indices(result.DifferingIndices)}; unobserved differing indices: {LaboratoryFormat.Indices(result.OmittedDifferingIndices)}");
    }

    private static string Build(string request, string demonstration, params string[] lines)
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
