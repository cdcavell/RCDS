using System.Numerics;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Presentation-boundary checks for the issue #94 RCDS-006 explorer: the expected outputs and reduction traces of the
/// record's validation cases, computed through the shared RCDS.Core artifact of issue #91 and compared with the values
/// recorded there. Finite examples only; they prove nothing about P1 to P3.
/// </summary>
public sealed class Rcds006LaboratoryTests
{
    private static readonly int[][] _x = [[1, 0]];
    private static readonly int[][] _y = [[0, 1]];

    [Theory]
    [InlineData(1, 0, 0, 1, new long[] { 3, 5 }, 2)]
    [InlineData(1, 0, 2, 0, new long[] { 3, 6 }, 1)]
    [InlineData(1, 1, 1, -1, new long[] { 8, -2 }, 2)]
    public void Pair_IssuePresets_GiveTheStatedJointOutputsAndRanks(long a, long b, long c, long d, long[] joint, int rank)
    {
        Rcds006PairResult result = Rcds006Laboratory.Pair(a, b, c, d, 3, 5);

        Assert.Equal(joint.Select(value => (BigInteger)value), result.Family.Analysis.JointOutput);
        Assert.Equal(rank, result.Family.Analysis.JointRank);
        Assert.Equal(rank == 2, result.Family.Analysis.IsJointlyInjective);
        Assert.True(result.Family.ReductionConsistent);
    }

    [Fact]
    public void Pair_Redundant_ShowsTheComputedWitness_AndAGenuineCollision()
    {
        Rcds006FamilyResult family = Rcds006Laboratory.Pair(1, 0, 2, 0, 3, 5).Family;

        Assert.NotNull(family.Collision);
        Assert.Equal([BigInteger.Zero, BigInteger.One], family.Collision.Witness);
        Assert.Equal(family.Analysis.CollisionWitness, family.Collision.Witness);
        Assert.Equal([BigInteger.Zero, BigInteger.Zero], family.Collision.JointOutputOfZero);
        Assert.True(family.Collision.OutputsEqual);
        Assert.Equal([0], family.SelectedIndices);
    }

