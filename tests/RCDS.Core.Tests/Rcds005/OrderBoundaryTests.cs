using RCDS.Core.Rcds005;

namespace RCDS.Core.Tests.Rcds005;

/// <summary>
/// Finite order checks for the D5 relations under the D8 split (issue #72, P5).
/// </summary>
/// <remarks>
/// These are finite computational checks of the implemented relations only; they do not prove any
/// infinite-dimensional RCDS-005 claim. The source orders are <see cref="FiniteVectors.CoordinatewiseLessOrEqual"/>
/// and <see cref="FiniteVectors.LexicographicLessOrEqual"/> on equal-length vectors; the target orders are
/// <see cref="FiniteVectors.ProductCoordinatewiseLessOrEqual"/> and the first-factor-first
/// <see cref="FiniteVectors.ProductLexicographicLessOrEqual"/> on their splits. Exhaustive ranges over
/// <c>{-1, 0, 1}^N</c> are kept small; the full N &lt;= 6 equivalence count is covered by
/// <see cref="FiniteChecksTests"/>.
/// </remarks>
public sealed class OrderBoundaryTests
{
    private const int _pairAuditMaxDimension = 4;
    private const int _tripleAuditMaxDimension = 3;

    [Theory]
    [InlineData(new[] { 0, 0, 0 }, new[] { 0, 0, 0 })]
    [InlineData(new[] { 0, 0, 0 }, new[] { 1, 0, 0 })]
    [InlineData(new[] { 0, 0, 0 }, new[] { 0, 1, 0 })]
    [InlineData(new[] { -1, 0, 1, 0 }, new[] { 0, 0, 1, 1 })]
    [InlineData(new[] { -1, -1 }, new[] { 1, 0 })]
    public void P5_CoordinatewisePreservation_ExplicitCases(int[] left, int[] right)
    {
        Assert.True(FiniteVectors.CoordinatewiseLessOrEqual(left, right));
        Assert.True(FiniteVectors.ProductCoordinatewiseLessOrEqual(FiniteVectors.Split(left), FiniteVectors.Split(right)));
    }

