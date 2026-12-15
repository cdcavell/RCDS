using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Core.Tests.Rcds006;

/// <summary>Tests of the reusable exact finite analysis contract for interactive callers.</summary>
public sealed class ObservationAnalysisTests
{
    [Fact]
    public void P1P3_ComplementaryCoordinates_ReturnIndividualAndJointResults()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Row(0, 1)]);
        ObservationAnalysis result = family.Analyze([3, 5]);

        Assert.Equal(Vector(3, 5), result.Input);
        Assert.Equal(Vector(3), result.Components[0].Output);
        Assert.Equal(Vector(5), result.Components[1].Output);
        Assert.Equal(Vector(3, 5), result.JointOutput);
        Assert.All(result.Components, component =>
        {
            Assert.Equal(1, component.Rank);
            Assert.False(component.IsInjective);
        });
        Assert.True(result.IsJointlyInjective);
        Assert.Equal(2, result.JointRank);
        Assert.Equal(2, result.SubfamilyBound);
        Assert.Null(result.CollisionWitness);
        Assert.Equal([0, 1], result.Reduction.SelectedIndices);
        Assert.Equal([2, 1, 0], result.Reduction.KernelDimensions);
        Assert.Equal(Vector(3, 5), result.SelectedOutput);
    }

    [Fact]
    public void P1P2_RedundantCoordinates_ReturnNonzeroCollisionAndPreserveKernel()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Row(2, 0)]);
        ObservationAnalysis result = family.Analyze([3, 5]);

        Assert.Equal(Vector(3, 6), result.JointOutput);
        Assert.False(result.IsJointlyInjective);
        Assert.Equal(1, result.JointRank);
        Assert.Equal(1, result.CommonKernel.Dimension);
        Assert.Equal(1, result.SubfamilyBound);
        IReadOnlyList<BigInteger> witness = Assert.IsAssignableFrom<IReadOnlyList<BigInteger>>(result.CollisionWitness);
        Assert.Contains(witness, coordinate => !coordinate.IsZero);
        Assert.Equal(Vector(0, 0), family.JointApply(family.AllIndices, witness));
        Assert.Equal([0], result.Reduction.SelectedIndices);
        Assert.Equal([2, 1], result.Reduction.KernelDimensions);
        Assert.True(result.CommonKernel.IsSameSubspaceAs(result.Reduction.Kernel));
        Assert.Equal(Vector(3), result.SelectedOutput);
    }

    [Fact]
    public void P1_DifferentScalarMaps_ReturnExactSignedOutputs()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 1), LinearObservation.Row(1, -1)]);
        ObservationAnalysis result = family.Analyze([3, 5]);

        Assert.Equal(Vector(8, -2), result.JointOutput);
        Assert.Equal(2, result.JointRank);
        Assert.True(result.IsJointlyInjective);
    }

    [Fact]
    public void P1P2_MultirowAndRepeatedMaps_PreserveOriginalIndicesAndRowOrder()
    {
        LinearObservation map = new(3, [[0, 1, 0], [0, 0, 1]]);
        ObservationFamily family = new(3, [map, map, LinearObservation.Row(1, 0, 0)]);
        ObservationAnalysis result = family.Analyze([7, 2, 3]);

        Assert.Equal([0, 1, 2], result.Components.Select(component => component.Index));
        Assert.Equal(Vector(2, 3, 2, 3, 7), result.JointOutput);
        Assert.Equal(2, result.Components[0].Rank);
        Assert.Equal([2, 0], result.Reduction.SelectedIndices);
        Assert.Equal([3, 2, 0], result.Reduction.KernelDimensions);
        Assert.Equal(Vector(7, 2, 3), result.SelectedOutput);
        Assert.True(result.IsJointlyInjective);
    }

    [Fact]
    public void P1P2_EmptyAndZeroFamilies_RespectDomainConventions()
    {
        ObservationAnalysis empty = new ObservationFamily(2, []).Analyze([1, 2]);
        Assert.Empty(empty.Components);
        Assert.Empty(empty.JointOutput);
        Assert.Equal(2, empty.CommonKernel.Dimension);
        Assert.False(empty.IsJointlyInjective);
        Assert.Empty(empty.Reduction.SelectedIndices);
        Assert.Equal(0, empty.SubfamilyBound);
        Assert.NotNull(empty.CollisionWitness);

        ObservationAnalysis zeroMaps = new ObservationFamily(
            2, [LinearObservation.Zero(2, 0), LinearObservation.Zero(2, 2)]).Analyze([1, 2]);
        Assert.Empty(zeroMaps.Components[0].Output);
        Assert.Equal(Vector(0, 0), zeroMaps.JointOutput);
        Assert.Empty(zeroMaps.Reduction.SelectedIndices);
        Assert.False(zeroMaps.IsJointlyInjective);

        ObservationAnalysis zeroDomain = new ObservationFamily(0, [LinearObservation.Zero(0, 1)]).Analyze([]);
        Assert.Equal(Vector(0), zeroDomain.JointOutput);
        Assert.True(zeroDomain.Components[0].IsInjective);
        Assert.True(zeroDomain.IsJointlyInjective);
        Assert.Null(zeroDomain.CollisionWitness);
        Assert.Equal([0], zeroDomain.Reduction.KernelDimensions);
        Assert.Empty(zeroDomain.Reduction.SelectedIndices);
    }

    [Fact]
    public void Analysis_ValidatesInputAndRetainsEvaluatedInputSnapshot()
    {
        ObservationFamily family = new(2, [LinearObservation.Identity(2)]);
        Assert.Throws<ArgumentNullException>(() => family.Analyze(null!));
        Assert.Throws<ArgumentException>(() => family.Analyze([1]));
        Assert.Throws<ArgumentException>(() => new ObservationFamily(2, []).Analyze([1]));

        BigInteger[] input = [1, 2];
        ObservationAnalysis result = family.Analyze(input);
        input[0] = 99;

        Assert.Equal(Vector(1, 2), result.Input);
        Assert.Equal(Vector(1, 2), result.JointOutput);
        Assert.True(result.Components[0].IsInjective);
    }

    [Fact]
    public void Analysis_ResultCollectionsCannotBeChangedByCasting()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Row(2, 0)]);
        ObservationAnalysis result = family.Analyze([3, 5]);

        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)result.Input)[0] = 99);
        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)result.JointOutput)[0] = 99);
        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)result.Components[0].Output)[0] = 99);
        Assert.Throws<NotSupportedException>(() => ((IList<ObservationEvaluation>)result.Components)[0] = result.Components[1]);
        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)result.SelectedOutput)[0] = 99);
        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)result.CollisionWitness!)[0] = 99);
        Assert.Equal(Vector(3, 6), result.JointOutput);
    }

    private static BigInteger[] Vector(params int[] values)
    {
        return [.. values.Select(value => (BigInteger)value)];
    }
}
