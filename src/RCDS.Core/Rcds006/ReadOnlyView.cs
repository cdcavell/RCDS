using System.Numerics;

namespace RCDS.Core.Rcds006;

/// <summary>Read-only views of internal arrays, so that exposed collections cannot be changed by casting.</summary>
internal static class ReadOnlyView
{
    /// <summary>Wraps the outer array and each inner array in a read-only view.</summary>
    public static IReadOnlyList<IReadOnlyList<BigInteger>> Of(BigInteger[][] rows)
    {
        return Array.AsReadOnly(Array.ConvertAll(rows, row => (IReadOnlyList<BigInteger>)Array.AsReadOnly(row)));
    }
}
