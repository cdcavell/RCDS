using RCDS.Core.Rcds004;
using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// RCDS-004 laboratory calculations (issue #186). Expected matrices, images, intervals and distances were written by hand from
/// the coordinates, following the record's E6 cases and bridge cases BC-1 to BC-5. All values are conditional on lookup L1.
/// </summary>
public sealed class Rcds004LaboratoryTests
{
    private static MinkowskiEvent E(int tn, int td, int xn, int xd) => new(new ExactRational(tn, td), new ExactRational(xn, xd));

    private static MinkowskiEvent E(int t, int x) => new(t, x);

    [Fact]
    public void CausalSet_Diamond_IsAPartialOrderWithTheExpectedAlexandroffSetsAndImages()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(1, 1, -1, 2), E(1, 1, 1, 2), E(2, 0)], null);

        Assert.Equal(FiniteRelation.FromRows("1111", "0101", "0011", "0001"), result.Induced);
        Assert.True(result.IsPartialOrder);
        Assert.Null(result.ConditionOne);
        Assert.Equal(
            ["A(0, 1) = {0, 1}", "A(0, 2) = {0, 2}", "A(0, 3) = {0, 1, 2, 3}", "A(1, 3) = {1, 3}", "A(2, 3) = {2, 3}"],
            result.Alexandroff.Select(row => $"A({row.Lower}, {row.Upper}) = {Rcds004Laboratory.Set(row.Members)}"));
        Assert.Equal(
            [new TwoCoordinateSequence(0, 0), new TwoCoordinateSequence(new ExactRational(3, 2), new ExactRational(1, 2)),
                new TwoCoordinateSequence(new ExactRational(1, 2), new ExactRational(3, 2)), new TwoCoordinateSequence(2, 2)],
            result.Images);
        Assert.True(result.ImagesAgree);
        Assert.DoesNotContain(result.LexicographicMismatches, m => m.Causal);
    }

    [Fact]
    public void CausalSet_ClaimedExtraRelation_FailsConditionOneAtTheSpacelikePair()
    {
        FiniteRelation claimed = FiniteRelation.FromRows("1111", "0111", "0011", "0001");

        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(1, 1, -1, 2), E(1, 1, 1, 2), E(2, 0)], claimed);

        Assert.NotNull(result.ConditionOne);
        Assert.True(result.ConditionOne.ClaimedIsPartialOrder);
        Assert.False(result.ConditionOne.Holds);
        Assert.Equal(new ConditionOneWitness(1, 2, true, false), result.ConditionOne.Failure);
    }

    [Fact]
    public void CausalSet_ClaimedRelationThatIsNotAPartialOrder_IsReportedAsSuch()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(1, 0)], FiniteRelation.FromRows("11", "11"));

        Assert.False(result.ConditionOne!.ClaimedIsPartialOrder);
        Assert.Equal(new ConditionOneWitness(1, 0, true, false), result.ConditionOne.Failure);
    }

    [Fact]
    public void CausalSet_NullBoundary_ClassifiesThePairsAndAgreesInOneImageCoordinate()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(1, 1), E(1, 1, 1001, 1000)], null);

        Assert.Equal(FiniteRelation.FromRows("110", "010", "001"), result.Induced);
        Assert.Equal(new TwoCoordinateSequence(0, 2), result.Images[1]);
        Assert.Equal(new TwoCoordinateSequence(new ExactRational(-1, 1000), new ExactRational(2001, 1000)), result.Images[2]);
        Assert.Equal(
            [MinkowskiSeparation.Null, MinkowskiSeparation.Spacelike, MinkowskiSeparation.Spacelike],
            result.Pairs.Select(pair => pair.Separation));
        Assert.True(result.ImagesAgree);
    }

    [Fact]
    public void CausalSet_Bc4_EqualSquaredIntervalsHaveDifferentImageDistances()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(1, 0), E(5, 4, 3, 4)], null);

        Rcds004PairRow[] pairs = [.. result.Pairs];
        Assert.Equal((0, 1, ExactRational.FromInteger(-1), ExactRational.FromInteger(2)), (pairs[0].First, pairs[0].Second, pairs[0].SquaredInterval, pairs[0].SquaredDistance));
        Assert.Equal((0, 2, ExactRational.FromInteger(-1), new ExactRational(17, 4)), (pairs[1].First, pairs[1].Second, pairs[1].SquaredInterval, pairs[1].SquaredDistance));
        Assert.Equal((MinkowskiSeparation.Spacelike, new ExactRational(1, 2), new ExactRational(5, 4)), (pairs[2].Separation, pairs[2].SquaredInterval, pairs[2].SquaredDistance));
        Assert.Equal(new TwoCoordinateSequence(new ExactRational(1, 2), 2), result.Images[2]);
    }

    [Fact]
    public void CausalSet_Bc5_LexicographicOrderOfImagesDoesNotReflect()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(0, 0), E(0, 1)], null);

        Assert.Equal(FiniteRelation.FromRows("10", "01"), result.Induced);
        Assert.Equal([new Rcds004LexicographicMismatch(1, 0, false, true)], result.LexicographicMismatches);
        Assert.Empty(result.Alexandroff);
        Assert.Equal(MinkowskiSeparation.Spacelike, Assert.Single(result.Pairs).Separation);
    }

    [Fact]
    public void CausalSet_SingleEvent_HasNoPairsAndIsAPartialOrder()
    {
        Rcds004CausalSetResult result = Rcds004Laboratory.CausalSet([E(3, 7)], FiniteRelation.FromRows("1"));

        Assert.True(result.IsPartialOrder);
        Assert.Empty(result.Pairs);
        Assert.True(result.ConditionOne!.Holds);
    }

    [Fact]
    public void Isomorphism_E5iii_ChainsAreIsomorphicWithDifferentSquaredIntervals()
    {
        Rcds004IsomorphismResult result = Rcds004Laboratory.Isomorphism([E(0, 0), E(1, 0)], [E(0, 0), E(2, 0)]);

        Assert.Equal([0, 1], result.Isomorphism!);
        Assert.Equal([ExactRational.FromInteger(-1)], result.First.SquaredIntervals);
        Assert.Equal([ExactRational.FromInteger(-4)], result.Second.SquaredIntervals);
        Assert.False(result.SameSquaredIntervals);
    }

    [Fact]
    public void Isomorphism_ChainAgainstAntichain_AndDifferentSizes_HaveNone()
    {
        Rcds004IsomorphismResult chainAntichain = Rcds004Laboratory.Isomorphism(
            [E(0, 0), E(1, 0), E(2, 1, 1, 2)], [E(0, 0), E(0, 1), E(1, 2, 3, 1)]);
        Rcds004IsomorphismResult sizes = Rcds004Laboratory.Isomorphism([E(0, 0), E(1, 0)], [E(0, 0), E(1, 0), E(2, 0)]);

        Assert.True(chainAntichain.SameSize);
        Assert.Null(chainAntichain.Isomorphism);
        Assert.False(sizes.SameSize);
        Assert.Null(sizes.Isomorphism);
    }

    [Fact]
    public void Isomorphism_ReorderedDiamond_FindsTheRelabelling()
    {
        // F' lists the top first, then the two middle events, then the bottom, all scaled by 2.
        Rcds004IsomorphismResult result = Rcds004Laboratory.Isomorphism(
            [E(0, 0), E(1, 1, -1, 2), E(1, 1, 1, 2), E(2, 0)],
            [E(4, 0), E(2, -1), E(2, 1), E(0, 0)]);

        Assert.NotNull(result.Isomorphism);
        Assert.Equal(3, result.Isomorphism[0]);
        Assert.Equal(0, result.Isomorphism[3]);
    }

    [Fact]
    public void Describe_NamesEverySeparation()
    {
        Assert.Equal("timelike", Rcds004Laboratory.Describe(MinkowskiSeparation.Timelike));
        Assert.Equal("null", Rcds004Laboratory.Describe(MinkowskiSeparation.Null));
        Assert.Equal("spacelike", Rcds004Laboratory.Describe(MinkowskiSeparation.Spacelike));
        Assert.Throws<ArgumentOutOfRangeException>(() => Rcds004Laboratory.Describe((MinkowskiSeparation)7));
    }
}
