using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// A finite indexed family of linear observations <c>T_i : R^n -&gt; R^(k_i)</c> on one domain (RCDS-006 D1 to D4,
/// restricted to finite index sets, finite-dimensional codomains and integer matrices). Indices are 0 to
/// <c>Count - 1</c>; repeated maps are allowed.
/// </summary>
/// <remarks>
/// Computation over a finite family of integer matrices illustrates RCDS-006; it does not discharge P1 to P3, which
/// also cover infinite index sets and arbitrary codomains.
/// </remarks>
public sealed class ObservationFamily
{
    private readonly LinearObservation[] _observations;

    /// <summary>Creates the family on <c>R^n</c>; every observation must have domain dimension <c>n</c>.</summary>
    public ObservationFamily(int domainDimension, IEnumerable<LinearObservation> observations)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(domainDimension);
        ArgumentNullException.ThrowIfNull(observations);
        _observations = [.. observations];
        foreach (LinearObservation observation in _observations)
        {
            ArgumentNullException.ThrowIfNull(observation, nameof(observations));
            if (observation.DomainDimension != domainDimension)
            {
                throw new ArgumentException(
                    $"Every observation must have domain dimension {domainDimension}.",
                    nameof(observations));
            }
        }

        DomainDimension = domainDimension;
        Observations = Array.AsReadOnly(_observations);
    }

    /// <summary>The domain dimension <c>n</c>.</summary>
    public int DomainDimension { get; }

    /// <summary>The number of observations, the size of the index set <c>I</c>.</summary>
    public int Count => _observations.Length;

    /// <summary>The observations in index order, as a read-only view.</summary>
    public IReadOnlyList<LinearObservation> Observations { get; }

    /// <summary>All indices <c>0 .. Count - 1</c>, the full index set <c>I</c>.</summary>
    public IReadOnlyList<int> AllIndices => [.. Enumerable.Range(0, Count)];

    /// <summary>
    /// The common kernel <c>K_J</c>: the null space of the stacked matrices of the observations in
    /// <paramref name="indices"/>. The empty subfamily gives <c>R^n</c> (D4).
    /// </summary>
    public Subspace CommonKernel(IEnumerable<int> indices)
    {
        int[] selected = ValidateIndices(indices);
        return Subspace.NullSpace(selected.SelectMany(index => _observations[index].Rows), DomainDimension);
    }

    /// <summary>The common kernel <c>K_I</c> of the whole family.</summary>
    public Subspace CommonKernel()
    {
        return CommonKernel(AllIndices);
    }

    /// <summary>The P2 bound <c>n - dim K_I</c>.</summary>
    public int SubfamilyBound => DomainDimension - CommonKernel().Dimension;

    /// <summary>
    /// The joint map <c>T_J(v) = (T_i(v))_(i in J)</c> of D3, computed by direct evaluation of each component and
    /// concatenation in the order of <paramref name="indices"/>. The empty subfamily gives the empty tuple.
    /// </summary>
    public BigInteger[] JointApply(IEnumerable<int> indices, IReadOnlyList<BigInteger> vector)
    {
        int[] selected = ValidateIndices(indices);
        ArgumentNullException.ThrowIfNull(vector);
        return vector.Count != DomainDimension
            ? throw new ArgumentException($"The vector must have {DomainDimension} coordinates.", nameof(vector))
            : [.. selected.SelectMany(index => _observations[index].Apply(vector))];
    }

    /// <summary>
    /// Evaluates a single input and returns the exact component and joint results, common kernel and P2
    /// reduction for a finite family. Intended for interactive and other callers, without running the fixture suite.
    /// </summary>
    /// <remarks>
    /// The caller must bound untrusted input sizes and coefficient magnitudes before constructing a family.
    /// This operation does not perform exhaustive subfamily enumeration, reconstruction or approximate recovery.
    /// </remarks>
    public ObservationAnalysis Analyze(IReadOnlyList<BigInteger> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        if (vector.Count != DomainDimension)
        {
            throw new ArgumentException($"The vector must have {DomainDimension} coordinates.", nameof(vector));
        }

        BigInteger[] input = [.. vector];
        ObservationEvaluation[] components = [.. _observations.Select((observation, index) =>
            new ObservationEvaluation(index, Array.AsReadOnly(observation.Apply(input)), observation.Kernel))];
        Subspace fullKernel = CommonKernel();
        FiniteReduction reduction = ReduceWithCommonKernel(fullKernel);
        BigInteger[] jointOutput = [.. components.SelectMany(component => component.Output)];
        return new ObservationAnalysis(
            Array.AsReadOnly(input),
            Array.AsReadOnly(components),
            Array.AsReadOnly(jointOutput),
            fullKernel,
            reduction);
    }

    /// <summary>
    /// Runs the P2 construction: start with <c>J = {}</c>; while <c>K_J != K_I</c>, take the first basis vector
    /// <c>v</c> of <c>K_J</c> not in <c>K_I</c> and add the smallest index <c>i</c> with <c>T_i(v) != 0</c>.
    /// </summary>
    /// <remarks>
    /// The returned steps let a caller check each claim of the argument (an index exists, it is new, the dimension
    /// drops strictly, termination within <c>n - dim K_I</c> steps). The selection rule is one deterministic choice;
    /// the construction does not claim a minimal or unique subfamily.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// No index separates the chosen vector, or <c>K_J != K_I</c> after <c>n - dim K_I</c> steps. Either would
    /// contradict the P2 argument for this finite family.
    /// </exception>
    public FiniteReduction ReduceToFiniteSubfamily()
    {
        return ReduceWithCommonKernel(CommonKernel());
    }

    private FiniteReduction ReduceWithCommonKernel(Subspace fullKernel)
    {
        int bound = DomainDimension - fullKernel.Dimension;
        List<int> selected = [];
        List<int> kernelDimensions = [DomainDimension];
        var current = Subspace.Whole(DomainDimension);
        while (!current.IsSameSubspaceAs(fullKernel))
        {
            if (selected.Count >= bound)
            {
                throw new InvalidOperationException("The P2 construction did not reach K_I within n - dim K_I steps.");
            }

            IReadOnlyList<BigInteger> vector = current.Basis.First(candidate => !fullKernel.Contains(candidate));
            int index = Enumerable.Range(0, Count)
                .FirstOrDefault(candidate => !FiniteSpace.IsZero(_observations[candidate].Apply(vector)), -1);
            if (index < 0)
            {
                throw new InvalidOperationException(
                    "No observation separates a vector outside the full common kernel.");
            }

            selected.Add(index);
            current = CommonKernel(selected);
            kernelDimensions.Add(current.Dimension);
        }

        return new FiniteReduction(selected.AsReadOnly(), kernelDimensions.AsReadOnly(), current);
    }

    private int[] ValidateIndices(IEnumerable<int> indices)
    {
        ArgumentNullException.ThrowIfNull(indices);
        int[] selected = [.. indices];
        foreach (int index in selected)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(index, nameof(indices));
            ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count, nameof(indices));
        }

        return selected;
    }
}

/// <summary>Output of <see cref="ObservationFamily.ReduceToFiniteSubfamily"/>.</summary>
/// <param name="SelectedIndices">The indices added, in selection order.</param>
/// <param name="KernelDimensions">
/// <c>dim K_(J_m)</c> for each stage <c>m = 0 .. |J|</c>, starting with <c>n</c> for the empty subfamily.
/// </param>
/// <param name="Kernel">The common kernel of the selected subfamily.</param>
public sealed record FiniteReduction(
    IReadOnlyList<int> SelectedIndices,
    IReadOnlyList<int> KernelDimensions,
    Subspace Kernel);
