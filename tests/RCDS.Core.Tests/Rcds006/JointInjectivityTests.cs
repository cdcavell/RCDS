using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Core.Tests.Rcds006;

/// <summary>
/// Finite checks for RCDS-006 P1 (product linearity, <c>ker T_J = K_J</c>, joint injectivity iff <c>K_I = {0}</c>)
/// and P3 (individually non-injective maps that jointly separate).
/// </summary>
/// <remarks>
/// These are finite computational checks on integer matrices. They do not prove P1 or P3, which also cover infinite
/// index sets and arbitrary real codomains.
/// </remarks>
public sealed class JointInjectivityTests
{
    [Fact]
    public void P1_JointMap_IsComponentwiseConcatenation()
    {
        ObservationFamily family = new(3, [LinearObservation.Row(1, 2, 0), new LinearObservation(3, [[0, 1, -1], [4, 0, 0]])]);

        Assert.Equal(Vector(2, -1, 8), family.JointApply([0, 1], Vector(2, 0, 1)));
        Assert.Equal(Vector(-1, 8, 2), family.JointApply([1, 0], Vector(2, 0, 1)));
    }

    [Fact]
    public void P1_JointMap_IsLinearOnAllPairsOfSmallVectors()
    {
        ObservationFamily family = new(3, [LinearObservation.Row(1, 2, 0), new LinearObservation(3, [[0, 1, -1], [4, 0, 3]])]);
        int[] indices = [0, 1];
        BigInteger[] scalars = [-2, 0, 3];

        foreach (BigInteger[] v in FiniteSpace.EnumerateSigned(3))
        {
            foreach (BigInteger[] w in FiniteSpace.EnumerateSigned(3))
            {
                foreach (BigInteger a in scalars)
                {
                    BigInteger[] combined = [.. v.Zip(w, (x, y) => (a * x) + y)];
                    BigInteger[] expected = [.. family.JointApply(indices, v).Zip(family.JointApply(indices, w), (x, y) => (a * x) + y)];

                    Assert.Equal(expected, family.JointApply(indices, combined));
                }
            }
        }
    }

    [Fact]
    public void P1_CommonKernel_IsIntersectionOfComponentKernels()
    {
        // ker [1 1 0] and ker [0 1 1] are planes in R^3; their intersection is the line through (1, -1, 1).
        ObservationFamily family = new(3, [LinearObservation.Row(1, 1, 0), LinearObservation.Row(0, 1, 1)]);

        Subspace kernel = family.CommonKernel();

        Assert.Equal(1, kernel.Dimension);
        Assert.True(kernel.Contains(Vector(1, -1, 1)));
        Assert.True(kernel.IsContainedIn(family.Observations[0].Kernel));
        Assert.True(kernel.IsContainedIn(family.Observations[1].Kernel));
        Assert.False(kernel.Contains(Vector(1, -1, 0)));
        Assert.True(family.Observations[0].Kernel.Contains(Vector(1, -1, 0)));
    }

    [Fact]
    public void P1_NonzeroCommonKernel_GivesAnExplicitCollision()
    {
        ObservationFamily family = new(3, [LinearObservation.Row(1, 1, 0), LinearObservation.Row(0, 1, 1)]);
        BigInteger[] v = Vector(2, 0, -1);
        BigInteger[] w = FiniteSpace.Subtract(v, Vector(1, -1, 1));

        Assert.NotEqual(v, w);
        Assert.Equal(family.JointApply([0, 1], v), family.JointApply([0, 1], w));
    }

    [Fact]
    public void P1_ZeroCommonKernel_HasNoCollisionOnTheFiniteGrid()
    {
        ObservationFamily family = new(3, [LinearObservation.Row(1, 1, 0), LinearObservation.Row(0, 1, 1), LinearObservation.Row(1, 0, 0)]);
        List<string> outputs = [.. FiniteSpace.EnumerateSigned(3).Select(v => string.Join(',', family.JointApply(family.AllIndices, v)))];

        Assert.True(family.CommonKernel().IsZero);
        Assert.Equal(outputs.Count, outputs.Distinct().Count());
    }

    [Fact]
    public void P1_EmptySubfamily_HasKernelEqualToTheWholeSpace()
    {
        ObservationFamily family = new(3, [LinearObservation.Identity(3)]);

        Assert.True(family.CommonKernel([]).IsSameSubspaceAs(Subspace.Whole(3)));
        Assert.Empty(family.JointApply([], Vector(1, 2, 3)));
    }

    [Fact]
    public void P1_ZeroCodomainMap_HasWholeKernel()
    {
        var toZeroSpace = LinearObservation.Zero(2, 0);

        Assert.Equal(0, toZeroSpace.CodomainDimension);
        Assert.Equal(2, toZeroSpace.Kernel.Dimension);
        Assert.Empty(toZeroSpace.Apply(Vector(1, -1)));
    }

