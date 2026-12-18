using RCDS.Core.Rcds002;

namespace RCDS.Core.Tests.Rcds002;

/// <summary>
/// Finite illustrations for RCDS-002 obligations G4 and G5: the digit map of Theorem 2.1's proof sketch on finite coalgebras
/// and on rational points of (I, ι), in exact arithmetic. Expected values were computed by hand in the record. A finite
/// coalgebra is not a proof of terminality.
/// </summary>
public sealed class IntervalCoalgebraTests
{
    [Fact]
    public void G4_DigitMap_IsAChoiceIndependentMorphismOnEverySmallCoalgebra()
    {
        int coalgebras = 0;
        foreach (IntervalDiagram carrier in IntervalDiagram.EnumerateAll(2, 4).Where(d => d.IsInC))
        {
            foreach (FiniteCoalgebra coalgebra in FiniteCoalgebra.EnumerateAll(carrier))
            {
                (bool independent, bool morphism, _) = IntervalCoalgebras.CheckDigitMap(coalgebra);
                Assert.True(independent);
                Assert.True(morphism);
                coalgebras++;
            }
        }

        Assert.Equal(5047, coalgebras);
    }

    [Fact]
    public void MalformedCoalgebras_AreRejectedBeforeDigitChecks()
    {
        var carrier = new IntervalDiagram(0, 1, [], []);
        GluedObject glued = GluingAndTensor.Glue(carrier);
        var valid = new FiniteCoalgebra(carrier, glued, [], [0]);
        Assert.True(valid.IsMapInC);
        FiniteCoalgebra[] malformed =
        [
            valid with { Xi0 = [0] },
            valid with { Xi1 = [] },
            valid with { Xi1 = [2] },
            valid with { Xi1 = [-1] },
            valid with { Glued = glued with { Left = [1], Right = [0] } },
            valid with { Carrier = new IntervalDiagram(1, 1, [0], [0]) },
        ];
        foreach (FiniteCoalgebra coalgebra in malformed)
        {
            Assert.False(coalgebra.IsMapInC);
            Assert.Throws<ArgumentException>(() => IntervalCoalgebras.CheckDigitMap(coalgebra));
            Assert.Throws<ArgumentException>(() => IntervalCoalgebras.Digits(coalgebra, 0, OverlapChoice.Left));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => IntervalCoalgebras.Digits(valid, 1, OverlapChoice.Left));
        Assert.Throws<ArgumentOutOfRangeException>(() => IntervalCoalgebras.UnitIntervalDigits(Fraction.Half, (OverlapChoice)99));
    }

    [Fact]
    public void G4_OverlapPoint_HasValueOneHalfUnderBothChoices()
    {
        // X = ({⋆} ⇉ {0, 1, 2}), u(⋆) = 0, v(⋆) = 2; ξ1(1) is the glued point 2_L = 0_R.
        var carrier = new IntervalDiagram(1, 3, [0], [2]);
        GluedObject glued = GluingAndTensor.Glue(carrier);
        Assert.Equal(glued.Left[2], glued.Right[0]);
        var coalgebra = new FiniteCoalgebra(carrier, glued, [0], [glued.Left[0], glued.Left[2], glued.Right[2]]);
        Assert.True(coalgebra.IsMapInC);

        EventuallyPeriodicDigits left = IntervalCoalgebras.Digits(coalgebra, 1, OverlapChoice.Left);
        EventuallyPeriodicDigits right = IntervalCoalgebras.Digits(coalgebra, 1, OverlapChoice.Right);

        Assert.Equal([0, 1, 1, 1], left.Take(4));
        Assert.Equal([1, 0, 0, 0], right.Take(4));
        Assert.Equal(Fraction.Half, left.Value);
        Assert.Equal(Fraction.Half, right.Value);
    }

