using System.Globalization;
using System.Numerics;
using System.Reflection;
using RCDS.Core.Rcds006;
using RCDS.Core.Unfolding;

namespace RCDS.Web.Laboratory;

/// <summary>Formats laboratory values for display. Formatting never changes a value.</summary>
public static class LaboratoryFormat
{
    /// <summary>Gets the informational version of the RCDS.Core assembly that performed the calculations.</summary>
    public static string CoreVersion { get; } =
        typeof(EvenOddUnfolding).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
        ?? "unknown";

    /// <summary>Formats a vector as <c>(v0, v1, ...)</c>; the empty vector is <c>()</c>.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The formatted vector.</returns>
    public static string Vector(IEnumerable<long> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        return "(" + string.Join(", ", vector.Select(Number)) + ")";
    }

    /// <summary>Formats an exact integer vector as <c>(v0, v1, ...)</c>; the empty vector is <c>()</c>.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The formatted vector.</returns>
    public static string Vector(IEnumerable<BigInteger> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        return "(" + string.Join(", ", vector.Select(value => value.ToString(CultureInfo.InvariantCulture))) + ")";
    }

    /// <summary>
    /// Formats a subspace by its computed basis as <c>span{(..), (..)}</c>; the zero subspace is <c>{0}</c>.
    /// </summary>
    /// <param name="basis">The basis vectors.</param>
    /// <returns>The formatted subspace.</returns>
    public static string Span(IEnumerable<IEnumerable<BigInteger>> basis)
    {
        ArgumentNullException.ThrowIfNull(basis);

        string[] vectors = [.. basis.Select(Vector)];
        return vectors.Length == 0 ? "{0}" : "span{" + string.Join(", ", vectors) + "}";
    }

    /// <summary>
    /// Formats the matrix of an observation in the laboratory's input syntax: rows separated by <c>|</c> inside
    /// square brackets. A map to the zero space is <c>[]</c>, and a row with no entries is <c>()</c>.
    /// </summary>
    /// <param name="observation">The observation.</param>
    /// <returns>The formatted matrix.</returns>
    public static string Matrix(LinearObservation observation)
    {
        ArgumentNullException.ThrowIfNull(observation);

        return "[" + string.Join(" | ", observation.Rows.Select(row =>
            row.Count == 0 ? "()" : string.Join(", ", row.Select(value => value.ToString(CultureInfo.InvariantCulture))))) + "]";
    }

    /// <summary>Formats a set of original indices as <c>{i0, i1, ...}</c>; the empty set is <c>∅</c>.</summary>
    /// <param name="indices">The indices, in the order to show.</param>
    /// <returns>The formatted set.</returns>
    public static string IndexSet(IEnumerable<int> indices)
    {
        ArgumentNullException.ThrowIfNull(indices);

        string[] items = [.. indices.Select(index => index.ToString(CultureInfo.InvariantCulture))];
        return items.Length == 0 ? "∅" : "{" + string.Join(", ", items) + "}";
    }

    /// <summary>Formats an index list as <c>(i0, i1, ...)</c>.</summary>
    /// <param name="indices">The indices.</param>
    /// <returns>The formatted indices.</returns>
    public static string Indices(IEnumerable<int> indices)
    {
        ArgumentNullException.ThrowIfNull(indices);

        return "(" + string.Join(", ", indices.Select(index => index.ToString(CultureInfo.InvariantCulture))) + ")";
    }

    /// <summary>Formats an integer with the invariant culture.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The formatted value.</returns>
    public static string Number(long value) => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>Formats a vector as a comma-separated form value, for presets and redisplay.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The form value.</returns>
    public static string FormValue(IEnumerable<long> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);

        return string.Join(",", vector.Select(Number));
    }

    /// <summary>Describes an order relation between a left and a right element.</summary>
    /// <param name="relation">The relation.</param>
    /// <param name="left">The left element's name.</param>
    /// <param name="right">The right element's name.</param>
    /// <returns>The description.</returns>
    public static string Relation(OrderRelation relation, string left, string right) => relation switch
    {
        OrderRelation.Equal => $"{left} = {right}",
        OrderRelation.LeftBelow => $"{left} < {right}",
        OrderRelation.RightBelow => $"{right} < {left}",
        OrderRelation.Incomparable => $"{left} and {right} are incomparable",
        _ => throw new ArgumentOutOfRangeException(nameof(relation), relation, null),
    };
}
