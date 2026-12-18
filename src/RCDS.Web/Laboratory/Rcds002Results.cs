using RCDS.Core.Rcds002;

namespace RCDS.Web.Laboratory;

/// <summary>A diagram <c>X0 ⇉ X1</c> as entered, with its classification against the category <c>C</c> (p. 11).</summary>
/// <param name="Diagram">The well-formed diagram.</param>
/// <param name="Violations">Every violated condition of <c>C</c>, as computed by RCDS.Core; empty exactly when the diagram is in <c>C</c>.</param>
/// <param name="Nd1">Whether condition ND1 of Leinster §4 holds.</param>
/// <param name="Nd2">Whether condition ND2 of Leinster §4 holds.</param>
public sealed record Rcds002DiagramSummary(IntervalDiagram Diagram, IReadOnlyList<DiagramConstraintViolation> Violations, bool Nd1, bool Nd2)
{
    /// <summary>Whether the diagram is an object of <c>C</c>.</summary>
    public bool IsInC => Violations.Count == 0;

    /// <summary>Whether this is the collapsed object <c>T = ({⋆} ⇉ {⋆})</c> of G5(iii).</summary>
    public bool IsCollapse => Diagram.Size0 == 1 && Diagram.Size1 == 1;
}

/// <summary>One element of <c>G(X)1</c>: the elements of each copy of <c>X1</c> that the pushout sends to it.</summary>
/// <param name="Index">The class label used by RCDS.Core.</param>
/// <param name="FromLeft">The elements <c>y</c> with <c>i_L(y)</c> equal to this element.</param>
/// <param name="FromRight">The elements <c>z</c> with <c>i_R(z)</c> equal to this element.</param>
public sealed record Rcds002GluedElement(int Index, IReadOnlyList<int> FromLeft, IReadOnlyList<int> FromRight)
{
    /// <summary>The element written by its representatives, for example <c>1_L = 0_R</c>.</summary>
    public string Name => string.Join(" = ", FromLeft.Select(y => $"{y}_L").Concat(FromRight.Select(z => $"{z}_R")));

    /// <summary>Whether the element lies in both copies (the overlap).</summary>
    public bool IsInOverlap => FromLeft.Count > 0 && FromRight.Count > 0;
}

/// <summary>One generating identification <c>v(a)_L ≈ u(a)_R</c> of the pushout (Lemma P).</summary>
/// <param name="Endpoint">The element <c>a ∈ X0</c>.</param>
/// <param name="LeftElement">The element <c>v(a)</c> of the first copy.</param>
/// <param name="RightElement">The element <c>u(a)</c> of the second copy.</param>
/// <param name="Glued">The element of <c>G(X)1</c> both are sent to.</param>
public sealed record Rcds002Identification(int Endpoint, int LeftElement, int RightElement, string Glued);

/// <summary>The result of the interval gluing explorer (Lemma P, G2; issue #140 area A).</summary>
/// <param name="Input">The entered diagram and its classification.</param>
/// <param name="Glued">The glued object <c>G(X)</c> computed by RCDS.Core.</param>
/// <param name="Elements">The elements of <c>G(X)1</c> with their representatives.</param>
/// <param name="Identifications">The generating identifications, one per element of <c>X0</c>.</param>
/// <param name="GluedSummary">The classification of <c>G(X)</c> against <c>C</c>.</param>
/// <param name="Tensor">The coend <c>M ⊗ X</c>, computed independently of the pushout.</param>
/// <param name="Eta">The check of the explicit map <c>η_X : M ⊗ X → G(X)</c>.</param>
/// <param name="NaturalEndomaps">The number of natural maps <c>X → X</c>, when the naturality check ran.</param>
/// <param name="EtaNaturalOnAll">Whether η is natural at every such map, when the check ran.</param>
/// <param name="NaturalityCandidates">The number of candidate component pairs <c>|X0|^|X0| · |X1|^|X1|</c>.</param>
public sealed record Rcds002GluingResult(
    Rcds002DiagramSummary Input,
    GluedObject Glued,
    IReadOnlyList<Rcds002GluedElement> Elements,
    IReadOnlyList<Rcds002Identification> Identifications,
    Rcds002DiagramSummary GluedSummary,
    TensorObject Tensor,
    EtaCheck Eta,
    int? NaturalEndomaps,
    bool? EtaNaturalOnAll,
    long NaturalityCandidates)
{
    /// <summary>The value <c>2|X1| − |X0|</c> that Lemma P predicts for <c>|G(X)1|</c> when the diagram is in <c>C</c>.</summary>
    public int PredictedSize => (2 * Input.Diagram.Size1) - Input.Diagram.Size0;

    /// <summary>The computed size of <c>G(X)1</c>.</summary>
    public int GluedSize => Glued.Diagram.Size1;
}

