using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// A linear map <c>T : R^n -&gt; R^k</c> given by an integer matrix with <c>k</c> rows of length <c>n</c>
/// (RCDS-006 D2, restricted to finite-dimensional codomains and integer entries). <c>k = 0</c> is the map to the
/// zero space.
/// </summary>
public sealed class LinearObservation
{
    private readonly BigInteger[][] _rows;

    /// <summary>Creates the map whose matrix has the given rows, each of length <paramref name="domainDimension"/>.</summary>
    public LinearObservation(int domainDimension, IEnumerable<IReadOnlyList<int>> rows)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainDimension);
        ArgumentNullException.ThrowIfNull(rows);
        List<BigInteger[]> converted = [];
        foreach (IReadOnlyList<int> row in rows)
        {
            ArgumentNullException.ThrowIfNull(row, nameof(rows));
            if (row.Count != domainDimension)
            {
                throw new ArgumentException($"Every row must have {domainDimension} entries.", nameof(rows));
            }

            converted.Add([.. row.Select(value => (BigInteger)value)]);
        }

        DomainDimension = domainDimension;
        _rows = [.. converted];
        Rows = ReadOnlyView.Of(_rows);
    }

    /// <summary>The domain dimension <c>n</c>.</summary>
    public int DomainDimension { get; }

    /// <summary>The codomain dimension <c>k</c>.</summary>
    public int CodomainDimension => _rows.Length;

    /// <summary>The matrix rows, as read-only views.</summary>
    public IReadOnlyList<IReadOnlyList<BigInteger>> Rows { get; }

    /// <summary>The kernel of this map.</summary>
    public Subspace Kernel => Subspace.NullSpace(_rows, DomainDimension);

    /// <summary>Whether the map is injective, decided by comparing its rank with the domain dimension.</summary>
    /// <remarks>This is the rank-nullity form of the zero-kernel criterion and is not an independent oracle.</remarks>
    public bool IsInjective => Kernel.IsZero;

    /// <summary>A map <c>R^n -&gt; R</c> with the single given row.</summary>
    public static LinearObservation Row(params int[] row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new LinearObservation(row.Length, [row]);
    }

    /// <summary>The coordinate map <c>x -&gt; x_index</c> on <c>R^n</c>, with coordinates indexed from 0.</summary>
    public static LinearObservation Coordinate(int domainDimension, int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, domainDimension);
        int[] row = new int[domainDimension];
        row[index] = 1;
        return new LinearObservation(domainDimension, [row]);
    }

    /// <summary>The zero map <c>R^n -&gt; R^k</c>.</summary>
    public static LinearObservation Zero(int domainDimension, int codomainDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(codomainDimension);
        return new LinearObservation(
            domainDimension,
            Enumerable.Range(0, codomainDimension).Select(_ => (IReadOnlyList<int>)new int[domainDimension]));
    }

    /// <summary>The identity map on <c>R^n</c>.</summary>
    public static LinearObservation Identity(int domainDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainDimension);
        return new LinearObservation(
            domainDimension,
            Enumerable.Range(0, domainDimension).Select(row =>
            {
                int[] values = new int[domainDimension];
                values[row] = 1;
                return (IReadOnlyList<int>)values;
            }));
    }

    /// <summary>Applies the map to <paramref name="vector"/> by direct matrix-vector multiplication.</summary>
    public BigInteger[] Apply(IReadOnlyList<BigInteger> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        if (vector.Count != DomainDimension)
        {
            throw new ArgumentException($"The vector must have {DomainDimension} coordinates.", nameof(vector));
        }

        var output = new BigInteger[_rows.Length];
        for (int row = 0; row < _rows.Length; row++)
        {
            BigInteger sum = BigInteger.Zero;
            for (int column = 0; column < DomainDimension; column++)
            {
                sum += _rows[row][column] * vector[column];
            }

            output[row] = sum;
        }

        return output;
    }
}
