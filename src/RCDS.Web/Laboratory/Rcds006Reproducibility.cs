using System.Text;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Builds the plain-text reproducibility record shown under each RCDS-006 calculation: the request, the inputs, the
/// exact outputs, the reduction trace and the RCDS.Core version that computed them.
/// </summary>
public static class Rcds006Reproducibility
{
    private const string _header =
        "RCDS interactive laboratory, RCDS-006 finite-dimensional exact linear demonstration. "
        + "Independent human review pending (issue #89). Not a proof.";

    /// <summary>Builds the record for the two-dimensional pair explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds006PairResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Two-dimensional pair (D1-D5; P1-P3)",
            [
                $"T1(x, y) = {LaboratoryFormat.Number(result.A)} x + {LaboratoryFormat.Number(result.B)} y (index 0); "
                    + $"T2(x, y) = {LaboratoryFormat.Number(result.C)} x + {LaboratoryFormat.Number(result.D)} y (index 1)",
                .. FamilyLines(result.Family, index => index == 0 ? "T1" : "T2"),
            ]);
    }

    /// <summary>Builds the record for the finite family explorer.</summary>
    /// <param name="request">The request path and query that reproduce the calculation.</param>
    /// <param name="result">The result.</param>
    /// <returns>The record.</returns>
    public static string For(string request, Rcds006FamilyResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Build(
            request,
            "Finite family (D1-D5; P1-P3)",
            [
                $"n = {result.DomainDimension}; family size = {result.Count}",
                .. result.Observations.Select((observation, index) =>
                    $"T{LaboratoryFormat.Number(index)} = {LaboratoryFormat.Matrix(observation)} : R^{result.DomainDimension} -> R^{observation.CodomainDimension}"),
                .. FamilyLines(result, index => "T" + LaboratoryFormat.Number(index)),
            ]);
    }

    private static IEnumerable<string> FamilyLines(Rcds006FamilyResult result, Func<int, string> name)
    {
        var analysis = result.Analysis;
        yield return $"v = {LaboratoryFormat.Vector(analysis.Input)}";
        foreach (var component in analysis.Components)
        {
            yield return $"{name(component.Index)}(v) = {LaboratoryFormat.Vector(component.Output)}; rank {component.Rank}; "
                + $"dim ker {component.Kernel.Dimension}; ker = {LaboratoryFormat.Span(component.Kernel.Basis)}; "
                + $"injective: {YesNo(component.IsInjective)}";
        }

        yield return $"T_I(v) = {LaboratoryFormat.Vector(analysis.JointOutput)}";
        yield return $"joint rank = {analysis.JointRank}; dim K_I = {analysis.CommonKernel.Dimension}; "
            + $"K_I = {LaboratoryFormat.Span(analysis.CommonKernel.Basis)}; jointly injective: {YesNo(analysis.IsJointlyInjective)}";
        if (result.Collision is { } collision)
        {
            string relation = collision.OutputsEqual ? "=" : "!=";
            yield return $"collision certificate: T_I(0) = {LaboratoryFormat.Vector(collision.JointOutputOfZero)} {relation} "
                + $"T_I({LaboratoryFormat.Vector(collision.Witness)}) = {LaboratoryFormat.Vector(collision.JointOutputOfWitness)}";
            yield return $"collision outputs equal: {YesNo(collision.OutputsEqual)}";
        }

        yield return $"selected J (original indices, selection order) = {LaboratoryFormat.Indices(result.SelectedIndices)} = "
            + $"{{{string.Join(", ", result.SelectedIndices.Select(name))}}}; "
            + $"dim K_J by stage = {LaboratoryFormat.Indices(analysis.Reduction.KernelDimensions)}";
        yield return $"|J| = {result.SelectedIndices.Count} <= n - dim K_I = {analysis.SubfamilyBound}: {YesNo(result.WithinBound)}; "
            + $"K_J = K_I: {YesNo(result.SelectedKernelEqualsCommonKernel)}";
        yield return $"T_J(v) = {LaboratoryFormat.Vector(analysis.SelectedOutput)}; reduction consistent: {YesNo(result.ReductionConsistent)}";
        foreach (Rcds006ReductionStep step in result.Steps)
        {
            yield return $"Step {step.Step}: add index {step.AddedIndex} ({name(step.AddedIndex)}); "
                + $"rank {result.DomainDimension - step.DimensionBefore} -> {result.DomainDimension - step.DimensionAfter}; "
                + $"dim K_J {step.DimensionBefore} -> {step.DimensionAfter}";
            yield return $"  K_J before = {LaboratoryFormat.Span(step.KernelBefore)}";
            yield return $"  {name(step.AddedIndex)} on previous basis (in order) = "
                + string.Join("; ", step.OutputsOnKernelBefore.Select(LaboratoryFormat.Vector));
            yield return $"  K_J after = {LaboratoryFormat.Span(step.KernelAfter)}";
        }

        if (result.Comparison is { } comparison)
        {
            yield return $"w = {LaboratoryFormat.Vector(comparison.W)}; T_I(w) = {LaboratoryFormat.Vector(comparison.JointOutputOfW)}; "
                + $"T_I(v) = T_I(w): {YesNo(comparison.JointOutputsEqual)}; v - w in K_I: {YesNo(comparison.DifferenceInCommonKernel)}; "
                + $"T_J(v) = T_J(w): {YesNo(comparison.SelectedOutputsEqual)}";
            yield return $"v - w = {LaboratoryFormat.Vector(comparison.Difference)}; v = w: {YesNo(comparison.InputsEqual)}; "
                + $"T_J(w) = {LaboratoryFormat.Vector(comparison.SelectedOutputOfW)}; pair collision: {YesNo(comparison.IsCollision)}";
        }
    }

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