/// <summary>One depth of a truncated complex with its exact enclosure.</summary>
/// <param name="Depth">The depth <c>n</c>.</param>
/// <param name="Sector">The sector <c>mₙ</c> added at this depth.</param>
/// <param name="Enclosure">The exact dyadic enclosure of <c>m₁ … mₙ</c>.</param>
public sealed record Rcds002EnclosureRow(int Depth, Sector Sector, DyadicEnclosure Enclosure);

/// <summary>A complex entered as an eventually periodic sector sequence, with its typing and truncations.</summary>
/// <param name="Sequence">The entered sequence.</param>
/// <param name="FirstIllTypedIndex">The first index <c>k</c> at which the sequence stops being typed, or <see langword="null"/> when every index is typed.</param>
/// <param name="Rows">The enclosures at depths 1 to the requested depth, when the sequence is typed.</param>
public sealed record Rcds002ComplexSummary(Rcds002Sequence<Sector> Sequence, int? FirstIllTypedIndex, IReadOnlyList<Rcds002EnclosureRow> Rows)
{
    /// <summary>Whether every index of the infinite sequence is typed.</summary>
    public bool IsTyped => FirstIllTypedIndex is null;
}

/// <summary>The result of the sector complex explorer (G6, Example 6.4; issue #140 area B).</summary>
/// <param name="Depth">The truncation depth.</param>
/// <param name="Source">The source complex.</param>
/// <param name="Target">The optional target complex of a candidate map.</param>
/// <param name="Arrows">The optional vertical arrows of a candidate map.</param>
/// <param name="Squares">The checked squares of the candidate map, when one was entered and both complexes are typed.</param>
public sealed record Rcds002SectorsResult(
    int Depth,
    Rcds002ComplexSummary Source,
    Rcds002ComplexSummary? Target,
    Rcds002Sequence<IntervalArrow>? Arrows,
    IReadOnlyList<ComplexSquare>? Squares)
{
    /// <summary>Whether every checked square is typed and commutes, through the requested depth.</summary>
    public bool AllSquaresCommute => Squares is { } squares && squares.Count == Depth && squares.All(square => square.Commutes);
}

/// <summary>The digits of a rational point of <c>(I, ι)</c> under one overlap choice.</summary>
/// <param name="Choice">The overlap choice.</param>
/// <param name="Digits">The eventually periodic digits computed by RCDS.Core.</param>
public sealed record Rcds002DigitRow(OverlapChoice Choice, EventuallyPeriodicDigits Digits);

/// <summary>The result of the rational digit explorer (G4, G5(ii); issue #140 area C).</summary>
/// <param name="Value">The rational point <c>t</c>.</param>
/// <param name="Left">The digits when every overlap is resolved to the first copy.</param>
/// <param name="Right">The digits when every overlap is resolved to the second copy.</param>
public sealed record Rcds002DigitsResult(Fraction Value, Rcds002DigitRow Left, Rcds002DigitRow Right)
{
    /// <summary>Whether the two choices give different digit sequences, so an overlap was met.</summary>
    public bool ChoicesDiffer =>
        !Left.Digits.Prefix.SequenceEqual(Right.Digits.Prefix) || !Left.Digits.Cycle.SequenceEqual(Right.Digits.Cycle);

