using RCDS.Core.Rcds001;

namespace RCDS.Web.Laboratory;

/// <summary>One stage <c>j</c> of the guarded feedback computation on the input prefix <c>x</c>.</summary>
/// <param name="Stage">The stage <c>j</c>, which is also the prefix length.</param>
/// <param name="Prefix">The input prefix <c>x↾j</c>.</param>
/// <param name="Solution">The guarded solution <c>s_j(x↾j)</c>.</param>
/// <param name="SatisfiesEquation">Whether <c>s_j(x↾j)</c> satisfies Equation (1) at stage <c>j</c>, checked letter by letter.</param>
/// <param name="TruncationHolds">Whether <c>s_j(x↾j)↾(j − 1) = s_{j−1}(x↾(j − 1))</c>; vacuously true at stage 0.</param>
/// <param name="Traced">The traced output <c>Tr(f)_j(x↾j) = f_out(x↾j, s_j(x↾j))</c>.</param>
public sealed record Rcds001FeedbackStage(
    int Stage,
    long[] Prefix,
    long[] Solution,
    bool SatisfiesEquation,
    bool TruncationHolds,
    long[] Traced);

/// <summary>The check of a candidate word <c>y</c> against the feedback equations at the last stage.</summary>
/// <param name="Candidate">The candidate <c>y</c>, of the same length as the input prefix.</param>
/// <param name="SatisfiesGuarded">Whether <c>y = r · (h(x, y)↾(n − 1))</c> (Equation (1) at stage <c>n</c>).</param>
/// <param name="SatisfiesUnguarded">Whether <c>y = h(x, y)</c> (the unguarded equation).</param>
/// <param name="EqualsSolution">Whether <c>y</c> equals the guarded solution computed by the stage formula.</param>
/// <param name="DifferingPositions">The positions where <c>y</c> differs from the guarded solution.</param>
public sealed record Rcds001CandidateCheck(
    long[] Candidate,
    bool SatisfiesGuarded,
    bool SatisfiesUnguarded,
    bool EqualsSolution,
    IReadOnlyList<int> DifferingPositions);

/// <summary>The finite-alphabet solution census for the chosen feedback operation, taken modulo the alphabet size.</summary>
/// <param name="AlphabetSize">The alphabet size <c>a</c>.</param>
/// <param name="Depth">The census depth <c>N</c>.</param>
/// <param name="InitialLetter">The initial letter <c>r mod a</c>.</param>
/// <param name="Guarded">The census of guarded solutions.</param>
/// <param name="Unguarded">The census of unguarded solutions.</param>
public sealed record Rcds001FeedbackCensus(
    int AlphabetSize,
    int Depth,
    int InitialLetter,
    FeedbackSolutionCensus Guarded,
    FeedbackSolutionCensus Unguarded);

/// <summary>The result of the feedback explorer (record Q3–Q6 and the failure checks).</summary>
/// <param name="Input">The input prefix <c>x</c>.</param>
/// <param name="InitialLetter">The initial letter <c>r</c>.</param>
/// <param name="Feedback">The feedback operation <c>h</c>.</param>
/// <param name="Output">The output operation <c>f_out</c>.</param>
/// <param name="Stages">Stages 0 through <c>n</c>.</param>
/// <param name="TracedCrossCheck">Whether <c>RCDS.Core</c>'s traced prefix agrees with the last stage's traced output.</param>
/// <param name="SolutionSatisfiesUnguarded">Whether the guarded solution also satisfies the unguarded equation at stage <c>n</c>.</param>
/// <param name="Candidate">The candidate check, when a candidate was supplied.</param>
/// <param name="Census">The finite-alphabet census.</param>
public sealed record Rcds001FeedbackResult(
    long[] Input,
    long InitialLetter,
    Rcds001Operation Feedback,
    Rcds001Operation Output,
    IReadOnlyList<Rcds001FeedbackStage> Stages,
    bool TracedCrossCheck,
    bool SolutionSatisfiesUnguarded,
    Rcds001CandidateCheck? Candidate,
    Rcds001FeedbackCensus Census)
{
    /// <summary>Gets the last stage, <c>n</c>.</summary>
    public Rcds001FeedbackStage Last => Stages[^1];

    /// <summary>Gets a value indicating whether every stage satisfies Equation (1) and the truncation equation.</summary>
    public bool AllStagesHold => Stages.All(stage => stage.SatisfiesEquation && stage.TruncationHolds);
}

/// <summary>One stage of a finite family of maps on words, shown as input and value words.</summary>
/// <param name="Stage">The stage <c>i</c>.</param>
/// <param name="Rows">The input and value words at stage <c>i</c>.</param>
public sealed record Rcds001StageTable(int Stage, IReadOnlyList<Rcds003TableRow> Rows);

/// <summary>A witness that a function <c>R^N → R^N</c> is not prefix-causal.</summary>
/// <param name="Length">The prefix length <c>i</c> at which causality fails.</param>
/// <param name="First">The first input word.</param>
/// <param name="Second">The second input word, which agrees with the first on its first <c>i</c> letters.</param>
/// <param name="FirstValue">The value at the first input.</param>
/// <param name="SecondValue">The value at the second input, which differs from the first value within its first <c>i</c> letters.</param>
public sealed record Rcds001CausalityWitness(int Length, string First, string Second, string FirstValue, string SecondValue);

/// <summary>The check of a candidate function <c>f : R^N → R^N</c> on the truncated chain.</summary>
/// <param name="Function">The value table of <c>f</c>, as words.</param>
/// <param name="IsPrefixCausal">Whether <c>f</c> is prefix-causal.</param>
/// <param name="Witness">A pair of inputs that refutes causality, when <c>f</c> is not prefix-causal.</param>
/// <param name="Inverse">The stages of the prefix-extension family <c>X(f)_i(u) = f(u · letter^(N − i))↾i</c>.</param>
/// <param name="InverseIsChainMap">Whether the prefix-extension family commutes with truncation.</param>
/// <param name="LastStageMatchesFunction">Whether the last stage of the prefix-extension family is <c>f</c> itself. This equality alone does not establish a chain map.</param>
public sealed record Rcds001CausalCheck(
    IReadOnlyList<Rcds003TableRow> Function,
    bool IsPrefixCausal,
    Rcds001CausalityWitness? Witness,
    IReadOnlyList<Rcds001StageTable> Inverse,
    bool InverseIsChainMap,
    bool LastStageMatchesFunction);

/// <summary>The result of the chain explorer (record Q2 and the section obstruction).</summary>
/// <param name="AlphabetSize">The alphabet size <c>a</c>.</param>
/// <param name="Depth">The depth <c>N</c>.</param>
/// <param name="Letter">The padding letter.</param>
/// <param name="Correspondence">The census of chain maps and prefix-causal functions.</param>
/// <param name="Sections">The census of families into the constant chain.</param>
/// <param name="PaddingIsNatural">Whether the padding splitting <c>e_i(u) = u · letter^(N − i)</c> is a chain map.</param>
/// <param name="Candidate">The candidate check, when a function was supplied.</param>
public sealed record Rcds001ChainsResult(
    int AlphabetSize,
    int Depth,
    int Letter,
    PrefixCorrespondenceCensus Correspondence,
    SectionCensus Sections,
    bool PaddingIsNatural,
    Rcds001CausalCheck? Candidate);
