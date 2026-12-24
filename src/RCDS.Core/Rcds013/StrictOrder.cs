using System.Numerics;

namespace RCDS.Core.Rcds013;

/// <summary>
/// A strict partial order on the finite nonempty carrier <c>{0, …, n−1}</c> (D1 of the RCDS-013 planning packet), stored
/// exactly as a set of ordered pairs. Every instance is irreflexive and transitive. Equality is the named comparison of
/// D5; <see cref="CanonicalCode()"/> gives the unnamed one.
/// </summary>
public sealed class StrictOrder : IEquatable<StrictOrder>
{
    /// <summary>The largest carrier that the 64-bit representation supports.</summary>
    public const int MaxSize = 8;

    private readonly int[] _past;
    private readonly int[] _future;

    private StrictOrder(int size, ulong code)
    {
        Size = size;
        Code = code;
        _past = new int[size];
        _future = new int[size];
        for (int u = 0; u < size; u++)
        {
            for (int v = 0; v < size; v++)
            {
                if ((code & Bit(size, u, v)) != 0)
                {
                    _future[u] |= 1 << v;
                    _past[v] |= 1 << u;
                }
            }
        }
    }

    /// <summary>The number of elements <c>n</c>.</summary>
    public int Size { get; }

    /// <summary>The related pairs as a bit set: bit <c>u·n + v</c> is set exactly when <c>u</c> precedes <c>v</c>.</summary>
    public ulong Code { get; }

    /// <summary>The number of related pairs, written <c>m</c> in the packet.</summary>
    public int RelatedPairCount => BitOperations.PopCount(Code);

    /// <summary>The bit that stands for the pair <c>(first, second)</c> on a carrier of <paramref name="size"/> elements.</summary>
    public static ulong Bit(int size, int first, int second)
    {
        CheckSize(size);
        CheckElement(size, first, nameof(first));
        CheckElement(size, second, nameof(second));
        return 1UL << ((first * size) + second);
    }

    /// <summary>The order in which nothing is related.</summary>
    public static StrictOrder WithoutRelations(int size)
    {
        CheckSize(size);
        return new StrictOrder(size, 0);
    }

    /// <summary>Builds the order with exactly the given related pairs, without adding forced pairs.</summary>
    /// <exception cref="ArgumentException">The pairs are not irreflexive and transitive.</exception>
    public static StrictOrder FromRelatedPairs(int size, params ElementPair[] pairs)
    {
        return FromCode(size, CodeOf(size, pairs))
            ?? throw new ArgumentException("The pairs do not form an irreflexive and transitive relation.", nameof(pairs));
    }

    /// <summary>Returns the order with the given bit set, or <c>null</c> if that relation is not a strict partial order.</summary>
    public static StrictOrder? FromCode(int size, ulong code)
    {
        CheckSize(size);
        return IsStrictOrder(size, code) ? new StrictOrder(size, code) : null;
    }

    /// <summary>
    /// Returns the smallest strict order that contains the given pairs, or <c>null</c> if they contain a directed cycle.
    /// The closure is computed by Warshall's algorithm and does not use the insertion formula of D4.
    /// </summary>
    public static StrictOrder? Generate(int size, params ElementPair[] pairs)
    {
        return GenerateFromCode(size, CodeOf(size, pairs));
    }

    /// <summary>As <see cref="Generate"/>, for a relation given as a bit set.</summary>
    public static StrictOrder? GenerateFromCode(int size, ulong code)
    {
        CheckSize(size);
        for (int middle = 0; middle < size; middle++)
        {
            for (int u = 0; u < size; u++)
            {
                if ((code & Bit(size, u, middle)) == 0)
                {
                    continue;
                }

                for (int v = 0; v < size; v++)
                {
                    if ((code & Bit(size, middle, v)) != 0)
                    {
                        code |= Bit(size, u, v);
                    }
                }
            }
        }

        return FromCode(size, code);
    }

