using RCDS.Core.Rcds002;

namespace RCDS.Core.Tests.Rcds002;

/// <summary>
/// Finite validation for RCDS-002 obligation G6: truncations of the Example 6.4 complexes (pp. 37–38) and the maps connecting
/// the representations (29)–(33) of ½. Sector sequences and expected enclosures were recorded in the record before testing.
/// m₁ is the sector nearest a₀ = 1. Enclosures never identify an infinite complex (Warning 6.2).
/// </summary>
public sealed class SectorComplexTests
{
    private static readonly Fraction _quarter = new(1, 4);

    private static Sector SevenSixteenths(int k)
    {
        return k switch
        {
            1 => Sector.Lower,
            2 or 3 => Sector.Upper,
            4 => Sector.PointHalf,
            _ => Sector.Id,
        };
    }

    private static Sector TwoThirds(int k)
    {
        return k % 2 == 1 ? Sector.Upper : Sector.Lower;
    }

    private static Sector Family29(int k)
    {
        return k == 1 ? Sector.PointHalf : Sector.Id;
    }

    private static Sector Family30(int k)
    {
        return k == 1 ? Sector.Upper : Sector.Lower;
    }

    private static Sector Family31(int k)
    {
        return k == 1 ? Sector.Lower : Sector.Upper;
    }

    private static Func<int, Sector> Family32(int n)
    {
        return k => k == 1 ? Sector.Lower : k <= n + 1 ? Sector.Upper : k == n + 2 ? Sector.Point1 : Sector.Id;
    }

    private static Func<int, Sector> Family33(int n)
    {
        return k => k == 1 ? Sector.Upper : k <= n + 1 ? Sector.Lower : k == n + 2 ? Sector.Point0 : Sector.Id;
    }

    private static Fraction Pow2(int n)
    {
        return new Fraction(1, System.Numerics.BigInteger.Pow(2, n));
    }

    [Theory]
    [InlineData(1, 0, 1, 1, 2)]
    [InlineData(2, 1, 4, 1, 2)]
    [InlineData(3, 3, 8, 1, 2)]
    [InlineData(4, 7, 16, 7, 16)]
    [InlineData(9, 7, 16, 7, 16)]
    public void G6_SevenSixteenths_EnclosuresMatchTheSourceReasoning(int depth, int lowN, int lowD, int highN, int highD)
    {
        IReadOnlyList<Sector> sectors = SectorComplexes.Truncate(SevenSixteenths, depth);

        Assert.True(SectorComplexes.IsWellTyped(sectors));
        Assert.Equal(new DyadicEnclosure(new Fraction(lowN, lowD), new Fraction(highN, highD)), SectorComplexes.Enclosure(sectors));
    }

    [Theory]
    [InlineData(1, 1, 2, 1, 1)]
    [InlineData(2, 1, 2, 3, 4)]
    [InlineData(3, 5, 8, 3, 4)]
    [InlineData(4, 5, 8, 11, 16)]
    public void G6_TwoThirds_EnclosuresHalveAndContainTwoThirds(int depth, int lowN, int lowD, int highN, int highD)
    {
        DyadicEnclosure enclosure = SectorComplexes.Enclosure(SectorComplexes.Truncate(TwoThirds, depth));

        Assert.Equal(new DyadicEnclosure(new Fraction(lowN, lowD), new Fraction(highN, highD)), enclosure);
        Assert.True(enclosure.Contains(new Fraction(2, 3)));
    }

    [Fact]
    public void G6_TwoThirds_EveryEnclosureUpToDepth40ContainsTwoThirdsWithWidthTwoToTheMinusN()
    {
        for (int depth = 1; depth <= 40; depth++)
        {
            DyadicEnclosure enclosure = SectorComplexes.Enclosure(SectorComplexes.Truncate(TwoThirds, depth));
            Assert.True(enclosure.Contains(new Fraction(2, 3)));
            Assert.Equal(Pow2(depth), enclosure.High - enclosure.Low);
            Assert.False(enclosure.IsSingleton);
        }
    }

