using System.Text.Json.Nodes;
using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Regression tests for the RCDS-005 finite checks (issue #46). Expected values are the results recorded for the
/// issue #20 Python artifact; they are finite computational findings, not proofs of any obligation.
/// </summary>
public sealed class FiniteChecksTests
{
    private const string _pythonReferenceFile = "rcds-005-finite-checks.python-66354de.json";

    private static readonly FiniteChecksReport _report = FiniteChecks.Run();

    [Fact]
    public void P1_AllVectorsHaveExpectedComponentLengths()
    {
        Assert.Equal(1093, _report.VectorCases);
    }

    [Fact]
    public void P2_AllSquaredNormsAgreeExactly()
    {
        Assert.Equal(0, _report.MaxExactNormSquaredDifference);
    }

    [Fact]
    public void P3_DomainAndProductRoundTripsPass()
    {
        Assert.Equal(1093, _report.ProductRoundTripCases);
    }

    [Fact]
    public void P5_CoordinatewiseEquivalenceHoldsForAllOrderedPairs()
    {
        Assert.Equal(597871, _report.CoordinatewiseOrderPairCases);
    }

    [Fact]
    public void P5_LexicographicPreservationCounterexampleIsReproduced()
    {
        OrderWitness witness = _report.LexicographicPreservationCounterexample;

        Assert.Equal([-1, -1, 0], witness.Left);
        Assert.Equal([-1, 0, -1], witness.Right);
        Assert.Equal([-1, 0], witness.SplitLeft.Even);
        Assert.Equal([-1], witness.SplitLeft.Odd);
        Assert.Equal([-1, -1], witness.SplitRight.Even);
        Assert.Equal([0], witness.SplitRight.Odd);
    }

    [Fact]
    public void P5_LexicographicReflectionCounterexampleIsReproduced()
    {
        OrderWitness witness = _report.LexicographicReflectionCounterexample;

        Assert.Equal([-1, 0, -1], witness.Left);
        Assert.Equal([-1, -1, 0], witness.Right);
        Assert.Equal([-1, -1], witness.SplitLeft.Even);
        Assert.Equal([0], witness.SplitLeft.Odd);
        Assert.Equal([-1, 0], witness.SplitRight.Even);
        Assert.Equal([-1], witness.SplitRight.Odd);
    }

    [Fact]
    public void P6_CollisionsAndFullFamilyRecoveryAreReproduced()
    {
        Assert.Equal(21, _report.ProperPrefixCollisionCases);
        Assert.Equal(120, _report.ProperCoordinateSubfamilyCollisionCases);
        Assert.Equal(7, _report.FullFiniteCoordinateFamilyInjectiveDimensions);
    }

    [Fact]
    public void Json_EqualsPythonReferenceOutput_IgnoringFormattingAndKeyOrder()
    {
        string referencePath = Path.Combine(AppContext.BaseDirectory, "Rcds005", _pythonReferenceFile);
        var reference = JsonNode.Parse(File.ReadAllText(referencePath));

        var actual = JsonNode.Parse(_report.ToJson());

        Assert.True(JsonNode.DeepEquals(reference, actual), "C# report differs from the Python reference output.");
    }

    [Fact]
    public void Run_IsDeterministic()
    {
        Assert.Equal(FiniteChecks.Run().ToJson(), FiniteChecks.Run().ToJson());
    }
}