    /// <summary>Whether the relation with the given bit set is irreflexive and transitive, checked on every triple.</summary>
    public static bool IsStrictOrder(int size, ulong code)
    {
        CheckSize(size);
        if (size * size < 64 && code >> (size * size) != 0)
        {
            return false;
        }

        for (int u = 0; u < size; u++)
        {
            if ((code & Bit(size, u, u)) != 0)
            {
                return false;
            }

            for (int v = 0; v < size; v++)
            {
                if ((code & Bit(size, u, v)) == 0)
                {
                    continue;
                }

                for (int w = 0; w < size; w++)
                {
                    if ((code & Bit(size, v, w)) != 0 && (code & Bit(size, u, w)) == 0)
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    /// <summary>The bit set of the given pairs.</summary>
    public static ulong CodeOf(int size, IEnumerable<ElementPair> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        CheckSize(size);
        ulong code = 0;
        foreach (ElementPair pair in pairs)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(pair.First, nameof(pairs));
            ArgumentOutOfRangeException.ThrowIfNegative(pair.Second, nameof(pairs));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(pair.First, size, nameof(pairs));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(pair.Second, size, nameof(pairs));
            code |= Bit(size, pair.First, pair.Second);
        }

        return code;
    }

    /// <summary>The pairs of a bit set, in increasing order of the first and then the second entry.</summary>
    public static IReadOnlyList<ElementPair> PairsOf(int size, ulong code)
    {
        CheckSize(size);
        if (size * size < 64 && code >> (size * size) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(code), "The relation contains bits outside the carrier.");
        }

        List<ElementPair> pairs = [];
        for (int u = 0; u < size; u++)
        {
            for (int v = 0; v < size; v++)
            {
                if ((code & Bit(size, u, v)) != 0)
                {
                    pairs.Add(new ElementPair(u, v));
                }
            }
        }

        return pairs;
    }

    /// <summary>Whether <paramref name="u"/> strictly precedes <paramref name="v"/>.</summary>
    public bool Precedes(int u, int v)
    {
        CheckElement(Size, u, nameof(u));
        CheckElement(Size, v, nameof(v));
        return (_future[u] & (1 << v)) != 0;
    }

    /// <summary>Whether <paramref name="u"/> precedes or equals <paramref name="v"/>.</summary>
    public bool PrecedesOrEquals(int u, int v)
    {
        return Precedes(u, v) || u == v;
    }

    /// <summary>Whether the pair is related.</summary>
    public bool Contains(ElementPair pair)
    {
        return Precedes(pair.First, pair.Second);
    }

    /// <summary>Whether every pair related here is related in <paramref name="other"/>, on the same carrier.</summary>
    public bool IsContainedIn(StrictOrder other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Size == other.Size && (Code & ~other.Code) == 0;
    }

    /// <summary>The set of elements that precede or equal <paramref name="x"/>, as a bit set of elements.</summary>
    public int DownSet(int x)
    {
        CheckElement(Size, x, nameof(x));
        return _past[x] | (1 << x);
    }

    /// <summary>The set of elements that <paramref name="y"/> precedes or equals, as a bit set of elements.</summary>
    public int UpSet(int y)
    {
        CheckElement(Size, y, nameof(y));
        return _future[y] | (1 << y);
    }

    /// <summary>The related pairs.</summary>
    public IReadOnlyList<ElementPair> RelatedPairs()
    {
        return PairsOf(Size, Code);
    }

    /// <summary>The bit set of covering pairs: related pairs with no element strictly between their entries.</summary>
    public ulong CoveringCode()
    {
        ulong covering = 0;
        for (int u = 0; u < Size; u++)
        {
            for (int v = 0; v < Size; v++)
            {
                if (Precedes(u, v) && (_future[u] & _past[v]) == 0)
                {
                    covering |= Bit(Size, u, v);
                }
            }
        }

        return covering;
    }

    /// <summary>The covering pairs, written <c>K(R)</c> in the packet.</summary>
    public IReadOnlyList<ElementPair> CoveringPairs()
    {
        return PairsOf(Size, CoveringCode());
    }

    /// <summary>The number of elements in a longest chain.</summary>
    public int Height()
    {
        return LargestSet(related: true);
    }

    /// <summary>The largest number of pairwise incomparable elements.</summary>
    public int Width()
    {
        return LargestSet(related: false);
    }

    /// <summary>The number of connected components of the comparability graph.</summary>
    public int ComponentCount()
    {
        int remaining = (1 << Size) - 1;
        int count = 0;
        while (remaining != 0)
        {
            int component = remaining & -remaining;
            int before;
            do
            {
                before = component;
                for (int u = 0; u < Size; u++)
                {
                    if ((component & (1 << u)) != 0)
                    {
                        component |= _past[u] | _future[u];
                    }
                }
            }
            while (component != before);

            remaining &= ~component;
            count++;
        }

        return count;
    }

    /// <summary>The elements that nothing precedes, as a bit set of elements.</summary>
    public int MinimalElements()
    {
        return ElementsWhere(u => _past[u] == 0);
    }

    /// <summary>The elements that precede nothing, as a bit set of elements.</summary>
    public int MaximalElements()
    {
        return ElementsWhere(u => _future[u] == 0);
    }

    /// <summary>The order carried along a renaming: <c>image[u]</c> precedes <c>image[v]</c> exactly when <c>u</c> precedes <c>v</c>.</summary>
    /// <param name="image">A bijection of the carrier, as an index map.</param>
    public StrictOrder Rename(IReadOnlyList<int> image)
    {
        ArgumentNullException.ThrowIfNull(image);
        bool isBijection = image.Count == Size && image.Distinct().Count() == Size && image.All(value => value >= 0 && value < Size);
        return isBijection
            ? new StrictOrder(Size, RenameCode(image))
            : throw new ArgumentException("The renaming must be a bijection of the carrier.", nameof(image));
    }

    /// <summary>
    /// The smallest bit set among all renamings. Two orders on carriers of the same size are isomorphic exactly when their
    /// canonical codes are equal. All <c>n!</c> bijections are tried.
    /// </summary>
    public ulong CanonicalCode()
    {
        ulong smallest = ulong.MaxValue;
        foreach (int[] image in Permutations.All(Size))
        {
            smallest = Math.Min(smallest, RenameCode(image));
        }

        return smallest;
    }

    /// <summary>
    /// The canonical form of the order together with a pair of distinct elements. Two such structures are isomorphic, by
    /// one renaming that carries both the order and the pair (D5), exactly when the forms are equal on carriers of the
    /// same size.
    /// </summary>
    public (ulong Code, ulong Pair) CanonicalCode(ElementPair pair)
    {
        CheckElement(Size, pair.First, nameof(pair));
        CheckElement(Size, pair.Second, nameof(pair));
        if (pair.First == pair.Second)
        {
            throw new ArgumentException("The entries must be distinct.", nameof(pair));
        }

        (ulong Code, ulong Pair) smallest = (ulong.MaxValue, ulong.MaxValue);
        foreach (int[] image in Permutations.All(Size))
        {
            (ulong Code, ulong Pair) candidate = (RenameCode(image), Bit(Size, image[pair.First], image[pair.Second]));
            if (candidate.CompareTo(smallest) < 0)
            {
                smallest = candidate;
            }
        }

        return smallest;
    }

    /// <summary>The renamings that leave the order unchanged.</summary>
    public IReadOnlyList<int[]> Symmetries()
    {
        return [.. Permutations.All(Size).Where(image => RenameCode(image) == Code).Select(image => (int[])image.Clone())];
    }

    /// <inheritdoc />
    public bool Equals(StrictOrder? other)
    {
        return other is not null && other.Size == Size && other.Code == Code;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as StrictOrder);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Size, Code);
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return $"{Size}:{{{string.Join(' ', RelatedPairs())}}}";
    }

