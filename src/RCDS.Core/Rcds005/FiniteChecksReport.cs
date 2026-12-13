using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace RCDS.Core.Rcds005;

/// <summary>
/// Result of <see cref="FiniteChecks.Run"/>. <see cref="ToJson"/> writes the JSON schema of the issue #20 artifact:
/// the same field names, types, array ordering and values, with keys sorted.
/// </summary>
public sealed record FiniteChecksReport(
    int VectorCases,
    int MaxExactNormSquaredDifference,
    int ProductRoundTripCases,
    int CoordinatewiseOrderPairCases,
    OrderWitness LexicographicPreservationCounterexample,
    OrderWitness LexicographicReflectionCounterexample,
    int ProperPrefixCollisionCases,
    int ProperCoordinateSubfamilyCollisionCases,
    int FullFiniteCoordinateFamilyInjectiveDimensions)
{
    /// <summary>The run status. Failed runs throw instead of returning a report.</summary>
    public static string Status => "passed";

    /// <summary>Stated limitations, reported verbatim with every run.</summary>
    public static IReadOnlyList<string> Limitations { get; } =
    [
        "Only finite vectors over the fixed alphabet were checked.",
        "The P1 check only confirms finite slicing shapes and is mathematically trivial.",
        "Passing checks do not prove or verify an infinite-dimensional obligation.",
        "In R^N the full N-coordinate family recovers the vector; this does not "
            + "provide a fixed finite family that recovers an element of l2.",
    ];

    /// <summary>Builds the report as a JSON object.</summary>
    public JsonObject ToJsonObject()
    {
        return new JsonObject
        {
            ["artifact"] = "RCDS-005 finite computational sanity checks",
            ["classification"] = "computational finding",
            ["inputs"] = new JsonObject
            {
                ["alphabet"] = ToJsonArray(FiniteVectors.Alphabet),
                ["arithmetic"] = "exact integer",
                ["dimension_range_inclusive"] = new JsonArray(0, FiniteChecks.MaxDimension),
                ["enumeration"] = "exhaustive",
                ["random_seed"] = null,
            },
            ["results"] = new JsonObject
            {
                ["P1"] = new JsonObject
                {
                    ["interpretation"] = "trivial finite slicing-shape illustration only",
                    ["trivial_split_shape_cases"] = VectorCases,
                },
                ["P2"] = new JsonObject
                {
                    ["direct_sum_norm_squared_cases"] = VectorCases,
                    ["max_exact_norm_squared_difference"] = MaxExactNormSquaredDifference,
                    ["counterexamples"] = 0,
                },
                ["P3"] = new JsonObject
                {
                    ["domain_round_trip_cases"] = VectorCases,
                    ["product_round_trip_cases"] = ProductRoundTripCases,
                    ["counterexamples"] = 0,
                },
                ["P5"] = new JsonObject
                {
                    ["coordinatewise_order_pair_cases"] = CoordinatewiseOrderPairCases,
                    ["coordinatewise_counterexamples"] = 0,
                    ["lexicographic_preservation_counterexample"] = ToJsonObject(LexicographicPreservationCounterexample),
                    ["lexicographic_reflection_counterexample"] = ToJsonObject(LexicographicReflectionCounterexample),
                },
                ["P6"] = new JsonObject
                {
                    ["proper_prefix_collision_cases"] = ProperPrefixCollisionCases,
                    ["proper_coordinate_subfamily_collision_cases"] = ProperCoordinateSubfamilyCollisionCases,
                    ["full_finite_coordinate_family_injective_dimensions"] = FullFiniteCoordinateFamilyInjectiveDimensions,
                },
            },
            ["limitations"] = new JsonArray([.. Limitations.Select(limitation => (JsonNode?)limitation)]),
            ["status"] = Status,
        };
    }

    /// <summary>
    /// Writes the report as indented JSON with object keys sorted by ordinal comparison, two-space indentation,
    /// <c>\n</c> line endings and a final newline.
    /// </summary>
    public string ToJson()
    {
        JsonWriterOptions options = new()
        {
            Indented = true,
            IndentSize = 2,
            NewLine = "\n",
        };

        using MemoryStream stream = new();
        using (Utf8JsonWriter writer = new(stream, options))
        {
            WriteSorted(writer, ToJsonObject());
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + "\n";
    }

    private static JsonObject ToJsonObject(OrderWitness witness)
    {
        return new JsonObject
        {
            ["left"] = ToJsonArray(witness.Left),
            ["right"] = ToJsonArray(witness.Right),
            ["split_left"] = new JsonArray(ToJsonArray(witness.SplitLeft.Even), ToJsonArray(witness.SplitLeft.Odd)),
            ["split_right"] = new JsonArray(ToJsonArray(witness.SplitRight.Even), ToJsonArray(witness.SplitRight.Odd)),
        };
    }

    private static JsonArray ToJsonArray(IEnumerable<int> values)
    {
        return new JsonArray([.. values.Select(value => (JsonNode?)value)]);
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
