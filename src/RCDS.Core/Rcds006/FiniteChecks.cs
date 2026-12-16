using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>
/// Deterministic finite checks for the RCDS-006 bounded reproduction (P1 to P3 and validation cases 1 to 4 and 6 in
/// docs/investigations/RCDS-006.md).
/// </summary>
/// <remarks>
/// The checks run on finite families of integer matrices on <c>R^n</c> with exact rational arithmetic. They
/// illustrate the drafted arguments and test this implementation; they do not prove P1 to P3, which also cover
/// infinite index sets and arbitrary real codomains. Validation case 5 (an infinite-dimensional domain) cannot be
/// represented and is not computed. Pseudorandom families use the fixed seed <see cref="RandomSeed"/>. A failed
/// expectation throws <see cref="FiniteCheckFailedException"/>.
/// </remarks>
public static class FiniteChecks
{
    /// <summary>Seed of the <see cref="Random"/> instance that generates the pseudorandom families.</summary>
    public const int RandomSeed = 6006;

    /// <summary>Number of pseudorandom families checked.</summary>
    public const int RandomFamilyCount = 1000;

    /// <summary>Largest domain dimension of a pseudorandom family.</summary>
    public const int RandomMaxDomainDimension = 4;

    /// <summary>Largest number of observations in a pseudorandom family.</summary>
    public const int RandomMaxFamilySize = 7;

    /// <summary>Largest codomain dimension of an observation in a pseudorandom family.</summary>
    public const int RandomMaxCodomainDimension = 2;

    /// <summary>Largest domain dimension for which the kernel-membership grid check runs.</summary>
    public const int KernelGridMaxDimension = 4;

    /// <summary>Largest domain dimension for which the output-equality pair check runs.</summary>
    public const int PairGridMaxDimension = 3;

    /// <summary>Largest family size for which every subfamily is enumerated.</summary>
    public const int ExhaustiveMaxFamilySize = 10;

    /// <summary>Runs every check and returns the report.</summary>
    /// <exception cref="FiniteCheckFailedException">An expectation failed.</exception>
    public static FiniteChecksReport Run()
    {
        Counters counters = new();
        List<CaseResult> cases = [];

        foreach (NamedCase named in NamedCases())
        {
            FamilyResult result = CheckFamily(named.Family, counters);
            named.Expect(named.Family, result);
            cases.Add(new CaseResult(
                named.Name,
                named.RecordCase,
                named.Family.DomainDimension,
                named.Family.Count,
                result.CommonKernelDimension,
                result.Bound,
                result.JointlyInjective,
                result.NonInjectiveComponents,
                result.Reduction.SelectedIndices,
                result.MinimumPreservingSize,
                Matrices(named.Family)));
        }

        RandomFamilySummary random = RunRandomFamilies(counters);
        return new FiniteChecksReport(
            cases,
            random,
            counters.KernelMembershipChecks,
            counters.OutputEqualityPairChecks,
            counters.SubfamiliesChecked,
            counters.RankCertificates);
    }