    [Fact]
    public void P1_FractionalPivots_AreHandledExactly()
    {
        // ker [3 2 0] needs the fraction -2/3 during row reduction; the integer basis vector (-2, 3, 0) spans that
        // direction.
        var map = LinearObservation.Row(3, 2, 0);

        Subspace kernel = map.Kernel;

        Assert.Equal(2, kernel.Dimension);
        Assert.True(kernel.Contains(Vector(-2, 3, 0)));
        Assert.True(kernel.Contains(Vector(0, 0, 1)));
        Assert.False(kernel.Contains(Vector(1, 1, 0)));
    }

    [Fact]
    public void P1_RankDeficientRows_DoNotOvercountRank()
    {
        LinearObservation map = new(3, [[2, 4, 6], [3, 6, 9], [1, 0, 1]]);

        Assert.Equal(1, map.Kernel.Dimension);
        Assert.True(map.Kernel.Contains(Vector(-1, -1, 1)));
    }

    [Fact]
    public void P3_ComplementaryCoordinateMaps_AreEachNonInjectiveButJointlyInjective()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Row(0, 1)]);

        Assert.False(family.Observations[0].IsInjective);
        Assert.False(family.Observations[1].IsInjective);
        Assert.Equal(family.JointApply([0], Vector(0, 0)), family.JointApply([0], Vector(0, 1)));
        Assert.Equal(family.JointApply([1], Vector(0, 0)), family.JointApply([1], Vector(1, 0)));
        Assert.True(family.CommonKernel().IsZero);
    }

    [Fact]
    public void ZeroDomain_EveryMapIsInjective()
    {
        ObservationFamily family = new(0, [LinearObservation.Zero(0, 0), LinearObservation.Zero(0, 3)]);

        Assert.All(family.Observations, observation => Assert.True(observation.IsInjective));
        Assert.True(family.CommonKernel().IsZero);
        Assert.Single(FiniteSpace.EnumerateSigned(0));
    }

    [Fact]
    public void Subspace_SameSubspace_IgnoresTheChoiceOfBasis()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 1), LinearObservation.Row(2, 2), LinearObservation.Row(-3, -3)]);

        Assert.True(family.CommonKernel([0]).IsSameSubspaceAs(family.CommonKernel([1, 2])));
        Assert.False(family.CommonKernel([0]).IsSameSubspaceAs(Subspace.Whole(2)));
    }

    [Fact]
    public void Arguments_AreValidated()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0)]);

        Assert.Throws<ArgumentException>(() => new LinearObservation(2, [[1, 0, 0]]));
        Assert.Throws<ArgumentException>(() => new ObservationFamily(3, [LinearObservation.Row(1, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => family.CommonKernel([1]));
        Assert.Throws<ArgumentOutOfRangeException>(() => family.CommonKernel([-1]));
        Assert.Throws<ArgumentException>(() => family.Observations[0].Apply(Vector(1, 2, 3)));
        Assert.Throws<ArgumentException>(() => family.JointApply([], Vector(1)));
        Assert.Throws<ArgumentNullException>(() => family.JointApply([], null!));
        Assert.Throws<ArgumentException>(() => new ObservationFamily(3, []).JointApply([], Vector(1)));
        Assert.Throws<ArgumentException>(() => Subspace.Whole(2).Contains(Vector(1)));
        Assert.Throws<ArgumentException>(() => Subspace.Whole(2).IsContainedIn(Subspace.Whole(3)));
    }

    [Fact]
    public void ExposedCollections_CannotBeChangedByCasting()
    {
        var whole = Subspace.Whole(1);
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0)]);

        Assert.False(whole.Basis is BigInteger[][]);
        Assert.False(whole.Basis[0] is BigInteger[]);
        Assert.False(family.Observations[0].Rows[0] is BigInteger[]);
        Assert.False(family.Observations is LinearObservation[]);
        Assert.Throws<NotSupportedException>(() => ((IList<IReadOnlyList<BigInteger>>)whole.Basis)[0] = Vector(0));
        Assert.Throws<NotSupportedException>(() => ((IList<BigInteger>)whole.Basis[0])[0] = BigInteger.Zero);
        Assert.Throws<NotSupportedException>(() => ((IList<LinearObservation>)family.Observations)[0] = LinearObservation.Row(0, 0, 0));
        Assert.Throws<NotSupportedException>(() => ((IList<int>)family.ReduceToFiniteSubfamily().SelectedIndices).Add(0));
        Assert.True(whole.Contains(Vector(1)));
    }

    private static BigInteger[] Vector(params int[] values)
    {
        return [.. values.Select(value => (BigInteger)value)];
    }
}
