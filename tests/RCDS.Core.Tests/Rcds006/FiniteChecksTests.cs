using System.Text.Json.Nodes;
using RCDS.Core.Rcds006;

namespace RCDS.Core.Tests.Rcds006;

/// <summary>
/// Regression tests for the RCDS-006 finite-check report. Expected values were produced by the first run of the
/// checks; they are finite computational findings, not proofs of P1 to P3.
/// </summary>
public sealed class FiniteChecksTests
{
    private static readonly FiniteChecksReport _report = FiniteChecks.Run();

    [Fact]
    public void Report_PassesWithZeroCounterexamples()
    {
        JsonNode root = JsonNode.Parse(_report.ToJson())!;

        Assert.Equal("passed", (string?)root["status"]);
        Assert.Equal(0, (int?)root["checks"]!["counterexamples"]);
    }

    [Fact]
    public void Report_CountsAreReproduced()
    {
        Assert.Equal(48698, _report.KernelMembershipChecks);
        Assert.Equal(152581, _report.OutputEqualityPairChecks);
        Assert.Equal(31040, _report.SubfamiliesChecked);
        Assert.Equal(6624, _report.RankCertificates);
    }

    [Fact]
    public void Report_RecordsInputsRunCommandEnvironmentAndOmissions()
    {
        JsonNode root = JsonNode.Parse(_report.ToJson())!;

        Assert.Equal(FiniteChecksReport.RunCommand, (string?)root["run_command"]);
        Assert.Equal(FiniteChecksReport.Environment, (string?)root["environment"]);
        Assert.Equal(6006, (int?)root["random_families"]!["seed"]);
        Assert.NotNull(root["random_families"]!["generator"]);
        JsonArray matrices = root["cases"]![0]!["matrices"]!.AsArray();
        Assert.Equal("[[[1,0]],[[0,1]]]", matrices.ToJsonString());
        Assert.Contains(FiniteChecksReport.Limitations, limitation => limitation.Contains("cross-checks", StringComparison.Ordinal));
        Assert.Contains(FiniteChecksReport.Limitations, limitation => limitation.Contains("enumeration shares the kernel solver", StringComparison.Ordinal));
        Assert.Contains(FiniteChecksReport.Limitations, limitation => limitation.Contains("not claimed to be minimal", StringComparison.Ordinal));
    }

    [Fact]
    public void RandomFamilies_SummaryIsReproduced()
    {
        Assert.Equal(new RandomFamilySummary(6006, 1000, 359, 641, 210, 748, 66), _report.RandomFamilies);
    }

    [Theory]
    [InlineData("complementary_coordinates", 0, 2, true, 2, 2)]
    [InlineData("redundant_nonseparation", 1, 1, false, 4, 1)]
    [InlineData("affine_line_sample", 0, 2, true, 7, 2)]
    [InlineData("coordinate_maps_n6", 0, 6, true, 6, 6)]
    [InlineData("zero_domain_empty_family", 0, 0, true, 0, 0)]
    [InlineData("zero_domain_zero_maps", 0, 0, true, 0, 0)]
    [InlineData("empty_family_n3", 3, 0, false, 0, 0)]
    [InlineData("all_zero_maps_n2", 2, 0, false, 3, 0)]
    [InlineData("repeated_nonzero_map", 1, 1, false, 3, 1)]
    [InlineData("repeated_zero_map", 2, 0, false, 3, 0)]
    [InlineData("one_injective_member", 0, 2, true, 2, 1)]
    public void ValidationCase_MatchesTheRecord(
        string name,
        int commonKernelDimension,
        int bound,
        bool jointlyInjective,
        int nonInjectiveComponents,
        int minimumPreservingSize)
    {
        CaseResult result = Assert.Single(_report.Cases, item => item.Name == name);

        Assert.Equal(commonKernelDimension, result.CommonKernelDimension);
        Assert.Equal(bound, result.Bound);
        Assert.Equal(jointlyInjective, result.JointlyInjective);
        Assert.Equal(nonInjectiveComponents, result.NonInjectiveComponents);
        Assert.Equal(minimumPreservingSize, result.MinimumPreservingSubfamilySize);
        Assert.True(result.SelectedIndices.Count <= result.Bound);
    }

    [Fact]
    public void ValidationCases_CoverEveryComputableRecordCase()
    {
        string[] recordCases = [.. _report.Cases.Select(item => item.RecordCase.Split(' ')[0]).Distinct()];

        Assert.Equal(["1", "2", "3", "4", "6"], recordCases);
        Assert.Contains(FiniteChecksReport.Limitations, limitation => limitation.Contains("case 5", StringComparison.Ordinal));
    }

    [Fact]
    public void Run_IsDeterministic()
    {
        Assert.Equal(FiniteChecks.Run().ToJson(), FiniteChecks.Run().ToJson());
    }
}
