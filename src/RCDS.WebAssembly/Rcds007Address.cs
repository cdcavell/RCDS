using System.Text;
using System.Text.Encodings.Web;

namespace RCDS.WebAssembly;

/// <summary>
/// Maps the address of the browser client to and from the raw field values of an RCDS-007 submission. The query has the
/// same form as the query of the MVC page, and is decoded and encoded as ASP.NET Core does it.
/// </summary>
public static class Rcds007Address
{
    /// <summary>The path of the MVC page, which takes the same query. The reproducibility record names this path.</summary>
    public const string MvcPath = "/Laboratory/Rcds007";

    /// <summary>Removes the fragment from an address.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The address up to the first number sign.</returns>
    public static string WithoutFragment(string address)
    {
        ArgumentNullException.ThrowIfNull(address);

        return address.Split('#', 2)[0];
    }

    /// <summary>
    /// Reads every key of an address query in order. Repeated keys stay separate entries, a bare key has an empty value and
    /// a malformed percent escape stays as it is, so that validation sees what was supplied.
    /// </summary>
    /// <param name="address">The address, with or without a query and a fragment.</param>
    /// <returns>One entry for each occurrence of a key.</returns>
    public static IEnumerable<KeyValuePair<string, IReadOnlyList<string?>>> Values(string address)
    {
        string[] parts = WithoutFragment(address).Split('?', 2);
        if (parts.Length == 1)
        {
            yield break;
        }

        foreach (string segment in parts[1].Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            string[] pair = segment.Split('=', 2);
            yield return new(Decode(pair[0]), [pair.Length == 1 ? string.Empty : Decode(pair[1])]);
        }
    }

    /// <summary>Encodes field values as a query, in the given order.</summary>
    /// <param name="values">The raw field values.</param>
    /// <returns>The query with its leading question mark.</returns>
    public static string Query(IEnumerable<KeyValuePair<string, string>> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        var builder = new StringBuilder();
        foreach ((string name, string value) in values)
        {
            _ = builder
                .Append(builder.Length == 0 ? '?' : '&')
                .Append(UrlEncoder.Default.Encode(name))
                .Append('=')
                .Append(UrlEncoder.Default.Encode(value));
        }

        return builder.ToString();
    }

    private static string Decode(string text) => Uri.UnescapeDataString(text.Replace('+', ' '));
}
