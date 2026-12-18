using RCDS.Core.Rcds002;

namespace RCDS.Core.Tests.Rcds002;

/// <summary>
/// Finite checks for RCDS-002 obligations G1 and G2 (the module and the identification of M ⊗ − with G). Expected values were
/// computed by hand in the record before the code ran. The checks illustrate the written arguments on stated finite diagrams;
/// they do not prove them.
/// </summary>
public sealed class FreydSystemTests
{
    [Fact]
    public void G1_ModuleLaws_HoldForTheTranscribedActions()
    {
        (bool holds, int equations, string? failure) = FreydSystem.CheckModuleLaws();

        Assert.True(holds, failure);
        Assert.True(equations > 0);
    }

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(1, 5, 9)]
    public void G1_CategoriesOfElements_AreFinite(int a, int objects, int arrows)
    {
        Assert.Equal((objects, arrows), FreydSystem.CategoryOfElementsSize(a));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void G1_CovariantSlices_SatisfyNd1AndNd2(int b)
    {
        IntervalDiagram slice = FreydSystem.CovariantSlice(b);

        (bool nd1, bool nd2, string? failure) = FreydSystem.CheckNondegeneracyConditions(slice);

        Assert.True(nd1 && nd2, failure);
        Assert.True(slice.IsInC);
    }

    [Fact]
    public void G1_CovariantSliceAtZero_IsTheTranscribedPair()
    {
        IntervalDiagram slice = FreydSystem.CovariantSlice(0);

        // σ · id = 0 (index 0) and τ · id = 1 (index 2) in M(0,1) = {0, ½, 1}.
        Assert.Equal((1, 3), (slice.Size0, slice.Size1));
        Assert.Equal([0], slice.U);
        Assert.Equal([2], slice.V);
    }

    [Fact]
    public void G1_Nd1AndNd2_AgreeWithExample42OnAllSmallDiagrams()
    {
        // Example 4.2 (p. 21): on A = (0 ⇉ 1), ND1 and ND2 hold exactly for pairs of injections with disjoint images.
        int count = 0;
        foreach (IntervalDiagram x in IntervalDiagram.EnumerateAll(2, 3))
        {
            (bool nd1, bool nd2, _) = FreydSystem.CheckNondegeneracyConditions(x);
            Assert.Equal(x.IsInC, nd1 && nd2);

            // The only nontrivial case of ND2 is f = σ, f' = τ: it fails exactly when u(a) = v(a) for some a.
            Assert.Equal(Enumerable.Range(0, x.Size0).All(a => x.U[a] != x.V[a]), nd2);
            count++;
        }

        Assert.Equal(116, count);
    }

    [Fact]
    public void G2_Eta_IsAnIsomorphismOnEverySmallDiagram()
    {
        // The coend computation does not use injectivity or disjointness, so η is checked on all of [A, Set] here, not only on C.
        foreach (IntervalDiagram x in IntervalDiagram.EnumerateAll(2, 3))
        {
            EtaCheck check = GluingAndTensor.CheckEta(x);
            Assert.True(check.IsIsomorphism, $"η fails at {x.Size0},{x.Size1}");
        }
    }

    [Fact]
    public void G2_GlueKeepsObjectsInC_WithTheExpectedSize()
    {
        foreach (IntervalDiagram x in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            GluedObject glued = GluingAndTensor.Glue(x);
            Assert.True(glued.Diagram.IsInC);
            Assert.Equal((2 * x.Size1) - x.Size0, glued.Diagram.Size1);
            Assert.Equal(x.Size1, glued.Left.Distinct().Count());
            Assert.Equal(x.Size1, glued.Right.Distinct().Count());
        }
    }

    [Fact]
    public void G2_TwoPointObject_GluesToThreePoints()
    {
        // P = ({⋆} ⇉ {0, 1}), u(⋆) = 0, v(⋆) = 1: G(P)1 = {0_L, 1_L = 0_R, 1_R}.
        var p = new IntervalDiagram(1, 2, [0], [1]);

        GluedObject glued = GluingAndTensor.Glue(p);

        Assert.Equal(3, glued.Diagram.Size1);
        Assert.Equal(glued.Left[1], glued.Right[0]);
        Assert.Equal(glued.Left[0], glued.Diagram.U[0]);
        Assert.Equal(glued.Right[1], glued.Diagram.V[0]);
        Assert.Equal(3, GluingAndTensor.Tensor(p).Diagram.Size1);
    }

    [Fact]
    public void G2_Eta_IsNaturalOnEveryMapBetweenSmallDiagrams()
    {
        IntervalDiagram[] objects = [.. IntervalDiagram.EnumerateAll(2, 2)];
        int maps = 0;
        foreach (IntervalDiagram x in objects)
        {
            foreach (IntervalDiagram y in objects)
            {
                foreach (DiagramMap f in GluingAndTensor.NaturalMaps(x, y))
                {
                    Assert.True(GluingAndTensor.CheckEtaNaturality(x, y, f));
                    maps++;
                }
            }
        }

        Assert.Equal(929, maps);
    }

    [Fact]
    public void MalformedDiagrams_AreRejectedBeforeCategoryOrQuotientChecks()
    {
        IntervalDiagram[] malformed =
        [
            new(-1, 2, [], []),
            new(0, -1, [], []),
            new(1, 2, [], [1]),
            new(0, 2, [0], []),
            new(1, 2, [-1], [1]),
            new(1, 2, [0], [2]),
        ];
        var valid = new IntervalDiagram(1, 2, [0], [1]);
        var identity = new DiagramMap([0], [0, 1]);
        foreach (IntervalDiagram diagram in malformed)
        {
            Assert.False(diagram.IsWellFormed);
            Assert.False(diagram.IsInC);
            Assert.False(identity.IsNatural(diagram, valid));
            Assert.False(identity.IsNatural(valid, diagram));
            Assert.Throws<ArgumentException>(() => GluingAndTensor.Glue(diagram));
            Assert.Throws<ArgumentException>(() => GluingAndTensor.Tensor(diagram));
            Assert.Throws<ArgumentException>(() => FreydSystem.CheckNondegeneracyConditions(diagram));
            Assert.Throws<ArgumentException>(() => GluingAndTensor.NaturalMaps(diagram, valid).ToArray());
        }
    }

    [Fact]
    public void NaturalMaps_RejectInvalidComponentLengthsAndRangesEvenWithNoEndpoints()
    {
        var source = new IntervalDiagram(0, 2, [], []);
        var target = new IntervalDiagram(0, 1, [], []);
        Assert.True(new DiagramMap([], [0, 0]).IsNatural(source, target));
        Assert.False(new DiagramMap([0], [0, 0]).IsNatural(source, target));
        Assert.False(new DiagramMap([], [0]).IsNatural(source, target));
        Assert.False(new DiagramMap([], [0, 0, 0]).IsNatural(source, target));
        Assert.False(new DiagramMap([], [-1, 0]).IsNatural(source, target));
        Assert.False(new DiagramMap([], [0, 1]).IsNatural(source, target));
        Assert.Throws<ArgumentException>(() => GluingAndTensor.CheckEtaNaturality(source, target, new DiagramMap([], [0, 1])));

        var endpointObject = new IntervalDiagram(1, 2, [0], [1]);
        Assert.False(new DiagramMap([], [0, 1]).IsNatural(endpointObject, endpointObject));
        Assert.False(new DiagramMap([1], [0, 1]).IsNatural(endpointObject, endpointObject));
        Assert.False(new DiagramMap([0], [1, 0]).IsNatural(endpointObject, endpointObject));
    }

    [Fact]
    public void G5iii_CollapsedObject_IsAFixedPointOutsideC()
    {
        // T = ({⋆} ⇉ {⋆}): u and v coincide, so T is not in C; G(T) has one point, so G(T) ≅ T.
        var t = new IntervalDiagram(1, 1, [0], [0]);
        var p = new IntervalDiagram(1, 2, [0], [1]);

        Assert.False(t.IsInC);
        Assert.False(FreydSystem.CheckNondegeneracyConditions(t).Nd1);
        Assert.Equal(1, GluingAndTensor.Glue(t).Diagram.Size1);

        // No map T → P exists, since it would send ⋆ to both u(⋆) = 0 and v(⋆) = 1: in particular none into (I, ι).
        Assert.Empty(GluingAndTensor.NaturalMaps(t, p));
    }
}
