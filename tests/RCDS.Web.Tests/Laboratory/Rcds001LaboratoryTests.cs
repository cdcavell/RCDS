using RCDS.Web.Laboratory;

namespace RCDS.Web.Tests.Laboratory;

/// <summary>
/// Laboratory calculations for the issue #121 RCDS-001 explorer, checked against the exact values in the record
/// (Q6 running sums, the unguarded failure checks and the Q2 validation cases).
/// </summary>
public sealed class Rcds001LaboratoryTests
{
    private static readonly long[] _q6Input = [3, -1, 4, 1, -5, 9, -2, 6];

    [Fact]
    public void Feedback_Q6RunningSums_MatchTheRecord()
    {
        Rcds001FeedbackResult result = Feedback(_q6Input, 0, "sum", "sum", [0, 3, 2, 6, 7, 2, 11, 9], 2, 2);

        Assert.Equal([0, 3, 2, 6, 7, 2, 11, 9], result.Last.Solution);
        Assert.Equal([3, 2, 6, 7, 2, 11, 9, 15], result.Last.Traced);
        Assert.Equal(9, result.Stages.Count);
        Assert.True(result.AllStagesHold);
        Assert.True(result.TracedCrossCheck);
        Assert.False(result.SolutionSatisfiesUnguarded);
        Assert.NotNull(result.Candidate);
        Assert.True(result.Candidate.SatisfiesGuarded);
        Assert.True(result.Candidate.EqualsSolution);
        Assert.Empty(result.Candidate.DifferingPositions);
    }