    [Fact]
    public void Case1_ComplementaryCoordinates_SeparateJointlyWithoutAnInjectiveMember()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [_x, _y], [3, 5], null);

        Assert.True(result.Analysis.IsJointlyInjective);
        Assert.Empty(result.InjectiveIndices);
        Assert.True(result.IsJointSeparationWithoutInjectiveMember);
        Assert.Null(result.Collision);
        Assert.Equal([0, 1], result.SelectedIndices);
        Assert.Equal([2, 1, 0], result.Analysis.Reduction.KernelDimensions);
        Assert.Equal(2, result.Analysis.SubfamilyBound);
    }

    [Fact]
    public void Case2_RedundantFamily_KeepsItsAmbiguity_AndComparisonCollides()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [[[1, 0]], [[-2, 0]], [[3, 0]], [[1, 0]]], [3, 5], [3, 9]);

        Assert.False(result.Analysis.IsJointlyInjective);
        Assert.Equal(1, result.Analysis.CommonKernel.Dimension);
        Assert.Equal([0], result.SelectedIndices);
        Assert.Equal(1, result.Analysis.SubfamilyBound);
        Assert.True(result.SelectedKernelEqualsCommonKernel);
        Assert.NotNull(result.Comparison);
        Assert.True(result.Comparison.IsCollision);
        Assert.True(result.Comparison.DifferenceInCommonKernel);
        Assert.True(result.Comparison.SelectedOutputsEqual);
    }

    [Fact]
    public void Case3_FiniteSampleOfXPlusTY_SelectsTMinus3AndMinus2()
    {
        IReadOnlyList<int[]>[] family = [.. Enumerable.Range(-3, 7).Select(t => (IReadOnlyList<int[]>)[[1, t]])];

        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, family, [3, 5], null);

        Assert.True(result.Analysis.IsJointlyInjective);
        Assert.Empty(result.InjectiveIndices);
        Assert.Equal([0, 1], result.SelectedIndices);
        for (int index = 0; index < 7; index++)
        {
            int t = index - 3;
            Assert.Equal([new BigInteger(-t), BigInteger.One], result.Analysis.Components[index].Kernel.Basis[0]);
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void Case4_CoordinateMaps_NeedAllNIndices(int n)
    {
        IReadOnlyList<int[]>[] family =
            [.. Enumerable.Range(0, n).Select(i => (IReadOnlyList<int[]>)[[.. Enumerable.Range(0, n).Select(j => i == j ? 1 : 0)]])];

        Rcds006FamilyResult result = Rcds006Laboratory.Family(n, family, [.. Enumerable.Repeat(1L, n)], null);

        Assert.Equal(Enumerable.Range(0, n), result.SelectedIndices);
        Assert.Equal(n, result.Analysis.SubfamilyBound);
        Assert.True(result.ReductionConsistent);
    }

    [Fact]
    public void Case6_ZeroDimensionalDomain_EveryMapIsInjective()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(0, [[], [[]], [[], []]], [], null);

        Assert.All(result.Analysis.Components, component => Assert.True(component.IsInjective));
        Assert.True(result.Analysis.IsJointlyInjective);
        Assert.Empty(result.SelectedIndices);
        Assert.Empty(result.Steps);
        Assert.Equal(3, result.Analysis.JointOutput.Count);
    }

    [Fact]
    public void Case6_EmptyFamily_HasTheWholeSpaceAsKernel()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [], [3, 5], [0, 0]);

        Assert.Equal(2, result.Analysis.CommonKernel.Dimension);
        Assert.False(result.Analysis.IsJointlyInjective);
        Assert.Empty(result.Analysis.JointOutput);
        Assert.Empty(result.SelectedIndices);
        Assert.True(result.Comparison!.IsCollision);
        Assert.False(result.IsJointSeparationWithoutInjectiveMember);
    }

    [Fact]
    public void Case6_EmptyFamilyOnZeroDomain_IsInjective()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(0, [], [], null);

        Assert.True(result.Analysis.IsJointlyInjective);
        Assert.Null(result.Collision);
    }

    [Fact]
    public void Case6_AllZeroMaps_SelectNothing()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [[[0, 0]], [[0, 0], [0, 0]], []], [3, 5], null);

        Assert.Equal(2, result.Analysis.CommonKernel.Dimension);
        Assert.Empty(result.SelectedIndices);
        Assert.Equal(0, result.Analysis.SubfamilyBound);
        Assert.NotNull(result.Collision);
    }

    [Fact]
    public void Case6_RepeatedMap_AddsNoDistinctions()
    {
        int[][] sum = [[1, 1]];
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [sum, sum, sum], [3, 5], [4, 4]);

        Assert.Equal(1, result.Analysis.CommonKernel.Dimension);
        Assert.Equal([0], result.SelectedIndices);
        Assert.True(result.Comparison!.IsCollision);
    }

    [Fact]
    public void Case6_OneInjectiveMember_SelectionIsWithinTheBoundButNotMinimal()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [_x, [[1, 0], [0, 1]], _y], [3, 5], null);

        Assert.Equal([1], result.InjectiveIndices);
        Assert.Equal([0, 1], result.SelectedIndices);
        Assert.False(result.IsJointSeparationWithoutInjectiveMember);
        Assert.True(result.WithinBound);
    }

    [Fact]
    public void Steps_CarryAnExactCertificateForEachDimensionDrop()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(3, [[[1, 0, 0], [0, 1, 0]], [[0, 1, 1]]], [1, 2, 3], [1, 2, 4]);

        Assert.Equal([0, 1], result.SelectedIndices);
        Assert.Equal(2, result.Steps.Count);
        Assert.All(result.Steps, step =>
        {
            Assert.True(step.DimensionDropped);
            Assert.NotEmpty(step.SeparatedBasisPositions);
            Assert.Equal(step.KernelBefore.Count, step.OutputsOnKernelBefore.Count);
        });
        Assert.Equal(3, result.Steps[0].DimensionBefore);
        Assert.Equal(1, result.Steps[0].DimensionAfter);
        Assert.Equal([new BigInteger(1), 2, 5], result.Analysis.JointOutput);
        Assert.False(result.Comparison!.JointOutputsEqual);
        Assert.False(result.Comparison.IsCollision);
    }

    [Fact]
    public void Reproducibility_RecordsInputsOutputsAndTheRequest()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(2, [[[1, 0]], [[2, 0]]], [3, 5], null);

        string record = Rcds006Reproducibility.For("/Laboratory/Rcds006/Family?n=2", result);

        Assert.Contains("independent human review pending (issue #89)", record, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("T0 = [1, 0] : R^2 -> R^1", record, StringComparison.Ordinal);
        Assert.Contains("T_I(v) = (3, 6)", record, StringComparison.Ordinal);
        Assert.Contains("K_I = span{(0, 1)}", record, StringComparison.Ordinal);
        Assert.Contains("selected J (original indices, selection order) = (0) = {T0}", record, StringComparison.Ordinal);
        Assert.Contains("ker = span{(0, 1)}", record, StringComparison.Ordinal);
        Assert.Contains("collision outputs equal: yes", record, StringComparison.Ordinal);
        Assert.Contains("T_J(v) = (3); reduction consistent: yes", record, StringComparison.Ordinal);
        Assert.Contains("Step 1: add index 0 (T0); rank 0 -> 1; dim K_J 2 -> 1", record, StringComparison.Ordinal);
        Assert.Contains("K_J before = span{(1, 0), (0, 1)}", record, StringComparison.Ordinal);
        Assert.Contains("T0 on previous basis (in order) = (1); (0)", record, StringComparison.Ordinal);
        Assert.Contains("K_J after = span{(0, 1)}", record, StringComparison.Ordinal);
        Assert.Contains("Request: /Laboratory/Rcds006/Family?n=2", record, StringComparison.Ordinal);
    }

    [Fact]
    public void Reproducibility_RecordsEveryStepAndComparison()
    {
        Rcds006FamilyResult result = Rcds006Laboratory.Family(3, [[[1, 0, 0], [0, 1, 0]], [[0, 1, 1]]], [1, 2, 3], [1, 2, 4]);
        string record = Rcds006Reproducibility.For("/Laboratory/Rcds006/Family", result);

        Assert.Contains("Step 1: add index 0 (T0); rank 0 -> 2; dim K_J 3 -> 1", record, StringComparison.Ordinal);
        Assert.Contains("Step 2: add index 1 (T1); rank 2 -> 3; dim K_J 1 -> 0", record, StringComparison.Ordinal);
        Assert.Contains("T1 on previous basis (in order) = (1)", record, StringComparison.Ordinal);
        Assert.Contains("K_J after = {0}", record, StringComparison.Ordinal);
        Assert.Contains("v - w = (0, 0, -1); v = w: no; T_J(w) = (1, 2, 6); pair collision: no", record, StringComparison.Ordinal);
    }
}
