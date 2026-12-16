using RCDS.Core.Rcds003;

namespace RCDS.Core.Tests.Rcds003;

/// <summary>
/// Finite checks for RCDS-003 P1: typing of <c>P(f) = f × f</c>, preservation of identities and composition, and the
/// projection equations, on finite sets.
/// </summary>
/// <remarks>
/// These enumerate functions between small finite sets only. They do not prove P1, which is argued for all of
/// <c>Set</c> in the record.
/// </remarks>
public sealed class FunctorTests
{
    [Fact]
    public void Pairs_AreListedLexicographically()
    {
        Assert.Equal(
            [new OrderedPair(0, 0), new OrderedPair(0, 1), new OrderedPair(1, 0), new OrderedPair(1, 1)],
            ProductFunctor.Pairs(2));
        Assert.Empty(ProductFunctor.Pairs(0));
        Assert.Equal(5, ProductFunctor.IndexOf(3, new OrderedPair(1, 2)));
        Assert.Equal(new OrderedPair(1, 2), ProductFunctor.PairAt(3, 5));
    }

    [Fact]
    public void Map_SendsEachPairToThePairOfValues()
    {
        // f : {0, 1} -> {0, 1, 2}, f(0) = 2, f(1) = 0; P(f)(x, y) = (f(x), f(y)) with pairs of a 3-element set.
        var f = new FiniteFunction(2, 3, [2, 0]);

        FiniteFunction mapped = ProductFunctor.Map(f);

        Assert.Equal(4, mapped.SourceSize);
        Assert.Equal(9, mapped.TargetSize);
        // (0,0)->(2,2)=8, (0,1)->(2,0)=6, (1,0)->(0,2)=2, (1,1)->(0,0)=0.
        Assert.Equal([8, 6, 2, 0], mapped.Values);
    }

    [Fact]
    public void Map_OfTheEmptyFunction_IsTheEmptyFunction()
    {
        FiniteFunction mapped = ProductFunctor.Map(new FiniteFunction(0, 3, []));

        Assert.Equal(0, mapped.SourceSize);
        Assert.Equal(9, mapped.TargetSize);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void P1_IdentitiesArePreserved(int size) => Assert.True(FunctorLaws.PreservesIdentity(size));

    [Fact]
    public void P1_EveryComposablePairOnSetsOfSizeAtMostTwo_SatisfiesTheFunctorLaws()
    {
        int pairs = 0;
        for (int x = 0; x <= 2; x++)
        {
            for (int y = 0; y <= 2; y++)
            {
                for (int z = 0; z <= 2; z++)
                {
                    foreach (FiniteFunction f in FiniteFunction.All(x, y))
                    {
                        foreach (FiniteFunction g in FiniteFunction.All(y, z))
                        {
                            FunctorLawCheck check = FunctorLaws.Check(f, g);
                            Assert.True(check.AllHold);
                            pairs++;
                        }
                    }
                }
            }
        }

        // The number of composable pairs is the sum over x, y, z in {0, 1, 2} of y^x * z^y, counted independently.
        Assert.Equal(ExpectedComposablePairs(), pairs);
    }

    [Fact]
    public void Check_RejectsNonComposableFunctions()
    {
        var f = new FiniteFunction(1, 2, [1]);
        var g = new FiniteFunction(3, 1, [0, 0, 0]);

        Assert.Throws<ArgumentException>(() => FunctorLaws.Check(f, g));
    }

    [Fact]
    public void FiniteFunction_RejectsValuesOutsideTheTarget()
    {
        Assert.Throws<ArgumentException>(() => new FiniteFunction(2, 2, [0, 2]));
        Assert.Throws<ArgumentException>(() => new FiniteFunction(2, 2, [0]));
        Assert.Throws<ArgumentException>(() => new FiniteFunction(1, 0, [0]));
    }

    [Fact]
    public void FiniteFunction_EqualityRequiresTheSameSourceAndTarget()
    {
        // The empty functions into sets of different sizes are different arrows of Set (record convention C2).
        Assert.NotEqual(new FiniteFunction(0, 1, []), new FiniteFunction(0, 2, []));
        Assert.Equal(new FiniteFunction(2, 3, [1, 2]), new FiniteFunction(2, 3, [1, 2]));
    }

    [Fact]
    public void All_EnumeratesExactlyTheExpectedCounts_AndRefusesOversizedRequests()
    {
        Assert.Single(FiniteFunction.All(0, 0));
        Assert.Single(FiniteFunction.All(0, 5));
        Assert.Empty(FiniteFunction.All(2, 0));
        Assert.Equal(27, FiniteFunction.All(3, 3).Count());
        Assert.Equal(27, FiniteFunction.All(3, 3).Distinct().Count());
        Assert.Throws<ArgumentOutOfRangeException>(() => FiniteFunction.All(5, 10));
    }

    private static int ExpectedComposablePairs()
    {
        int total = 0;
        for (int x = 0; x <= 2; x++)
        {
            for (int y = 0; y <= 2; y++)
            {
                for (int z = 0; z <= 2; z++)
                {
                    total += Power(y, x) * Power(z, y);
                }
            }
        }

        return total;
    }

    private static int Power(int b, int e)
    {
        int result = 1;
        for (int i = 0; i < e; i++)
        {
            result *= b;
        }

        return result;
    }
}
