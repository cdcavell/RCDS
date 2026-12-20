namespace RCDS.Core.Rcds007;

/// <summary>
/// Exact quarter-turn evaluation of the single two-spin Page-Wootters instance recorded for RCDS-007.
/// The integer inputs denote angles in units of pi/2; this is a finite illustration, not a continuous proof.
/// </summary>
public static class Rcds007RelationalClock
{
    /// <summary>Evaluates the declared instance at one reading and one comparison reading.</summary>
    public static Rcds007ClockResult Evaluate(int readingQuarterTurns, int zeroShiftQuarterTurns, int comparisonQuarterTurns, int clockParticle)
    {
        if (clockParticle is not (1 or 2))
        {
            throw new ArgumentOutOfRangeException(nameof(clockParticle), clockParticle, "The clock particle must be 1 or 2.");
        }

        int effective = checked(readingQuarterTurns + zeroShiftQuarterTurns);
        int difference = checked(comparisonQuarterTurns - readingQuarterTurns);
        int expectationNumerator = (clockParticle == 1 ? 1 : -1) * SinQuarterTurn(effective);
        int normalizedProjectorDifference = Mod(difference, 4);
        int normalizedVectorDifference = Mod(difference, 8);

        return new Rcds007ClockResult(
            readingQuarterTurns,
            zeroShiftQuarterTurns,
            comparisonQuarterTurns,
            clockParticle,
            effective,
            new Rcds007Fraction(1, 2),
            new Rcds007Fraction(expectationNumerator, 2),
            normalizedProjectorDifference switch
            {
                0 => new Rcds007Fraction(1, 1),
                2 => new Rcds007Fraction(0, 1),
                _ => new Rcds007Fraction(1, 2),
            },
            ExpMinusIQuarterTurn(effective),
            CosQuarterTurn(readingQuarterTurns),
            -SinQuarterTurn(readingQuarterTurns),
            normalizedProjectorDifference == 0,
            normalizedProjectorDifference == 2,
            normalizedVectorDifference == 0,
            normalizedVectorDifference == 4);
    }

    private static int SinQuarterTurn(int index) => Mod(index, 4) switch { 0 => 0, 1 => 1, 2 => 0, _ => -1 };

    private static int CosQuarterTurn(int index) => Mod(index, 4) switch { 0 => 1, 1 => 0, 2 => -1, _ => 0 };

    private static string ExpMinusIQuarterTurn(int index) => Mod(index, 4) switch { 0 => "1", 1 => "-i", 2 => "-1", _ => "i" };

    private static int Mod(int value, int modulus) => ((value % modulus) + modulus) % modulus;
}
