using RCDS.Core.Rcds001;

namespace RCDS.Core.Tests.Rcds001;

/// <summary>
/// Finite illustrations for RCDS-001 Q2 on the truncated chain 1 ← R ← … ← R^N. Every count comes from exhaustive
/// enumeration, not from the record's formulas; the expected values are the record's predictions. The truncated chain
/// is not the ω-chain of the record, so these tests illustrate Q2 and the section obstruction and prove neither.
/// </summary>
public sealed class TruncatedPrefixTests
{
    [Theory]
    [InlineData(1, 0, 1, 1)]
    [InlineData(1, 4, 1, 1)]
    [InlineData(2, 1, 4, 4)]
    [InlineData(2, 2, 1_024, 256)]
    [InlineData(3, 1, 27, 27)]
    public void Q2_ChainMapsAndPrefixCausalFunctions_CorrespondByLimitAndPrefixExtension(
        int alphabet, int depth, long families, long functions)
    {
        PrefixCorrespondenceCensus census = TruncatedPrefixChecks.CorrespondenceCensus(alphabet, depth);

        // Record prediction: both counts equal the product over 1 ≤ i ≤ N of a^(a^i).
        long expected = 1;
        for (int i = 1; i <= depth; i++)
        {
            expected *= (long)Math.Pow(alphabet, Math.Pow(alphabet, i));
        }

        Assert.Equal(families, census.StageFamilyCount);
        Assert.Equal(functions, census.FunctionCount);
        Assert.Equal(expected, census.ChainMapCount);
        Assert.Equal(expected, census.CausalFunctionCount);
        Assert.True(census.RoundTripsHold);
    }

    [Fact]
    public void Q2_NonCausalFunction_IsRejected()
    {
        // a = 2, N = 2, words 0..3 = 00, 01, 10, 11. f swaps the first letter according to the second: not causal at i = 1.
        int[] f = [0, 2, 1, 3];

        Assert.False(TruncatedPrefixChecks.IsPrefixCausal(2, 2, f));
    }

    [Theory]
    [InlineData(0, 0, 1, 1, 1, 1)]
    [InlineData(2, 0, 1, 1, 1, 1)]
    [InlineData(0, 1, 0, 0, 0, 0)]
    [InlineData(1, 3, 1, 1, 1, 1)]
    [InlineData(2, 1, 8, 2, 2, 0)]
    [InlineData(2, 2, 16_384, 4, 16, 0)]
    [InlineData(3, 1, 81, 3, 3, 0)]
    public void Q2_SectionOfCounit_ExistsForSingletonAlphabetOrDepthZero(
        int alphabet, int depth, long families, long natural, long splitting, long sections)
    {
        SectionCensus census = TruncatedPrefixChecks.SectionSearch(alphabet, depth);

        Assert.Equal(families, census.FamilyCount);
        Assert.Equal(natural, census.NaturalFamilyCount);
        Assert.Equal(splitting, census.SplittingFamilyCount);
        Assert.Equal(sections, census.SectionCount);
    }

    [Theory]
    [InlineData(1, 3, true)]
    [InlineData(2, 0, true)]
    [InlineData(2, 1, false)]
    [InlineData(2, 3, false)]
    [InlineData(3, 2, false)]
    public void Q2_PaddingSplitting_IsNaturalForSingletonAlphabetOrDepthZero(int alphabet, int depth, bool natural)
    {
        for (int letter = 0; letter < alphabet; letter++)
        {
            Assert.Equal(natural, TruncatedPrefixChecks.PaddingFamilyIsNatural(alphabet, depth, letter));
        }
    }

    [Fact]
    public void Q2_PrefixExtensionInverse_DoesNotDependOnThePaddingLetterForACausalFunction()
    {
        // a = 2, N = 2: f(x0 x1) = x0 (x0 xor x1), a causal function.
        int[] f = [0, 1, 3, 2];
        Assert.True(TruncatedPrefixChecks.IsPrefixCausal(2, 2, f));

        int[][] padZero = TruncatedPrefixChecks.PrefixExtensionInverse(2, 2, f, 0);
        int[][] padOne = TruncatedPrefixChecks.PrefixExtensionInverse(2, 2, f, 1);

        for (int i = 0; i <= 2; i++)
        {
            Assert.Equal(padZero[i], padOne[i]);
        }

        Assert.True(TruncatedPrefixChecks.IsChainMap(2, padZero));
    }

    [Fact]
    public void Encoding_TruncateAndPad_AreConsistent()
    {
        // a = 3, word 2 1 0 encodes as 2·9 + 1·3 + 0 = 21.
        Assert.Equal(21, TruncatedPrefixChecks.Pad(3, 2, 7, 3, 0));
        Assert.Equal(7, TruncatedPrefixChecks.Truncate(3, 3, 21, 2));
        Assert.Equal(2, TruncatedPrefixChecks.Truncate(3, 3, 21, 1));
        Assert.Equal(0, TruncatedPrefixChecks.Truncate(3, 3, 21, 0));
        Assert.Equal(1, TruncatedPrefixChecks.WordCount(0, 0));
        Assert.Equal(0, TruncatedPrefixChecks.WordCount(0, 1));
    }

    [Fact]
    public void Census_AboveTheBound_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TruncatedPrefixChecks.CorrespondenceCensus(2, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => TruncatedPrefixChecks.SectionSearch(2, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => TruncatedPrefixChecks.CorrespondenceCensus(int.MaxValue, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => TruncatedPrefixChecks.SectionSearch(1, TruncatedPrefixChecks.MaxDepth + 1));
    }

    [Fact]
    public void Q2_NonCausalFunction_ReturnsAnExactWitness()
    {
        int[] function = [0, 2, 1, 3];

        PrefixCausalityWitness witness = Assert.IsType<PrefixCausalityWitness>(
            TruncatedPrefixChecks.FindPrefixCausalityWitness(2, 2, function));

        Assert.Equal(new PrefixCausalityWitness(1, 0, 1, 0, 2), witness);
        Assert.False(TruncatedPrefixChecks.IsPrefixCausal(2, 2, function));
    }

    [Fact]
    public void Q2_CausalAndZeroDepthFunctions_HaveNoWitness()
    {
        Assert.Null(TruncatedPrefixChecks.FindPrefixCausalityWitness(2, 2, [0, 0, 1, 1]));
        Assert.Null(TruncatedPrefixChecks.FindPrefixCausalityWitness(2, 0, [0]));
    }

    [Fact]
    public void Q2_MistypedFunctionCannotBeClassifiedAsCausal()
    {
        Assert.Throws<ArgumentException>(() => TruncatedPrefixChecks.FindPrefixCausalityWitness(2, 1, [0]));
        Assert.Throws<ArgumentException>(() => TruncatedPrefixChecks.FindPrefixCausalityWitness(2, 1, [0, 2]));
        Assert.Throws<ArgumentException>(() => TruncatedPrefixChecks.IsPrefixCausal(2, 1, [-1, 1]));
    }
}