    private static void CheckSize(int size)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(size, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(size, MaxSize);
    }

    private static void CheckElement(int size, int index, string parameterName)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index, parameterName);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, size, parameterName);
    }

    private ulong RenameCode(IReadOnlyList<int> image)
    {
        ulong renamed = 0;
        for (ulong rest = Code; rest != 0; rest &= rest - 1)
        {
            int index = BitOperations.TrailingZeroCount(rest);
            renamed |= Bit(Size, image[index / Size], image[index % Size]);
        }

        return renamed;
    }

    private int ElementsWhere(Func<int, bool> predicate)
    {
        int elements = 0;
        for (int u = 0; u < Size; u++)
        {
            if (predicate(u))
            {
                elements |= 1 << u;
            }
        }

        return elements;
    }

    private int LargestSet(bool related)
    {
        int largest = 0;
        for (int candidate = 1; candidate < 1 << Size; candidate++)
        {
            int count = BitOperations.PopCount((uint)candidate);
            if (count > largest && IsUniform(candidate, related))
            {
                largest = count;
            }
        }

        return largest;
    }

    private bool IsUniform(int elements, bool related)
    {
        for (int u = 0; u < Size; u++)
        {
            if ((elements & (1 << u)) == 0)
            {
                continue;
            }

            int others = elements & ~(1 << u);
            int comparable = others & (_past[u] | _future[u]);
            if (comparable != (related ? others : 0))
            {
                return false;
            }
        }

        return true;
    }
}