    /// <summary>The validation-case families of the RCDS-006 record, with the expectations stated there.</summary>
    internal static IEnumerable<NamedCase> NamedCases()
    {
        // Case 1 / P3: complementary coordinate maps on R^2.
        yield return new NamedCase(
            "complementary_coordinates",
            "1 (P3)",
            Family(2, LinearObservation.Row(1, 0), LinearObservation.Row(0, 1)),
            (family, result) =>
            {
                Require(result.NonInjectiveComponents == 2, "case 1: both components must be non-injective");
                Require(result.JointlyInjective, "case 1: the joint map must be injective");
                Require(result.MinimumPreservingSize == 2 && result.Bound == 2, "case 1: both maps must be needed");
                RequireCollision(family, [0], FiniteSpace.UnitVector(2, 1), "case 1: T_1 witness (0,1)");
                RequireCollision(family, [1], FiniteSpace.UnitVector(2, 0), "case 1: T_2 witness (1,0)");
            });

        // Case 2: redundant nonseparation, T_i(x, y) = a_i x with a_i != 0 and a repetition.
        yield return new NamedCase(
            "redundant_nonseparation",
            "2",
            Family(2, LinearObservation.Row(1, 0), LinearObservation.Row(-2, 0), LinearObservation.Row(3, 0), LinearObservation.Row(1, 0)),
            (family, result) =>
            {
                Require(result.CommonKernelDimension == 1 && result.Bound == 1, "case 2: common kernel must be a line");
                Require(family.CommonKernel().Contains(FiniteSpace.UnitVector(2, 1)), "case 2: (0,1) must be in K_I");
                Require(!result.AnySubfamilyInjective, "case 2: no subfamily may be injective");
                Require(result.MinimumPreservingSize == 1, "case 2: a singleton must preserve K_I");
                for (int index = 0; index < family.Count; index++)
                {
                    Require(family.CommonKernel([index]).IsSameSubspaceAs(family.CommonKernel()), "case 2: every singleton must preserve K_I");
                }

                RequireCollision(family, family.AllIndices, FiniteSpace.UnitVector(2, 1), "case 2: (0,0) and (0,1)");
            });

        // Case 3: a finite sample t = -3..3 of the infinite family T_t(x, y) = x + t y.
        yield return new NamedCase(
            "affine_line_sample",
            "3 (finite sample of the infinite family)",
            Family(2, [.. Enumerable.Range(-3, 7).Select(t => LinearObservation.Row(1, t))]),
            (family, result) =>
            {
                Require(result.NonInjectiveComponents == family.Count, "case 3: no singleton may be injective");
                for (int index = 0; index < family.Count; index++)
                {
                    int t = index - 3;
                    Require(family.Observations[index].Kernel.Contains([-t, 1]), "case 3: (-t,1) must be in ker T_t");
                    for (int other = index + 1; other < family.Count; other++)
                    {
                        Require(family.CommonKernel([index, other]).IsZero, "case 3: every pair of distinct t must separate");
                    }
                }

                Require(family.CommonKernel([3, 4]).IsZero, "case 3: the record's indices t = 0 and t = 1 must suffice");
                Require(result.JointlyInjective && result.Bound == 2 && result.MinimumPreservingSize == 2, "case 3: bound 2 attained");
            });

        // Case 4: sharpness, the n coordinate maps on R^n.
        for (int n = 2; n <= 6; n++)
        {
            int dimension = n;
            yield return new NamedCase(
                $"coordinate_maps_n{dimension}",
                "4 (sharpness)",
                Family(dimension, [.. Enumerable.Range(0, dimension).Select(index => LinearObservation.Coordinate(dimension, index))]),
                (family, result) =>
                {
                    Require(result.JointlyInjective && result.NonInjectiveComponents == dimension, "case 4: components non-injective, family injective");
                    Require(result.MinimumPreservingSize == dimension && result.Bound == dimension, "case 4: all n maps must be needed");
                    foreach (int[] subset in Subsets(dimension).Where(subset => subset.Length < dimension))
                    {
                        int omitted = Enumerable.Range(0, dimension).First(index => !subset.Contains(index));
                        RequireCollision(family, subset, FiniteSpace.UnitVector(dimension, omitted), "case 4: omitted unit vector");
                    }
                });
        }

        // Case 6: degenerate cases.
        yield return new NamedCase(
            "zero_domain_empty_family",
            "6 (V = {0}, I empty)",
            Family(0),
            (_, result) => RequireDegenerate(result, injective: true, "case 6: V = {0}, I empty"));

        yield return new NamedCase(
            "zero_domain_zero_maps",
            "6 (V = {0}, nonempty family of zero maps)",
            Family(0, LinearObservation.Zero(0, 0), LinearObservation.Zero(0, 1), LinearObservation.Zero(0, 2)),
            (_, result) =>
            {
                RequireDegenerate(result, injective: true, "case 6: V = {0}, zero maps");
                Require(result.NonInjectiveComponents == 0, "case 6: every map out of {0} is injective");
            });

        for (int n = 1; n <= 4; n++)
        {
            int dimension = n;
            yield return new NamedCase(
                $"empty_family_n{dimension}",
                "6 (I empty)",
                Family(dimension),
                (family, result) =>
                {
                    RequireDegenerate(result, injective: false, "case 6: I empty");
                    RequireCollision(family, [], FiniteSpace.UnitVector(dimension, 0), "case 6: I empty, zero and e_0");
                });

            yield return new NamedCase(
                $"all_zero_maps_n{dimension}",
                "6 (all components zero)",
                Family(dimension, LinearObservation.Zero(dimension, 1), LinearObservation.Zero(dimension, 2), LinearObservation.Zero(dimension, 0)),
                (family, result) =>
                {
                    RequireDegenerate(result, injective: false, "case 6: all zero");
                    Require(result.NonInjectiveComponents == family.Count, "case 6: every zero map on a nonzero space is non-injective");
                    RequireCollision(family, family.AllIndices, FiniteSpace.UnitVector(dimension, 0), "case 6: all zero, zero and e_0");
                });
        }

        yield return new NamedCase(
            "repeated_nonzero_map",
            "6 (repeated map)",
            Family(2, LinearObservation.Row(1, 1), LinearObservation.Row(1, 1), LinearObservation.Row(1, 1)),
            (family, result) =>
            {
                Require(result.CommonKernelDimension == 1 && result.Bound == 1, "case 6: K_I = ker S, a line");
                Require(result.Reduction.SelectedIndices.Count == 1 && result.MinimumPreservingSize == 1, "case 6: one copy suffices");
                RequireCollision(family, family.AllIndices, [1, -1], "case 6: repeated map, (1,-1)");
            });

        yield return new NamedCase(
            "repeated_zero_map",
            "6 (repeated zero map)",
            Family(2, LinearObservation.Zero(2, 1), LinearObservation.Zero(2, 1), LinearObservation.Zero(2, 1)),
            (_, result) => RequireDegenerate(result, injective: false, "case 6: repeated zero map"));

        yield return new NamedCase(
            "one_injective_member",
            "6 (one injective map)",
            Family(2, LinearObservation.Row(1, 0), LinearObservation.Identity(2), LinearObservation.Row(0, 1)),
            (family, result) =>
            {
                Require(result.JointlyInjective && result.Bound == 2, "case 6: full family injective");
                Require(family.CommonKernel([1]).IsZero && result.MinimumPreservingSize == 1, "case 6: the injective member alone suffices");
                Require(result.NonInjectiveComponents == 2, "case 6: exactly one member is injective");
            });
    }

