namespace RCDS.Core.Tests.Rcds010;

/// <summary>
/// Exhaustive checks of two finite examples quoted in the RCDS-010 Phase 0B planning supplement
/// (docs/rcds-010-preliminary-definitions.md). RCDS-010 is Planned and has no proof obligations, so these tests relate
/// to none: they guard the wording of elementary examples and use no engine code.
/// </summary>
public sealed class PlanningExampleTests
{
    private const int _points = 4;
    private const int _wholeSet = (1 << _points) - 1;

    [Fact]
    public void Interdefinability_TwoPairings_HaveTheSameClosedSubsets()
    {
        // Point n of the document is bit n - 1. Each point is orthogonal only to its partner.
        bool[,] first = Orthogonality((1, 2), (3, 4));
        bool[,] second = Orthogonality((1, 3), (2, 4));
        int[] expected = [0b0000, 0b0001, 0b0010, 0b0100, 0b1000, _wholeSet];

        Assert.NotEqual(first.Cast<bool>(), second.Cast<bool>());
        Assert.Equal(expected, ClosedSubsets(first).OrderBy(subset => subset));
        Assert.Equal(expected, ClosedSubsets(second).OrderBy(subset => subset));

        // {1,2} has empty complement under both pairings, because no point is orthogonal to itself.
        Assert.Equal(0, Complement(first, 0b0011));
        Assert.Equal(0, Complement(second, 0b0011));
    }

    [Fact]
    public void Interdefinability_BlockwiseReading_IsADifferentExample()
    {
        // Making every element of one pair orthogonal to every element of the other gives different closed subsets.
        bool[,] first = Orthogonality((1, 3), (1, 4), (2, 3), (2, 4));
        bool[,] second = Orthogonality((1, 2), (1, 4), (3, 2), (3, 4));

        Assert.Equal([0, 0b0011, 0b1100, _wholeSet], ClosedSubsets(first).OrderBy(subset => subset));
        Assert.Equal([0, 0b0101, 0b1010, _wholeSet], ClosedSubsets(second).OrderBy(subset => subset));
    }

    [Fact]
    public void OrderDual_OneMinimalAndTwoMaximalElements_IsNotSelfDual()
    {
        static bool LessOrEqual(int x, int y) => x == y || x == 0;
        int[][] bijections = [[0, 1, 2], [0, 2, 1], [1, 0, 2], [1, 2, 0], [2, 0, 1], [2, 1, 0]];

        Assert.DoesNotContain(bijections, theta =>
            Enumerable.Range(0, 3).All(x => Enumerable.Range(0, 3).All(y =>
                LessOrEqual(x, y) == LessOrEqual(theta[y], theta[x]))));
    }

    private static bool[,] Orthogonality(params (int X, int Y)[] pairs)
    {
        bool[,] relation = new bool[_points, _points];
        foreach ((int x, int y) in pairs)
        {
            relation[x - 1, y - 1] = true;
            relation[y - 1, x - 1] = true;
        }

        return relation;
    }

    private static int Complement(bool[,] orthogonal, int subset)
    {
        int complement = 0;
        for (int y = 0; y < _points; y++)
        {
            if (Enumerable.Range(0, _points).All(x => (subset & (1 << x)) == 0 || orthogonal[x, y]))
            {
                complement |= 1 << y;
            }
        }

        return complement;
    }

    private static IEnumerable<int> ClosedSubsets(bool[,] orthogonal) =>
        Enumerable.Range(0, _wholeSet + 1)
            .Where(subset => Complement(orthogonal, Complement(orthogonal, subset)) == subset);
}