    /// <summary>Whether both digit values equal <c>t</c>, as the identity map <c>(I, ι) → (I, ι)</c> requires.</summary>
    public bool BothValuesEqualInput => Left.Digits.Value == Value && Right.Digits.Value == Value;

    /// <summary>The value <c>2t</c>.</summary>
    public Fraction Doubled => Fraction.FromInteger(2) * Value;

    /// <summary>The value <c>t/2</c>.</summary>
    public Fraction Halved => Value / Fraction.FromInteger(2);
}

/// <summary>One element of <c>X1</c> of a finite coalgebra, with its structure value and digit sequences.</summary>
/// <param name="Element">The element <c>x</c>.</param>
/// <param name="Image">The element <c>ξ1(x)</c> of <c>G(X)1</c>, by its representatives.</param>
/// <param name="Representations">Every representation <c>ξ1(x) = i_d(y)</c> as text, for example <c>i_L(2) = i_R(0)</c>.</param>
/// <param name="Left">The digits under the first-copy choice.</param>
/// <param name="Right">The digits under the second-copy choice.</param>
/// <param name="Value">The digit value <c>f1(x)</c> (first-copy choice).</param>
public sealed record Rcds002CoalgebraRow(int Element, string Image, string Representations, EventuallyPeriodicDigits Left, EventuallyPeriodicDigits Right, Fraction Value);

/// <summary>One endpoint square of a candidate structure map, <c>ξ1(u a) = i_L(u(ξ0 a))</c> and <c>ξ1(v a) = i_R(v(ξ0 a))</c>.</summary>
/// <param name="Endpoint">The element <c>a ∈ X0</c>.</param>
/// <param name="UpperLeft">The element <c>ξ1(u a)</c>.</param>
/// <param name="UpperRight">The element <c>i_L(u(ξ0 a))</c>.</param>
/// <param name="LowerLeft">The element <c>ξ1(v a)</c>.</param>
/// <param name="LowerRight">The element <c>i_R(v(ξ0 a))</c>.</param>
public sealed record Rcds002EndpointSquare(int Endpoint, string UpperLeft, string UpperRight, string LowerLeft, string LowerRight)
{
    /// <summary>Whether both equations hold.</summary>
    public bool Holds => UpperLeft == UpperRight && LowerLeft == LowerRight;
}

/// <summary>The result of the finite coalgebra explorer (G4, G5; issue #140 area C).</summary>
/// <param name="Carrier">The entered carrier and its classification.</param>
/// <param name="GluedSize">The size of <c>G(X)1</c>.</param>
/// <param name="Elements">The elements of <c>G(X)1</c> with their representatives.</param>
/// <param name="Xi0">The component <c>ξ0</c>, when the carrier is in <c>C</c>.</param>
/// <param name="Xi1">The component <c>ξ1</c> as class labels, when the carrier is in <c>C</c>.</param>
/// <param name="EndpointSquares">The endpoint squares of <c>ξ</c>, when the carrier is in <c>C</c>.</param>
/// <param name="IsMapInC">Whether <c>ξ</c> is a map in <c>C</c>, as decided by RCDS.Core.</param>
/// <param name="IsInvertible">Whether <c>ξ</c> is invertible, when it is a map in <c>C</c>.</param>
/// <param name="ChoiceIndependent">Whether the digit values do not depend on the overlap choice, when <c>ξ</c> is a map in <c>C</c>.</param>
/// <param name="IsMorphism">Whether the digit map is a coalgebra morphism into <c>(I, ι)</c>, when <c>ξ</c> is a map in <c>C</c>.</param>
/// <param name="Rows">One row per element of <c>X1</c>, when <c>ξ</c> is a map in <c>C</c>.</param>
public sealed record Rcds002CoalgebraResult(
    Rcds002DiagramSummary Carrier,
    int GluedSize,
    IReadOnlyList<Rcds002GluedElement> Elements,
    IReadOnlyList<int>? Xi0,
    IReadOnlyList<int>? Xi1,
    IReadOnlyList<Rcds002EndpointSquare> EndpointSquares,
    bool IsMapInC,
    bool? IsInvertible,
    bool? ChoiceIndependent,
    bool? IsMorphism,
    IReadOnlyList<Rcds002CoalgebraRow> Rows);

