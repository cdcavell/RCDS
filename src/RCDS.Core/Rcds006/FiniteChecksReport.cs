using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RCDS.Core.Rcds006;

/// <summary>Result of <see cref="FiniteChecks.Run"/>; <see cref="ToJson"/> writes it with sorted keys.</summary>
/// <param name="Cases">One entry per validation-case family, in check order.</param>
/// <param name="RandomFamilies">Summary of the pseudorandom families.</param>
/// <param name="KernelMembershipChecks">Grid vectors for which <c>T_J(v) = 0</c> was compared with <c>v in K_J</c>.</param>
/// <param name="OutputEqualityPairChecks">Grid pairs for which equal outputs were compared with the kernel test.</param>
/// <param name="SubfamiliesChecked">Subfamilies whose common kernel was computed in the exhaustive check.</param>
/// <param name="RankCertificates">
/// Kernels re-checked without the row reduction: direct multiplication of each basis vector and nonzero minors by
/// fraction-free elimination (rank-nullity).
/// </param>
public sealed record FiniteChecksReport(
    IReadOnlyList<CaseResult> Cases,
    RandomFamilySummary RandomFamilies,
    int KernelMembershipChecks,
    int OutputEqualityPairChecks,
    int SubfamiliesChecked,
    int RankCertificates)
{
    /// <summary>The command that reproduces the report, from the repository root.</summary>
    public const string RunCommand = "dotnet run --project src/RCDS.Rcds006.FiniteChecks --configuration Release";

    /// <summary>The required environment, not a measurement of the executing machine; fixed for deterministic output.</summary>
    public const string Environment =
        "Environment requirements (not measured runtime metadata): .NET SDK pinned in global.json (rollForward latestPatch), target framework net10.0; no external process or other language runtime.";

    /// <summary>How the pseudorandom families are generated.</summary>
    public const string Generator =
        "System.Random(seed); n in 0..4, 0..7 maps, codomain dimension 0..2; each entry 0 with probability 1/2, otherwise from {-2,-1,1,2}.";

    /// <summary>The fixed status written when every check passed.</summary>
    public const string Status = "passed";

    /// <summary>What the report does not show.</summary>
    public static IReadOnlyList<string> Limitations { get; } =
    [
        "Finite families of integer matrices on R^n only; P1 to P3 also cover infinite index sets and arbitrary real codomains.",
        "Validation case 3 is checked on the finite sample t = -3..3 of the infinite family, not on the family itself.",
        "Validation case 5 (an infinite-dimensional domain) cannot be represented and is not computed.",
        "Kernels, membership tests and the P2 construction use one exact row reduction. Kernel dimensions, rank-nullity and the final K_J = K_I are re-checked without it, by direct multiplication and nonzero minors computed by fraction-free (Bareiss) elimination.",
        "The {-1,0,1}^n grid checks use direct evaluation as finite sanity cross-checks; exhaustive subfamily enumeration shares the kernel solver and is not an independent rank check. Neither is a proof of P1 or P2. Enumeration is capped at families of at most 10 maps.",
        "The selected J is one deterministic choice within the bound n - dim K_I; it is not claimed to be minimal or unique. The smallest preserving subfamily size is reported for comparison only.",
        "The random-family counts depend on the sequence of System.Random for a fixed seed; the named cases do not.",
        "Passing these checks is a computational finding, not a proof and not independent review.",
    ];

    /// <summary>
    /// Writes the report as indented JSON with object keys sorted by ordinal comparison, two-space indentation,
    /// <c>\n</c> line endings and a final newline.
    /// </summary>
    public string ToJson()
    {
        JsonObject root = new()
        {
            ["investigation"] = "RCDS-006",
            ["arithmetic"] = "exact rational (System.Numerics.BigInteger); rank certificates by integer fraction-free elimination",
            ["run_command"] = RunCommand,
            ["environment"] = Environment,
            ["cases"] = new JsonArray([.. Cases.Select(item => (JsonNode?)ToJsonObject(item))]),
            ["random_families"] = new JsonObject
            {
                ["seed"] = RandomFamilies.Seed,
                ["generator"] = Generator,
                ["families"] = RandomFamilies.Families,
                ["max_domain_dimension"] = FiniteChecks.RandomMaxDomainDimension,
                ["max_family_size"] = FiniteChecks.RandomMaxFamilySize,
                ["max_codomain_dimension"] = FiniteChecks.RandomMaxCodomainDimension,
                ["nonzero_common_kernel"] = RandomFamilies.NonzeroCommonKernel,
                ["jointly_injective"] = RandomFamilies.JointlyInjective,
                ["all_components_non_injective_but_jointly_injective"] = RandomFamilies.AllComponentsNonInjectiveButJointlyInjective,
                ["selection_attains_bound"] = RandomFamilies.SelectionAttainsBound,
                ["selection_larger_than_minimum"] = RandomFamilies.SelectionLargerThanMinimum,
            },
            ["checks"] = new JsonObject
            {
                ["kernel_membership_grid_checks"] = KernelMembershipChecks,
                ["output_equality_pair_checks"] = OutputEqualityPairChecks,
                ["subfamilies_checked"] = SubfamiliesChecked,
                ["independent_rank_certificates"] = RankCertificates,
                ["counterexamples"] = 0,
            },
            ["limitations"] = new JsonArray([.. Limitations.Select(limitation => (JsonNode?)limitation)]),
            ["status"] = Status,
        };

        JsonWriterOptions options = new()
        {
            Indented = true,
            IndentSize = 2,
            NewLine = "\n",
        };

        using MemoryStream stream = new();
        using (Utf8JsonWriter writer = new(stream, options))
        {
            WriteSorted(writer, root);
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + "\n";
    }

    private static JsonObject ToJsonObject(CaseResult item)
    {
        return new JsonObject
        {
            ["name"] = item.Name,
            ["record_case"] = item.RecordCase,
            ["domain_dimension"] = item.DomainDimension,
            ["family_size"] = item.FamilySize,
            ["common_kernel_dimension"] = item.CommonKernelDimension,
            ["bound"] = item.Bound,
            ["jointly_injective"] = item.JointlyInjective,
            ["non_injective_components"] = item.NonInjectiveComponents,
            ["selected_indices"] = new JsonArray([.. item.SelectedIndices.Select(index => (JsonNode?)index)]),
            ["minimum_preserving_subfamily_size"] = item.MinimumPreservingSubfamilySize,
            ["matrices"] = new JsonArray([.. item.Matrices.Select(matrix => (JsonNode?)new JsonArray(
                [.. matrix.Select(row => (JsonNode?)new JsonArray([.. row.Select(value => (JsonNode?)value)]))]))]),
        };
    }

    private static void WriteSorted(Utf8JsonWriter writer, JsonNode? node)
    {
        switch (node)
        {
            case JsonObject jsonObject:
                writer.WriteStartObject();
                foreach (KeyValuePair<string, JsonNode?> property in jsonObject.OrderBy(pair => pair.Key, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Key);
                    WriteSorted(writer, property.Value);
                }

                writer.WriteEndObject();
                break;
            case JsonArray jsonArray:
                writer.WriteStartArray();
                foreach (JsonNode? item in jsonArray)
                {
                    WriteSorted(writer, item);
                }

                writer.WriteEndArray();
                break;
            case null:
                writer.WriteNullValue();
                break;
            default:
                node.WriteTo(writer);
                break;
        }
    }
}

/// <summary>Outcome for one validation-case family.</summary>
/// <param name="Name">Short identifier of the family.</param>
/// <param name="RecordCase">The validation case or obligation of the RCDS-006 record it illustrates.</param>
/// <param name="DomainDimension">The domain dimension <c>n</c>.</param>
/// <param name="FamilySize">The number of observations.</param>
/// <param name="CommonKernelDimension"><c>dim K_I</c>.</param>
/// <param name="Bound">The P2 bound <c>n - dim K_I</c>.</param>
/// <param name="JointlyInjective">Whether <c>K_I = {0}</c>.</param>
/// <param name="NonInjectiveComponents">How many individual observations are not injective.</param>
/// <param name="SelectedIndices">The subfamily chosen by the P2 construction, in selection order.</param>
/// <param name="MinimumPreservingSubfamilySize">
/// The smallest size of a subfamily with <c>K_J = K_I</c>, found by exhaustive enumeration as a cross-check. The
/// construction does not claim to attain it.
/// </param>
/// <param name="Matrices">
/// The input: each observation's integer matrix in original index order, as rows of length <c>n</c>.
/// </param>
public sealed record CaseResult(
    string Name,
    string RecordCase,
    int DomainDimension,
    int FamilySize,
    int CommonKernelDimension,
    int Bound,
    bool JointlyInjective,
    int NonInjectiveComponents,
    IReadOnlyList<int> SelectedIndices,
    int? MinimumPreservingSubfamilySize,
    IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> Matrices);

/// <summary>Summary of the pseudorandom families.</summary>
/// <param name="Seed">The <see cref="Random"/> seed.</param>
/// <param name="Families">Number of families checked.</param>
/// <param name="NonzeroCommonKernel">Families whose joint map is not injective.</param>
/// <param name="JointlyInjective">Families whose joint map is injective.</param>
/// <param name="AllComponentsNonInjectiveButJointlyInjective">Nonempty injective families with no injective member.</param>
/// <param name="SelectionAttainsBound">Families where the P2 construction selected exactly <c>n - dim K_I</c> indices.</param>
/// <param name="SelectionLargerThanMinimum">Families where a smaller kernel-preserving subfamily exists.</param>
public sealed record RandomFamilySummary(
    int Seed,
    int Families,
    int NonzeroCommonKernel,
    int JointlyInjective,
    int AllComponentsNonInjectiveButJointlyInjective,
    int SelectionAttainsBound,
    int SelectionLargerThanMinimum);
