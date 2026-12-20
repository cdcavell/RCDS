using RCDS.Core.Rcds004;

namespace RCDS.Web.Laboratory;

/// <summary>The causal character of an ordered pair of distinct events of <c>𝕃²</c>, read from <c>Δt</c> and <c>Δx</c>.</summary>
public enum Rcds004Separation
{
    /// <summary><c>|Δt| &gt; |Δx|</c>.</summary>
    Timelike,

    /// <summary><c>|Δt| = |Δx| ≠ 0</c>: the events lie on a common null line.</summary>
    Null,

    /// <summary><c>|Δt| &lt; |Δx|</c>.</summary>
    Spacelike,
}

/// <summary>One unordered pair <c>i &lt; j</c> of events with its causal and bridge data.</summary>
/// <param name="First">The index <c>i</c>.</param>
/// <param name="Second">The index <c>j</c>.</param>
/// <param name="DeltaT">The difference <c>t_j − t_i</c>.</param>
/// <param name="DeltaX">The difference <c>x_j − x_i</c>.</param>
/// <param name="Separation">The causal character of the pair.</param>
/// <param name="FirstPrecedes">Whether <c>i ≤ j</c> (event <c>i</c> in <c>J⁻</c> of event <c>j</c>).</param>
/// <param name="SecondPrecedes">Whether <c>j ≤ i</c>.</param>
/// <param name="SquaredInterval">The squared interval <c>−Δt² + Δx²</c> of the metric of convention C-5.</param>
/// <param name="SquaredDistance">The RCDS-005 D2 squared distance <c>‖ψ(j) − ψ(i)‖²</c> of the images.</param>
public sealed record Rcds004PairRow(
    int First,
    int Second,
    ExactRational DeltaT,
    ExactRational DeltaX,
    Rcds004Separation Separation,
    bool FirstPrecedes,
    bool SecondPrecedes,
    ExactRational SquaredInterval,
    ExactRational SquaredDistance);

/// <summary>An ordered pair <c>(i, j)</c> of distinct indices on which the lexicographic order of the images and the causal relation disagree (BC-5).</summary>
/// <param name="First">The index <c>i</c>.</param>
/// <param name="Second">The index <c>j</c>.</param>
/// <param name="Causal">Whether <c>i ≤ j</c> causally.</param>
/// <param name="Lexicographic">Whether <c>ψ(i) ≤_lex ψ(j)</c>.</param>
public sealed record Rcds004LexicographicMismatch(int First, int Second, bool Causal, bool Lexicographic);

/// <summary>A nonempty Alexandroff set <c>A(x, y) = {z : x ≤ z ≤ y}</c> for a related pair <c>x ≤ y</c> with <c>x ≠ y</c>.</summary>
/// <param name="Lower">The index <c>x</c>.</param>
/// <param name="Upper">The index <c>y</c>.</param>
/// <param name="Members">The members, in index order.</param>
public sealed record Rcds004AlexandroffRow(int Lower, int Upper, IReadOnlyList<int> Members);

/// <summary>The check of the letter's condition (1) for a claimed abstract order and the entered coordinates.</summary>
/// <param name="Claimed">The claimed order on the indices.</param>
/// <param name="ClaimedIsPartialOrder">Whether the claimed relation is reflexive, transitive and noncircular.</param>
/// <param name="Failure">The first pair on which condition (1) fails, or <see langword="null"/> when it holds for every pair.</param>
public sealed record Rcds004ConditionOneCheck(FiniteRelation Claimed, bool ClaimedIsPartialOrder, ConditionOneWitness? Failure)
{
    /// <summary>Whether condition (1) holds for every pair.</summary>
    public bool Holds => Failure is null;
}

/// <summary>The result of the finite causal-set explorer (E1–E4, E6; B-1 to B-3, BC-4, BC-5).</summary>
/// <param name="Events">The entered events, in index order.</param>
/// <param name="Induced">The induced relation <c>≼_F</c>.</param>
/// <param name="ReflexivityWitness">The first index at which reflexivity fails, if any.</param>
/// <param name="TransitivityWitness">The first triple at which transitivity fails, if any.</param>
/// <param name="NoncircularityWitness">The first pair at which noncircularity fails, if any.</param>
/// <param name="Alexandroff">The Alexandroff sets of the related pairs of distinct events.</param>
/// <param name="ConditionOne">The condition (1) check, when a claimed order was entered.</param>
/// <param name="Images">The images <c>ψ(event)</c> in <c>E₂ ⊂ ℓ²</c>, in index order.</param>
/// <param name="ImageRelation">The RCDS-005 D5 coordinatewise relation of the images.</param>
/// <param name="LexicographicMismatches">The ordered pairs on which the lexicographic order of the images disagrees with the causal relation.</param>
/// <param name="Pairs">The unordered pairs with their causal and bridge data.</param>
public sealed record Rcds004CausalSetResult(
    IReadOnlyList<MinkowskiEvent> Events,
    FiniteRelation Induced,
    int? ReflexivityWitness,
    (int X, int Y, int Z)? TransitivityWitness,
    (int X, int Y)? NoncircularityWitness,
    IReadOnlyList<Rcds004AlexandroffRow> Alexandroff,
    Rcds004ConditionOneCheck? ConditionOne,
    IReadOnlyList<TwoCoordinateSequence> Images,
    FiniteRelation ImageRelation,
    IReadOnlyList<Rcds004LexicographicMismatch> LexicographicMismatches,
    IReadOnlyList<Rcds004PairRow> Pairs)
{
    /// <summary>Whether the induced relation is a partial order (E1–E3 on this instance).</summary>
    public bool IsPartialOrder => ReflexivityWitness is null && TransitivityWitness is null && NoncircularityWitness is null;

    /// <summary>Whether the coordinatewise relation of the images equals the induced relation (B-1 on this instance).</summary>
    public bool ImagesAgree => ImageRelation.Equals(Induced);
}

/// <summary>One event set of the isomorphism explorer with its induced relation and squared-interval multiset.</summary>
/// <param name="Events">The events, in index order.</param>
/// <param name="Induced">The induced relation.</param>
/// <param name="SquaredIntervals">The squared intervals of all unordered pairs, sorted ascending.</param>
public sealed record Rcds004EventSetSummary(IReadOnlyList<MinkowskiEvent> Events, FiniteRelation Induced, IReadOnlyList<ExactRational> SquaredIntervals);

/// <summary>The result of the order-isomorphism explorer (E5(iii)).</summary>
/// <param name="First">The first set <c>F</c>.</param>
/// <param name="Second">The second set <c>F′</c>.</param>
/// <param name="Isomorphism">An order isomorphism <c>F → F′</c> as an index map, or <see langword="null"/> when none exists or the sizes differ.</param>
public sealed record Rcds004IsomorphismResult(Rcds004EventSetSummary First, Rcds004EventSetSummary Second, int[]? Isomorphism)
{
    /// <summary>Whether the two sets have the same number of events.</summary>
    public bool SameSize => First.Events.Count == Second.Events.Count;

    /// <summary>Whether the sorted squared-interval multisets are equal.</summary>
    public bool SameSquaredIntervals => First.SquaredIntervals.SequenceEqual(Second.SquaredIntervals);
}
