namespace RCDS.Core.Rcds004;

/// <summary>
/// A binary relation on the finite carrier <c>{0, …, n−1}</c>, stored as a Boolean matrix: <c>Holds(i, j)</c> reads
/// "<c>i</c> precedes <c>j</c>". The checks follow the order vocabulary of Bombelli et al. (1987, p. 522) as transcribed in
/// the RCDS-004 record: a reflexive, transitive and noncircular relation is a (reflexive) partial order, and the
/// Alexandroff set <c>A(x, y)</c> is <c>{z : x ≤ z ≤ y}</c>. Every check enumerates the whole carrier; none uses a
/// derivation from the record.
/// </summary>
public sealed class FiniteRelation : IEquatable<FiniteRelation>
{
    /// <summary>The largest carrier for which an order isomorphism is searched by enumerating permutations.</summary>
    public const int MaxIsomorphismSize = 8;

    private readonly bool[,] _holds;

    private FiniteRelation(bool[,] holds)
    {
        _holds = holds;
    }

    /// <summary>The number of elements of the carrier.</summary>
    public int Size => _holds.GetLength(0);

    /// <summary>Builds the relation from a predicate evaluated on every ordered pair.</summary>
    /// <param name="size">The carrier size <c>n</c> (0 allowed).</param>
    /// <param name="predicate">Whether the first index precedes the second.</param>
    /// <returns>The relation.</returns>
    public static FiniteRelation FromPredicate(int size, Func<int, int, bool> predicate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        ArgumentNullException.ThrowIfNull(predicate);
        bool[,] matrix = new bool[size, size];
        for (int i = 0; i < size; i++)
        {
            for (int j = 0; j < size; j++)
            {
                matrix[i, j] = predicate(i, j);
            }
        }

        return new FiniteRelation(matrix);
    }

    /// <summary>
    /// Builds the relation from rows of <c>'1'</c> (related) and <c>'0'</c> (unrelated) characters, row <c>i</c> column
    /// <c>j</c> meaning "<c>i</c> precedes <c>j</c>". Used to write expected matrices independently of any implementation.
    /// </summary>
    /// <param name="rows">One string per element, each of length <c>rows.Length</c>.</param>
    /// <returns>The relation.</returns>
    public static FiniteRelation FromRows(params string[] rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        int size = rows.Length;
        foreach (string row in rows)
        {
            if (row is null || row.Length != size || row.Any(c => c is not ('0' or '1')))
            {
                throw new ArgumentException("Each row must have one '0' or '1' character per element.", nameof(rows));
            }
        }

        return FromPredicate(size, (i, j) => rows[i][j] == '1');
    }

    /// <summary>Whether <paramref name="first"/> precedes <paramref name="second"/>.</summary>
    public bool Holds(int first, int second)
    {
        return _holds[first, second];
    }

    /// <summary>The first element <c>x</c> with <c>x ≤ x</c> false, or <c>null</c> if the relation is reflexive.</summary>
    public int? ReflexivityWitness()
    {
        for (int i = 0; i < Size; i++)
        {
            if (!_holds[i, i])
            {
                return i;
            }
        }

        return null;
    }

    /// <summary>The first triple with <c>x ≤ y ≤ z</c> but not <c>x ≤ z</c>, or <c>null</c> if the relation is transitive.</summary>
    public (int X, int Y, int Z)? TransitivityWitness()
    {
        for (int x = 0; x < Size; x++)
        {
            for (int y = 0; y < Size; y++)
            {
                if (!_holds[x, y])
                {
                    continue;
                }

                for (int z = 0; z < Size; z++)
                {
                    if (_holds[y, z] && !_holds[x, z])
                    {
                        return (x, y, z);
                    }
                }
            }
        }

        return null;
    }

    /// <summary>
    /// The first pair <c>x ≠ y</c> with <c>x ≤ y ≤ x</c> (a failure of the letter's noncircularity), or <c>null</c> if the
    /// relation is noncircular.
    /// </summary>
    public (int X, int Y)? NoncircularityWitness()
    {
        for (int x = 0; x < Size; x++)
        {
            for (int y = x + 1; y < Size; y++)
            {
                if (_holds[x, y] && _holds[y, x])
                {
                    return (x, y);
                }
            }
        }

        return null;
    }

    /// <summary>Whether the relation is reflexive, transitive and noncircular, that is, a reflexive partial order.</summary>
    public bool IsPartialOrder => ReflexivityWitness() is null && TransitivityWitness() is null && NoncircularityWitness() is null;

    /// <summary>The Alexandroff set <c>A(x, y) = {z : x ≤ z ≤ y}</c>, in increasing index order.</summary>
    public IReadOnlyList<int> AlexandroffSet(int x, int y)
    {
        List<int> members = [];
        for (int z = 0; z < Size; z++)
        {
            if (_holds[x, z] && _holds[z, y])
            {
                members.Add(z);
            }
        }

        return members;
    }

    /// <summary>The number of ordered pairs <c>(x, y)</c> with <c>x ≤ y</c>.</summary>
    public int RelatedPairCount()
    {
        int count = 0;
        foreach (bool value in _holds)
        {
            if (value)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Searches every bijection <c>φ</c> of the carriers for one with <c>x ≤ y ⇔ φ(x) ≤' φ(y)</c>.
    /// </summary>
    /// <param name="other">The second relation.</param>
    /// <returns>An order isomorphism as an index map, or <c>null</c> if none exists.</returns>
    public int[]? FindIsomorphism(FiniteRelation other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (other.Size != Size || RelatedPairCount() != other.RelatedPairCount())
        {
            return null;
        }

        if (Size > MaxIsomorphismSize)
        {
            throw new ArgumentOutOfRangeException(nameof(other), $"Isomorphism search is limited to {MaxIsomorphismSize} elements.");
        }

        int[] image = new int[Size];
        bool[] used = new bool[Size];
        return Extend(0) ? image : null;

        bool Extend(int next)
        {
            if (next == Size)
            {
                return true;
            }

            for (int candidate = 0; candidate < Size; candidate++)
            {
                if (used[candidate])
                {
                    continue;
                }

                image[next] = candidate;
                bool consistent = true;
                for (int earlier = 0; earlier <= next && consistent; earlier++)
                {
                    consistent = _holds[earlier, next] == other._holds[image[earlier], candidate]
                        && _holds[next, earlier] == other._holds[candidate, image[earlier]];
                }

                if (consistent)
                {
                    used[candidate] = true;
                    if (Extend(next + 1))
                    {
                        return true;
                    }

                    used[candidate] = false;
                }
            }

            return false;
        }
    }

    /// <inheritdoc />
    public bool Equals(FiniteRelation? other)
    {
        if (other is null || other.Size != Size)
        {
            return false;
        }

        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                if (_holds[i, j] != other._holds[i, j])
                {
                    return false;
                }
            }
        }

        return true;
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return Equals(obj as FiniteRelation);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Size, RelatedPairCount());
    }

    /// <summary>The relation as rows of <c>'1'</c> and <c>'0'</c>, separated by spaces.</summary>
    public override string ToString()
    {
        return string.Join(' ', Enumerable.Range(0, Size).Select(i =>
            new string([.. Enumerable.Range(0, Size).Select(j => _holds[i, j] ? '1' : '0')])));
    }
}