    [Fact]
    public void G4_TwoCycle_HasValuesOneThirdAndTwoThirds()
    {
        // X = ({⋆} ⇉ {0, 1, 2, 3}), u(⋆) = 0, v(⋆) = 3; ξ1(1) = 2_L and ξ1(2) = 1_R.
        var carrier = new IntervalDiagram(1, 4, [0], [3]);
        GluedObject glued = GluingAndTensor.Glue(carrier);
        var coalgebra = new FiniteCoalgebra(carrier, glued, [0], [glued.Left[0], glued.Left[2], glued.Right[1], glued.Right[3]]);
        Assert.True(coalgebra.IsMapInC);

        (bool independent, bool morphism, IReadOnlyList<Fraction> values) = IntervalCoalgebras.CheckDigitMap(coalgebra);

        Assert.True(independent && morphism);
        Assert.Equal([Fraction.Zero, new Fraction(1, 3), new Fraction(2, 3), Fraction.One], values);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(1, 2)]
    [InlineData(3, 8)]
    [InlineData(7, 16)]
    [InlineData(1, 3)]
    [InlineData(2, 3)]
    [InlineData(5, 7)]
    public void G4_DigitMapOnTheUnitInterval_IsTheIdentityAtRationalPoints(int numerator, int denominator)
    {
        // Uniqueness predicts that the only coalgebra map (I, ι) → (I, ι) is the identity.
        var t = new Fraction(numerator, denominator);

        Assert.Equal(t, IntervalCoalgebras.UnitIntervalDigits(t, OverlapChoice.Left).Value);
        Assert.Equal(t, IntervalCoalgebras.UnitIntervalDigits(t, OverlapChoice.Right).Value);
    }

    [Fact]
    public void G4_OneHalf_HasTwoDigitSequences()
    {
        EventuallyPeriodicDigits left = IntervalCoalgebras.UnitIntervalDigits(Fraction.Half, OverlapChoice.Left);
        EventuallyPeriodicDigits right = IntervalCoalgebras.UnitIntervalDigits(Fraction.Half, OverlapChoice.Right);

        Assert.Equal([0], left.Prefix);
        Assert.Equal([1], left.Cycle);
        Assert.Equal([1], right.Prefix);
        Assert.Equal([0], right.Cycle);
    }

    [Fact]
    public void G5i_EmptyObject_HasExactlyOneCoalgebraStructure_AndReceivesNoMapFromANonemptyX0()
    {
        var empty = new IntervalDiagram(0, 0, [], []);
        var p = new IntervalDiagram(1, 2, [0], [1]);

        Assert.True(empty.IsInC);
        Assert.Equal(0, GluingAndTensor.Glue(empty).Diagram.Size1);
        Assert.Single(FiniteCoalgebra.EnumerateAll(empty));
        Assert.Empty(GluingAndTensor.NaturalMaps(p, empty));
    }

    [Fact]
    public void G5ii_OneThird_IsForcedOutsideTheDyadics()
    {
        // Any coalgebra map (I, ι) → (J, ι_J) would have to send 1/3 to Σ dₙ 2^(−n) = 1/3, which is not dyadic.
        EventuallyPeriodicDigits digits = IntervalCoalgebras.UnitIntervalDigits(new Fraction(1, 3), OverlapChoice.Left);

        Assert.Empty(digits.Prefix);
        Assert.Equal([0, 1], digits.Cycle);
        Assert.False(digits.Value.IsDyadic);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    [InlineData(3, 2)]
    [InlineData(5, 3)]
    [InlineData(11, 4)]
    [InlineData(13, 5)]
    public void G5ii_DyadicPoints_StayDyadicUnderDoublingAndHalving(int k, int n)
    {
        var t = new Fraction(k, System.Numerics.BigInteger.Pow(2, n));
        Fraction two = Fraction.FromInteger(2);

        Assert.True(t.IsDyadic);
        Assert.True((two * t).IsDyadic);
        Assert.True((t / two).IsDyadic);
        EventuallyPeriodicDigits digits = IntervalCoalgebras.UnitIntervalDigits(t, OverlapChoice.Left);
        Assert.Single(digits.Cycle);
    }
}
