namespace RCDS.Core.Rcds007;

/// <summary>Exact output for one bounded quarter-turn clock calculation.</summary>
public sealed record Rcds007ClockResult(
    int ReadingQuarterTurns,
    int ZeroShiftQuarterTurns,
    int ComparisonQuarterTurns,
    int ClockParticle,
    int EffectiveReadingQuarterTurns,
    Rcds007Fraction ConditioningProbability,
    Rcds007Fraction ConditionalExpectation,
    Rcds007Fraction ClockOverlapSquared,
    string ProjectorOffDiagonal,
    int RestJxCoefficient,
    int RestJyCoefficient,
    bool SameProjector,
    bool OrthogonalProjectors,
    bool SameClockVector,
    bool OppositeClockVector)
{
    /// <summary>Gets the rest particle.</summary>
    public int RestParticle => ClockParticle == 1 ? 2 : 1;
}
