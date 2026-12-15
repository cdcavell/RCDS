using System.Numerics;
using RCDS.Core.Rcds006;

namespace RCDS.Web.Laboratory;

/// <summary>
/// Runs the RCDS-006 laboratory calculations (laboratory Stage 3, issue #94) through the shared RCDS.Core artifact
/// of issue #91: <see cref="LinearObservation"/>, <see cref="ObservationFamily"/> and its
/// <see cref="ObservationFamily.Analyze"/> contract, <see cref="Subspace"/> and <see cref="FiniteSpace"/>. This class
/// only arranges inputs and outputs; it holds no state and implements no rank, kernel or selection logic of its own.
/// </summary>
/// <remarks>
/// Finite-dimensional exact linear demonstrations only. They illustrate the RCDS-006 record; they do not prove P1 to
/// P3, which also cover infinite index sets and arbitrary codomains, and they are not independent review. Callers
/// pass inputs already checked by <see cref="Rcds006InputParser"/>.
/// </remarks>
public static class Rcds006Laboratory
{
    /// <summary>
    /// Evaluates the two-map family T₁(x, y) = a x + b y, T₂(x, y) = c x + d y on R² at the state (x, y).
    /// </summary>
    /// <param name="a">The coefficient a.</param>
    /// <param name="b">The coefficient b.</param>
    /// <param name="c">The coefficient c.</param>
    /// <param name="d">The coefficient d.</param>
    /// <param name="x">The first state coordinate.</param>
    /// <param name="y">The second state coordinate.</param>
    /// <returns>The calculation result.</returns>
    public static Rcds006PairResult Pair(long a, long b, long c, long d, long x, long y)
    {
        IReadOnlyList<int[]>[] observations =
        [
            [[checked((int)a), checked((int)b)]],
            [[checked((int)c), checked((int)d)]],
        ];

        return new Rcds006PairResult(a, b, c, d, Family(2, observations, [x, y], null));
    }

    /// <summary>
    /// Evaluates a finite family of integer matrices on R^n at the state v, optionally comparing v with a second
    /// state w.
    /// </summary>
    /// <param name="domainDimension">The domain dimension n.</param>
    /// <param name="observations">The matrices in original index order, each a list of rows of length n.</param>
    /// <param name="v">The state v, with n coordinates.</param>
    /// <param name="w">An optional second state w, with n coordinates.</param>
    /// <returns>The calculation result.</returns>
    public static Rcds006FamilyResult Family(
        int domainDimension,
        IReadOnlyList<IReadOnlyList<int[]>> observations,
        IReadOnlyList<long> v,
        IReadOnlyList<long>? w)
    {
        ArgumentNullException.ThrowIfNull(observations);
        ArgumentNullException.ThrowIfNull(v);

        LinearObservation[] maps =
            [.. observations.Select(rows => new LinearObservation(domainDimension, rows.Select(row => (IReadOnlyList<int>)row)))];
        var family = new ObservationFamily(domainDimension, maps);
        BigInteger[] state = ToBig(v);
        ObservationAnalysis analysis = family.Analyze(state);
        FiniteReduction reduction = analysis.Reduction;

        List<Rcds006ReductionStep> steps = [];
        for (int step = 1; step <= reduction.SelectedIndices.Count; step++)
        {
            int added = reduction.SelectedIndices[step - 1];
            Subspace before = family.CommonKernel(reduction.SelectedIndices.Take(step - 1));
            Subspace after = family.CommonKernel(reduction.SelectedIndices.Take(step));
            steps.Add(new Rcds006ReductionStep(
                step,
                added,
                reduction.KernelDimensions[step - 1],
                reduction.KernelDimensions[step],
                before.Basis,
                [.. before.Basis.Select(vector => (IReadOnlyList<BigInteger>)maps[added].Apply(vector))],
                after.Basis));
        }

        Rcds006CollisionCertificate? collision = null;
        if (analysis.CollisionWitness is { } witness)
        {
            collision = new Rcds006CollisionCertificate(
                witness,
                family.JointApply(family.AllIndices, FiniteSpace.ZeroVector(domainDimension)),
                family.JointApply(family.AllIndices, witness));
        }

        Rcds006Comparison? comparison = null;
        if (w is not null)
        {
            BigInteger[] other = ToBig(w);
            BigInteger[] difference = FiniteSpace.Subtract(state, other);
            BigInteger[] jointOfW = family.JointApply(family.AllIndices, other);
            comparison = new Rcds006Comparison(
                other,
                jointOfW,
                difference,
                FiniteSpace.IsZero(difference),
                analysis.JointOutput.SequenceEqual(jointOfW),
                analysis.CommonKernel.Contains(difference),
                family.JointApply(reduction.SelectedIndices, state),
                family.JointApply(reduction.SelectedIndices, other));
        }

        return new Rcds006FamilyResult(
            domainDimension,
            family.Observations,
            analysis,
            steps,
            reduction.Kernel.IsSameSubspaceAs(analysis.CommonKernel),
            collision,
            comparison);
    }

    private static BigInteger[] ToBig(IReadOnlyList<long> vector) => [.. vector.Select(value => (BigInteger)value)];
}
