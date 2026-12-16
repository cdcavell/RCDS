using System.Numerics;
using RCDS.Core.Rcds003;

namespace RCDS.Web.Laboratory;

/// <summary>One input of a finite function shown with its value, both written as elements or ordered pairs.</summary>
/// <param name="Input">The input.</param>
/// <param name="Output">The value.</param>
public sealed record Rcds003TableRow(string Input, string Output);

/// <summary>One element of <c>P(X)</c> with its image under <c>P(f)</c> and both sides of the composition law.</summary>
/// <param name="Input">The pair <c>(x, y)</c> in <c>P(X)</c>.</param>
/// <param name="MapF">The pair <c>P(f)(x, y)</c> in <c>P(Y)</c>.</param>
/// <param name="MapOfComposite">The pair <c>P(g ∘ f)(x, y)</c> in <c>P(Z)</c>.</param>
/// <param name="CompositeOfMaps">The pair <c>P(g)(P(f)(x, y))</c> in <c>P(Z)</c>.</param>
public sealed record Rcds003FunctorRow(OrderedPair Input, OrderedPair MapF, OrderedPair MapOfComposite, OrderedPair CompositeOfMaps)
{
    /// <summary>Whether the two sides of the composition law agree at this pair.</summary>
    public bool Agrees => MapOfComposite == CompositeOfMaps;
}

/// <summary>The result of the functor explorer (record P1).</summary>
/// <param name="SizeX">The size of <c>X</c>.</param>
/// <param name="SizeY">The size of <c>Y</c>.</param>
/// <param name="SizeZ">The size of <c>Z</c>.</param>
/// <param name="Check">The functor-law check computed by RCDS.Core.</param>
/// <param name="Rows">One row per element of <c>P(X)</c>, in lexicographic order.</param>
public sealed record Rcds003FunctorResult(int SizeX, int SizeY, int SizeZ, FunctorLawCheck Check, IReadOnlyList<Rcds003FunctorRow> Rows);

/// <summary>One compatibility row of a morphism check, with input and both sides written as elements or pairs.</summary>
/// <param name="Input">The input.</param>
/// <param name="Left">The left side of the defining equation.</param>
/// <param name="Right">The right side of the defining equation.</param>
/// <param name="Holds">Whether the two sides agree.</param>
public sealed record Rcds003CompatibilityRow(string Input, string Left, string Right, bool Holds);

/// <summary>One function in a morphism census.</summary>
/// <param name="Values">The value table, written as <c>[h(0), h(1), ...]</c>.</param>
/// <param name="IsMorphism">Whether it is a morphism.</param>
/// <param name="FailingInputs">The number of inputs at which the defining equation fails.</param>
public sealed record Rcds003CensusRow(string Values, bool IsMorphism, int FailingInputs);

/// <summary>The result of the algebra and coalgebra morphism explorer (record P2, P3, P6; validation cases 3 and 4).</summary>
/// <param name="IsAlgebra">Whether the structures are algebras; otherwise they are coalgebras.</param>
/// <param name="SourceSize">The size of the source carrier.</param>
/// <param name="TargetSize">The size of the target carrier.</param>
/// <param name="SourceStructure">The source structure map as a table.</param>
/// <param name="TargetStructure">The target structure map as a table.</param>
/// <param name="SourceStructureIsInvertible">Whether the source structure map is a bijection.</param>
/// <param name="TargetStructureIsInvertible">Whether the target structure map is a bijection.</param>
/// <param name="Census">The census of every function between the carriers, as computed by RCDS.Core.</param>
/// <param name="CensusRows">The census, one row per function in lexicographic order.</param>
/// <param name="Candidate">The user's candidate function, when supplied.</param>
/// <param name="CandidateRows">The compatibility rows of the candidate, when supplied.</param>
public sealed record Rcds003MorphismResult(
    bool IsAlgebra,
    int SourceSize,
    int TargetSize,
    IReadOnlyList<Rcds003TableRow> SourceStructure,
    IReadOnlyList<Rcds003TableRow> TargetStructure,
    bool SourceStructureIsInvertible,
    bool TargetStructureIsInvertible,
    MorphismCensus Census,
    IReadOnlyList<Rcds003CensusRow> CensusRows,
    MorphismCheck? Candidate,
    IReadOnlyList<Rcds003CompatibilityRow> CandidateRows)
{
    /// <summary>The word for the structures: "algebra" or "coalgebra".</summary>
    public string Kind => IsAlgebra ? "algebra" : "coalgebra";

    /// <summary>The number of morphisms found.</summary>
    public int MorphismCount => Census.Morphisms.Count;
}

