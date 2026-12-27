using RCDS.Laboratory.Shared;

namespace RCDS.WebAssembly.Tests;

/// <summary>Signed values in words for screen readers (issues #370 and #387).</summary>
public sealed class SpokenWordsTests
{
    [Theory]
    [InlineData("x | tau) = -1/2 (O2/O5)", "x | tau) = minus one half (O2/O5)")]
    [InlineData("1/2 (O1; nonzero)", "one half (O1; nonzero)")]
    [InlineData("P = 1/2 [[1, -i], [conjugate, 1]]", "P = one half [[1, minus i], [conjugate, 1]]")]
    [InlineData("x(tau) = -Jy", "x(tau) = minus Jy")]
    [InlineData("Zero-state shift index: -17 is outside the supported range -16 to 16.", "Zero-state shift index: minus 17 is outside the supported range minus sixteen to plus sixteen.")]
    [InlineData("\"-1.5\" is not an integer", "\"minus 1.5\" is not an integer")]
    [InlineData("|<tau|tau-prime>|", "|<tau|tau-prime>|")]
    [InlineData("", "")]
    public void Split_ChangesOnlyTheSpokenWords(string text, string spoken)
    {
        IReadOnlyList<SpokenPart> parts = SpokenWords.Split(text);

        Assert.Equal(text, string.Concat(parts.Select(part => part.Text)));
        Assert.Equal(spoken, string.Concat(parts.Select(part => part.Words ?? part.Text)));
    }

    [Fact]
    public void EveryResult_IsDisplayedUnchangedAndSpokenWithoutAMinusSign()
    {
        int limit = Rcds007Limits.MaxQuarterTurnIndex;
        for (int reading = -limit; reading <= limit; reading++)
        {
            for (int zero = -limit; zero <= limit; zero++)
            {
                for (int clock = 1; clock <= 2; clock++)
                {
                    var state = new Rcds007PageState($"?reading={reading}&zero={zero}&compare=5&clock={clock}");
                    Assert.All(state.Outcome.Evaluation!.Descriptions.SelectMany(description => description.Value), run =>
                    {
                        IReadOnlyList<SpokenPart> parts = SpokenWords.Split(run.Text);
                        Assert.Equal(run.Text, string.Concat(parts.Select(part => part.Text)));
                        Assert.DoesNotContain("-", string.Concat(parts.Select(part => part.Words ?? part.Text)).Replace("tau-prime", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);
                    });
                }
            }
        }
    }
}