    [Fact]
    public void Feedback_RunningSumsWithoutTheShift_FailEquationOne()
    {
        Rcds001FeedbackResult result = Feedback(_q6Input, 0, "sum", "sum", [3, 2, 6, 7, 2, 11, 9, 15], 2, 2);

        Assert.NotNull(result.Candidate);
        Assert.False(result.Candidate.SatisfiesGuarded);
        Assert.False(result.Candidate.SatisfiesUnguarded);
        Assert.False(result.Candidate.EqualsSolution);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7], result.Candidate.DifferingPositions);
    }

    [Fact]
    public void Feedback_StagesAreThePrefixesOfTheLastStage()
    {
        Rcds001FeedbackResult result = Feedback(_q6Input, 0, "sum", "sum", null, 1, 0);

        foreach (Rcds001FeedbackStage stage in result.Stages)
        {
            Assert.Equal(_q6Input[..stage.Stage], stage.Prefix);
            Assert.Equal(result.Last.Solution[..stage.Stage], stage.Solution);
            Assert.True(stage.SatisfiesEquation);
            Assert.True(stage.TruncationHolds);
        }
    }

    [Fact]
    public void Feedback_FeedbackOnly_EveryChainMapSolvesTheUnguardedEquation()
    {
        Rcds001FeedbackResult result = Feedback([1, 2, 3], 0, "feedback", "input", [1, 2, 3], 2, 2);

        Assert.Equal([0, 0, 0], result.Last.Solution);
        Assert.NotNull(result.Candidate);
        Assert.False(result.Candidate.SatisfiesGuarded);
        Assert.True(result.Candidate.SatisfiesUnguarded);
        Assert.Equal(64, result.Census.Guarded.ChainMapCount);
        Assert.Equal(1, result.Census.Guarded.SolutionCount);
        Assert.Equal(64, result.Census.Unguarded.SolutionCount);
    }

    [Fact]
    public void Feedback_Successor_HasOneGuardedSolution_AndNoUnguardedSolution()
    {
        Rcds001FeedbackResult result = Feedback([5, 5, 5, 5], 0, "successor", "feedback", [0, 1, 2, 3], 3, 1);

        Assert.Equal([0, 1, 2, 3], result.Last.Solution);
        Assert.Equal([0, 1, 2, 3], result.Last.Traced);
        Assert.NotNull(result.Candidate);
        Assert.True(result.Candidate.EqualsSolution);
        Assert.Equal(27, result.Census.Guarded.ChainMapCount);
        Assert.Equal(1, result.Census.Guarded.SolutionCount);
        Assert.Equal(0, result.Census.Unguarded.SolutionCount);
    }

    [Fact]
    public void Feedback_InitialLetter_StartsEverySolution_AndIsReducedForTheCensus()
    {
        Rcds001FeedbackResult result = Feedback([1, 1, 1], 7, "sum", "sum", null, 4, 1);

        Assert.Equal([7, 8, 9], result.Last.Solution);
        Assert.Equal([8, 9, 10], result.Last.Traced);
        Assert.All(result.Stages.Skip(1), stage => Assert.Equal(7, stage.Solution[0]));
        Assert.Equal(3, result.Census.InitialLetter);
        Assert.Equal(1, result.Census.Guarded.SolutionCount);
    }

    [Fact]
    public void Feedback_NegativeInitialLetter_IsReducedToTheLeastResidue()
    {
        Rcds001FeedbackResult result = Feedback([2], -1, "input", "input", null, 3, 1);

        Assert.Equal([-1], result.Last.Solution);
        Assert.Equal(2, result.Census.InitialLetter);
        Assert.Equal(1, result.Census.Guarded.SolutionCount);
    }

    [Fact]
    public void Feedback_EmptyInput_HasOnlyStageZero()
    {
        Rcds001FeedbackResult result = Feedback([], 0, "sum", "sum", [], 1, 4);

        Rcds001FeedbackStage stage = Assert.Single(result.Stages);
        Assert.Empty(stage.Solution);
        Assert.True(result.SolutionSatisfiesUnguarded);
        Assert.NotNull(result.Candidate);
        Assert.True(result.Candidate.SatisfiesGuarded);
        Assert.Equal(1, result.Census.Guarded.SolutionCount);
    }

    [Theory]
    [InlineData("sum", 2)]
    [InlineData("feedback", 2)]
    [InlineData("successor", 2)]
    [InlineData("input", 2)]
    [InlineData("sum", 4)]
    [InlineData("successor", 3)]
    public void Feedback_CensusFindsExactlyOneGuardedSolution(string operation, int alphabetSize)
    {
        int depth = Rcds001Limits.MaxDepthFor(alphabetSize);
        for (long r = 0; r < alphabetSize; r++)
        {
            Rcds001FeedbackResult result = Feedback([1], r, operation, "sum", null, alphabetSize, depth);
            Assert.Equal(1, result.Census.Guarded.SolutionCount);
        }
    }

    [Theory]
    [InlineData(7L, 3, 1)]
    [InlineData(-7L, 3, 2)]
    [InlineData(0L, 1, 0)]
    [InlineData(-4L, 4, 0)]
    public void Reduce_ReturnsTheLeastNonnegativeResidue(long value, int alphabetSize, int expected) =>
        Assert.Equal(expected, Rcds001Laboratory.Reduce(value, alphabetSize));

    [Fact]
    public void Operations_AreListedInMenuOrder()
    {
        Assert.Equal(["sum", "feedback", "successor", "input"], Rcds001Laboratory.OperationKeys);
        Assert.Equal(5, Rcds001Laboratory.Operation("sum").Apply(2, 3));
        Assert.Equal(3, Rcds001Laboratory.Operation("feedback").Apply(2, 3));
        Assert.Equal(4, Rcds001Laboratory.Operation("successor").Apply(2, 3));
        Assert.Equal(2, Rcds001Laboratory.Operation("input").Apply(2, 3));
        Assert.Equal(0, Rcds001Laboratory.Operation("successor").Modulo(2)(0, 1));
    }

    [Fact]
    public void Chains_TwoLettersDepthTwo_MatchTheRecordedCounts()
    {
        Rcds001ChainsResult result = Rcds001Laboratory.Chains(2, 2, 0, null);

        Assert.Equal(1024, result.Correspondence.StageFamilyCount);
        Assert.Equal(64, result.Correspondence.ChainMapCount);
        Assert.Equal(256, result.Correspondence.FunctionCount);
        Assert.Equal(64, result.Correspondence.CausalFunctionCount);
        Assert.True(result.Correspondence.RoundTripsHold);
        Assert.Equal(16_384, result.Sections.FamilyCount);
        Assert.Equal(4, result.Sections.NaturalFamilyCount);
        Assert.Equal(16, result.Sections.SplittingFamilyCount);
        Assert.Equal(0, result.Sections.SectionCount);
        Assert.False(result.PaddingIsNatural);
        Assert.Null(result.Candidate);
    }

    [Theory]
    [InlineData(1, 4, 1)]
    [InlineData(2, 0, 1)]
    [InlineData(3, 1, 0)]
    [InlineData(4, 1, 0)]
    public void Chains_SectionsExistOnlyForOneLetterOrDepthZero(int alphabetSize, int depth, long sections)
    {
        Rcds001ChainsResult result = Rcds001Laboratory.Chains(alphabetSize, depth, alphabetSize - 1, null);

        Assert.Equal(sections, result.Sections.SectionCount);
        Assert.Equal(sections == 1, result.PaddingIsNatural);
        Assert.Equal(result.Correspondence.ChainMapCount, result.Correspondence.CausalFunctionCount);
        Assert.True(result.Correspondence.RoundTripsHold);
    }

    [Fact]
    public void Chains_CausalCandidate_IsRecoveredByThePrefixExtension()
    {
        Rcds001ChainsResult result = Rcds001Laboratory.Chains(2, 2, 1, [0, 0, 1, 1]);

        Rcds001CausalCheck candidate = Assert.IsType<Rcds001CausalCheck>(result.Candidate);
        Assert.True(candidate.IsPrefixCausal);
        Assert.Null(candidate.Witness);
        Assert.True(candidate.InverseIsChainMap);
        Assert.True(candidate.LastStageMatchesFunction);
        Assert.Equal(["00", "00", "01", "01"], candidate.Function.Select(row => row.Output));
        Assert.Equal(3, candidate.Inverse.Count);
        Assert.Equal("⟨⟩", candidate.Inverse[0].Rows[0].Input);
    }

    [Fact]
    public void Chains_LetterSwap_IsNotCausal_WithAWitness()
    {
        Rcds001ChainsResult result = Rcds001Laboratory.Chains(2, 2, 0, [0, 2, 1, 3]);

        Rcds001CausalCheck candidate = Assert.IsType<Rcds001CausalCheck>(result.Candidate);
        Assert.False(candidate.IsPrefixCausal);
        Assert.Equal(new Rcds001CausalityWitness(1, "00", "01", "00", "10"), candidate.Witness);
        Assert.False(candidate.InverseIsChainMap);
        Assert.True(candidate.LastStageMatchesFunction);
    }

    [Fact]
    public void Chains_LookAhead_PrefixExtensionDependsOnThePaddingLetter()
    {
        int[] lookAhead = [0, 3, 0, 3];
        Rcds001CausalCheck zero = Assert.IsType<Rcds001CausalCheck>(Rcds001Laboratory.Chains(2, 2, 0, lookAhead).Candidate);
        Rcds001CausalCheck one = Assert.IsType<Rcds001CausalCheck>(Rcds001Laboratory.Chains(2, 2, 1, lookAhead).Candidate);

        Assert.False(zero.IsPrefixCausal);
        Assert.Equal(["0", "0"], zero.Inverse[1].Rows.Select(row => row.Output));
        Assert.Equal(["1", "1"], one.Inverse[1].Rows.Select(row => row.Output));
        Assert.False(one.InverseIsChainMap);
    }

    private static Rcds001FeedbackResult Feedback(
        long[] input, long r, string feedback, string output, long[]? candidate, int alphabetSize, int depth) =>
        Rcds001Laboratory.Feedback(
            input,
            r,
            Rcds001Laboratory.Operation(feedback),
            Rcds001Laboratory.Operation(output),
            candidate,
            alphabetSize,
            depth);
}