    private static FamilyResult CheckFamily(ObservationFamily family, Counters counters)
    {
        int n = family.DomainDimension;
        Subspace fullKernel = family.CommonKernel();
        IReadOnlyList<int> all = family.AllIndices;

        // P1: a nonzero kernel vector gives an explicit collision with 0 under direct evaluation. The certificate also
        // re-checks dim K_I and rank-nullity without the row reduction that computed the basis.
        CertifyKernel(family, all, fullKernel, "P1: K_I", counters);
        for (int index = 0; index < family.Count; index++)
        {
            CertifyKernel(family, [index], family.Observations[index].Kernel, $"P1: ker T_{index}", counters);
        }

        // P2: the construction of the record, step by step.
        FiniteReduction reduction;
        try
        {
            reduction = family.ReduceToFiniteSubfamily();
        }
        catch (InvalidOperationException exception)
        {
            throw new FiniteCheckFailedException("P2: " + exception.Message, exception);
        }

        int bound = n - fullKernel.Dimension;
        Require(reduction.SelectedIndices.All(index => index >= 0 && index < family.Count), "P2: an index is outside the family");
        Require(reduction.SelectedIndices.Distinct().Count() == reduction.SelectedIndices.Count, "P2: an index was selected twice");
        Require(reduction.KernelDimensions.Count == reduction.SelectedIndices.Count + 1, "P2: incorrect number of recorded stages");
        Require(reduction.KernelDimensions[0] == n, "P2: the construction must start at K_{} = R^n");
        for (int step = 1; step < reduction.KernelDimensions.Count; step++)
        {
            Require(reduction.KernelDimensions[step] < reduction.KernelDimensions[step - 1], "P2: dimension did not drop strictly");
            Require(reduction.KernelDimensions[step] >= fullKernel.Dimension, "P2: dimension fell below dim K_I");
        }

        Require(reduction.Kernel.IsSameSubspaceAs(fullKernel), "P2: K_J differs from K_I");
        Require(reduction.SelectedIndices.Count <= bound, "P2: |J| exceeds n - dim K_I");

        // P2 without the row reduction: each stage's kernel dimension is certified, and K_J = K_I follows from
        // K_I in K_J (every basis vector of K_I has T_J output zero by direct multiplication) and equal certified
        // dimensions.
        for (int stage = 0; stage < reduction.KernelDimensions.Count; stage++)
        {
            int[] prefix = [.. reduction.SelectedIndices.Take(stage)];
            // Certify the actual returned kernel at the final stage (including the empty selection).
            Subspace stageKernel = stage == reduction.SelectedIndices.Count ? reduction.Kernel : family.CommonKernel(prefix);
            Require(stageKernel.Dimension == reduction.KernelDimensions[stage], "P2: recorded stage dimension differs");
            CertifyKernel(family, prefix, stageKernel, $"P2: K_J at stage {stage}", counters);
        }

        Require(reduction.Kernel.Dimension == fullKernel.Dimension, "P2: certified final dimension differs from dim K_I");
        foreach (IReadOnlyList<BigInteger> basisVector in fullKernel.Basis)
        {
            Require(
                FiniteSpace.IsZero(family.JointApply(reduction.SelectedIndices, basisVector)),
                "P2: a vector of K_I is not in K_J by direct multiplication");
        }

        // Cross-check, not proof: on the finite grid {-1,0,1}^n, kernel membership against direct evaluation, for
        // J = I and the selected J.
        if (n <= KernelGridMaxDimension)
        {
            foreach (BigInteger[] vector in FiniteSpace.EnumerateSigned(n))
            {
                foreach ((IReadOnlyList<int> indices, Subspace kernel) in new[] { (all, fullKernel), (reduction.SelectedIndices, reduction.Kernel) })
                {
                    counters.KernelMembershipChecks++;
                    Require(
                        FiniteSpace.IsZero(family.JointApply(indices, vector)) == kernel.Contains(vector),
                        "P1: T_J(v) = 0 disagrees with v in K_J");
                }
            }
        }

        // Cross-check, not proof: on finite grid pairs, equal outputs iff the difference is in K_I, and the selected J
        // makes exactly the distinctions the full family makes.
        if (n <= PairGridMaxDimension)
        {
            List<BigInteger[]> grid = [.. FiniteSpace.EnumerateSigned(n)];
            List<BigInteger[]> fullOutputs = [.. grid.Select(vector => family.JointApply(all, vector))];
            List<BigInteger[]> selectedOutputs = [.. grid.Select(vector => family.JointApply(reduction.SelectedIndices, vector))];
            for (int left = 0; left < grid.Count; left++)
            {
                for (int right = 0; right < grid.Count; right++)
                {
                    counters.OutputEqualityPairChecks++;
                    bool fullEqual = fullOutputs[left].SequenceEqual(fullOutputs[right]);
                    Require(
                        fullEqual == fullKernel.Contains(FiniteSpace.Subtract(grid[left], grid[right])),
                        "P1: T_I(v) = T_I(w) disagrees with v - w in K_I");
                    Require(
                        fullEqual == selectedOutputs[left].SequenceEqual(selectedOutputs[right]),
                        "P2: the selected subfamily and the full family make different distinctions");
                    if (fullKernel.IsZero && left != right)
                    {
                        Require(!fullEqual, "P1: zero common kernel but a finite collision");
                    }
                }
            }
        }

        // Cross-check, not proof: exhaustive enumeration of every subfamily, capped separately at
        // ExhaustiveMaxFamilySize. No subfamily separates more than the full family, and the smallest
        // kernel-preserving subfamily is reported for comparison only; the construction does not claim it.
        int? minimum = null;
        bool anySubfamilyInjective = false;
        if (family.Count <= ExhaustiveMaxFamilySize)
        {
            foreach (int[] subset in Subsets(family.Count))
            {
                counters.SubfamiliesChecked++;
                Subspace kernel = family.CommonKernel(subset);
                Require(fullKernel.IsContainedIn(kernel), "P2: K_I is not contained in K_J");
                if (kernel.Dimension == fullKernel.Dimension && (minimum is null || subset.Length < minimum))
                {
                    minimum = subset.Length;
                }

                if (kernel.IsZero)
                {
                    anySubfamilyInjective = true;
                    Require(fullKernel.IsZero, "P2: a subfamily separates but the full family does not");
                }
            }

            Require(minimum is not null && minimum <= reduction.SelectedIndices.Count, "P2: exhaustive minimum is inconsistent");
        }

        int nonInjective = family.Observations.Count(observation => !observation.IsInjective);
        return new FamilyResult(
            fullKernel.Dimension,
            bound,
            fullKernel.IsZero,
            nonInjective,
            reduction,
            minimum,
            anySubfamilyInjective);
    }