    [Theory]
    [InlineData(new[] { 1, 0, 0 }, new[] { 0, 0, 0 })]
    [InlineData(new[] { 0, 1, 0 }, new[] { 0, 0, 0 })]
    [InlineData(new[] { 0, 0, 1, 1 }, new[] { -1, 0, 1, 0 })]
    public void P5_CoordinatewiseReflection_ExplicitCases_SplitFailsExactlyWhenSourceFails(int[] left, int[] right)
    {
        // Strict inequality in the opposite direction at an even index, an odd index and a mixed case.
        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual(left, right));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(FiniteVectors.Split(left), FiniteVectors.Split(right)));
    }

    [Fact]
    public void P5_CoordinatewisePreservation_BoundedExhaustive()
    {
        for (int dimension = 0; dimension <= _pairAuditMaxDimension; dimension++)
        {
            List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];
            foreach (int[] left in vectors)
            {
                foreach (int[] right in vectors)
                {
                    if (FiniteVectors.CoordinatewiseLessOrEqual(left, right))
                    {
                        Assert.True(FiniteVectors.ProductCoordinatewiseLessOrEqual(
                            FiniteVectors.Split(left),
                            FiniteVectors.Split(right)));
                    }
                }
            }
        }
    }

    [Fact]
    public void P5_CoordinatewiseReflection_BoundedExhaustive()
    {
        for (int dimension = 0; dimension <= _pairAuditMaxDimension; dimension++)
        {
            List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];
            foreach (int[] left in vectors)
            {
                foreach (int[] right in vectors)
                {
                    if (FiniteVectors.ProductCoordinatewiseLessOrEqual(FiniteVectors.Split(left), FiniteVectors.Split(right)))
                    {
                        Assert.True(FiniteVectors.CoordinatewiseLessOrEqual(left, right));
                    }
                }
            }
        }
    }

    [Theory]
    [InlineData(new[] { 0, 1 }, new[] { 1, 0 })]
    [InlineData(new[] { 1, 0, 0 }, new[] { 0, 1, 0 })]
    public void P5_IncomparablePair_IsIncomparableInBothSourceAndSplitCoordinatewiseOrders(int[] left, int[] right)
    {
        SplitVector splitLeft = FiniteVectors.Split(left);
        SplitVector splitRight = FiniteVectors.Split(right);

        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual(left, right));
        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual(right, left));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(splitLeft, splitRight));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(splitRight, splitLeft));
    }

    [Fact]
    public void P5_ProductCoordinatewise_RequiresBothComponents()
    {
        // Violation isolated in the even component only, then in the odd component only.
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(new SplitVector([1], [0]), new SplitVector([0], [1])));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(new SplitVector([0], [1]), new SplitVector([1], [0])));
        Assert.True(FiniteVectors.ProductCoordinatewiseLessOrEqual(new SplitVector([0], [0]), new SplitVector([1], [1])));
    }

    /// <summary>
    /// Refutes reflection for the lexicographic orders: source lexicographic order on R^3 is false, yet the
    /// first-factor-first product lexicographic order on the splits is true. Both vectors are valid inputs of equal
    /// length 3 over the alphabet {-1, 0, 1}; their splits have the matched D8 shapes (2, 1).
    /// </summary>
    [Fact]
    public void P5_LexicographicReflection_FailsForVerifiedWitness()
    {
        int[] left = [-1, 0, -1];
        int[] right = [-1, -1, 0];
        SplitVector splitLeft = FiniteVectors.Split(left);
        SplitVector splitRight = FiniteVectors.Split(right);

        Assert.Equal([-1, -1], splitLeft.Even);
        Assert.Equal([0], splitLeft.Odd);
        Assert.Equal([-1, 0], splitRight.Even);
        Assert.Equal([-1], splitRight.Odd);

        Assert.False(FiniteVectors.LexicographicLessOrEqual(left, right));
        Assert.True(FiniteVectors.ProductLexicographicLessOrEqual(splitLeft, splitRight));
    }

    [Fact]
    public void P5_ProductLexicographic_EvenComponentsDecideWhenTheyDiffer()
    {
        // Even components [0, 0] < [0, 1] decide, although the odd components compare the other way (1 > -1).
        SplitVector left = FiniteVectors.Split([0, 1, 0]);
        SplitVector right = FiniteVectors.Split([0, -1, 1]);

        Assert.True(FiniteVectors.ProductLexicographicLessOrEqual(left, right));
        Assert.False(FiniteVectors.ProductLexicographicLessOrEqual(right, left));
    }

    [Fact]
    public void P5_ProductLexicographic_OddComponentsDecideOnlyWhenEvenComponentsAreEqual()
    {
        SplitVector left = FiniteVectors.Split([0, -1, 0]);
        SplitVector right = FiniteVectors.Split([0, 1, 0]);

        Assert.Equal(left.Even, right.Even);
        Assert.True(FiniteVectors.ProductLexicographicLessOrEqual(left, right));
        Assert.False(FiniteVectors.ProductLexicographicLessOrEqual(right, left));
    }

    /// <summary>
    /// The pair x = (2, 0, ...), y = (1, 5, ...) proposed in an earlier audit is an agreement case, not a
    /// counterexample: the source and first-factor-first product lexicographic orders agree in both orientations.
    /// </summary>
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void P5_AuditPairTwoZeroOneFive_IsAnAgreementCaseNotACounterexample(int dimension)
    {
        int[] x = new int[dimension];
        int[] y = new int[dimension];
        x[0] = 2;
        y[0] = 1;
        y[1] = 5;
        SplitVector splitX = FiniteVectors.Split(x);
        SplitVector splitY = FiniteVectors.Split(y);

        Assert.False(FiniteVectors.LexicographicLessOrEqual(x, y));
        Assert.False(FiniteVectors.ProductLexicographicLessOrEqual(splitX, splitY));
        Assert.True(FiniteVectors.LexicographicLessOrEqual(y, x));
        Assert.True(FiniteVectors.ProductLexicographicLessOrEqual(splitY, splitX));
    }

    [Fact]
    public void P5_ProductLexicographic_UnequalComponentLengthThrowsWhenThatComponentIsReached()
    {
        // Even components differ in length, so they are compared and the length mismatch is reported.
        Assert.Throws<ArgumentException>(() => FiniteVectors.ProductLexicographicLessOrEqual(
            new SplitVector([0], [0]),
            new SplitVector([0, 0], [0])));

        // Equal even components; the odd components differ in length.
        Assert.Throws<ArgumentException>(() => FiniteVectors.ProductLexicographicLessOrEqual(
            new SplitVector([0], [0]),
            new SplitVector([0], [0, 0])));
    }

    [Fact]
    public void P5_ProductCoordinatewise_UnequalComponentLengthIsFalse()
    {
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(new SplitVector([0], [0]), new SplitVector([0, 0], [0])));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(new SplitVector([0], [0]), new SplitVector([0], [0, 0])));
    }

    [Fact]
    public void P5_OrderAxioms_ReflexivityAntisymmetryAndTotality()
    {
        for (int dimension = 0; dimension <= _pairAuditMaxDimension; dimension++)
        {
            List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];
            foreach (int[] left in vectors)
            {
                SplitVector splitLeft = FiniteVectors.Split(left);
                Assert.True(FiniteVectors.CoordinatewiseLessOrEqual(left, left));
                Assert.True(FiniteVectors.ProductCoordinatewiseLessOrEqual(splitLeft, splitLeft));
                Assert.True(FiniteVectors.LexicographicLessOrEqual(left, left));
                Assert.True(FiniteVectors.ProductLexicographicLessOrEqual(splitLeft, splitLeft));

                foreach (int[] right in vectors)
                {
                    SplitVector splitRight = FiniteVectors.Split(right);
                    bool equal = left.SequenceEqual(right);

                    bool coordinatewiseBoth = FiniteVectors.CoordinatewiseLessOrEqual(left, right)
                        && FiniteVectors.CoordinatewiseLessOrEqual(right, left);
                    bool productCoordinatewiseBoth = FiniteVectors.ProductCoordinatewiseLessOrEqual(splitLeft, splitRight)
                        && FiniteVectors.ProductCoordinatewiseLessOrEqual(splitRight, splitLeft);
                    bool lexLeft = FiniteVectors.LexicographicLessOrEqual(left, right);
                    bool lexRight = FiniteVectors.LexicographicLessOrEqual(right, left);
                    bool productLexLeft = FiniteVectors.ProductLexicographicLessOrEqual(splitLeft, splitRight);
                    bool productLexRight = FiniteVectors.ProductLexicographicLessOrEqual(splitRight, splitLeft);

                    Assert.Equal(equal, coordinatewiseBoth);
                    Assert.Equal(equal, productCoordinatewiseBoth);
                    Assert.Equal(equal, lexLeft && lexRight);
                    Assert.Equal(equal, productLexLeft && productLexRight);

                    // Totality of both lexicographic relations on equal-shape inputs.
                    Assert.True(lexLeft || lexRight);
                    Assert.True(productLexLeft || productLexRight);
                }
            }
        }
    }

    [Fact]
    public void P5_OrderAxioms_Transitivity()
    {
        for (int dimension = 0; dimension <= _tripleAuditMaxDimension; dimension++)
        {
            List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];
            List<SplitVector> splits = [.. vectors.Select(FiniteVectors.Split)];
            for (int a = 0; a < vectors.Count; a++)
            {
                for (int b = 0; b < vectors.Count; b++)
                {
                    for (int c = 0; c < vectors.Count; c++)
                    {
                        AssertTransitive(FiniteVectors.CoordinatewiseLessOrEqual, vectors[a], vectors[b], vectors[c]);
                        AssertTransitive(FiniteVectors.LexicographicLessOrEqual, vectors[a], vectors[b], vectors[c]);
                        AssertTransitive(FiniteVectors.ProductCoordinatewiseLessOrEqual, splits[a], splits[b], splits[c]);
                        AssertTransitive(FiniteVectors.ProductLexicographicLessOrEqual, splits[a], splits[b], splits[c]);
                    }
                }
            }
        }
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void P5_CoordinatewiseOrders_AreNotTotalFromDimensionTwo(int dimension)
    {
        int[] left = FiniteVectors.UnitVector(dimension, 0);
        int[] right = FiniteVectors.UnitVector(dimension, 1);

        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual(left, right));
        Assert.False(FiniteVectors.CoordinatewiseLessOrEqual(right, left));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(FiniteVectors.Split(left), FiniteVectors.Split(right)));
        Assert.False(FiniteVectors.ProductCoordinatewiseLessOrEqual(FiniteVectors.Split(right), FiniteVectors.Split(left)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Enumerate_ConsecutiveVectorsAreStrictlyLexicographicallyIncreasing(int dimension)
    {
        // Holds because Alphabet is in ascending order (-1, 0, 1).
        List<int[]> vectors = [.. FiniteVectors.Enumerate(dimension)];

        for (int index = 1; index < vectors.Count; index++)
        {
            Assert.True(FiniteVectors.LexicographicLessOrEqual(vectors[index - 1], vectors[index]));
            Assert.False(FiniteVectors.LexicographicLessOrEqual(vectors[index], vectors[index - 1]));
        }
    }

    private static void AssertTransitive<T>(Func<T, T, bool> lessOrEqual, T a, T b, T c)
    {
        if (lessOrEqual(a, b) && lessOrEqual(b, c))
        {
            Assert.True(lessOrEqual(a, c));
        }
    }
}
