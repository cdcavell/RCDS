using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>Exact evaluation and kernel information for one original observation in a finite family.</summary>
/// <param name="Index">The original zero-based observation index, including repeated maps.</param>
/// <param name="Output">The evaluated output in matrix row order; empty for a zero-dimensional codomain.</param>
/// <param name="Kernel">The exact kernel, represented by an integer basis spanning the real subspace.</param>
public sealed record ObservationEvaluation(int Index, IReadOnlyList<BigInteger> Output, Subspace Kernel)
{
    /// <summary>The rank of the observation.</summary>
    public int Rank => Kernel.AmbientDimension - Kernel.Dimension;

    /// <summary>Whether the observation is injective on its entire real finite-dimensional domain.</summary>
    public bool IsInjective => Kernel.IsZero;
}

/// <summary>
/// Exact results for one supplied input and the finite family containing its observations.
/// The evaluation of one input is distinct from the global kernel and injectivity calculations.
/// </summary>
/// <param name="Input">The evaluated input, in coordinate order.</param>
/// <param name="Components">Individual evaluations in original observation order.</param>
/// <param name="JointOutput">The concatenated component outputs in original observation and row order.</param>
/// <param name="CommonKernel">The exact full-family common kernel.</param>
/// <param name="Reduction">The deterministic P2 construction and its selected kernel.</param>
/// <remarks>
/// A computational illustration of the bounded RCDS-006 specimen, not a proof of the general result.
/// No minimum selection, recovery or physical observation claim is made.
/// </remarks>
public sealed record ObservationAnalysis(
    IReadOnlyList<BigInteger> Input,
    IReadOnlyList<ObservationEvaluation> Components,
    IReadOnlyList<BigInteger> JointOutput,
    Subspace CommonKernel,
    FiniteReduction Reduction)
{
    /// <summary>The exact rank of the stacked matrix, equal to the P2 upper bound.</summary>
    public int JointRank => CommonKernel.AmbientDimension - CommonKernel.Dimension;

    /// <summary>Whether the whole family distinguishes all distinct domain states.</summary>
    public bool IsJointlyInjective => CommonKernel.IsZero;

    /// <summary>The maximum number of original indices required by the P2 construction.</summary>
    public int SubfamilyBound => JointRank;

    /// <summary>
    /// A nonzero common-kernel vector, or null when injective. This vector and the zero vector have equal
    /// joint outputs; the witness is a global non-injectivity certificate, not a reconstructed state.
    /// </summary>
    public IReadOnlyList<BigInteger>? CollisionWitness =>
        CommonKernel.IsZero ? null : CommonKernel.Basis[0];

    /// <summary>The concatenated outputs for the selected subfamily in selection order.</summary>
    public IReadOnlyList<BigInteger> SelectedOutput =>
        Array.AsReadOnly([.. Reduction.SelectedIndices.SelectMany(index => Components[index].Output)]);
}