    private static RandomFamilySummary RunRandomFamilies(Counters counters)
    {
        Random random = new(RandomSeed);
        int nonzeroKernel = 0;
        int injective = 0;
        int allComponentsNonInjectiveButJointlyInjective = 0;
        int selectionAttainsBound = 0;
        int selectionAboveMinimum = 0;
        for (int sample = 0; sample < RandomFamilyCount; sample++)
        {
            int n = random.Next(0, RandomMaxDomainDimension + 1);
            int size = random.Next(0, RandomMaxFamilySize + 1);
            List<LinearObservation> observations = [];
            for (int member = 0; member < size; member++)
            {
                int codomain = random.Next(0, RandomMaxCodomainDimension + 1);
                List<int[]> rows = [];
                for (int row = 0; row < codomain; row++)
                {
                    // Half of the entries are zero, so that nonzero common kernels are frequent.
                    rows.Add([.. Enumerable.Range(0, n).Select(_ => random.Next(2) == 0 ? 0 : RandomNonzeroEntry(random))]);
                }

                observations.Add(new LinearObservation(n, rows));
            }

            ObservationFamily family = new(n, observations);
            FamilyResult result = CheckFamily(family, counters);
            if (result.JointlyInjective)
            {
                injective++;
                if (family.Count > 0 && result.NonInjectiveComponents == family.Count)
                {
                    allComponentsNonInjectiveButJointlyInjective++;
                }
            }
            else
            {
                nonzeroKernel++;
            }

            if (result.Reduction.SelectedIndices.Count == result.Bound)
            {
                selectionAttainsBound++;
            }

            if (result.MinimumPreservingSize < result.Reduction.SelectedIndices.Count)
            {
                selectionAboveMinimum++;
            }
        }

        return new RandomFamilySummary(
            RandomSeed,
            RandomFamilyCount,
            nonzeroKernel,
            injective,
            allComponentsNonInjectiveButJointlyInjective,
            selectionAttainsBound,
            selectionAboveMinimum);
    }