    [Fact]
    public void G6_FamiliesForOneHalf_HaveTheStatedEnclosures()
    {
        for (int depth = 1; depth <= 20; depth++)
        {
            Assert.Equal(new DyadicEnclosure(Fraction.Half, Fraction.Half), SectorComplexes.Enclosure(SectorComplexes.Truncate(Family29, depth)));
            Assert.Equal(new DyadicEnclosure(Fraction.Half, Fraction.Half + Pow2(depth)), SectorComplexes.Enclosure(SectorComplexes.Truncate(Family30, depth)));
            Assert.Equal(new DyadicEnclosure(Fraction.Half - Pow2(depth), Fraction.Half), SectorComplexes.Enclosure(SectorComplexes.Truncate(Family31, depth)));
        }

        for (int n = 0; n <= 5; n++)
        {
            for (int depth = n + 2; depth <= n + 8; depth++)
            {
                Assert.Equal(new DyadicEnclosure(Fraction.Half, Fraction.Half), SectorComplexes.Enclosure(SectorComplexes.Truncate(Family32(n), depth)));
                Assert.Equal(new DyadicEnclosure(Fraction.Half, Fraction.Half), SectorComplexes.Enclosure(SectorComplexes.Truncate(Family33(n), depth)));
            }

            // Before the point sector is reached the enclosure is a nondegenerate interval with ½ as an endpoint.
            DyadicEnclosure early32 = SectorComplexes.Enclosure(SectorComplexes.Truncate(Family32(n), n + 1));
            DyadicEnclosure early33 = SectorComplexes.Enclosure(SectorComplexes.Truncate(Family33(n), n + 1));
            Assert.Equal(new DyadicEnclosure(Fraction.Half - Pow2(n + 1), Fraction.Half), early32);
            Assert.Equal(new DyadicEnclosure(Fraction.Half, Fraction.Half + Pow2(n + 1)), early33);
        }
    }

    [Fact]
    public void G6_IllTypedTruncations_AreRejected()
    {
        Assert.False(SectorComplexes.IsWellTyped([Sector.Id]));
        Assert.False(SectorComplexes.IsWellTyped([Sector.Lower, Sector.Id]));
        Assert.False(SectorComplexes.IsWellTyped([Sector.PointHalf, Sector.Lower]));
        Assert.True(SectorComplexes.IsWellTyped([Sector.Lower, Sector.Point0, Sector.Id]));
        Assert.Equal(new DyadicEnclosure(Fraction.Zero, _quarter), SectorComplexes.Enclosure([Sector.Lower, Sector.Lower]));
    }

    [Fact]
    public void G6_Family29_MapsToEachOfTheOtherFamilies()
    {
        const int Depth = 16;
        Assert.True(SectorComplexes.CheckComplexMap(Family29, Family30, _ => IntervalArrow.Sigma, Depth));
        Assert.True(SectorComplexes.CheckComplexMap(Family29, Family31, _ => IntervalArrow.Tau, Depth));
        for (int n = 0; n <= 5; n++)
        {
            int last = n + 1;
            Assert.True(SectorComplexes.CheckComplexMap(Family29, Family32(n), k => k <= last ? IntervalArrow.Tau : IntervalArrow.Identity0, Depth));
            Assert.True(SectorComplexes.CheckComplexMap(Family29, Family33(n), k => k <= last ? IntervalArrow.Sigma : IntervalArrow.Identity0, Depth));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void G6_NonpositiveMapDepth_IsRejected(int depth)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SectorComplexes.CheckComplexMap(Family29, Family30, _ => IntervalArrow.Sigma, depth));
    }

    [Fact]
    public void G6_InvalidSectorAndArrowValues_AreRejected()
    {
        Assert.False(SectorComplexes.IsWellTyped([(Sector)99]));
        Assert.False(SectorComplexes.CheckComplexMap(_ => (Sector)99, Family30, _ => IntervalArrow.Sigma, 1));
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family30, _ => (IntervalArrow)99, 1));
    }

    [Fact]
    public void G6_WrongVerticalArrows_DoNotGiveMaps()
    {
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family30, _ => IntervalArrow.Tau, 4));
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family31, _ => IntervalArrow.Sigma, 4));
        Assert.False(SectorComplexes.CheckComplexMap(Family29, Family32(2), _ => IntervalArrow.Tau, 6));
    }
}