/// <summary>The RCDS-005 joint-covering witness on a finite truncation (K5 of the RCDS-005 comparison; issue #140 area D).</summary>
/// <param name="Vector">The entered finite vector <c>x</c> (even length, RCDS-005 D8).</param>
/// <param name="Even">The even-place coordinates <c>E₅x</c>.</param>
/// <param name="Odd">The odd-place coordinates <c>O₅x</c>.</param>
/// <param name="EvenCopy">The vector <c>a(E₅x)</c>: <c>E₅x</c> on the even places, zero elsewhere.</param>
/// <param name="OddCopy">The vector <c>b(O₅x)</c>: <c>O₅x</c> on the odd places, zero elsewhere.</param>
/// <param name="Sum">The coordinatewise sum <c>a(E₅x) + b(O₅x)</c>.</param>
public sealed record Rcds002Rcds005Witness(long[] Vector, long[] Even, long[] Odd, long[] EvenCopy, long[] OddCopy, long[] Sum)
{
    /// <summary>Whether <c>x</c> lies in the image of the even copy map <c>a</c>, that is <c>O₅x = 0</c>.</summary>
    public bool InEvenImage => Odd.All(value => value == 0);

    /// <summary>Whether <c>x</c> lies in the image of the odd copy map <c>b</c>, that is <c>E₅x = 0</c>.</summary>
    public bool InOddImage => Even.All(value => value == 0);

    /// <summary>Whether the sum recomposes <c>x</c>.</summary>
    public bool SumRecomposes => Sum.SequenceEqual(Vector);
}

/// <summary>The RCDS-003 finite witness at <c>Y0</c> for V3 and V5 (issue #163), computed by RCDS.Core.</summary>
/// <param name="Glued">The glued object <c>G(Y0)</c>.</param>
/// <param name="Elements">The elements of <c>G(Y0)1</c>.</param>
/// <param name="SquareSize">The size of the Cartesian square <c>Y0,1 × Y0,1</c>.</param>
public sealed record Rcds002Rcds003Witness(GluedObject Glued, IReadOnlyList<Rcds002GluedElement> Elements, int SquareSize)
{
    /// <summary>Whether <c>i_L(1) = i_R(0)</c> in <c>G(Y0)1</c>.</summary>
    public bool OverlapPointShared => Glued.Left[1] == Glued.Right[0];
}

/// <summary>The bounded census of PR #164 (Lemmas F and Z), recomputed by the existing RCDS.Core enumerators.</summary>
/// <param name="Objects">The number of objects of <c>C</c> with <c>|X0| ≤ 2</c>, <c>|X1| ≤ 4</c>.</param>
/// <param name="Coalgebras">The number of finite <c>G</c>-coalgebras on those objects.</param>
/// <param name="InvertibleCarriers">The carriers <c>(|X0|, |X1|)</c> of the coalgebras with invertible structure maps.</param>
/// <param name="ObjectsWithUniqueMapsFromBoth">The number of objects <c>Z</c> receiving exactly one map from each of <c>Y0</c> and <c>Y1</c>.</param>
/// <param name="ProductFixedPointSizes">The sizes <c>|X| ≤ 3</c> at which <c>P(X) = X × X</c> has a bijection <c>X → P(X)</c> (RCDS-003 census).</param>
public sealed record Rcds002Census(
    int Objects,
    int Coalgebras,
    IReadOnlyList<(int Size0, int Size1)> InvertibleCarriers,
    int ObjectsWithUniqueMapsFromBoth,
    IReadOnlyList<int> ProductFixedPointSizes);

/// <summary>The result of the structural comparisons page (issue #140 area D).</summary>
/// <param name="Rcds005">The RCDS-005 witness for the entered vector.</param>
public sealed record Rcds002ComparisonResult(Rcds002Rcds005Witness Rcds005);
