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
public sealed record FiniteChecksReport(
    IReadOnlyList<CaseResult> Cases,
    RandomFamilySummary RandomFamilies,
    int KernelMembershipChecks,
    int OutputEqualityPairChecks,
    int SubfamiliesChecked)
{
    /// <summary>The fixed status written when every check passed.</summary>
    public const string Status = "passed";

    /// <summary>What the report does not show.</summary>
    public static IReadOnlyList<string> Limitations { get; } =
    [
        "Finite families of integer matrices on R^n only; P1 to P3 also cover infinite index sets and arbitrary real codomains.",
        "Validation case 3 is checked on the finite sample t = -3..3 of the infinite family, not on the family itself.",
        "Validation case 5 (an infinite-dimensional domain) cannot be represented and is not computed.",
        "Kernels and the P2 construction use the same exact row reduction; grid checks compare it with direct evaluation on {-1,0,1}^n only.",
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
            ["arithmetic"] = "exact rational (System.Numerics.BigInteger)",
            ["cases"] = new JsonArray([.. Cases.Select(item => (JsonNode?)ToJsonObject(item))]),
            ["random_families"] = new JsonObject
            {
                ["seed"] = RandomFamilies.Seed,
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
/// The smallest size of a subfamily with <c>K_J = K_I</c>, found by exhaustive enumeration.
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
    int? MinimumPreservingSubfamilySize);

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
