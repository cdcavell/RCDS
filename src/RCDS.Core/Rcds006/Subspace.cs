using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// A linear subspace of <c>R^n</c> given by a basis of integer vectors. Membership, inclusion and equality are
/// decided exactly by rank comparisons over the rationals.
/// </summary>
/// <remarks>
/// Only subspaces spanned by integer (equivalently rational) vectors are represented. That covers every kernel of
/// an integer matrix, which is all that the RCDS-006 finite checks use.
/// </remarks>
public sealed class Subspace
{
    private readonly BigInteger[][] _basis;

    private Subspace(int ambientDimension, IEnumerable<BigInteger[]> basis)
    {
        AmbientDimension = ambientDimension;
        _basis = [.. basis];
        Basis = ReadOnlyView.Of(_basis);
    }

    /// <summary>The dimension <c>n</c> of the ambient space <c>R^n</c>.</summary>
    public int AmbientDimension { get; }

    /// <summary>A basis of the subspace; empty for the zero subspace.</summary>
    /// <remarks>The vectors are read-only views, so callers cannot change the subspace.</remarks>
    public IReadOnlyList<IReadOnlyList<BigInteger>> Basis { get; }

    /// <summary>The dimension of the subspace, which is the number of basis vectors.</summary>
    public int Dimension => _basis.Length;

    /// <summary>Whether this is the zero subspace <c>{0}</c>.</summary>
    public bool IsZero => _basis.Length == 0;

    /// <summary>The whole space <c>R^n</c>, with the standard basis.</summary>
    public static Subspace Whole(int ambientDimension)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ambientDimension);
        return new Subspace(
            ambientDimension,
            Enumerable.Range(0, ambientDimension).Select(index => FiniteSpace.UnitVector(ambientDimension, index)));
    }

    /// <summary>The null space of the integer matrix whose rows are <paramref name="rows"/>.</summary>
    internal static Subspace NullSpace(IEnumerable<IReadOnlyList<BigInteger>> rows, int ambientDimension)
    {
        return new Subspace(ambientDimension, ExactLinearAlgebra.NullSpaceBasis(rows, ambientDimension));
    }

    /// <summary>Whether <paramref name="vector"/> lies in the subspace.</summary>
    public bool Contains(IReadOnlyList<BigInteger> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        return vector.Count != AmbientDimension
            ? throw new ArgumentException($"The vector must have {AmbientDimension} coordinates.", nameof(vector))
            : ExactLinearAlgebra.Rank([.. _basis, vector], AmbientDimension) == Dimension;
    }

    /// <summary>Whether every vector of this subspace lies in <paramref name="other"/>.</summary>
    public bool IsContainedIn(Subspace other)
    {
        ArgumentNullException.ThrowIfNull(other);
        RequireSameAmbient(other);
        return _basis.All(other.Contains);
    }

    /// <summary>Whether this subspace and <paramref name="other"/> are the same set of vectors.</summary>
    public bool IsSameSubspaceAs(Subspace other)
    {
        ArgumentNullException.ThrowIfNull(other);
        RequireSameAmbient(other);
        return Dimension == other.Dimension && IsContainedIn(other);
    }

    private void RequireSameAmbient(Subspace other)
    {
        if (other.AmbientDimension != AmbientDimension)
        {
            throw new ArgumentException("Both subspaces must lie in the same ambient space.", nameof(other));
        }
    }
}
