using RCDS.Core.Rcds001;

namespace RCDS.Core.Tests.Rcds001;

/// <summary>
/// Finite illustrations for RCDS-001 Q4–Q6 and the unguarded failure checks. Prefix checks on ℤ evaluate the record's
/// stage formula; the censuses enumerate every chain map on a truncated chain without using it. Neither proves Q4–Q6.
/// </summary>
public sealed class GuardedFeedbackTests
{
    private static readonly long[] _q6Input = [3, -1, 4, 1, -5, 9, -2, 6];
    private static readonly int[] _decoded = [2, 1, 0];

    [Fact]
    public void Q6_GuardedSolution_IsTheStrictRunningSum()
    {
        long[][] stages = GuardedFeedbackChecks.GuardedSolutionPrefixes<long>(_q6Input, (x, y) => x + y, 0);

        Assert.Equal(new long[] { 0, 3, 2, 6, 7, 2, 11, 9 }, stages[_q6Input.Length]);
        for (int j = 0; j <= _q6Input.Length; j++)
        {
            long[] expected = Enumerable.Range(0, j).Select(k => _q6Input.Take(k).Sum()).ToArray();
            Assert.Equal(expected, stages[j]);
        }
    }

    [Fact]
    public void Q6_TracedMap_IsTheRunningSum()
    {
        long[] traced = GuardedFeedbackChecks.TracedPrefix<long>(_q6Input, (x, y) => x + y, (x, y) => x + y, 0);

        Assert.Equal(new long[] { 3, 2, 6, 7, 2, 11, 9, 15 }, traced);
    }

    [Fact]
    public void Q4_GuardedSolutionPrefixes_SatisfyEquationOneAndCommuteWithTruncation()
    {
        long[][] stages = GuardedFeedbackChecks.GuardedSolutionPrefixes<long>(_q6Input, (x, y) => x + y, 0);

        for (int j = 0; j <= _q6Input.Length; j++)
        {
            long[] prefix = _q6Input.Take(j).ToArray();
            Assert.True(GuardedFeedbackChecks.SatisfiesGuardedEquation<long>(prefix, stages[j], (x, y) => x + y, 0));
            if (j > 0)
            {
                Assert.Equal(stages[j - 1], stages[j].Take(j - 1).ToArray());
            }
        }
    }

    [Fact]
    public void FailureChecks_GuardedVersions_HaveTheStatedUniqueSolutions()
    {
        // h(x, y) = y, guarded with r = 0: the zero stream. h(x, y) = y + 1, guarded with r = 0: 0, 1, 2, ...
        Assert.Equal(new long[8], GuardedFeedbackChecks.GuardedSolutionPrefixes<long>(_q6Input, (x, y) => y, 0)[8]);
        Assert.Equal(
            new long[] { 0, 1, 2, 3, 4, 5, 6, 7 },
            GuardedFeedbackChecks.GuardedSolutionPrefixes<long>(_q6Input, (x, y) => y + 1, 0)[8]);
    }

    [Fact]
    public void FailureCheck_SuccessorOnIntegers_HasNoUnguardedSolutionAtStageOne()
    {
        // y = y + 1 position-wise has no solution in ℤ at any stage with a letter; checked on a sample of values.
        for (long value = -50; value <= 50; value++)
        {
            Assert.False(GuardedFeedbackChecks.SatisfiesUnguardedEquation<long>([7], [value], (x, y) => y + 1));
        }
    }

    [Theory]
    [InlineData(2, 2)]
    [InlineData(3, 1)]
    [InlineData(1, 4)]
    public void Q4_GuardedEquation_HasExactlyOneChainMapSolution(int alphabet, int depth)
    {
        Func<int, int, int>[] operations =
        [
            (x, y) => y,
            (x, y) => (y + 1) % alphabet,
            (x, y) => (x + y) % alphabet,
            (x, y) => x,
        ];

        foreach (Func<int, int, int> operation in operations)
        {
            for (int letter = 0; letter < alphabet; letter++)
            {
                FeedbackSolutionCensus census =
                    GuardedFeedbackChecks.SolutionCensus(alphabet, depth, operation, guarded: true, letter);
                Assert.Equal(1, census.SolutionCount);
            }
        }
    }

    [Theory]
    [InlineData(2, 2, 64)]
    [InlineData(3, 1, 27)]
    public void FailureCheck_UnguardedIdentityFeedback_IsSolvedByEveryChainMap(int alphabet, int depth, long chainMaps)
    {
        FeedbackSolutionCensus census = GuardedFeedbackChecks.SolutionCensus(alphabet, depth, (x, y) => y, guarded: false);

        Assert.Equal(chainMaps, census.ChainMapCount);
        Assert.Equal(chainMaps, census.SolutionCount);
    }

    [Theory]
    [InlineData(2, 2)]
    [InlineData(3, 1)]
    public void FailureCheck_UnguardedSuccessorFeedback_HasNoSolution(int alphabet, int depth)
    {
        FeedbackSolutionCensus census =
            GuardedFeedbackChecks.SolutionCensus(alphabet, depth, (x, y) => (y + 1) % alphabet, guarded: false);

        Assert.Equal(0, census.SolutionCount);
    }

    [Fact]
    public void Decode_ReadsTheFirstLetterAsMostSignificant()
    {
        Assert.Equal(_decoded, GuardedFeedbackChecks.Decode(3, 3, 21));
        Assert.Empty(GuardedFeedbackChecks.Decode(2, 0, 0));
    }

    [Fact]
    public void Q4_GuardedEquation_DoesNotEvaluateDiscardedFeedbackLetter()
    {
        // The last unguarded sum would overflow; it does not contribute to the guarded prefix.
        Assert.True(GuardedFeedbackChecks.SatisfiesGuardedEquation<long>(
            [1, long.MaxValue], [0, 1], (x, y) => checked(x + y), 0));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Q4_ZeroDepth_HasOneSolutionWithoutEvaluatingFeedback(bool guarded)
    {
        FeedbackSolutionCensus census = GuardedFeedbackChecks.SolutionCensus(
            int.MaxValue, 0, (x, y) => throw new InvalidOperationException("No letters at depth zero."), guarded);

        Assert.Equal(1, census.ChainMapCount);
        Assert.Equal(1, census.SolutionCount);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void Census_RejectsFeedbackOutsideTheAlphabet(int invalidLetter)
    {
        Assert.Throws<ArgumentException>(() =>
            GuardedFeedbackChecks.SolutionCensus(2, 1, (x, y) => invalidLetter, guarded: true));
    }

    [Fact]
    public void Census_AboveTheBound_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GuardedFeedbackChecks.SolutionCensus(2, 3, (x, y) => y, guarded: true));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GuardedFeedbackChecks.SolutionCensus(1, TruncatedPrefixChecks.MaxDepth + 1, (x, y) => y, guarded: false));
    }

    [Theory]
    [InlineData(2, 0, 1)]
    [InlineData(2, 1, 2)]
    [InlineData(2, 2, -1)]
    [InlineData(1, 3, 1)]
    [InlineData(2, -1, 0)]
    public void Decode_RejectsInvalidWordCodes(int alphabet, int length, int code)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GuardedFeedbackChecks.Decode(alphabet, length, code));
    }

    [Fact]
    public void Q4_EmptyPrefix_StillRequiresAFeedbackOperation()
    {
        Assert.Throws<ArgumentNullException>(() => GuardedFeedbackChecks.GuardedSolutionPrefixes<int>([], null!, 0));
    }
}