/// <summary>The result of the finite fixed-point explorer (record P4; validation case 1).</summary>
/// <param name="Size">The size <c>n</c> of <c>X</c>.</param>
/// <param name="Census">The exhaustive census computed by RCDS.Core.</param>
/// <param name="FirstBijection">The first bijection found, as a table, when there is one.</param>
/// <param name="Candidate">The check of the user's candidate, when supplied.</param>
/// <param name="CandidateTable">The user's candidate as a table, when supplied.</param>
public sealed record Rcds003FixedPointResult(
    int Size,
    FixedPointCensus Census,
    IReadOnlyList<Rcds003TableRow>? FirstBijection,
    CandidateCheck? Candidate,
    IReadOnlyList<Rcds003TableRow>? CandidateTable)
{
    /// <summary>The size of <c>P(X)</c>, <c>n²</c>.</summary>
    public int PairCount => ProductFunctor.ObjectSize(Size);
}

/// <summary>One row of the tabulated range of the inverse Cantor pairing.</summary>
/// <param name="Number">The natural number <c>N</c>.</param>
/// <param name="Decoding">The decoding <c>c(N)</c> with its diagonal and remainder.</param>
/// <param name="Reencoded">The value <c>q(c(N))</c>.</param>
public sealed record Rcds003PairingRow(BigInteger Number, CantorDecoding Decoding, BigInteger Reencoded)
{
    /// <summary>Whether <c>q(c(N)) = N</c>.</summary>
    public bool RoundTrips => Reencoded == Number;
}

/// <summary>The result of the Cantor pairing explorer (record P5 and the recorded failed approach).</summary>
/// <param name="Number">The decoded number <c>N</c>.</param>
/// <param name="Decoding">The decoding <c>c(N)</c>.</param>
/// <param name="Reencoded">The value <c>q(c(N))</c>.</param>
/// <param name="M">The first component of the encoded pair.</param>
/// <param name="N">The second component of the encoded pair.</param>
/// <param name="Encoded">The value <c>q(m, n)</c>.</param>
/// <param name="EncodedDecoding">The decoding <c>c(q(m, n))</c>.</param>
/// <param name="Bound">The bound <c>K</c> of the tabulated range.</param>
/// <param name="Table">The rows for <c>N = 0, ..., K</c>.</param>
/// <param name="IdentityRows">Both sides of <c>c ∘ id = P(id) ∘ c</c> for <c>N = 0, ..., K</c>.</param>
/// <param name="ZeroRows">Both sides of <c>c ∘ z = P(z) ∘ c</c> for the constant map <c>z = 0</c>, for <c>N = 0, ..., K</c>.</param>
/// <param name="DiagonalFixedPoints">The numbers <c>N ≤ K</c> with <c>q(N, N) = N</c>.</param>
public sealed record Rcds003PairingResult(
    BigInteger Number,
    CantorDecoding Decoding,
    BigInteger Reencoded,
    BigInteger M,
    BigInteger N,
    BigInteger Encoded,
    CantorDecoding EncodedDecoding,
    int Bound,
    IReadOnlyList<Rcds003PairingRow> Table,
    IReadOnlyList<CantorMorphismRow> IdentityRows,
    IReadOnlyList<CantorMorphismRow> ZeroRows,
    IReadOnlyList<BigInteger> DiagonalFixedPoints)
{
    /// <summary>Whether <c>q(c(N)) = N</c> for the entered <c>N</c>.</summary>
    public bool DecodingRoundTrips => Reencoded == Number;

    /// <summary>Whether <c>c(q(m, n)) = (m, n)</c> for the entered pair.</summary>
    public bool EncodingRoundTrips => EncodedDecoding.First == M && EncodedDecoding.Second == N;

    /// <summary>Whether every tabulated row, and both morphism checks, hold.</summary>
    public bool AllTabulatedChecksHold =>
        Table.All(row => row.RoundTrips) && IdentityRows.All(row => row.Holds) && ZeroRows.All(row => row.Holds);
}
