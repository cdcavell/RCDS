using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Web.Laboratory;

/// <summary>One step of the deterministic P2 construction as computed by RCDS.Core, with its exact certificate.</summary>
/// <param name="Step">The step number m, from 1.</param>
/// <param name="AddedIndex">The original index i added at this step.</param>
/// <param name="DimensionBefore">dim K_J before the step.</param>
/// <param name="DimensionAfter">dim K_J after the step.</param>
/// <param name="KernelBefore">The computed basis of K_J before the step.</param>
/// <param name="OutputsOnKernelBefore">T_i applied to each vector of <paramref name="KernelBefore"/>, in order.</param>
/// <param name="KernelAfter">The computed basis of K_J after the step.</param>
public sealed record Rcds006ReductionStep(
    int Step,
    int AddedIndex,
    int DimensionBefore,
    int DimensionAfter,
    IReadOnlyList<IReadOnlyList<BigInteger>> KernelBefore,
    IReadOnlyList<IReadOnlyList<BigInteger>> OutputsOnKernelBefore,
    IReadOnlyList<IReadOnlyList<BigInteger>> KernelAfter)
{
    /// <summary>Gets a value indicating whether the step lowered the common-kernel dimension strictly.</summary>
    public bool DimensionDropped => DimensionAfter < DimensionBefore;

    /// <summary>
    /// Gets the positions of the vectors of the previous kernel basis on which T_i is nonzero. A nonempty list is an
    /// exact certificate that the new common kernel is a proper subspace of the previous one.
    /// </summary>
    public IReadOnlyList<int> SeparatedBasisPositions =>
        [.. OutputsOnKernelBefore.Select((output, position) => (output, position))
            .Where(pair => !FiniteSpace.IsZero(pair.output))
            .Select(pair => pair.position)];
}

/// <summary>
/// The exact global non-injectivity certificate: a nonzero vector of the common kernel and the joint outputs of the
/// zero vector and of that vector, both computed by direct evaluation.
/// </summary>
/// <param name="Witness">The nonzero common-kernel vector supplied by RCDS.Core.</param>
/// <param name="JointOutputOfZero">T_I(0).</param>
/// <param name="JointOutputOfWitness">T_I(witness).</param>
public sealed record Rcds006CollisionCertificate(
    IReadOnlyList<BigInteger> Witness,
    IReadOnlyList<BigInteger> JointOutputOfZero,
    IReadOnlyList<BigInteger> JointOutputOfWitness)
{
    /// <summary>Gets a value indicating whether the two joint outputs are equal, as the certificate requires.</summary>
    public bool OutputsEqual => JointOutputOfZero.SequenceEqual(JointOutputOfWitness);
}

/// <summary>The comparison of the entered state v with an optional second state w.</summary>
/// <param name="W">The second state w.</param>
/// <param name="JointOutputOfW">T_I(w).</param>
/// <param name="Difference">v − w.</param>
/// <param name="InputsEqual">Whether v = w.</param>
/// <param name="JointOutputsEqual">Whether T_I(v) = T_I(w), by direct evaluation.</param>
/// <param name="DifferenceInCommonKernel">Whether v − w lies in K_I, decided by RCDS.Core.</param>
/// <param name="SelectedOutputOfV">T_J(v) for the selected subfamily J, in selection order.</param>
/// <param name="SelectedOutputOfW">T_J(w) for the selected subfamily J, in selection order.</param>
public sealed record Rcds006Comparison(
    IReadOnlyList<BigInteger> W,
    IReadOnlyList<BigInteger> JointOutputOfW,
    IReadOnlyList<BigInteger> Difference,
    bool InputsEqual,
    bool JointOutputsEqual,
    bool DifferenceInCommonKernel,
    IReadOnlyList<BigInteger> SelectedOutputOfV,
    IReadOnlyList<BigInteger> SelectedOutputOfW)
{
    /// <summary>Gets a value indicating whether T_J(v) = T_J(w) for the selected subfamily.</summary>
    public bool SelectedOutputsEqual => SelectedOutputOfV.SequenceEqual(SelectedOutputOfW);

    /// <summary>Gets a value indicating whether this pair is a collision: different states with equal joint outputs.</summary>
    public bool IsCollision => JointOutputsEqual && !InputsEqual;
}

/// <summary>Result of the RCDS-006 finite-family calculation, every value computed by RCDS.Core.</summary>
/// <param name="DomainDimension">The domain dimension n.</param>
/// <param name="Observations">The observations in original index order.</param>
/// <param name="Analysis">The RCDS.Core analysis of the entered state v.</param>
/// <param name="Steps">The P2 construction steps, in order.</param>
/// <param name="SelectedKernelEqualsCommonKernel">Whether K_J = K_I for the selected J, decided by RCDS.Core.</param>
/// <param name="Collision">The non-injectivity certificate, or <see langword="null"/> when K_I = {0}.</param>
/// <param name="Comparison">The comparison with a second state, or <see langword="null"/> when none was entered.</param>
public sealed record Rcds006FamilyResult(
    int DomainDimension,
    IReadOnlyList<LinearObservation> Observations,
    ObservationAnalysis Analysis,
    IReadOnlyList<Rcds006ReductionStep> Steps,
    bool SelectedKernelEqualsCommonKernel,
    Rcds006CollisionCertificate? Collision,
    Rcds006Comparison? Comparison)
{
    /// <summary>Gets the number of observations.</summary>
    public int Count => Observations.Count;

    /// <summary>Gets the original indices of the injective observations.</summary>
    public IReadOnlyList<int> InjectiveIndices =>
        [.. Analysis.Components.Where(component => component.IsInjective).Select(component => component.Index)];

    /// <summary>Gets the selected subfamily J, as original indices in selection order.</summary>
    public IReadOnlyList<int> SelectedIndices => Analysis.Reduction.SelectedIndices;

    /// <summary>Gets a value indicating whether |J| is within the P2 bound n − dim K_I.</summary>
    public bool WithinBound => SelectedIndices.Count <= Analysis.SubfamilyBound;

    /// <summary>
    /// Gets a value indicating whether every step lowered the dimension strictly, the selected indices are distinct
    /// and the construction ended at K_I within the bound.
    /// </summary>
    public bool ReductionConsistent =>
        SelectedKernelEqualsCommonKernel
        && WithinBound
        && Steps.All(step => step.DimensionDropped && step.SeparatedBasisPositions.Count > 0)
        && SelectedIndices.Distinct().Count() == SelectedIndices.Count;

    /// <summary>
    /// Gets a value indicating whether the family is nonempty, no member is injective and the family is jointly
    /// injective: the situation of RCDS-006 P3.
    /// </summary>
    public bool IsJointSeparationWithoutInjectiveMember =>
        Count > 0 && InjectiveIndices.Count == 0 && Analysis.IsJointlyInjective;
}

/// <summary>Result of the RCDS-006 two-dimensional pair explorer: T₁(x, y) = a x + b y and T₂(x, y) = c x + d y.</summary>
/// <param name="A">The coefficient a.</param>
/// <param name="B">The coefficient b.</param>
/// <param name="C">The coefficient c.</param>
/// <param name="D">The coefficient d.</param>
/// <param name="Family">The calculation for the two-map family on R², T₁ at original index 0 and T₂ at index 1.</param>
public sealed record Rcds006PairResult(long A, long B, long C, long D, Rcds006FamilyResult Family);