    private static int RandomNonzeroEntry(Random random)
    {
        int magnitude = random.Next(1, 3);
        return random.Next(2) == 0 ? -magnitude : magnitude;
    }

    private static System.Collections.ObjectModel.ReadOnlyCollection<IReadOnlyList<IReadOnlyList<int>>> Matrices(ObservationFamily family)
    {
        return Array.AsReadOnly([.. family.Observations.Select(observation =>
            (IReadOnlyList<IReadOnlyList<int>>)Array.AsReadOnly([.. observation.Rows.Select(row =>
                (IReadOnlyList<int>)Array.AsReadOnly([.. row.Select(value => (int)value)]))]))]);
    }

    private static ObservationFamily Family(int domainDimension, params LinearObservation[] observations)
    {
        return new ObservationFamily(domainDimension, observations);
    }

    private static IEnumerable<int[]> Subsets(int count)
    {
        for (int mask = 0; mask < 1 << count; mask++)
        {
            yield return [.. Enumerable.Range(0, count).Where(index => (mask & (1 << index)) != 0)];
        }
    }

    /// <summary>
    /// Certifies <paramref name="kernel"/> as the kernel of the stacked matrix of <paramref name="indices"/> without
    /// <see cref="ExactLinearAlgebra"/>: every basis vector is nonzero and has output zero by direct multiplication,
    /// the basis has a nonzero <c>d x d</c> minor (so it is linearly independent), and the stacked matrix has a
    /// nonzero <c>(n - d) x (n - d)</c> minor (so its rank is at least <c>n - d</c>). Together these give rank
    /// exactly <c>n - d</c>, <c>dim ker = d</c> and a basis that spans the kernel.
    /// </summary>
    private static void CertifyKernel(
        ObservationFamily family,
        IReadOnlyList<int> indices,
        Subspace kernel,
        string label,
        Counters counters)
    {
        int n = family.DomainDimension;
        Require(kernel.AmbientDimension == n, label + ": incorrect ambient dimension");
        Require(kernel.Dimension <= n, label + ": dimension exceeds ambient dimension");
        foreach (IReadOnlyList<BigInteger> basisVector in kernel.Basis)
        {
            Require(!FiniteSpace.IsZero(basisVector), label + ": basis vector is zero");
            Require(FiniteSpace.IsZero(family.JointApply(indices, basisVector)), label + ": basis vector has nonzero output");
        }

        IReadOnlyList<BigInteger>[] stacked = [.. indices.SelectMany(index => family.Observations[index].Rows)];
        Require(IndependentRank.HasNonzeroMinor(kernel.Basis, n, kernel.Dimension), label + ": basis is not linearly independent");
        Require(IndependentRank.HasNonzeroMinor(stacked, n, n - kernel.Dimension), label + ": rank is below n - dim kernel");
        counters.RankCertificates++;
    }

