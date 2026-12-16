using System.Numerics;
using RCDS.Core.Rcds003;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Checks that the issue #105 RCDS-003 laboratory arranges RCDS.Core results faithfully, against expected values
/// specified independently from the record.
/// </summary>
public sealed class Rcds003LaboratoryTests
{
    [Fact]
    public void Functor_TabulatesEveryPairInLexicographicOrder()
    {
        Rcds003FunctorResult result = Rcds003Laboratory.Functor(new FiniteFunction(2, 3, [2, 0]), new FiniteFunction(3, 2, [1, 1, 0]));

        Assert.True(result.Check.AllHold);
        Assert.Equal(
            [new OrderedPair(0, 0), new OrderedPair(0, 1), new OrderedPair(1, 0), new OrderedPair(1, 1)],
            result.Rows.Select(row => row.Input));
        Assert.Equal(
            [new OrderedPair(2, 2), new OrderedPair(2, 0), new OrderedPair(0, 2), new OrderedPair(0, 0)],
            result.Rows.Select(row => row.MapF));
        // g o f = [0, 1], so P(g o f)(x, y) = (gf(x), gf(y)).
        Assert.Equal(
            [new OrderedPair(0, 0), new OrderedPair(0, 1), new OrderedPair(1, 0), new OrderedPair(1, 1)],
            result.Rows.Select(row => row.MapOfComposite));
        Assert.All(result.Rows, row => Assert.True(row.Agrees));
    }

    [Fact]
    public void AlgebraMorphisms_FormatPairsAndElements()
    {
        // Source ({0, 1}, pi_1), target ({0, 1}, pi_2), candidate id: fails at (0, 1) and (1, 0).
        Rcds003MorphismResult result = Rcds003Laboratory.AlgebraMorphisms(
            ProductFunctor.FirstProjection(2),
            ProductFunctor.SecondProjection(2),
            FiniteFunction.Identity(2));

        Assert.True(result.IsAlgebra);
        Assert.Equal("(0, 1)", result.SourceStructure[1].Input);
        Assert.Equal("0", result.SourceStructure[1].Output);
        Assert.Equal(4, result.CensusRows.Count);
        Assert.Equal(["[0, 0]", "[1, 1]"], result.CensusRows.Where(row => row.IsMorphism).Select(row => row.Values));
        Assert.Equal(["(0, 1)", "(1, 0)"], result.CandidateRows.Where(row => !row.Holds).Select(row => row.Input));
    }

    [Fact]
    public void CoalgebraMorphisms_FormatSidesAsPairs()
    {
        Rcds003MorphismResult result = Rcds003Laboratory.CoalgebraMorphisms(
            new FiniteFunction(2, 4, [0, 3]),
            FiniteFunction.Identity(1),
            new FiniteFunction(2, 1, [0, 0]));

        Assert.False(result.IsAlgebra);
        Assert.Equal(1, result.MorphismCount);
        Assert.Equal(["(0, 0)", "(0, 0)"], result.CandidateRows.Select(row => row.Left));
        Assert.True(result.TargetStructureIsInvertible);
        Assert.False(result.SourceStructureIsInvertible);
    }

    [Fact]
    public void FixedPoints_ReportsTheCensusAndTheCandidate()
    {
        Rcds003FixedPointResult result = Rcds003Laboratory.FixedPoints(1, new FiniteFunction(1, 1, [0]));

        Assert.Equal(BigInteger.One, result.Census.BijectionCount);
        Assert.Equal("(0, 0)", result.FirstBijection!.Single().Output);
        Assert.True(result.Candidate!.IsBijection);
    }

    [Fact]
    public void Pairing_TabulatesTheRecordValues()
    {
        Rcds003PairingResult result = Rcds003Laboratory.Pairing(4, 2, 1, 5);

        Assert.Equal([(0, 0), (1, 0), (0, 1), (2, 0), (1, 1), (0, 2)], result.Table.Select(row => ((int)row.Decoding.First, (int)row.Decoding.Second)));
        Assert.True(result.DecodingRoundTrips);
        Assert.Equal(new BigInteger(7), result.Encoded); // q(2, 1) = T(3) + 1 = 7.
        Assert.True(result.EncodingRoundTrips);
        Assert.True(result.AllTabulatedChecksHold);
        Assert.Equal([BigInteger.Zero], result.DiagonalFixedPoints);
    }
}
