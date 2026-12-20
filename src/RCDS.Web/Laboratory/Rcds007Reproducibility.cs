using System.Globalization;
using System.Text;
using RCDS.Core.Rcds007;

namespace RCDS.Web.Laboratory;

/// <summary>Builds the plain-text reproducibility record for the RCDS-007 specimen.</summary>
public static class Rcds007Reproducibility
{
    /// <summary>Builds the record.</summary>
    public static string For(string request, Rcds007ClockResult result)
    {
        ArgumentNullException.ThrowIfNull(result);
        var builder = new StringBuilder();
        builder.AppendLine("RCDS interactive laboratory, RCDS-007 two-spin relational-clock specimen. Independent human review pending (issue #204). Bounded exact illustration, not proof, physical validation or a derivation of temporal order.");
        builder.AppendLine("Declared model: n = 2, j = 1/2, hbar = 1, H_c = H_r = omega J_z, stationary state (|up,down> + i|down,up>)/sqrt(2), zero state |+x>, A = J_x on the rest particle.");
        builder.AppendLine(CultureInfo.InvariantCulture, $"Inputs: omega tau = {result.ReadingQuarterTurns} pi/2; omega delta = {result.ZeroShiftQuarterTurns} pi/2; comparison omega tau' = {result.ComparisonQuarterTurns} pi/2; clock particle {result.ClockParticle}; rest particle {result.RestParticle}.");
        builder.AppendLine(CultureInfo.InvariantCulture, $"Conditioning probability: {result.ConditioningProbability}; conditional expectation: {result.ConditionalExpectation}; clock overlap squared: {result.ClockOverlapSquared}.");
        builder.AppendLine(CultureInfo.InvariantCulture, $"Same projector: {YesNo(result.SameProjector)}; orthogonal projectors: {YesNo(result.OrthogonalProjectors)}; same clock vector: {YesNo(result.SameClockVector)}; opposite clock vector: {YesNo(result.OppositeClockVector)}.");
        builder.AppendLine("Request: " + request);
        builder.Append("RCDS.Core version: " + LaboratoryFormat.CoreVersion);
        return builder.ToString();
    }

    private static string YesNo(bool value) => value ? "yes" : "no";
}
