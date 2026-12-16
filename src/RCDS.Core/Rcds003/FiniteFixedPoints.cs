using System.Numerics;

namespace RCDS.Core.Rcds003;

/// <summary>
/// The outcome of checking one candidate <c>δ : X → P(X)</c> on a finite set <c>X</c> for bijectivity (record P4).
/// </summary>
/// <param name="Candidate">The candidate <c>δ</c>.</param>
/// <param name="CollidingPairs">Elements of <c>P(X)</c> that are the value of more than one input, with those inputs.</param>
/// <param name="MissedPairs">Elements of <c>P(X)</c> that are not a value; <c>δ</c> is not surjective when there are any.</param>
public sealed record CandidateCheck(
    FiniteFunction Candidate,
    IReadOnlyList<KeyValuePair<OrderedPair, IReadOnlyList<int>>> CollidingPairs,
    IReadOnlyList<OrderedPair> MissedPairs)
{
    /// <summary>Whether <c>δ</c> is injective.</summary>
    public bool IsInjective => CollidingPairs.Count == 0;

    /// <summary>Whether <c>δ</c> is surjective.</summary>
    public bool IsSurjective => MissedPairs.Count == 0;

    /// <summary>Whether <c>δ</c> is a bijection, so that <c>(X, δ)</c> is a fixed point of <c>P</c>.</summary>
    public bool IsBijection => IsInjective && IsSurjective;
}

/// <summary>
/// An exhaustive enumeration of all functions <c>X → P(X)</c> for one finite size <c>|X|</c>, counting bijections.
/// </summary>
/// <param name="Size">The size <c>n</c> of <c>X</c>.</param>
/// <param name="FunctionCount">The number of functions enumerated, <c>(n²)^n</c>.</param>
/// <param name="BijectionCount">The number of those that are bijections.</param>
/// <param name="FirstBijection">The first bijection in lexicographic order, when there is one.</param>
public sealed record FixedPointCensus(int Size, BigInteger FunctionCount, BigInteger BijectionCount, FiniteFunction? FirstBijection)
{
    /// <summary>Whether some bijection <c>X → P(X)</c> exists.</summary>
    public bool HasFixedPoint => BijectionCount > 0;
}

/// <summary>
/// Finite fixed-point checks for <c>P</c> on finite sets (record P4 and validation case 1). The census enumerates
/// every function, so for the bounded sizes it is an exhaustive check that does not use the record's lemmas F1 and F2;
/// it does not prove P4 for sizes beyond <see cref="MaxCensusSize"/>.
/// </summary>
public static class FiniteFixedPoints
{
    /// <summary>The largest size enumerated by <see cref="Census"/>: <c>(4²)^4 = 65,536</c> functions.</summary>
    public const int MaxCensusSize = 4;

    /// <summary>Checks a candidate <c>δ : X → P(X)</c> for injectivity and surjectivity, listing every failure.</summary>
    /// <param name="candidate">A function from a set of size <c>n</c> to a set of size <c>n²</c>.</param>
    /// <returns>The check.</returns>
    /// <exception cref="ArgumentException">The candidate is not typed <c>X → P(X)</c>.</exception>
    public static CandidateCheck CheckCandidate(FiniteFunction candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        int size = candidate.SourceSize;
        if (candidate.TargetSize != ProductFunctor.ObjectSize(size))
        {
            throw new ArgumentException(
                $"The candidate must be typed X -> P(X), with target size {ProductFunctor.ObjectSize(size)}; "
                    + $"its target has size {candidate.TargetSize}.",
                nameof(candidate));
        }

        List<int>[] preimages = [.. Enumerable.Range(0, candidate.TargetSize).Select(_ => new List<int>())];
        for (int x = 0; x < size; x++)
        {
            preimages[candidate.Apply(x)].Add(x);
        }

        List<KeyValuePair<OrderedPair, IReadOnlyList<int>>> colliding = [];
        List<OrderedPair> missed = [];
        for (int index = 0; index < preimages.Length; index++)
        {
            OrderedPair pair = ProductFunctor.PairAt(size, index);
            if (preimages[index].Count == 0)
            {
                missed.Add(pair);
            }
            else if (preimages[index].Count > 1)
            {
                colliding.Add(KeyValuePair.Create(pair, (IReadOnlyList<int>)preimages[index].AsReadOnly()));
            }
        }

        return new CandidateCheck(candidate, colliding, missed);
    }

    /// <summary>Enumerates every function <c>X → P(X)</c> for <c>|X| = size</c> and counts the bijections.</summary>
    /// <param name="size">The size of <c>X</c>, from 0 to <see cref="MaxCensusSize"/>.</param>
    /// <returns>The census.</returns>
    public static FixedPointCensus Census(int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaxCensusSize);

        int target = ProductFunctor.ObjectSize(size);
        BigInteger functions = 0;
        BigInteger bijections = 0;
        FiniteFunction? first = null;
        foreach (FiniteFunction candidate in FiniteFunction.All(size, target))
        {
            functions++;
            if (candidate.IsBijective)
            {
                bijections++;
                first ??= candidate;
            }
        }

        return new FixedPointCensus(size, functions, bijections, first);
    }
}