    private static void RequireDegenerate(FamilyResult result, bool injective, string label)
    {
        Require(result.Bound == 0 && result.Reduction.SelectedIndices.Count == 0, label + ": J must be empty with bound 0");
        Require(result.JointlyInjective == injective, label + ": unexpected joint injectivity");
    }

    private static void RequireCollision(ObservationFamily family, IReadOnlyList<int> indices, IReadOnlyList<BigInteger> witness, string label)
    {
        Require(!FiniteSpace.IsZero(witness), label + ": witness must be nonzero");
        Require(
            family.JointApply(indices, witness).SequenceEqual(family.JointApply(indices, FiniteSpace.ZeroVector(family.DomainDimension))),
            label + ": witness and zero must have equal outputs");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new FiniteCheckFailedException(message);
        }
    }

    internal sealed record NamedCase(
        string Name,
        string RecordCase,
        ObservationFamily Family,
        Action<ObservationFamily, FamilyResult> Expect);

    internal sealed record FamilyResult(
        int CommonKernelDimension,
        int Bound,
        bool JointlyInjective,
        int NonInjectiveComponents,
        FiniteReduction Reduction,
        int? MinimumPreservingSize,
        bool AnySubfamilyInjective);

    private sealed class Counters
    {
        public int KernelMembershipChecks { get; set; }

        public int OutputEqualityPairChecks { get; set; }

        public int SubfamiliesChecked { get; set; }

        public int RankCertificates { get; set; }
    }
}
