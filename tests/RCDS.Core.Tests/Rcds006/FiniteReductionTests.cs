using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Core.Tests.Rcds006;

/// <summary>
/// Finite checks for RCDS-006 P2: the construction selects distinct original indices, the common kernel drops
/// strictly at each step, and the result keeps <c>K_I</c> with <c>|J| &lt;= n - dim K_I</c>.
/// </summary>
/// <remarks>
/// These are finite computational checks on integer matrices. They do not prove P2, which also covers infinite index
/// sets. The construction is one deterministic choice rule; no minimality or uniqueness is claimed.
/// </remarks>
public sealed class FiniteReductionTests
{
    [Fact]
    public void P2_EmptyFamily_SelectsNothing()
    {
        FiniteReduction reduction = new ObservationFamily(3, []).ReduceToFiniteSubfamily();

        Assert.Empty(reduction.SelectedIndices);
        Assert.Equal([3], reduction.KernelDimensions);
    }

    [Fact]
    public void P2_InjectiveFamily_SelectsAtMostNIndicesAndIsInjective()
    {
        // Three maps on R^2 whose common kernel is {0}; the bound is n - 0 = 2.
        ObservationFamily family = new(2, [LinearObservation.Row(1, 1), LinearObservation.Row(2, 2), LinearObservation.Row(1, -1)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal([0, 2], reduction.SelectedIndices);
        Assert.Equal([2, 1, 0], reduction.KernelDimensions);
        Assert.True(reduction.Kernel.IsZero);
    }

    [Fact]
    public void P2_NonInjectiveFamily_PreservesTheCommonKernelWithinTheBound()
    {
        // On R^3, K_I is the line through (0, 0, 1); the bound is 3 - 1 = 2.
        ObservationFamily family = new(3, [LinearObservation.Row(1, 0, 0), LinearObservation.Row(1, 0, 0), LinearObservation.Row(1, 1, 0), LinearObservation.Row(0, 2, 0)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal(2, family.SubfamilyBound);
        Assert.True(reduction.SelectedIndices.Count <= 2);
        Assert.True(reduction.Kernel.IsSameSubspaceAs(family.CommonKernel()));
        Assert.True(reduction.Kernel.Contains([0, 0, 1]));
        Assert.False(reduction.Kernel.IsZero);
    }

    [Fact]
    public void P2_SelectedSubfamily_MakesExactlyTheDistinctionsOfTheFullFamily()
    {
        ObservationFamily family = new(3, [LinearObservation.Row(1, 0, 0), LinearObservation.Row(1, 1, 0), LinearObservation.Row(2, 1, 0)]);
        FiniteReduction reduction = family.ReduceToFiniteSubfamily();
        List<BigInteger[]> grid = [.. FiniteSpace.EnumerateSigned(3)];

        foreach (BigInteger[] v in grid)
        {
            foreach (BigInteger[] w in grid)
            {
                bool full = family.JointApply(family.AllIndices, v).SequenceEqual(family.JointApply(family.AllIndices, w));
                bool selected = family.JointApply(reduction.SelectedIndices, v).SequenceEqual(family.JointApply(reduction.SelectedIndices, w));
                Assert.Equal(full, selected);
            }
        }
    }

    [Fact]
    public void P2_Construction_IsNotMinimal()
    {
        // Validation case 6, one injective member: the construction picks (1, 0) first and needs a second map, while
        // the identity alone already has kernel {0}. P2 claims existence within the bound, not minimality.
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Identity(2), LinearObservation.Row(0, 1)]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal([0, 1], reduction.SelectedIndices);
        Assert.True(family.CommonKernel([1]).IsZero);
    }

    [Fact]
    public void P2_SubfamilyCannotSeparateMoreThanTheFullFamily()
    {
        ObservationFamily family = new(2, [LinearObservation.Row(1, 0), LinearObservation.Row(-2, 0), LinearObservation.Row(3, 0)]);

        for (int mask = 0; mask < 8; mask++)
        {
            int[] subset = [.. Enumerable.Range(0, 3).Where(index => (mask & (1 << index)) != 0)];
            Assert.False(family.CommonKernel(subset).IsZero);
        }
    }

    [Fact]
    public void P2_SharpnessFamily_NeedsAllNCoordinates()
    {
        const int n = 5;
        ObservationFamily family = new(n, [.. Enumerable.Range(0, n).Select(index => LinearObservation.Coordinate(n, index))]);

        FiniteReduction reduction = family.ReduceToFiniteSubfamily();

        Assert.Equal(n, reduction.SelectedIndices.Count);
        Assert.Equal([5, 4, 3, 2, 1, 0], reduction.KernelDimensions);
        for (int omitted = 0; omitted < n; omitted++)
        {
            int[] subset = [.. Enumerable.Range(0, n).Where(index => index != omitted)];
            Assert.True(family.CommonKernel(subset).Contains(FiniteSpace.UnitVector(n, omitted)));
        }
    }
}
